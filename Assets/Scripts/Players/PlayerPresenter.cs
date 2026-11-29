using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class PlayerPresenter : MonoBehaviour
{
    private void Awake()
    {
        SpriteRenderer body = GetComponent<SpriteRenderer>();
        body.color = new Color(0.2f, 0.85f, 0.3f, 1f);
        transform.localScale = new Vector3(0.32f, 0.45f, 1f);
    }
}
