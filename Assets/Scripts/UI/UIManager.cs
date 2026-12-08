using UnityEngine;

// controls menu navigation and transitions between ui in the game

public class UIManager : MonoBehaviour
{

    public static UIManager Instance { get; private set; }

    [SerializeField] private MenuBackgroundController backgroundController;

    [SerializeField] private GameObject backgroundCanvas;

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
        backgroundCanvas.SetActive(true);
        backgroundController.gameObject.SetActive(true);
        backgroundController.ShowMainMenu();
        mainMenuPanel.SetActive(true);
    }

    public void ShowConnection()
    {
        HideAll();
        backgroundCanvas.SetActive(true);
        backgroundController.gameObject.SetActive(true);
        backgroundController.ShowConnection();
        connectionPanel.SetActive(true);
    }

    public void ShowLobby()
    {
        HideAll();
        backgroundCanvas.SetActive(true);
        backgroundController.gameObject.SetActive(true);
        backgroundController.ShowLobby();
        lobbyPannel.SetActive(true);
    }

    public void ShowCharacterSelect()
    {
        HideAll();
        backgroundCanvas.SetActive(true);
        backgroundController.gameObject.SetActive(true);
        backgroundController.ShowCharacterSelect();
        characterSelectPanel.SetActive(true);
    }

    public void ShowHUD()
    {
        mainMenuPanel.SetActive(false);
        connectionPanel.SetActive(false);
        lobbyPannel.SetActive(false);
        characterSelectPanel.SetActive(false);
        winnerPannel.SetActive(false);
        backgroundCanvas.SetActive(false);
        backgroundController.gameObject.SetActive(false);

        gameHUDPanel.SetActive(true);
    }

    public void ShowWinner()
    {
        HideAll();
        backgroundCanvas.SetActive(true);
        backgroundController.gameObject.SetActive(true);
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
