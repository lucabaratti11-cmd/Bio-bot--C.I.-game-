using UnityEngine;

/// <summary>
/// Inquadra entrambi i giocatori e adatta lo zoom in base alla loro distanza.
/// La camera deve essere Orthographic.
/// </summary>
[RequireComponent(typeof(Camera))]
public sealed class CoopCameraController : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform playerOne;
    [SerializeField] private Transform playerTwo;

    [Header("Framing")]
    [SerializeField, Min(1f)] private float minOrthographicSize = 5f;
    [SerializeField, Min(1f)] private float maxOrthographicSize = 9f;
    [SerializeField, Min(0.1f)] private float zoomMultiplier = 1.15f;
    [SerializeField, Min(0f)] private float screenPadding = 2f;

    [Header("Smoothing")]
    [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.2f;
    [SerializeField, Min(0.01f)] private float zoomSmoothTime = 0.25f;

    private Camera cam;
    private Vector3 positionVelocity;
    private float zoomVelocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
    }

    private void LateUpdate()
    {
        if (playerOne == null || playerTwo == null)
            return;

        Vector3 midpoint = (playerOne.position + playerTwo.position) * 0.5f;
        midpoint.z = transform.position.z;

        transform.position = Vector3.SmoothDamp(
            transform.position, midpoint, ref positionVelocity, positionSmoothTime);

        float distance = Vector2.Distance(playerOne.position, playerTwo.position);
        float targetSize = Mathf.Clamp(
            minOrthographicSize + distance * zoomMultiplier + screenPadding,
            minOrthographicSize, maxOrthographicSize);

        cam.orthographicSize = Mathf.SmoothDamp(
            cam.orthographicSize, targetSize, ref zoomVelocity, zoomSmoothTime);
    }

    public void SetTargets(Transform p1, Transform p2)
    {
        playerOne = p1;
        playerTwo = p2;
    }
}
