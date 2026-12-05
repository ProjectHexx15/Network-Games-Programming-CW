using UnityEngine;
using System.Collections;

public class DestructibleBlock : MonoBehaviour, IDestructible
{
    [SerializeField] private Sprite brokenSprite;
    [SerializeField] private float destroyDelay = 0.5f;

    [SerializeField] private ItemDropper itemDropper;

    private SpriteRenderer spriteRenderer;

    private bool isDestroyed;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }


    public void DestroyObject()
    {
        if (isDestroyed)
        {
            return;
        }

        isDestroyed = true;

        StartCoroutine(DestroyRoutine());
    }

    private IEnumerator DestroyRoutine()
    {
        if (brokenSprite != null)
        {
            spriteRenderer.sprite = brokenSprite;
        }

        yield return new WaitForSeconds(destroyDelay);

        if (itemDropper != null)
        {
            itemDropper.DropItem();
        }

        Destroy(gameObject);
    }

}
