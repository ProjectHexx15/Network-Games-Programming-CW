using UnityEngine;

public class BombCount : PowerUp
{
    [SerializeField] private int bombIncrease = 1;

    protected override void Apply(PlayerStats stats)
    {
        stats.AddBomb(bombIncrease);
        Debug.Log(
    $"Bomb Amount: {stats.BombAmount}");
    }

}
