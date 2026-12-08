using UnityEngine;
using Unity.Netcode;

// handles bomb placemrnt requests and tracks the amount of bombs players can place.

public class BombController : NetworkBehaviour
{
    [SerializeField] private GameObject bombPrefab;

    private PlayerStats stats;

    private Collider2D playerCollider;

    private NetworkVariable<int> activeBombs =  new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        playerCollider = GetComponent<Collider2D>();
    }

    public void TryPlaceBomb()
    {
        if(!IsOwner)
        {
            return;
        }

        if(activeBombs.Value >= stats.BombAmount.Value)
        {
            return;
        }

        PlaceBombServerRpc();
    }

    [ServerRpc]
    private void PlaceBombServerRpc()
    {
        if(activeBombs.Value >= stats.BombAmount.Value)
        {
            return;
        }

        Vector2 position = new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));

        GameObject bombObject = Instantiate(bombPrefab, position, Quaternion.identity);

        Bomb bomb = bombObject.GetComponent<Bomb>();

        if(bomb != null)
        {
            bomb.Initialize(this, stats.BlastRadius.Value, playerCollider);
        }

        NetworkObject networkObject = bombObject.GetComponent<NetworkObject>();

        if(networkObject != null)
        {
            networkObject.Spawn();
        }

        activeBombs.Value++;
    }

    public void ReturnBomb()
    {
        activeBombs.Value = Mathf.Max(0, activeBombs.Value - 1);
    }

}


