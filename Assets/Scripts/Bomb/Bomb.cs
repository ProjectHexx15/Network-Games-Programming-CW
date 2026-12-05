using UnityEngine;
using System.Collections;

public class Bomb : MonoBehaviour
{
    [SerializeField] private float fuseTime = 3f;

    private BombController owner;
    private int blastRadius;

    public void Initialize(BombController bombController, int radius)
    {
        owner = bombController;
        blastRadius = radius;

        StartCoroutine(Fuse());
    }

    private IEnumerator Fuse()
    {
        yield return new WaitForSeconds(fuseTime);

        Explode();
    }

    private void Explode()
    {
        ExplosionManager explosionManager = FindFirstObjectByType<ExplosionManager>();

        if (explosionManager != null)
        {
            explosionManager.CreateExplosion(transform.position, blastRadius);

        }

        owner.ReturnBomb();

        Destroy(gameObject);
    }

}
