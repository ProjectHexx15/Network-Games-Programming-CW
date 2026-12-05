using UnityEngine;
using System.Collections.Generic;

public class ExplosionDamage : MonoBehaviour
{
    private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();

        if(damageable == null)
        {
            return;
        }

        if (damagedTargets.Contains(damageable))
        {
            return;
        }

        damagedTargets.Add(damageable);

        damageable.TakeDamage(1);
    }
}
