using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimento top-down per uno dei due giocatori.
/// Richiede Rigidbody2D e il pacchetto Input System.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public sealed class CoopPlayerController : MonoBehaviour
{
    [Header("Player")]
    [Range(1, 2)] [SerializeField] private int playerNumber = 1;
    [SerializeField, Min(0.1f)] private float moveSpeed = 4.5f;

    [Header("Gamepad")]
    [Tooltip("Se attivo, usa il gamepad con lo stesso indice del giocatore (P1 = primo, P2 = secondo).")]
    [SerializeField] private bool useGamepadWhenAvailable = true;
    [SerializeField, Range(0.1f, 1f)] private float gamepadDeadzone = 0.2f;

    private Rigidbody2D body;
    private Vector2 moveInput;

    public int PlayerNumber => playerNumber;
    public Vector2 MoveInput => moveInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        moveInput = ReadMovement();
        if (moveInput.sqrMagnitude > 1f)
            moveInput.Normalize();
    }

    private void FixedUpdate()
    {
        body.velocity = moveInput * moveSpeed;
    }

    private Vector2 ReadMovement()
    {
        // Il gamepad assegnato al giocatore ha priorità quando è collegato.
        if (useGamepadWhenAvailable && Gamepad.all.Count >= playerNumber)
        {
            Vector2 stick = Gamepad.all[playerNumber - 1].leftStick.ReadValue();
            if (stick.magnitude >= gamepadDeadzone)
                return stick;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return Vector2.zero;

        if (playerNumber == 1)
        {
            float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            return new Vector2(x, y);
        }

        float horizontal = (keyboard.rightArrowKey.isPressed ? 1f : 0f) -
                           (keyboard.leftArrowKey.isPressed ? 1f : 0f);
        float vertical = (keyboard.upArrowKey.isPressed ? 1f : 0f) -
                         (keyboard.downArrowKey.isPressed ? 1f : 0f);
        return new Vector2(horizontal, vertical);
    }

    /// <summary>Consente ad altri sistemi di bloccare o ripristinare il movimento.</summary>
    public void SetMovementEnabled(bool enabled)
    {
        if (!enabled)
        {
            moveInput = Vector2.zero;
            body.velocity = Vector2.zero;
        }

        this.enabled = enabled;
    }
}
