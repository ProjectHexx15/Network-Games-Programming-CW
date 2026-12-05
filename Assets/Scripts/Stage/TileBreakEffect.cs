using UnityEngine;
using System.Collections;

public class TileBreakEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    public void Initialize(Sprite brokenSprite, float duration)
    {
        spriteRenderer.sprite = brokenSprite;

        StartCoroutine(RemoveAfterDelay(duration));
    }

    private IEnumerator RemoveAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }

}
