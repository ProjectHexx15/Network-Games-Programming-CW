using UnityEngine;
using Unity.Netcode;
using System.Collections;

// manages the creation and synchonisation of explosion effects, damage and destruction on the network

public class ExplosionManager : NetworkBehaviour
{
    public static ExplosionManager Instance { get; private set; }

    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionDuration = 0.5f;
    [SerializeField] private LayerMask explosionLayerMask;

    private StageManager stageManager;

    private void Awake()
    {
        Instance = this;
        stageManager = FindFirstObjectByType<StageManager>();
    }

    public void CreateExplosion(Vector2 center, int radius)
    {
        if(!IsServer)
        {
            return;
        }


        CreatePiece(center, ExplosionState.Start, ExplosionDirection.Center);

        Explode(center, Vector2.up, radius);
        Explode(center, Vector2.down, radius);
        Explode(center, Vector2.left, radius);
        Explode(center, Vector2.right, radius);

        AudioManager.Instance?.PlayExplosion();
    }

    private void Explode(Vector2 start, Vector2 direction, int length)
    {
        for (int i = 1; i <= length; i++)
        {
            Vector2 target = new Vector2(Mathf.Round(start.x + direction.x * i), Mathf.Round(start.y + direction.y * i));

            if (stageManager.HasIndestructibleTile(target))
            {
                break;
            }

            if(stageManager.TryDestroyTile(target))
            {
                CreatePiece(target, ExplosionState.End, GetDirection(direction));
                break;
            }

            Collider2D[] hits = Physics2D.OverlapPointAll(target, explosionLayerMask);

            bool blocked = false;

            foreach (Collider2D hit in hits)
            {
                if (hit == null)
                {
                    continue;
                }

                IDestructible destructible = hit.GetComponent<IDestructible>();

                destructible?.DestroyObject();

                if (hit.gameObject.layer == LayerMask.NameToLayer("Indestructible"))
                {
                    blocked = true;
                }
            }

            if (blocked)
            {
                break;
            }

            ExplosionState state = (i == length) ? ExplosionState.End : ExplosionState.Middle;

            CreatePiece(target, state, GetDirection(direction));
        }
    }

    private void CreatePiece(Vector2 position, ExplosionState state, ExplosionDirection direction)
    {
        if(!IsServer)
        {
            return;
        }

        GameObject piece = Instantiate(explosionPrefab, position, Quaternion.identity);

        ExplosionController controller = piece.GetComponent<ExplosionController>();

        if(controller != null)
        {
            controller.Initialize(state, direction);
        }

        NetworkObject networkObject = piece.GetComponent<NetworkObject>();

        if(networkObject != null)
        {
            networkObject.Spawn();

            StartCoroutine(DestroyExplosion(networkObject));
        }
    }

    private IEnumerator DestroyExplosion(NetworkObject obj)
    {
        yield return new WaitForSeconds(explosionDuration);

        if(obj != null && obj.IsSpawned)
        {
            obj.Despawn(true);
        }
    }

    private ExplosionDirection GetDirection(Vector2 direction)
    {
        if (direction == Vector2.up)
        {
            return ExplosionDirection.Up;
        }

        if (direction == Vector2.down)
        {
            return ExplosionDirection.Down;
        }

        if (direction == Vector2.left)
        {
            return ExplosionDirection.Left;
        }

        return ExplosionDirection.Right;
    }
}
