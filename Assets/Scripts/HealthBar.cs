using UnityEngine;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health target;
    [SerializeField] private RectTransform fill;
    [SerializeField] private TMP_Text HealthText;
    [SerializeField] private bool hideWhenFull = false;

    private CanvasGroup group;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (target == null) target = GetComponentInParent<Health>();
    }

    private void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("HealthBar has no target", this);
            enabled = false;
            return;
        }

        target.Changed += Refresh;
        Refresh(target.Current, target.Max);
    }

    private void OnDestroy()
    {
        if (target != null) target.Changed -= Refresh;
    }

    private void Refresh(float current, float max)
    {
        float pct = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        HealthText.text = current.ToString();
        fill.localScale = new Vector3(pct, 1f, 1f);
        group.alpha = (hideWhenFull && pct >= 1f) ? 0f : 1f;
    }
}
