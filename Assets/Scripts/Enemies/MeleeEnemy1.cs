using System.Collections;
using UnityEngine;

public class MeleeEnemy1 : EnemyBase
{
    [Header("Sword")]
    [SerializeField] private Transform swordPivot;
    [SerializeField] private GameObject swordPrefab;
    [SerializeField] private float damage = 10f;

    [Header("Attack timing")]
    [SerializeField] private float windupTime = 0.45f;
    [SerializeField] private float swingDuration = 0.25f;
    [SerializeField] private float swingArc = 120f;
    [SerializeField] private float recoveryTime = 0.4f;
    [SerializeField] private Color telegraphColor = new Color(1f, 0.6f, 0.1f);
    [Range(0f, 1f)]
    [SerializeField] private float windupTracking = 0.3f;

    private GameObject currentSword;

    protected override IEnumerator AttackRoutine()
    {
        SetBaseColor(telegraphColor);
        float t = 0f;
        while (t < windupTime)
        {
            if (TargetAlive)
                RotateTowards(Flat(target.position - transform.position), windupTracking);
            t += Time.deltaTime;
            yield return null;
        }
        ResetBaseColor();

        currentSword = Instantiate(swordPrefab, swordPivot);
        currentSword.transform.localPosition = Vector3.zero;
        currentSword.transform.localRotation = Quaternion.identity;
        currentSword.GetComponent<SwordHitbox>().Init(health, damage);

        float half = swingArc * 0.5f;
        float elapsed = 0f;
        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / swingDuration);
            float eased = 1f - (1f - p) * (1f - p);

            swordPivot.localRotation = Quaternion.Euler(0f, Mathf.Lerp(-half, half, eased), 0f);
            yield return null;
        }

        DestroySword();

        //recovery - vulnerability
        yield return new WaitForSeconds(recoveryTime);
    }

    protected override void OnDeath()
    {
        DestroySword();
    }

    private void DestroySword()
    {
        if (currentSword != null) Destroy(currentSword);
        currentSword = null;
        if (swordPivot != null) swordPivot.localRotation = Quaternion.identity;
    }
}
