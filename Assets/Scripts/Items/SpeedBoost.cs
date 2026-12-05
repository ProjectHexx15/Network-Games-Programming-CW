using UnityEngine;

public class SpeedBoost : PowerUp
{
    [SerializeField] private float speedIncrease = 1f;

    protected override void Apply(PlayerStats stats)
    {
        stats.AddSpeed(speedIncrease);
    }
}
