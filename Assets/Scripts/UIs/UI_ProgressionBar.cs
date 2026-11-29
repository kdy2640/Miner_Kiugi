using System.Collections;
using TMPro;
using UnityEngine;

public sealed class UI_ProgressionBar : MonoBehaviour
{
    private TextMeshProUGUI remainingTimeText;
    private TextMeshProUGUI stageText;
    private TextMeshProUGUI progressText;
    private RectTransform barRect;
    private Vector2 originPosition;
    private Color normalTimeColor;
    private int previousSeconds = -1;

    private void Awake()
    {
        remainingTimeText = transform.Find("RemainingTimeText").GetComponent<TextMeshProUGUI>();
        stageText = transform.Find("StageText").GetComponent<TextMeshProUGUI>();
        progressText = transform.Find("ProgressText").GetComponent<TextMeshProUGUI>();
        barRect = (RectTransform)transform;
        originPosition = barRect.anchoredPosition;
        normalTimeColor = remainingTimeText.color;
    }

    public void SetRemainingTime(int seconds)
    {
        remainingTimeText.text = seconds.ToString();
        remainingTimeText.color = seconds <= 3 ? new Color32(255, 85, 85, 255) : normalTimeColor;
        if (seconds == previousSeconds)
            return;

        previousSeconds = seconds;
        StopAllCoroutines();
        barRect.anchoredPosition = originPosition;
        if (seconds > 0 && seconds <= 3)
            StartCoroutine(ShakeRoutine());
    }

    public void SetStage(int stage)
    {
        stageText.text = $"스테이지 {stage}";
    }

    public void SetProgress(int now, int max)
    {
        progressText.text = $"{now}/{max}";
    }

    private IEnumerator ShakeRoutine()
    {
        const float duration = 0.25f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float strength = 8f * (1f - elapsed / duration);
            barRect.anchoredPosition = originPosition + Vector2.right * (Mathf.Sin(elapsed * 80f) * strength);
            elapsed += Time.deltaTime;
            yield return null;
        }
        barRect.anchoredPosition = originPosition;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        barRect.anchoredPosition = originPosition;
        previousSeconds = -1;
    }
}
