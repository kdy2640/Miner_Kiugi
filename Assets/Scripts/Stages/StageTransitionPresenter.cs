using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class StageTransitionPresenter : MonoBehaviour
{
    [SerializeField] private SpriteRenderer curtain;
    [SerializeField, Min(0.01f)] private float duration = 0.25f;

    private Camera viewCamera;

    private void Awake()
    {
        viewCamera = GetComponentInParent<Camera>();
        curtain.enabled = false;
    }

    public IEnumerator Cover()
    {
        float height = viewCamera.orthographicSize * 2f;
        Vector2 spriteSize = curtain.sprite.bounds.size;
        transform.localScale = new Vector3(height * viewCamera.aspect / spriteSize.x, height / spriteSize.y, 1f);
        transform.localPosition = new Vector3(0f, height, viewCamera.nearClipPlane + 0.1f);
        curtain.enabled = true;
        yield return MoveDown(height, 0f);
    }

    public IEnumerator Reveal()
    {
        yield return MoveDown(0f, -viewCamera.orthographicSize * 2f);
        curtain.enabled = false;
    }

    private IEnumerator MoveDown(float from, float to)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.localPosition = new Vector3(0f, Mathf.Lerp(from, to, t), viewCamera.nearClipPlane + 0.1f);
            yield return null;
        }
        transform.localPosition = new Vector3(0f, to, viewCamera.nearClipPlane + 0.1f);
    }
}
