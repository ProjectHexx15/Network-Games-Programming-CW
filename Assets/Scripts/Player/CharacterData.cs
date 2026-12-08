using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "FruitSalad/Character")]
public class CharacterData : ScriptableObject
{
    public string CharacterName;

    public Sprite Portrait;

    public Sprite IdleUp;
    public Sprite IdleDown;
    public Sprite IdleLeft;
    public Sprite IdleRight;

    public Sprite[] WalkUp;
    public Sprite[] WalkDown;
    public Sprite[] WalkLeft;
    public Sprite[] WalkRight;

    public Sprite[] DeathSprites;

}
