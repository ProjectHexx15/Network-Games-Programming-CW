using UnityEngine;
using TMPro;

public class MatchTimerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    private void Update()
    {
        if(GameManager.Instance == null)
        {
            return;
        }

        if(GameManager.Instance.State.Value != GameManager.GameState.Playing)
        {
            return;
        }

        float time = GameManager.Instance.MatchTimer.Value;

        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}
