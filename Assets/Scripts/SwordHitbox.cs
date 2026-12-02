using System.Collections.Generic;
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    private Health owner;
    private float damage;

    //one swing cant dmg taget twice
    private readonly HashSet<Health> alreadyHit = new HashSet<Health>();

    public void Init(Health owner, float damage)
    {
        this.owner = owner;
        this.damage = damage;    
    }

    private void OnTriggerEnter(Collider other) => TryHit(other);
    
    private void OnTriggerStay(Collider other) => TryHit(other);

    private void TryHit(Collider other)
    {
        if (owner == null) return;

        Health target = other.GetComponentInParent<Health>();
        if (target == null || target == owner) return;
        if (target.Team == owner.Team) return; //prevent friendly fire

        //hit is always registered so a dodged hit isnt applied after the dodge ends
        if (!alreadyHit.Add(target)) return;

        target.TakeDamage(damage, owner.transform.position);

    }
}
