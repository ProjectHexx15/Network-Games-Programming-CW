using UnityEngine;
using TMPro;

public class PlayerDisplay : MonoBehaviour
{
    private PlayerLives playerLives;

    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI playerNameText;

    public void Initialize(PlayerLives lives, string playerName)
    {
        playerLives = lives;
        playerNameText.text = playerName;

        UpdateLives(0, playerLives.Lives.Value);
        playerLives.Lives.OnValueChanged += UpdateLives;
    }

    private void OnDestroy()
    {
        if (playerLives != null)
        {
            playerLives.Lives.OnValueChanged -= UpdateLives;
        }
    }

    private void UpdateLives(int previous, int current)
    {
        livesText.text = current.ToString();
    }

    public void Clear()
    {
        playerNameText.text = "";
        livesText.text = "";
    }
}

