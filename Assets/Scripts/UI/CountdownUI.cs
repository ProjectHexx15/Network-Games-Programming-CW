using UnityEngine;
using TMPro;

public class CountdownUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;

    private void Update()
    {
        if(GameManager.Instance == null)
        {
            return;
        }

        if(GameManager.Instance.State.Value != GameManager.GameState.Countdown)
        {
            countdownText.gameObject.SetActive(false);
            return;
        }

        countdownText.gameObject.SetActive(true);

        float time = GameManager.Instance.CountdownTimer.Value;

        countdownText.text = Mathf.CeilToInt(time).ToString();
    }
}
