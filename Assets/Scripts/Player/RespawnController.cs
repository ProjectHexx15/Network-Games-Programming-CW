using UnityEngine;
using System.Collections;

public class RespawnController : MonoBehaviour
{
    [SerializeField] private float respawnDelay = 3f;

    [SerializeField] private float invulnerabilityDuration = 2f;

    private Collider2D playerCollider;
    private SpriteRenderer playerSpriteRenderer;

    private void Awake()
    {
        playerCollider = GetComponent<Collider2D>();
        playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void BeginRespawn()
    {
        StartCoroutine(RespawnRoutine());
    }

    public IEnumerator RespawnRoutine()
    {
        DisablePlayer();

        yield return new WaitForSeconds(respawnDelay);

        Vector3 spawnPosition = SpawnManager.Instance.GetSpawnPosition(gameObject);

        transform.position = spawnPosition;

        EnablePlayer();

        yield return StartCoroutine(InvulnerabilityRoutine());
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        float timer = 0f;

        while (timer < invulnerabilityDuration)
        {
            playerSpriteRenderer.enabled = !playerSpriteRenderer.enabled;

            yield return new WaitForSeconds(0.15f);

            timer += 0.15f;

            playerSpriteRenderer.enabled = true;
        }
    }

    private void DisablePlayer()
    {
        GetComponent<MovementController>().enabled = false;
        GetComponent<BombController>().enabled = false;

        playerSpriteRenderer.enabled = false;
        playerCollider.enabled = false;
    }

    private void EnablePlayer()
    {
        GetComponent<MovementController>().enabled = true;
        GetComponent<BombController>().enabled = true;
        PlayerInputHandler input = GetComponent<PlayerInputHandler>();

        if(input != null)
        {
            input.enabled = true;
        }

        playerSpriteRenderer.enabled = true;
        playerCollider.enabled = true;

        GetComponent<PlayerAnimationController>().ResetAnimationState();
    }

}
