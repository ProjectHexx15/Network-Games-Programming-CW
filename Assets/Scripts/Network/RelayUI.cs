using UnityEngine;
using TMPro;
using UnityEngine.UI;

// controls the multiplayer menu inteface so players can join relay seesiosns.

public class RelayUI : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button joinButton;

    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TMP_Text statusText;

    private void Awake()
    {
        hostButton.onClick.AddListener(HostGame);
        joinButton.onClick.AddListener(JoinGame);
    }

    private async void HostGame()
    {
        if (!RelayManager.Instance.IsReady)
        {
            statusText.text = "Relay Initialising...";
            return;
        }

        statusText.text = "Creating Lobby...";

        string joinCode =
            await RelayManager.Instance.StartRelayHost(3);

        if (string.IsNullOrEmpty(joinCode))
        {
            statusText.text = "Failed To Create Lobby";
            return;
        }

        statusText.text =
            $"Join Code: {joinCode}";

        UIManager.Instance.ShowLobby();
    }

    private async void JoinGame()
    {
        if (!RelayManager.Instance.IsReady)
        {
            statusText.text = "Relay Initialising...";
            return;
        }

        string joinCode = joinCodeInput.text.Trim();

        if (string.IsNullOrEmpty(joinCode))
        {
            statusText.text = "Enter Join Code";
            return;
        }

        statusText.text = "Connecting...";

        bool success = await RelayManager.Instance.StartRelayClient(joinCode);

        if (!success)
        {
            statusText.text = "Connection Failed";
            return;
        }

        statusText.text = "Connected";

        UIManager.Instance.ShowLobby();
    }

    private void OnDestroy()
    {
        hostButton.onClick.RemoveListener(HostGame);
        joinButton.onClick.RemoveListener(JoinGame);
    }


}
