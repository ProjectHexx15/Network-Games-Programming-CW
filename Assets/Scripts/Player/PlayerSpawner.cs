using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;

    [SerializeField] private SpawnPoint[] spawnPoints;

    private GameObject playerInstance;

    [SerializeField][Range(1, 4)] private int playerCount = 4;

    private void Start()
    {
        SpawnPlayers();
    }

    private void SpawnPlayers()
    {
        /*
        playerInstance = Instantiate(playerPrefab, spawnPoints[0].transform.position, Quaternion.identity);

        playerInstance.name = "Player 1";

        SpawnManager.Instance.RegisterPlayer(playerInstance, 0);

        PlayerIdentity playerIdentity = playerInstance.GetComponent<PlayerIdentity>();

        if (playerIdentity != null)
        {
            playerIdentity.Initialize(1);
        }
        */

    }
}
