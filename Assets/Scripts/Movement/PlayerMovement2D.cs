using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float moveSpeed = 4.5f;

    [Header("Comandi")]
    [SerializeField] private KeyCode upKey = KeyCode.W;
    [SerializeField] private KeyCode downKey = KeyCode.S;
    [SerializeField] private KeyCode leftKey = KeyCode.A;
    [SerializeField] private KeyCode rightKey = KeyCode.D;

    private Rigidbody2D rb;
    private Vector2 movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        movement = Vector2.zero;

        if (Input.GetKey(upKey)) movement.y += 1f;
        if (Input.GetKey(downKey)) movement.y -= 1f;
        if (Input.GetKey(leftKey)) movement.x -= 1f;
        if (Input.GetKey(rightKey)) movement.x += 1f;

        movement = movement.normalized;
    }

    private void FixedUpdate()
    {
        rb.velocity = movement * moveSpeed;
    }
}
