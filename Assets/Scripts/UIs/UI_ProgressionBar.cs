using TMPro;
using UnityEngine;

public sealed class UI_ProgressionBar : MonoBehaviour
{
    private TextMeshProUGUI remainingTimeText;
    private TextMeshProUGUI stageText;
    private TextMeshProUGUI progressText;

    private void Awake()
    {
        remainingTimeText = transform.Find("RemainingTimeText").GetComponent<TextMeshProUGUI>();
        stageText = transform.Find("StageText").GetComponent<TextMeshProUGUI>();
        progressText = transform.Find("ProgressText").GetComponent<TextMeshProUGUI>();
    }

    public void SetRemainingTime(int seconds)
    {
        remainingTimeText.text = seconds.ToString();
    }

    public void SetStage(int stage)
    {
        stageText.text = $"스테이지 {stage}";
    }

    public void SetProgress(int now, int max)
    {
        progressText.text = $"{now}/{max}";
    }
}
