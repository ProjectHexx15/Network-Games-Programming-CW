using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;

public class ExplosionDamage : NetworkBehaviour
{
    private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();

        if (!IsServer)
        {
            return;
        }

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
