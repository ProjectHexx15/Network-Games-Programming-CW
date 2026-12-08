using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        playButton.onClick.AddListener(HandlePlayPressed);

        quitButton.onClick.AddListener(HandleQuitPressed);
    }

    private void HandlePlayPressed()
    {
        AudioManager.Instance?.PlayButton();
        UIManager.Instance.ShowConnection();
    }

    private void HandleQuitPressed()
    {
        AudioManager.Instance?.PlayButton();
        Application.Quit();
    }

}
