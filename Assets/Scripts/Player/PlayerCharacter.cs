using UnityEngine;
using Unity.Netcode;

// stores and synchronices the selected character and asssigns the players spawn

public class PlayerCharacter : NetworkBehaviour
{
    public NetworkVariable<int> CharacterId = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private void Start()
    {
        NetworkObject networkObject = GetComponent<NetworkObject>();

        if (networkObject != null)
        {
            transform.position = SpawnManager.Instance.GetSpawnPosition(networkObject.OwnerClientId);
        }
    }

    public void SetCharacter(int characterId)
    {
        if (!IsServer)
        {
            return;
        }

        CharacterId.Value = characterId;
    }
}
