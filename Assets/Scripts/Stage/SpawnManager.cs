using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;

// manages and assignes spawn locations for connected players

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [SerializeField] private SpawnPoint[] spawnPoints;

    private readonly Dictionary<ulong, int> clientSpawnAssignments = new();

    private void Awake()
    {
        Instance = this;
    }

    public void AssignSpawnPoint(ulong clientId)
    {
        if(clientSpawnAssignments.ContainsKey(clientId))
        {
            return;
        }

        int spawnIndex = clientSpawnAssignments.Count % spawnPoints.Length;
        clientSpawnAssignments.Add(clientId, spawnIndex);
    }

    public Vector3 GetSpawnPosition(ulong clientId)
    {
        if(clientSpawnAssignments.TryGetValue(clientId, out int spawnIndex))
        {
            return spawnPoints[spawnIndex].transform.position;
        }

        return spawnPoints[0].transform.position;
    }

    public void RemovePlayer(ulong clientId)
    {
        clientSpawnAssignments.Remove(clientId);
    }

}

