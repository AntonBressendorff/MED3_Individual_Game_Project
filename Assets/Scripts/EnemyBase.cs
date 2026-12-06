using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Health))]
public abstract class EnemyBase : MonoBehaviour
{
    protected enum State { Idle, Chase, Attacking, Dead }

    [Header("References")]
    [SerializeField] protected Renderer bodyRenderer;

    [Header("Detection")]
    [SerializeField] protected float detectionRange = 10f;
    [Range(10f, 360f)]
    [SerializeField] protected float detectionAngle = 90f;
    [SerializeField] protected float loseTargetRange = 16f;
    [SerializeField] protected LayerMask sightBlockers;

    [Header("Movement")]
    [SerializeField] protected float chaseSpeed = 4f;
    [SerializeField] protected float turnSpeed = 360f;
    [SerializeField] protected float gravity = -25f;

    [Header("Combat")]
    [SerializeField] protected float attackRange = 1.8f;
    [SerializeField] protected float attackCooldown = 1.2f;

    [Header("Hit Reaction")]
    [SerializeField] protected float knockbackForce = 6f;
    [SerializeField] protected float knockbackDecay = 30f;
    [SerializeField] protected Color hitFlashColor = Color.white;
    [SerializeField] protected float hitFlashTime = 0.1f;
    [SerializeField] protected Color deathCOlor = Color.gray;
    [SerializeField] protected float despawnDelay = 0.6f;

    protected State state = State.Idle;
    protected Health health;
    protected CharacterController controller;
    protected Transform target;
    protected Health targetHealth;

    protected Vector3 desiredVelocity;

    private Material bodyMaterial;
    private Color originalColor;
    private Color baseColor;
    private Vector3 knockbackVelocity;
    private float verticalVelocity;
    private float nextAttackTime;

    protected bool TargetAlive => target != null && !targetHealth.IsDead;

    // subclasses with their own awake must call base.Awake()
    protected virtual void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();
        health.Damaged += OnDamaged;
        health.Died += HandleDeath;

        bodyMaterial = bodyRenderer.material;
        originalColor = bodyMaterial.color;
        baseColor = originalColor;
    }

    protected virtual void Start()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            target = player.transform;
            targetHealth = player.GetComponent<Health>();
        }
    }

    protected virtual void OnDestroy()
    {
        if (health == null) return;
        health.Damaged -= OnDamaged;
        health.Died -= HandleDeath;
    }

    protected virtual void Update()
    {
        if (state == State.Dead) return;

        if (state != State.Attacking) desiredVelocity = Vector3.zero;

        switch (state)
        {
            case State.Idle: UpdateIdle(); break;
            case State.Chase: UpdateChase(); break;
            
        }

        ApplyMovement();
    }

    protected virtual void UpdateIdle()
    {
        if (CanSeeTarget()) Alert();
    }

    protected virtual void UpdateChase()
    {
        if (!TargetAlive) { state = State.Idle; return; } //dont keep attacking when target is dead

        Vector3 toTarget = Flat(target.position - transform.position);  //find direction vector from enemy to target (Flat removes vertical axis)
        float distance = toTarget.magnitude;                            

        if (distance > loseTargetRange) { state = State.Idle; return; } //check if target is out of range

        //go to target
        RotateTowards(toTarget);

        if (distance > attackRange)
        {
            desiredVelocity = transform.forward * chaseSpeed;
        }
        else if (Time.time >= nextAttackTime && Vector3.Angle(transform.forward, toTarget) < 25f)
        {
            StartAttack();
        }
    }

    protected void Alert()
    {
        if (state != State.Idle) return;
        state = State.Chase;
        OnAlerted();
    }

    /// <summary> Hook for subclasses (do something etc.).</summary>
    protected virtual void OnAlerted() { } //could be used for enemies looking for player after escaping

    //detection
    protected bool CanSeeTarget()
    {
        if (!TargetAlive) return false;

        Vector3 toTarget = Flat(target.position - transform.position);
        float distance = toTarget.magnitude;

        if (distance > detectionRange) return false;

        if (distance > 0.01f && Vector3.Angle(transform.forward, toTarget) > detectionAngle * 0.5f) return false;

        if (sightBlockers.value != 0 && Physics.Linecast(transform.position, target.position, sightBlockers)) return false;

        return true;
    }

    //attack
    private void StartAttack()
    {
        state = State.Attacking;
        StartCoroutine(RunAttack());
    }

    private IEnumerator RunAttack()
    {
        yield return AttackRoutine(); //run subclass attack to completion

        desiredVelocity = Vector3.zero;
        nextAttackTime = Time.time + attackCooldown;
        if (state != State.Dead) state = State.Chase;
    }

    /// <summary> Whole attack implemented by Enemy Subclass </summary>
    protected abstract IEnumerator AttackRoutine();

    //movement
    private void ApplyMovement()
    {
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;  
        verticalVelocity += gravity * Time.deltaTime;

        knockbackVelocity = Vector3.MoveTowards(
            knockbackVelocity, Vector3.zero, knockbackDecay * Time.deltaTime);

        Vector3 velocity = desiredVelocity + knockbackVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    //used to rotate enemy towards target direction vector with vertical axis removed
    protected void RotateTowards(Vector3 flatDirection, float speedMultiplier = 1f)
    {
        if (flatDirection.sqrMagnitude < 0.001f) return;
        Quaternion goal = Quaternion.LookRotation(flatDirection);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, goal, turnSpeed * speedMultiplier * Time.deltaTime);
    }

    //removes / zeros out y/vertical axis
    protected static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }

    // hit / death
    private void OnDamaged(Vector3 sourcePosition)
    {
        if (state == State.Dead) return; //ignore if dead

        Alert(); //getting hit makes enmy aggro

        Vector3 away = Flat(transform.position - sourcePosition).normalized;
        knockbackVelocity = away * knockbackForce;

        StartCoroutine(HitFlash());
    }

    //hit feedback
    private IEnumerator HitFlash()
    {
        bodyMaterial.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashTime);
        bodyMaterial.color = baseColor;
    }


    private void HandleDeath()
    {
        state = State.Dead;
        StopAllCoroutines();
        OnDeath();
        controller.enabled = false;
        bodyMaterial.color = deathCOlor;
        Destroy(gameObject, despawnDelay);
    }

    /// <summary> Hook for subclasses to clean up </summary>
    protected virtual void OnDeath() { } //could also be used for specific enemy loot drops

    protected void SetBaseColor(Color c)
    {
        baseColor = c;
        bodyMaterial.color = c;
    }

    protected void ResetBaseColor() => SetBaseColor(originalColor);

    //helpfull gizmos in editor when creating enemy subclasses
    //view detection cone and attack range
    protected virtual void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position;
        float half = detectionAngle * 0.5f;

        Gizmos.color = Color.yellow;
        Vector3 prev = origin + Quaternion.Euler(0f, -half, 0f) * transform.forward * detectionRange;
        Gizmos.DrawLine(origin, prev);

        const int steps = 24;
        for (int i = 1; i <= steps; i++)
        {
            float angle = Mathf.Lerp(-half, half, i / (float)steps);
            Vector3 next = origin + Quaternion.Euler(0f, angle, 0f) * transform.forward * detectionRange;
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, attackRange);
    }

}
