using UnityEngine;
using Unity.Netcode;

// updates character visuals and animations based on the chosen network chaaracter

public class CharacterAppearance : NetworkBehaviour
{
    [SerializeField] private PlayerAnimationController animationController;
    [SerializeField] private PlayerSpriteAnimation spriteAnimation;

    [SerializeField] private PlayerCharacter playerCharacter;

    private void ApplyCharacter()
    {
        CharacterData character = CharacterDatabase.Instance.GetCharacter(playerCharacter.CharacterId.Value);

        if(character == null)
        {
            return;
        }

        animationController.SetCharacter(character);

        spriteAnimation.SetCharacter(character);

        animationController.ResetAnimationState();
    }

    public override void OnNetworkSpawn()
    {
        ApplyCharacter();

        playerCharacter.CharacterId.OnValueChanged += OnCharacterChanged;
    }

    public override void OnNetworkDespawn()
    {
        playerCharacter.CharacterId.OnValueChanged -= OnCharacterChanged;
    }

    private void OnCharacterChanged(int previous, int current)
    {
        ApplyCharacter();
    }
}
