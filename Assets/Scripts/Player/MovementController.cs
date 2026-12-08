using UnityEngine;
using Unity.Netcode;

// Controls the movement of the player, facing direction and synchronises movement state

public class MovementController : NetworkBehaviour
{
    private Rigidbody2D rb;
    private PlayerStats stats;

    public Vector2 MovementInput { get; private set; }

    public FacingDirection Facing { get; private set; } = FacingDirection.Down;
    public NetworkVariable<FacingDirection> NetworkFacing = new(FacingDirection.Down, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    public NetworkVariable<bool> NetworkIsMoving = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    public bool IsMoving => MovementInput != Vector2.zero;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<PlayerStats>();
    }

    public void SetInput(Vector2 input)
    {

        if(!IsOwner)
        {
            return;
        }

        MovementInput = input;

        NetworkIsMoving.Value = input != Vector2.zero;

        if (input == Vector2.up)
        {
            Facing = FacingDirection.Up;
        }
        else if (input == Vector2.down)
        {
            Facing = FacingDirection.Down;
        }
        else if (input == Vector2.left)
        {
            Facing = FacingDirection.Left;
        }   
        else if (input == Vector2.right)
        {
            Facing = FacingDirection.Right;
        }

        if (NetworkFacing.Value != Facing)
        {
            NetworkFacing.Value = Facing;
        }

    }

    private void FixedUpdate()
    {
        if (!IsOwner)
        {
            return;
        }

        rb.linearVelocity = MovementInput * stats.MoveSpeed.Value;
    }

    private void OnDisable()
    {
        if(rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
