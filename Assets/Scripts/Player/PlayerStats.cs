using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private int bombAmount = 1;
    [SerializeField] private int blastRadius = 2;
    [SerializeField] private float moveSpeed = 5f;

    public int BombAmount => bombAmount;
    public int BlastRadius => blastRadius;
    public float MoveSpeed => moveSpeed;

    public void AddBomb(int amount)
    {
        bombAmount = Mathf.Min(bombAmount + amount, 10);
    }

    public void AddBlastRadius(int amount)
    {
        blastRadius = Mathf.Min(blastRadius + amount, 10);
    }

    public void AddSpeed(float amount)
    {
        moveSpeed = Mathf.Min(moveSpeed + amount, 10f);
    }

}
