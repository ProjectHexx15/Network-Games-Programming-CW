using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

// handles the input received from player devices, so anyone can play online regardless of control type

public class PlayerInputHandler : NetworkBehaviour
{
    private PlayerInput playerInput;

    private MovementController movementController;
    private BombController bombController;

    private void Awake()
    {
        movementController = GetComponent<MovementController>();
        bombController = GetComponent<BombController>();

        playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        playerInput.Player.Move.performed += OnMove;
        playerInput.Player.Move.canceled += OnMoveCanceled;

        playerInput.Player.PlaceBomb.performed += OnPlaceBomb;

        playerInput.Player.Enable();
    }

    private void OnDisable()
    {
        playerInput.Player.Disable();

        playerInput.Player.Move.performed -= OnMove;
        playerInput.Player.Move.canceled -= OnMoveCanceled;

        playerInput.Player.PlaceBomb.performed -= OnPlaceBomb;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
        }
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 input = ctx.ReadValue<Vector2>();
        Vector2 direction = Vector2.zero;

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            direction = new Vector2(Mathf.Sign(input.x), 0);
        }
        else if (input != Vector2.zero)
        {
            direction = new Vector2(0, Mathf.Sign(input.y));
        }

        movementController.SetInput(direction);

    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        movementController.SetInput(Vector2.zero);
    }

    private void OnPlaceBomb(InputAction.CallbackContext ctx)
    {
        bombController.TryPlaceBomb();
    }


}
