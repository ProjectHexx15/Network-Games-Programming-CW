using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Assets/Stage/Destructible Object")]
public class DestructibleObjectData : ScriptableObject
{
    public TileBase Tile;

    public Sprite BrokenSprite;
    public float BreakDuration = 0.5f;

    [Range(0f, 1f)]
    public float DropChance = 0.5f;

    public GameObject[] PosibleDrops;   
}
