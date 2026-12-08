using UnityEngine;
using System.Collections;
using Unity.Netcode;

public class PlayerAnimationController : NetworkBehaviour
{

    // choses which animation should play for the player based on movmeent/facing direction

    [SerializeField] private MovementController movementController;

    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private PlayerSpriteAnimation spriteAnimation;

    // idle sprites for each direction
    [SerializeField] private Sprite idleUp;
    [SerializeField] private Sprite idleDown;
    [SerializeField] private Sprite idleLeft;
    [SerializeField] private Sprite idleRight;

    [SerializeField] private Sprite[] deathSprites;

    private bool isDead;

    private FacingDirection currentFacing = FacingDirection.Down;

    private void Awake()
    {
        if(movementController == null)
        {
            movementController = GetComponent<MovementController>();
        }

        if(spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if(isDead)
        {
            return;
        }

        UpdateFacing();

        bool moving;

        if(IsOwner)
        {
            moving = movementController.IsMoving;
        }
        else
        {
            moving = movementController.NetworkIsMoving.Value;
        }

        if (moving)
        {
            spriteAnimation.Play(currentFacing);

        }
        else
        {
            spriteAnimation.Stop();
            SetIdleSprite();
        }
    }

    private void UpdateFacing()
    {
        if(IsOwner)
        {
            currentFacing = movementController.Facing;
        }
        else
        {
            currentFacing = movementController.NetworkFacing.Value;
        }
    }

    public void PlayDeathAnimation(float duration)
    {
        if(isDead)
        {
            return;
        }

        StartCoroutine(DeathAnimationCoroutine(duration));
    }

    private IEnumerator DeathAnimationCoroutine(float duration)
    {
        isDead = true;
        spriteAnimation.Stop();

        if (deathSprites == null || deathSprites.Length == 0)
        {
            yield break;
        }

        float frameDuration = duration / deathSprites.Length;

        foreach (Sprite frame in deathSprites)
        {
            spriteRenderer.sprite = frame;
            yield return new WaitForSeconds(frameDuration);
        }
    }

    public void ResetAnimationState()
    {
        isDead = false;
        spriteAnimation.Stop();
        SetIdleSprite();
    }

    private void SetIdleSprite()
    {
        switch(currentFacing)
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

    public void SetCharacter(CharacterData character)
    {
        idleUp = character.IdleUp;
        idleDown = character.IdleDown;
        idleLeft = character.IdleLeft;
        idleRight = character.IdleRight;

        deathSprites = character.DeathSprites;
    }

}
