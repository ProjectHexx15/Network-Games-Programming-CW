using UnityEngine;
using UnityEngine.Tilemaps;

public class ExplosionManager : MonoBehaviour
{
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionDuration = 0.5f;
    [SerializeField] private LayerMask explosionLayerMask;

    private StageManager stageManager;

    private void Awake()
    {
        stageManager = FindFirstObjectByType<StageManager>();
    }


    public void CreateExplosion(Vector2 center, int radius)
    {
        CreatePiece(center, ExplosionState.Start, ExplosionDirection.Center);

        Explode(center, Vector2.up, radius);
        Explode(center, Vector2.down, radius);
        Explode(center, Vector2.left, radius);
        Explode(center, Vector2.right, radius);
    }

    private void Explode(Vector2 start, Vector2 direction, int length)
    {
        for (int i = 1; i <= length; i++)
        {
            Vector2 target = start + direction * i;

            if(stageManager != null && stageManager.TryDestroyTile(target))
            {
                CreatePiece(target, ExplosionState.End, GetDirection(direction));
                break;
            }

            Collider2D hit = Physics2D.OverlapPoint(target, explosionLayerMask);

            if(hit != null)
            {
                IDamageable damageable = hit.GetComponent<IDamageable>();
                damageable?.TakeDamage(1);

                IDestructible destructible = hit.GetComponent<IDestructible>();
                destructible?.DestroyObject();

                if(hit.CompareTag("Indestructible"))
                {
                    break;
                }
            }

            ExplosionState state = (i == length) ? ExplosionState.End : ExplosionState.Middle;
            CreatePiece(target, state, GetDirection(direction));
        }
    }

    private void CreatePiece(Vector2 position, ExplosionState state, ExplosionDirection direction)
    {
        GameObject piece = Instantiate(explosionPrefab, position, Quaternion.identity);

        piece.GetComponent<ExplosionController>().Initialize(state, direction);

        Destroy(piece, explosionDuration);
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

