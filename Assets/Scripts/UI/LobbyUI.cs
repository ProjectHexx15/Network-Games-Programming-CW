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

    [SerializeField] private CharacterData[] characters;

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

            string characterName = "????";
            Sprite portrait = null;

            if (data.CharacterId >= 0 && data.CharacterId < characters.Length)
            {
                CharacterData character = characters[data.CharacterId];

                characterName = character.CharacterName;

                portrait = character.Portrait;
            }

            entries[i].SetData($"Player {i + 1}", portrait, characterName, data.Ready);
        }
    }

    private void ToggleReady()
    {
        ready = !ready;

        LobbyManager.Instance.SetReadyServerRpc(ready);
    }

    private void OpenCharacterSelect()
    {
        AudioManager.Instance?.PlayButton();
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

        AudioManager.Instance?.PlayButton();
        UIManager.Instance.ShowMainMenu();
    }

    private void Start()
    {
        startGameButton.gameObject.SetActive(NetworkManager.Singleton.IsHost);
    }

    private void StartGame()
    {
        if(GameManager.Instance != null)
        {
            AudioManager.Instance?.PlayButton();
            GameManager.Instance.StartMatch();
        }
    }

}
