
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDefense : MonoBehaviour
{
    private PlayerMovement movement;
    private PlayerAttack attack;
    private PlayerParry parry;

    public bool IsDefending { get; private set; }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        parry = GetComponent<PlayerParry>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Mantener Z para defenderse
        bool defensePressed = Keyboard.current.zKey.isPressed;

        IsDefending = defensePressed;

        // Bloquear el movimiento mientras se defiende, ataca o contraataca
        movement.MovementLocked = IsDefending
            || (attack != null && attack.IsAttacking)
            || (parry != null && parry.IsCountering);
    }
}
