using UnityEngine;
using TMPro;

public class LobbyPlayerDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI readyText;

    public void SetData(string playerName, bool ready)
    {
        playerNameText.text = playerName;

        readyText.text = ready ? "READY" : "NOT READY";
        readyText.color = ready ? Color.green : Color.red;
    }
}

