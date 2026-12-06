using UnityEngine;
using Unity.Netcode;

public class ExplosionController : NetworkBehaviour
{
    public ExplosionState State { get; private set; }
    public ExplosionDirection Direction { get; private set; }

    [SerializeField] private ExplosionSpriteController spriteController;

    private NetworkVariable<ExplosionState> networkState = new();
    private NetworkVariable<ExplosionDirection> networkDirection = new();

    public void Initialize(ExplosionState state, ExplosionDirection direction)
    {
        networkState.Value = state;
        networkDirection.Value = direction;

        if(spriteController != null)
        {
            spriteController.SetExplosion(this);
        }
    }

    public override void OnNetworkSpawn()
    {
        networkState.OnValueChanged += OnStateChanged;

        networkDirection.OnValueChanged += OnDirectionChanged;

        State = networkState.Value;
        Direction = networkDirection.Value;

        if(spriteController !=  null)
        {
            spriteController.SetExplosion(this);
        }
    }

    private void OnStateChanged(ExplosionState oldValue, ExplosionState newValue)
    {
        State = newValue;
    }

    private void OnDirectionChanged(ExplosionDirection oldValue, ExplosionDirection newValue)
    {
        Direction = newValue;
    }
}

