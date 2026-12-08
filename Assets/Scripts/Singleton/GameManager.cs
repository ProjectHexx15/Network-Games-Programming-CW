using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.Netcode;

// controls overall game flow, including states, timers, registration and win conditions.

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    private readonly List<PlayerLives> players = new();

    public IReadOnlyList<PlayerLives> Players => players;

    private GameState previousState;

    public enum GameState
    {
        Waiting,
        Countdown,
        Playing,
        GameOver
    }

    public NetworkVariable<GameState> State = new(GameState.Waiting);

    public NetworkVariable<float> CountdownTimer = new(3f);
    public NetworkVariable<float> MatchTimer = new(60f);

    private bool gameEnded;

    public string WinnerName { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if(IsServer)
        {
            State.Value = GameState.Waiting;
        }
    }

    private void Update()
    {
        if(!IsServer)
        {
            return;
        }

        switch (State.Value)
        {
            case GameState.Waiting:
                break;

            case GameState.Countdown:

                CountdownTimer.Value -= Time.deltaTime;

                if (CountdownTimer.Value <= 0f)
                {
                    State.Value = GameState.Playing;
                    MatchTimer.Value = 60f;
                }

                break;

            case GameState.Playing:

                MatchTimer.Value -= Time.deltaTime;

                if (MatchTimer.Value <= 0f)
                {
                    State.Value = GameState.GameOver;
                    EndGame();
                }

                break;

            case GameState.GameOver:
                break;
        }
    }

    private void LateUpdate()
    {
        if (State.Value == previousState)
        {
            return;
        }

        previousState = State.Value;

        OnStateChanged(State.Value);
    }

    private void OnStateChanged(GameState newState)
    {
        switch (newState)
        {
            case GameState.Countdown:
            case GameState.Playing:

                UIManager.Instance?.ShowHUD();
                break;

            case GameState.GameOver:

                UIManager.Instance?.ShowWinner();
                break;
        }

    }

    public void RegisterPlayer(PlayerLives player)
    {
        if(!players.Contains(player))
        {
            players.Add(player);

            NetworkObject networkObject = player.GetComponent<NetworkObject>();

            if (networkObject != null)
            {
                SpawnManager.Instance?.AssignSpawnPoint(networkObject.OwnerClientId);
            }
        }
    }

    public void PlayerEliminated(PlayerLives player)
    {
        players.Remove(player);

        if (players.Count <= 1)
        {
            State.Value = GameState.GameOver;

            EndGame();
        }
    }

    private void EndGame()
    {
        if(gameEnded)
        {
            return;
        }

        gameEnded = true;
        UIManager.Instance?.ShowWinner();

        if (players.Count == 1)
        {
            Debug.Log("Player " + players[0].name + " wins!");
            WinnerName = players[0].name;
        }
        else if (players.Count == 0)
        {
            Debug.Log("Draw!");
            WinnerName = "Draw";
        }

    }

    public void StartMatch()
    {
        if(!IsServer)
        {
            return;
        }

        AssignCharacters();
        AudioManager.Instance?.PlayMatchMusic();

        CountdownTimer.Value = 3f;
        State.Value = GameState.Countdown;
    }

    private void AssignCharacters()
    {
        if (LobbyManager.Instance == null)
        {
            return;
        }

        foreach (PlayerLives player in players)
        {
            if (player == null)
            {
                continue;
            }

            NetworkObject networkObject = player.GetComponent<NetworkObject>();

            if (networkObject == null)
            {
                continue;
            }

            ulong clientId = networkObject.OwnerClientId;

            for (int i = 0; i < LobbyManager.Instance.Players.Count; i++)
            {
                LobbyPlayerData lobbyPlayer = LobbyManager.Instance.Players[i];

                if (lobbyPlayer.ClientId == clientId)
                {
                    PlayerCharacter character = player.GetComponent<PlayerCharacter>();

                    if (character != null)
                    {
                        character.SetCharacter(lobbyPlayer.CharacterId);
                    }

                    break;
                }
            }
        }
    }

}
