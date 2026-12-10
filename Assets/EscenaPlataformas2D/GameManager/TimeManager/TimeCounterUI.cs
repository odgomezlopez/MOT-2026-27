using TMPro;
using UnityEngine;

public class TimeCounterUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;

    private void Start()
    {
        timeText = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        int minutes = Mathf.FloorToInt(TimeManager.Instance.timeLeft / 60f);
        int seconds = Mathf.FloorToInt(TimeManager.Instance.timeLeft % 60f);

        timeText.text = $"{minutes:00}:{seconds:00}";
    }

    public void ChangeColorToRed()
    {
        timeText.color = Color.red;
    }
}
