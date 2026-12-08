using UnityEngine;
using System.Collections;

// controls the behaviour of players when they die, and determines if they can respawn or not

public class PlayerDeath : MonoBehaviour
{
    private RespawnController respawnController;

    [SerializeField] private PlayerAnimationController animationController;

    private float deathAnimationDuration = 1.0f;

    private bool dying;

    private void Awake()
    {
        respawnController = GetComponent<RespawnController>();

        animationController = GetComponent<PlayerAnimationController>();
    }

    public void Die(bool permanentDeath)
    {
        if (dying)
        {
            return;
        }
        AudioManager.Instance?.PlayDeath();

        StartCoroutine(DeathRoutine(permanentDeath));
    }

    private IEnumerator DeathRoutine(bool permanentDeath)
    {
        dying = true;

        DisablePlayer();

        animationController.PlayDeathAnimation(deathAnimationDuration);

        yield return new WaitForSeconds(deathAnimationDuration);

        if(permanentDeath)
        {
            gameObject.SetActive(false);
        }
        else
        {
           StartCoroutine(respawnController.RespawnRoutine());
        }

        dying = false;
    }

    private void DisablePlayer()
    {
        MovementController movement = GetComponent<MovementController>();

        GetComponent<PlayerInputHandler>().enabled = false;
        GetComponent<BombController>().enabled = false;

        Collider2D collider = GetComponent<Collider2D>();

        if (collider != null)
        {
            collider.enabled = false;
        }

        if (movement != null)
        {
            movement.SetInput(Vector2.zero);
        }
    }

    public void EnablePlayer()
    {
        GetComponent<MovementController>().enabled = true;
        GetComponent<PlayerInputHandler>().enabled = true;
        GetComponent<BombController>().enabled = true;

        Collider2D collider = GetComponent<Collider2D>();

        if (collider != null)
        {
            collider.enabled = true;
        }
    }
}
