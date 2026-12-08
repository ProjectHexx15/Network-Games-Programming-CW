using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

public class CharacterSelectUI : MonoBehaviour
{
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button backButton;

    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI characterNameText;

    [SerializeField] private CharacterData[] characters;

    private int selectedCharacter;

    private void Awake()
    {
        previousButton.onClick.AddListener(PreviousCharacter);
        nextButton.onClick.AddListener(NextCharacter);
        confirmButton.onClick.AddListener(ConfirmSelection);
        backButton.onClick.AddListener(BackToLobby);
    }

    private void Start()
    {
        UpdateCharacterDisplay();
    }

    private void OnEnable()
    {
        if (LobbyManager.Instance ==  null)
        {
            return;
        }

        ulong clientId = NetworkManager.Singleton.LocalClientId;

        foreach (var player in LobbyManager.Instance.Players)
        {
            if(player.ClientId == clientId)
            {
                selectedCharacter = player.CharacterId;
                break;
            }
        }

        UpdateCharacterDisplay();
    }

    private void PreviousCharacter()
    {
        if(characters.Length == 0)
        {
            return;
        }

        selectedCharacter--;

        if(selectedCharacter < 0)
        {
            selectedCharacter = characters.Length - 1;
        }

        UpdateCharacterDisplay();
    }

    private void NextCharacter()
    {
        if(characters.Length == 0)
        {
            return;
        }

        selectedCharacter++;

        if(selectedCharacter >= characters.Length)
        {
            selectedCharacter = 0;
        }

        UpdateCharacterDisplay();
    }

    private void ConfirmSelection()
    {
        if(LobbyManager.Instance == null)
        {
            return;
        }

        if(!LobbyManager.Instance.IsSpawned)
        {
            return;
        }

        AudioManager.Instance?.PlayButton();

        LobbyManager.Instance.SetCharacterServerRpc(selectedCharacter);
        UIManager.Instance.ShowLobby();
    }

    private void BackToLobby()
    {
        AudioManager.Instance?.PlayButton();
        UIManager.Instance.ShowLobby();
    }

    private void UpdateCharacterDisplay()
    {
        if (characters == null || characters.Length == 0)
        {
            return;
        }

        CharacterData character = characters[selectedCharacter];

        portraitImage.sprite = character.Portrait;

        characterNameText.text = character.CharacterName;
    }

}
