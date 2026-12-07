using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.Netcode;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    private readonly List<PlayerLives> players = new();

    public IReadOnlyList<PlayerLives> Players => players;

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

    public void RegisterPlayer(PlayerLives player)
    {
        if(!players.Contains(player))
        {
            players.Add(player);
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

        CountdownTimer.Value = 3f;
        State.Value = GameState.Countdown;
    }

}
