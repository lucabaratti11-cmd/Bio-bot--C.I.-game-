using UnityEngine;

[RequireComponent(typeof(Camera))]
public class DynamicCamera2D : MonoBehaviour
{
    [Header("Giocatori")]
    [SerializeField] private Transform player1;
    [SerializeField] private Transform player2;

    [Header("Telecamera")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 10f;
    [SerializeField] private float zoomPadding = 2f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (player1 == null || player2 == null) return;

        Vector3 center = (player1.position + player2.position) * 0.5f;
        Vector3 targetPosition = new Vector3(center.x, center.y, transform.position.z);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        float distance = Vector2.Distance(player1.position, player2.position);
        float targetZoom = Mathf.Clamp(
            minZoom + distance * 0.5f + zoomPadding,
            minZoom,
            maxZoom
        );

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            smoothSpeed * Time.deltaTime
        );
    }
}
