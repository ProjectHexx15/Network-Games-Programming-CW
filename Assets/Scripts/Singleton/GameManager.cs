using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private readonly List<PlayerLives> players = new();

    private void Awake()
    {
        Instance = this;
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
