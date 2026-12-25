
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDefense : MonoBehaviour
{
    [Tooltip("Abanico que protege, hacia donde mira. Los golpes de fuera entran")]
    [SerializeField] private float blockAngle = 120f;

    private PlayerMovement movement;
    private PlayerAttack attack;

    public bool IsDefending { get; private set; }
    public float BlockAngle => blockAngle;

    /// <summary>
    /// true si se está cubriendo y el golpe viene de frente
    /// </summary>
    public bool Blocks(Vector2 attacker) => IsDefending
        && Vector2.Angle(movement.FacingDirection, attacker - (Vector2)transform.position) <= blockAngle / 2f;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Mantener Z para defenderse
        bool defensePressed = Keyboard.current.zKey.isPressed;

        IsDefending = defensePressed;

        // Bloquear el movimiento mientras se defiende o ataca
        movement.MovementLocked = IsDefending
            || (attack != null && attack.IsAttacking);
    }

    // Dibuja el abanico en el editor, con el jugador seleccionado
    private void OnDrawGizmosSelected()
    {
        Vector3 facing = movement != null ? movement.FacingDirection : Vector2.down;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0f, 0f, blockAngle / 2f) * facing * 1.5f);
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0f, 0f, -blockAngle / 2f) * facing * 1.5f);
    }
}
