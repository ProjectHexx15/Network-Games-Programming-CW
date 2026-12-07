using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] private Button readyButton;
    [SerializeField] private Button characterSelectButton;
    [SerializeField] private Button leaveLobbyButton;
    [SerializeField] private Button startGameButton;

    [SerializeField] private Transform playerListContainer;
    [SerializeField] private LobbyPlayerDisplay playerEntryPrefab;

    private readonly List<LobbyPlayerDisplay> entries = new();

    private bool ready;

    private void Awake()
    {
        readyButton.onClick.AddListener(ToggleReady);

        characterSelectButton.onClick.AddListener(OpenCharacterSelect);

        leaveLobbyButton.onClick.AddListener(LeaveLobby);

        startGameButton.onClick.AddListener(StartGame);
    }

    private void Update()
    {
        RefreshPlayerList();
    }

    private void RefreshPlayerList()
    {
        if (LobbyManager.Instance == null)
        {
            return;
        }

        int connectedPlayers = LobbyManager.Instance.Players.Count;

        while (entries.Count < connectedPlayers)
        {
            LobbyPlayerDisplay entry = Instantiate(playerEntryPrefab, playerListContainer);

            entries.Add(entry);
        }

        for(int i = 0; i < entries.Count; i++)
        {
            if(i >= connectedPlayers)
            {
                entries[i].gameObject.SetActive(false);
                continue;
            }

            entries[i].gameObject.SetActive(true);
            LobbyPlayerData data = LobbyManager.Instance.Players[i];
            entries[i].SetData($"Player {i + 1}", data.Ready);
        }
    }

    private void ToggleReady()
    {
        ready = !ready;

        LobbyManager.Instance.SetReadyServerRpc(ready);
    }

    private void OpenCharacterSelect()
    {
        UIManager.Instance.ShowCharacterSelect();
    }

    private void LeaveLobby()
    {
        if(NetworkManager.Singleton != null)
        {
            if(NetworkManager.Singleton.IsHost)
            {
                NetworkManager.Singleton.Shutdown();
            }
            else if(NetworkManager.Singleton.IsClient)
            {
                NetworkManager.Singleton.Shutdown();
            }
        }

        UIManager.Instance.ShowMainMenu();
    }

    private void Start()
    {
        startGameButton.gameObject.SetActive(NetworkManager.Singleton.IsHost);
    }

    private void StartGame()
    {
        UIManager.Instance.ShowHUD();

        if(GameManager.Instance != null)
        {
            GameManager.Instance.StartMatch();
        }
    }

}
