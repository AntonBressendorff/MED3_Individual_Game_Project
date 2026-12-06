using System;
using UnityEngine;

public enum Team { Player, Enemy }

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Team team = Team.Enemy;

    public Team Team => team;
    public float Max => maxHealth;
    public float Current { get; private set; }
    public bool IsDead { get; private set; }

    /// <summary>
    /// While true, all incoming damage is ignored (used by player dodge).
    /// </summary>
    public bool Invulnerable { get; set;} //could also be used for enemy mechanics

    public event Action<float, float> Changed;
    public event Action<Vector3> Damaged;
    public event Action Died;

    private void Awake()
    {
        Current = maxHealth;
    }

    /// <returns> True if the damage was applied.</returns>
    public bool TakeDamage(float amount, Vector3 sourcePosition)
    {
        if (IsDead || Invulnerable || amount <= 0f) return false;

        Current = Mathf.Max(0f, Current - amount);
        Changed?.Invoke(Current, maxHealth);
        Damaged?.Invoke(sourcePosition);

        if (Current <= 0f)
        {
            IsDead = true;
            Died?.Invoke(); //trigger Died event for subscribers
        }
        return true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
