using UnityEngine;
using Unity.Netcode;

// manages player health, lives, damage and elimination logic

public class PlayerLives : NetworkBehaviour, IDamageable
{
    [SerializeField] private int startingLives = 3;

    public NetworkVariable<int> Lives = new(3, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private PlayerDeath playerDeath;

    private void Awake()
    {
        playerDeath = GetComponent<PlayerDeath>();
    }

    public override void OnNetworkSpawn()
    {
        if(IsServer)
        {
            Lives.Value = startingLives;
        }

        GameManager.Instance?.RegisterPlayer(this);
    }

    public void TakeDamage(int amount)
    {
        if(!IsServer)
        {
            return;
        }

        Lives.Value -= amount;

        if (Lives.Value <= 0)
        {
            GameManager.Instance?.PlayerEliminated(this);
            playerDeath.Die(true);
        }
        else
        {
            playerDeath.Die(false);
        }
    }

}