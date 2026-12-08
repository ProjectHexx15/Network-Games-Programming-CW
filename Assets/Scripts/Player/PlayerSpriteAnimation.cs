using UnityEngine;

public class PlayerSpriteAnimation : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [SerializeField] private Sprite[] upAnimationSprites;
    [SerializeField] private Sprite[] downAnimationSprites;
    [SerializeField] private Sprite[] leftAnimationSprites;
    [SerializeField] private Sprite[] rightAnimationSprites;

    [SerializeField] private float frameRate = 0.1f;

    private FacingDirection currentFacingDirection;

    private float timer;
    private int currentFrame;
    private bool isPlaying;


    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        timer += Time.deltaTime;

        if(timer >= frameRate)
        {
            timer = 0;

            Sprite[] frames = GetDirectionFrames(currentFacingDirection);

            if (frames == null || frames.Length == 0)
            {
                return;
            }

            currentFrame++;
            currentFrame %= frames.Length;

            spriteRenderer.sprite = frames[currentFrame];
        }
    }

    public void Play(FacingDirection direction)
    {
        if (isPlaying && currentFacingDirection == direction)
        {
            return;
        }

        currentFacingDirection = direction;

        currentFrame = 0;
        timer = 0f;

        isPlaying = true;

        Sprite[] frames = GetDirectionFrames(direction);

        if(frames != null && frames.Length > 0)
        {
            spriteRenderer.sprite = frames[0];
        }
    }

    public void Stop()
    {
        isPlaying = false;
        currentFrame = 0;
        timer = 0;

    }

    private Sprite[] GetDirectionFrames(FacingDirection direction)
    {
        switch (direction)
        {
            case FacingDirection.Up:
                return upAnimationSprites;

            case FacingDirection.Down:
                return downAnimationSprites;

            case FacingDirection.Left:
                return leftAnimationSprites;

            case FacingDirection.Right:
                return rightAnimationSprites;

            default:
                return null;
        }
    }

    public void SetCharacter(CharacterData character)
    {
        upAnimationSprites = character.WalkUp;

        downAnimationSprites = character.WalkDown;

        leftAnimationSprites = character.WalkLeft;

        rightAnimationSprites = character.WalkRight;
    }

}
