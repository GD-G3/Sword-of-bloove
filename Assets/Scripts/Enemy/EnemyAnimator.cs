using UnityEngine;

/// <summary>
/// Conecta al enemigo con su Animator Controller (Assets/Animator)
/// </summary>
[RequireComponent(typeof(Animator), typeof(EnemyAttack), typeof(Health))]
public class EnemyAnimator : MonoBehaviour
{
    [Tooltip("Espera desde que avisa hasta que empieza el dibujo, para que el golpe coincida")]
    [SerializeField] private float attackAnimationDelay = 0.4f;

    private Animator animator;
    private SpriteRenderer sr;
    private EnemyAttack attack;
    private EnemyMovement movement;
    private Health health;
    private float attackTimer = -1f;
    private bool wasAttacking;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        attack = GetComponent<EnemyAttack>();
        movement = GetComponent<EnemyMovement>();
        health = GetComponent<Health>();
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    private void OnDestroy()
    {
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    private void LateUpdate()
    {
        // El que está más abajo se dibuja delante
        sr.sortingOrder = -Mathf.RoundToInt(transform.position.y * 100f);
        if (health.IsDead) return;

        bool attacking = attack.IsAttacking;
        if (attacking && !wasAttacking) attackTimer = attackAnimationDelay;
        if (!attacking) attackTimer = -1f;
        wasAttacking = attacking;

        // Durante el ataque ya no cambia de dirección
        if (!attack.IsBusy && attack.Target != null)
        {
            Vector2 direction = (attack.Target.position - transform.position).normalized;
            animator.SetFloat("DirX", direction.x);
            animator.SetFloat("DirY", direction.y);
        }
        animator.SetFloat("Velocidad", movement != null ? movement.CurrentSpeed : 0f);

        if (attackTimer >= 0f)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer < 0f) animator.Play("atacar", 0, 0f);
        }
    }

    private void OnDamaged()
    {
        if (!attack.IsAttacking) animator.Play("recibir_golpe", 0, 0f);
    }

    private void OnDied()
    {
        animator.Play("muerte", 0, 0f);
        sr.color = Color.white;
        attack.enabled = false;
        if (movement != null) movement.enabled = false;
        if (TryGetComponent(out Collider2D body)) body.enabled = false;
    }
}
