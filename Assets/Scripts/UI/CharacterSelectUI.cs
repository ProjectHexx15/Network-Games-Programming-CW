using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectUI : MonoBehaviour
{
    [SerializeField] private Button backButton;

    private void Awake()
    {
        backButton.onClick.AddListener(BackToLobby);
    }

    private void BackToLobby()
    {
        UIManager.Instance.ShowLobby();
    }

}
