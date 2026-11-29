using System.Collections;
using TMPro;
using UnityEngine;

public sealed class CurrencyGainPopup : MonoBehaviour
{
    [SerializeField] private TextMeshPro amountText;

    public void Play(int amount)
    {
        amountText.text = $"<sprite name=\"coins\"> +{amount:N0}";
        StartCoroutine(FloatAndFade());
    }

    private IEnumerator FloatAndFade()
    {
        const float duration = 0.6f;
        Vector3 origin = transform.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            transform.position = origin + Vector3.up * (0.6f * progress);
            amountText.alpha = 1f - progress;
            yield return null;
            elapsed += Time.deltaTime;
        }

        Destroy(gameObject);
    }
}
