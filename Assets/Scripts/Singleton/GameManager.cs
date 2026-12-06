using System.Collections.Generic;
using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private readonly List<PlayerLives> players = new();

    private enum State
    {
        WaitingToStart,
        CountdownToStart,
        GamePlaying,
        GameOver
    }

    private State state;
    private float countdownToStartTimer = 3f;
    private float gamePlayingTimer;
    private float gamePlayingTimerMax = 60f;

    private void Awake()
    {
        Instance = this;
        state = State.WaitingToStart;
    }

    private void Start()
    {
        state = State.CountdownToStart;
    }

    private void Update()
    {
        switch (state)
        {
            case State.WaitingToStart:
                break;

            case State.CountdownToStart:
                countdownToStartTimer -= Time.deltaTime;
                if (countdownToStartTimer <= 0f)
                {
                    state = State.GamePlaying;
                    gamePlayingTimer = gamePlayingTimerMax;
                }
                break;

            case State.GamePlaying:
                gamePlayingTimer -= Time.deltaTime;
                if (gamePlayingTimer <= 0f)
                {
                    state = State.GameOver;
                }
                break;

            case State.GameOver:
                EndGame();
                break;
        }
    }

    public void RegisterPlayer(PlayerLives player)
    {
        players.Add(player);
    }

    public void PlayerEliminated(PlayerLives player)
    {
        players.Remove(player);

        if (players.Count <= 1)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        if(players.Count == 1)
        {
            Debug.Log("Player " + players[0].name + " wins!");
        }
    }

}
