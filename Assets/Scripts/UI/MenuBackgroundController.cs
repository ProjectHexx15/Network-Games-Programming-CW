using UnityEngine;
using UnityEngine.UI;

public class MenuBackgroundController : MonoBehaviour
{
    [SerializeField] private RawImage backgroundImage;

    [SerializeField] private Texture mainMenuTexture;
    [SerializeField] private Texture connectionTexture;
    [SerializeField] private Texture lobbyTexture;
    [SerializeField] private Texture characterTexture;
    [SerializeField] private Texture winnerTexture;
    [SerializeField] private Texture gameHUDTexture;

    private Vector2 scrollSpeed;

    private void Update()
    {
        backgroundImage.uvRect = new Rect(backgroundImage.uvRect.position + scrollSpeed * Time.deltaTime, backgroundImage.uvRect.size);
    }

    public void ShowMainMenu()
    {
        backgroundImage.texture = mainMenuTexture;
        scrollSpeed = new Vector2(0.02f, 0f);
    }

    public void ShowConnection()
    {
        backgroundImage.texture = connectionTexture;
        scrollSpeed = new Vector2(0.02f, 0.02f);
    }

    public void ShowLobby()
    {
        backgroundImage.texture = lobbyTexture;
        scrollSpeed = new Vector2(-0.03f, 0f);
    }

    public void ShowCharacterSelect()
    {
        backgroundImage.texture = characterTexture;
        scrollSpeed = new Vector2(0f, 0.02f);
    }

    public void ShowWinner()
    {
        backgroundImage.texture = winnerTexture;
        scrollSpeed = new Vector2(0.01f, 0.01f);
    }

    public void ShowHUD()
    {
        backgroundImage.texture = gameHUDTexture;
        scrollSpeed = Vector2.zero;
    }
}
