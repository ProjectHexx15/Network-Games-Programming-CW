using UnityEngine;
using System.Collections;
using Unity.Netcode;

// controls bombbehaviour, fuse timing, collisions and explosion triggers

public class Bomb : NetworkBehaviour, IDestructible
{
    [SerializeField] private float fuseTime = 3f;

    private BombController owner;

    private ulong ownerClientId;

    private Collider2D ownerCollider;
    private Collider2D bombCollider;

    private bool ownerLeftBomb;
    private bool hasExploded;

    private int blastRadius;

    public void Initialize(BombController bombController, int radius, Collider2D playerCollider)
    {
        owner = bombController;
        ownerClientId = bombController.OwnerClientId;
        blastRadius = radius;

        ownerCollider = playerCollider;
        bombCollider = GetComponent<Collider2D>();

        if (ownerCollider != null && bombCollider != null)
        {
            Physics2D.IgnoreCollision(ownerCollider, bombCollider, true);
        }

    }

    public override void OnNetworkSpawn()
    {
        if(!IsServer)
        {
            return;
        }

        StartCoroutine(Fuse());
    }


    private IEnumerator Fuse()
    {
        yield return new WaitForSeconds(fuseTime);
        Explode();
    }

    public void DestroyObject()
    {
        if(hasExploded)
        {
            return;
        }

        StopAllCoroutines();
        Explode();
    }

    private void Explode()
    {
        if (!IsServer)
        {
            return;
        }

        if (hasExploded)
        {
            return;
        }

        hasExploded = true;

        ExplosionManager.Instance?.CreateExplosion(transform.position, blastRadius);

        owner?.ReturnBomb();

        NetworkObject.Despawn(true);

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(ownerLeftBomb)
        {
            return;
        }    

        if(collision == ownerCollider)
        {
            ownerLeftBomb = true;

            Physics2D.IgnoreCollision(ownerCollider, bombCollider, false);
        }
    }
}
