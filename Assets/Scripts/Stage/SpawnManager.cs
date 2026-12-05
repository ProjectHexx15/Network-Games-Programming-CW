using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance;

    [SerializeField] private SpawnPoint[] spawnPoints;

    private Dictionary<GameObject, int> playerSpawnAssignments = new Dictionary<GameObject, int>();

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterPlayer(GameObject player, int playerIndex)
    {
        playerSpawnAssignments[player] = playerIndex;
    }

    public Vector3 GetSpawnPosition(GameObject player)
    {
        if (playerSpawnAssignments.TryGetValue(player, out int playerIndex))
        {
            if (playerIndex >= 0 && playerIndex < spawnPoints.Length)
            {
                return spawnPoints[playerIndex].transform.position;
            }
        }

        return spawnPoints[0].transform.position;
    }

}

