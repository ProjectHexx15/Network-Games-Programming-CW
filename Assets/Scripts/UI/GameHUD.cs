using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private PlayerDisplay[] slots;

    private readonly Dictionary<PlayerLives, PlayerDisplay> assignedPlayers = new();

    private void Update()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        var players = GameManager.Instance.Players;

        var removedPlayers = assignedPlayers.Keys.Where(p => !players.Contains(p)).ToList();

        foreach (var player in removedPlayers)
        {
            assignedPlayers[player].Clear();
            assignedPlayers.Remove(player);
        }

        foreach (PlayerLives player in players)
        {
            if (player == null)
            {
                continue;
            }

            if(assignedPlayers.ContainsKey(player))
            {
                continue;
            }

            AssignPlayer(player);

        }

    }

    private void AssignPlayer(PlayerLives player)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                continue;
            }

            if (assignedPlayers.ContainsValue(slots[i]))
            {
                continue;
            }

            string playerName = GetPlayerName(player);

            slots[i].Initialize(player, playerName);

            assignedPlayers.Add(player, slots[i]);
            return;
        }
    }

    private string GetPlayerName(PlayerLives player)
    {
        PlayerIdentity identity = player.GetComponent<PlayerIdentity>();

        if(identity != null)
        {
            return $"Player {identity.PlayerId}";
        }

        return player.name;
    }
}
