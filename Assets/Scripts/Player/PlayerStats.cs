using UnityEngine;
using Unity.Netcode;

// stores and synchornices player gameplay stats like speed, bombcount and blast radius.

public class PlayerStats : NetworkBehaviour
{
    [SerializeField] private int startingBombAmount = 1;
    [SerializeField] private int startingBlastRadius = 2;
    [SerializeField] private float startingMoveSpeed = 5f;

    public NetworkVariable<int> BombAmount = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> BlastRadius = new(2, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<float> MoveSpeed = new(5f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            return;
        }

        BombAmount.Value = startingBombAmount;
        BlastRadius.Value = startingBlastRadius;
        MoveSpeed.Value = startingMoveSpeed;
    }

    public void AddBomb(int amount)
    {
        if (!IsServer)
        {
            return;
        }

        BombAmount.Value = Mathf.Min(BombAmount.Value + amount, 10);
    }

    public void AddBlastRadius(int amount)
    {
        if (!IsServer)
        {
            return;
        }

        BlastRadius.Value = Mathf.Min(BlastRadius.Value + amount, 10);
    }

    public void AddSpeed(float amount)
    {
        if (!IsServer)
        {
            return;
        }

        MoveSpeed.Value = Mathf.Min(MoveSpeed.Value + amount, 10f);
    }
}
