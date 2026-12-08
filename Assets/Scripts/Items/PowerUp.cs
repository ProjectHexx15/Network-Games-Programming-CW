using UnityEngine;
using Unity.Netcode;

public abstract class PowerUp : NetworkBehaviour
{
    protected abstract void Apply(PlayerStats stats);

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (!IsServer)
        {
            return;
        }

        PlayerStats playerStats = collision.GetComponent<PlayerStats>();

        if (playerStats == null)
        {
            return;
        }

        Apply(playerStats);
        AudioManager.Instance?.PlayPowerup();

        NetworkObject.Despawn(true);
    }

}
