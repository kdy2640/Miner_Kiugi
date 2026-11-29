using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class BlockPresenter : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;
    [SerializeField] private CurrencyGainPopup currencyGainPopupPrefab;
    [SerializeField, Min(0f)] private float hitDuration = 0.18f;
    [SerializeField, Min(1f)] private float squashWidth = 1.12f;
    [SerializeField, Range(0f, 1f)] private float squashHeight = 0.85f;
    [SerializeField, Min(0f)] private float deathDuration = 0.24f;

    private Vector3 originLocalScale;
    private bool isInitialized;

    public void Init()
    {
        StopAllCoroutines();

        if (!isInitialized)
        {
            originLocalScale = visualRoot.localScale;
            isInitialized = true;
        }

        visualRoot.localScale = originLocalScale;
    }

    public void PlayHit()
    {
        StopAllCoroutines();
        StartCoroutine(HitRoutine());
    }

    public void PlayDeath(int rewardAmount, Action onCompleted)
    {
        StopAllCoroutines();
        CurrencyGainPopup popup = Instantiate(currencyGainPopupPrefab,
            transform.position + new Vector3(0f, 0.25f, -0.1f), Quaternion.identity);
        popup.Play(rewardAmount);
        GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Mining_OreCollect);
        StartCoroutine(DeathRoutine(onCompleted));
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator HitRoutine()
    {
        Vector3 startScale = visualRoot.localScale;
        Vector3 impactScale = Vector3.Scale(
            originLocalScale, new Vector3(squashWidth, squashHeight, 1f));
        float impactDuration = hitDuration * 0.3f;
        float recoverDuration = hitDuration * 0.7f;
        float elapsed = 0f;

        while (elapsed < impactDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / impactDuration);
            visualRoot.localScale = Vector3.Lerp(startScale, impactScale, t);
            yield return null;
        }

        visualRoot.localScale = impactScale;
        elapsed = 0f;

        while (elapsed < recoverDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / recoverDuration);
            visualRoot.localScale = Vector3.Lerp(impactScale, originLocalScale, t);
            yield return null;
        }

        visualRoot.localScale = originLocalScale;
    }

    private IEnumerator DeathRoutine(Action onCompleted)
    {
        Vector3 startScale = visualRoot.localScale;
        Vector3 endScale = new Vector3(0f, 0f, originLocalScale.z);
        float elapsed = 0f;

        while (elapsed < deathDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / deathDuration);
            visualRoot.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        visualRoot.localScale = endScale;
        onCompleted();
    }
}
