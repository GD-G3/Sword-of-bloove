using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// mientras se defiende (Z), si un enemigo cercano está en rojo
/// y se presiona una dirección:
/// - hacia el enemigo: desvía el golpe y contraataca
/// - hacia otro lado: hace un dash y esquiva el golpe
/// </summary>
[RequireComponent(typeof(PlayerMovement), typeof(PlayerDefense))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float invulnerableTime = 0.35f;
    [SerializeField] private float cooldown = 0.8f;
    [SerializeField] private float detectRange = 2.5f;

    [Header("Contraataque")]
    [SerializeField] private float counterDamage = 20f;
    [Tooltip("Momento del golpe, desde el desvío")]
    [SerializeField] private float counterDelay = 0.4f;
    [SerializeField] private float counterTime = 0.65f;

    private PlayerMovement movement;
    private PlayerDefense defense;
    private InputAction moveAction;
    private Vector2 lastInput;
    private float invulnerableTimer;
    private float cooldownTimer;
    private float counterTimer;
    private EnemyAttack counterTarget;

    // Mientras sea true el jugador no recibe golpes físicos
    public bool IsParrying => invulnerableTimer > 0f;
    public bool IsCountering => counterTimer > 0f;
    public Vector2 CounterDirection { get; private set; }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        defense = GetComponent<PlayerDefense>();
        moveAction = InputSystem.actions?.FindAction("Player/Move");
    }

    private void Update()
    {
        if (invulnerableTimer > 0f) invulnerableTimer -= Time.deltaTime;
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
        UpdateCounter();

        Vector2 input = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        // Solo cuenta el momento en que se presiona la dirección, no mantenerla
        bool directionPressed = input.sqrMagnitude > 0.01f && lastInput.sqrMagnitude <= 0.01f;
        lastInput = input;

        if (!directionPressed || !defense.IsDefending || cooldownTimer > 0f)
            return;

        Vector2 pos = transform.position;

        EnemyAttack enemy = EnemyAttack.ClosestInParryWindow(pos, detectRange);
        Vector2 toEnemy = enemy != null ? (Vector2)enemy.transform.position - pos : Vector2.zero;

        if (enemy != null && Vector2.Angle(input, toEnemy) <= 60f)
        {
            counterTarget = enemy;
            counterTimer = counterTime;
            CounterDirection = toEnemy.normalized;
            enemy.Interrupt(counterTime);
            invulnerableTimer = counterTime;
            cooldownTimer = cooldown;
            Debug.Log("¡Parry con contraataque!");
        }
        else if (enemy != null)
        {
            movement.Dash(input.normalized * dashSpeed, dashDuration);
            invulnerableTimer = invulnerableTime;
            cooldownTimer = cooldown;
            Debug.Log("¡Parry!");
        }
        else if (EnemyAttack.AnyAttacking(pos, detectRange))
        {
            // Muy temprano: falla y entra en cooldown
            cooldownTimer = cooldown;
            Debug.Log("Parry fallido");
        }
    }

    private void UpdateCounter()
    {
        if (counterTimer <= 0f) return;
        counterTimer -= Time.deltaTime;

        if (counterTarget != null && counterTime - counterTimer >= counterDelay)
        {
            if (counterTarget.TryGetComponent(out IDamageable target))
                target.TakeDamage(counterDamage);
            counterTarget = null;
        }
    }
}
