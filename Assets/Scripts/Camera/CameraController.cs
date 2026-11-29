using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Min(0f)] private float followSpeed = 8f;

    private Camera viewCamera;

    private void Awake()
    {
        viewCamera = GetComponent<Camera>();
    }

    private void Start()
    {
        SnapToPlayer();
    }

    public void SnapToPlayer()
    {
        transform.position = new Vector3(
            player.position.x,
            player.position.y - viewCamera.orthographicSize * 0.5f,
            transform.position.z);
    }

    private void LateUpdate()
    {
        Vector3 targetPosition = new Vector3(
            player.position.x,
            player.position.y - viewCamera.orthographicSize * 0.5f,
            transform.position.z);

        float t = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, targetPosition, t);
    }
}
