using UnityEngine;

public class UIManager : MonoBehaviour
{

    public static UIManager Instance { get; private set; }

    [SerializeField] private MenuBackgroundController backgroundController;

    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject connectionPanel;
    [SerializeField] private GameObject lobbyPannel;
    [SerializeField] private GameObject characterSelectPanel;
    [SerializeField] private GameObject gameHUDPanel;
    [SerializeField] private GameObject winnerPannel;

    private void Awake()
    {
        Instance = this;
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        HideAll();
        backgroundController.ShowMainMenu();
        mainMenuPanel.SetActive(true);
    }

    public void ShowConnection()
    {
        HideAll();
        backgroundController.ShowConnection();
        connectionPanel.SetActive(true);
    }

    public void ShowLobby()
    {
        HideAll();
        backgroundController.ShowLobby();
        lobbyPannel.SetActive(true);
    }

    public void ShowCharacterSelect()
    {
        HideAll();
        backgroundController.ShowCharacterSelect();
        characterSelectPanel.SetActive(true);
    }

    public void ShowHUD()
    {
        HideAll();
        backgroundController.gameObject.SetActive(false);
        gameHUDPanel.SetActive(true);
    }

    public void ShowWinner()
    {
        HideAll();
        backgroundController.ShowWinner();
        winnerPannel.SetActive(true);
    }

    private void HideAll()
    {
        mainMenuPanel.SetActive(false);
        connectionPanel.SetActive(false);
        lobbyPannel.SetActive(false);
        characterSelectPanel.SetActive(false);
        gameHUDPanel.SetActive(false);
        winnerPannel.SetActive(false);
    }


}
