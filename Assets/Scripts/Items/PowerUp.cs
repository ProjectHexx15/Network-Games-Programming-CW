using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    protected abstract void Apply(PlayerStats stats);

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerStats playerStats = collision.GetComponent<PlayerStats>();

        if (playerStats == null)
        {
            return;
        }

        Apply(playerStats);

        Destroy(gameObject);
    }

}
