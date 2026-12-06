using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera cam;
    [SerializeField] private Renderer bodyRenderer;
    [SerializeField] private Transform swordPivot;
    [SerializeField] private GameObject swordPrefab;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [Tooltip("Speed multiplier when moving directly away from facing direction, sideways blended.")]
    [Range(0.1f, 1f)]
    [SerializeField] private float backwardSpeedMultiplier = 0.6f;
    [SerializeField] private float gravity = -25f;

    [Header("Jumping")]
    [SerializeField] private bool enableJumping = false;
    [SerializeField] private float jumpHeight = 1.2f;

    [Header("Attack")]
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float swingDuration = 0.2f;
    [SerializeField] private float attackRecovery = 0.15f;
    [SerializeField] private float swingArc = 120f;
    [Range(0f, 1f)]
    [SerializeField] private float moveSpeedWhileAttacking = 0.5f;
    [SerializeField] private bool lockAimDuringAttack = true;

    [Header("Dodge")]
    [SerializeField] private float dodgeSpeed = 16f;
    [SerializeField] private float dodgeDuration = 0.2f;
    [SerializeField] private float dodgeCooldown = 0.5f;
    [SerializeField] private Color dodgeColor = new Color(0.3f, 0.8f, 1f); //only for prototyping
    [SerializeField] private bool dodgeTowardsMoveInput = false;

    // Public states
    public bool IsAttacking { get; private set;}
    public bool IsDodging { get; private set;}
    public bool IsInvulnerable { get; private set;}

    private CharacterController controller;
    private Material bodyMaterial;
    private Color originalColor; //only for prototype
    
    private float verticalVelocity;
    private float nextDodgeTime;
    private Vector3 dodgeDirection;

    private Coroutine attackRoutine;
    private GameObject currentSword;
    
    private Health health;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();
        health.Died += OnDied;

        if (cam == null) cam = Camera.main;

        bodyMaterial = bodyRenderer.material;
        originalColor = bodyMaterial.color;
    }

    private void OnDestroy()
    {
        if (health != null) health.Died -= OnDied;
    }

    // Update is called once per frame
    void Update()
    {
        HandleAim();
        HandleDodgeInput();
        HandleAttackInput();
        HandleMovement();
    }

    private void HandleAim()
    {
        if (lockAimDuringAttack && IsAttacking) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);

        // intersect cursor with plane at player height
        Plane aimPlane = new Plane(Vector3.up, transform.position);
        if (!aimPlane.Raycast(ray, out float distance)) return;

        Vector3 lookDir = ray.GetPoint(distance) - transform.position;
        lookDir.y = 0f;

        //ignore when the cursor is on player
        if (lookDir.sqrMagnitude < 0.01f) return;

        transform.rotation = Quaternion.LookRotation(lookDir);
    }

    private Vector3 GetMoveInput()
    {
        Keyboard kb = Keyboard.current;
        Vector2 input = Vector2.zero;

        if (kb.wKey.isPressed) input.y += 1f;
        if (kb.sKey.isPressed) input.y -= 1f;
        if (kb.dKey.isPressed) input.x += 1f;
        if (kb.aKey.isPressed) input.x -= 1f;

        input = Vector2.ClampMagnitude(input, 1f); //diagonals arent faster

        Vector3 camForward = cam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        Vector3 camRight = cam.transform.right;
        camRight.y = 0f;
        camRight.Normalize();

        return camForward * input.y + camRight * input.x;
    }

    private void HandleMovement()
    {
        Vector3 horizontalVelocity;

        if (IsDodging)
        {
            horizontalVelocity = dodgeDirection * dodgeSpeed;
        }
        else
        {
            Vector3 moveDir = GetMoveInput();
            float speed = moveSpeed;

            if (moveDir.sqrMagnitude > 0.001f)
            {
                float facingDot = Vector3.Dot(moveDir.normalized, transform.forward);
                if (facingDot < 0f)
                {
                    speed *= Mathf.Lerp(1f, backwardSpeedMultiplier, -facingDot);
                }
            }

            if (IsAttacking) speed *= moveSpeedWhileAttacking;

            horizontalVelocity = moveDir * speed;
        }

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f; //stay glued to ground/slopes
        }

        if (enableJumping && !IsDodging && controller.isGrounded
            && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleAttackInput()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        // spam protection
        if (IsAttacking || IsDodging) return;

        attackRoutine = StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        IsAttacking = true;

        currentSword = Instantiate(swordPrefab, swordPivot);
        currentSword.transform.localPosition = Vector3.zero;
        currentSword.transform.localRotation = Quaternion.identity;
        currentSword.GetComponent<SwordHitbox>().Init(health, attackDamage);

        float half = swingArc * 0.5f;
        float elapsed = 0f;

        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / swingDuration); //t = % of animation completed
            float eased = 1f - (1f - t) * (1f - t); //Ease Out Quadratic

            // swing from left to right
            float yaw = Mathf.Lerp(half, -half, eased);
            swordPivot.localRotation = Quaternion.Euler(0f, yaw, 0f);

            yield return null;
        }

        DestroySword();

        yield return new WaitForSeconds(attackRecovery);

        IsAttacking = false;
        attackRoutine = null;
    }

    private void CancelAttack()
    {
        if (attackRoutine != null) StopCoroutine(attackRoutine);
        attackRoutine = null;
        DestroySword();
        IsAttacking = false;
    }

    private void DestroySword()
    {
        if (currentSword != null) Destroy(currentSword);
        currentSword = null;
        swordPivot.localRotation = Quaternion.identity;
    }

    private void HandleDodgeInput()
    {
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            TryDodge();
        }
    }

    private void TryDodge()
    {
        if (IsDodging || Time.time < nextDodgeTime) return;

        //dodge cancels attack in progress
        if (IsAttacking) CancelAttack();

        StartCoroutine(DodgeRoutine());
    }

    private IEnumerator DodgeRoutine()
    {
        IsDodging = true;
        IsInvulnerable = true;
        health.Invulnerable = true;
        nextDodgeTime = Time.time + dodgeDuration + dodgeCooldown;

        dodgeDirection = transform.forward; //aim direction
        if (dodgeTowardsMoveInput)
        {
            Vector3 input = GetMoveInput();
            if (input.sqrMagnitude > 0.001f) dodgeDirection = input.normalized;
        }

        bodyMaterial.color = dodgeColor;

        yield return new WaitForSeconds(dodgeDuration);

        bodyMaterial.color = originalColor;
        IsDodging = false;
        IsInvulnerable = false;
        health.Invulnerable = false;
    }

    private void OnDied()
    {
        CancelAttack();
        StopAllCoroutines();
        IsDodging = false;
        bodyMaterial.color = Color.gray;
        enabled = false; //this stops update and thus input
    }
}
