using UnityEngine;
using System.Collections;

public class PlayerAnimationController : MonoBehaviour
{

    // choses which animation should play for the player based on movmeent/facing direction

    [SerializeField] private MovementController movementController;

    [SerializeField] private SpriteRenderer spriteRenderer;

    // idle sprites for each direction
    [SerializeField] private Sprite idleUp;
    [SerializeField] private Sprite idleDown;
    [SerializeField] private Sprite idleLeft;
    [SerializeField] private Sprite idleRight;

    [SerializeField] private Sprite[] deathSprites;

    [SerializeField] private PlayerSpriteAnimation spriteAnimation;

    private bool isDead;

    private void Update()
    {
        if(isDead)
        {
            return;
        }   

        if (movementController.IsMoving)
        {
            spriteAnimation.Play(movementController.Facing);

        }
        else
        {
            StopCurrentAnimation();
            SetIdleSprite();

        }
    }

    public void PlayDeathAnimation(float duration)
    {
        if(!isDead)
        {
            StartCoroutine(DeathAnimationCoroutine(duration));
        }
    }

    private IEnumerator DeathAnimationCoroutine(float duration)
    {
        isDead = true;
        spriteAnimation.Stop();

        foreach (Sprite frame in deathSprites)
        {
            spriteRenderer.sprite = frame;
            yield return new WaitForSeconds(duration / deathSprites.Length);
        }
    }

    public void ResetAnimationState()
    {
        isDead = false;
        spriteAnimation.Stop();
        SetIdleSprite();
    }

    private void PlayAnimation(FacingDirection direction)
    {
        spriteAnimation.Play(direction);
    }

    private void StopCurrentAnimation()
    {
        spriteAnimation.Stop();
    }

    private void SetIdleSprite()
    {
        switch(movementController.Facing)
        {
            case FacingDirection.Up:
                spriteRenderer.sprite = idleUp;
                break;

            case FacingDirection.Down:
                spriteRenderer.sprite = idleDown;
                break;

            case FacingDirection.Left:
                spriteRenderer.sprite = idleLeft;
                break;

            case FacingDirection.Right:
                spriteRenderer.sprite = idleRight;
                break;
        }
    }

}
