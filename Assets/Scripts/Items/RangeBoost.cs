using UnityEngine;

public class RangeBoost : PowerUp
{
    [SerializeField] private int blastRadiusIncrease = 1;

    protected override void Apply(PlayerStats stats)
    {
        stats.AddBlastRadius(blastRadiusIncrease);
    }
}
