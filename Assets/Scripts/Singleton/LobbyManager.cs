using UnityEngine;
using Unity.Netcode;

// maintains the network player list and synchornices lobby data, like character selection

public class LobbyManager : NetworkBehaviour
{
    public static LobbyManager Instance { get; private set; }

    public NetworkList<LobbyPlayerData> Players;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if(Players == null)
        {
            Players = new NetworkList<LobbyPlayerData>();
        }

        if (IsServer)
        {

            if(Players.Count == 0)
            {
                Players.Add(new LobbyPlayerData(NetworkManager.Singleton.LocalClientId, false, 0));
            }

            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;

            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
        }
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer)
        {
            return;
        }

        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        foreach (var player in Players)
        {
            if (player.ClientId == clientId)
            {
                return;
            }
        }

        Players.Add(new LobbyPlayerData(clientId, false, 0));
    }

    private void OnClientDisconnected(ulong clientId)
    {
        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId == clientId)
            {
                Players.RemoveAt(i);
                break;
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetReadyServerRpc(bool ready, ServerRpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId == clientId)
            {
                LobbyPlayerData player = Players[i];

                player.Ready = ready;

                Players[i] = player;

                break;
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetCharacterServerRpc(int characterId, ServerRpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i].ClientId == clientId)
            {
                LobbyPlayerData player = Players[i];

                player.CharacterId = characterId;

                Players[i] = player;

                Debug.Log(
       $"Client {clientId} selected character {characterId}");


                break;
            }
        }
    }
}
