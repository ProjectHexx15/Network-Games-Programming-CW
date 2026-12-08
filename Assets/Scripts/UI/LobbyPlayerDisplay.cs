using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyPlayerDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI characterText;
    [SerializeField] private TextMeshProUGUI readyText;

    public void SetData(string playerName, Sprite portrait, string characterName, bool ready)
    {
        playerNameText.text = playerName;

        portraitImage.sprite = portrait;

        characterText.text = characterName;

        readyText.text = ready ? "READY" : "NOT READY";
        readyText.color = ready ? Color.green : Color.red;
    }
}

