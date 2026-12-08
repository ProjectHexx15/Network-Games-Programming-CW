using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Netcode;

public class WinnerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI winnerText;

    [SerializeField] private Button mainMenuButton;

    [SerializeField] private Button rematchButton;

    private void Awake()
    {
        mainMenuButton.onClick.AddListener(ReturnToMenu);

        rematchButton.onClick.AddListener(Rematch);
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (GameManager.Instance.WinnerName == "Draw")
        {
            winnerText.text = "DRAW!";
        }
        else
        {
            winnerText.text = $"{GameManager.Instance.WinnerName} Wins!";
        }
    }

    private void ReturnToMenu()
    {
        NetworkManager.Singleton?.Shutdown();
        AudioManager.Instance?.PlayButton();
        UIManager.Instance.ShowMainMenu();
    }

    private void Rematch()
    {
        AudioManager.Instance?.PlayButton();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}


