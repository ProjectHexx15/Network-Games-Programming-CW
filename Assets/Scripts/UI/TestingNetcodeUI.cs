using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class TestingNetcodeUI : MonoBehaviour
{
    [SerializeField]
    private Button startHostButton;

    [SerializeField]
    private Button startClientButton;

    private void Awake()
    {
        startHostButton.onClick.AddListener(
            StartHost);

        startClientButton.onClick.AddListener(
            StartClient);
    }

    private void StartHost()
    {
        bool success =
            NetworkManager.Singleton
                .StartHost();

        if (success)
        {
            Debug.Log(
                "Host started");

            UIManager.Instance.ShowLobby();
        }
    }

    private void StartClient()
    {
        bool success =
            NetworkManager.Singleton
                .StartClient();

        if (success)
        {
            Debug.Log(
                "Client started");

            UIManager.Instance.ShowLobby();
        }
    }

    public void BackToMainMenu()
    {
        UIManager.Instance.ShowMainMenu();
    }

}