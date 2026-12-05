using UnityEngine;

public class PlayerLives : MonoBehaviour, IDamageable
{
    [SerializeField] private int lives = 3;

    private PlayerDeath playerDeath;
    private RespawnController respawnController;

    private void Awake()
    {
        playerDeath = GetComponent<PlayerDeath>();
        respawnController = GetComponent<RespawnController>();
    }

    public void TakeDamage(int amount)
    {
        lives -= amount;

        if (lives <= 0)
        {
            playerDeath.Die(true);
        }
        else
        {
            playerDeath.Die(false);
        }
    }

}