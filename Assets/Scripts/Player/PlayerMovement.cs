using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento top-down en 8 direcciones
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Tooltip("Velocidad al correr (Shift)")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float walkSpeed = 2.5f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 30f;
    public bool MovementLocked { get; set; }
    public Vector2 FacingDirection { get; private set; } = Vector2.down;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction sprintAction;
    private Vector2 moveInput;
    private Vector2 dashVelocity;
    private float dashTimer;

    public bool IsDashing => dashTimer > 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        moveAction = InputSystem.actions?.FindAction("Player/Move");
        sprintAction = InputSystem.actions?.FindAction("Player/Sprint");
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        sprintAction?.Enable();
    }

    private void Update()
    {
        moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        if (moveInput.sqrMagnitude > 1f)
            moveInput.Normalize();
        if (moveInput.sqrMagnitude > 0.01f)
            FacingDirection = moveInput.normalized;
    }

    /// <summary>
    /// Movimiento rápido forzado (ignora MovementLocked mientras dure)
    /// </summary>
    public void Dash(Vector2 velocity, float duration)
    {
        dashVelocity = velocity;
        dashTimer = duration;
    }

    private void FixedUpdate()
    {
        if (IsDashing)
        {
            dashTimer -= Time.fixedDeltaTime;
            // Al terminar se detiene, para que no siga resbalando
            rb.linearVelocity = IsDashing ? dashVelocity : Vector2.zero;
            return;
        }
        if (MovementLocked){
            rb.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 targetVelocity = moveInput * (sprintAction != null && sprintAction.IsPressed() ? moveSpeed : walkSpeed);
        float rate = moveInput.sqrMagnitude > 0.01f ? acceleration : deceleration;
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);
    }
}
