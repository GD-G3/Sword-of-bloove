using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Persigue al jugador cuando está cerca y se detiene a la distancia de golpe
/// </summary>
[RequireComponent(typeof(EnemyAttack))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 1.6f;
    [SerializeField] private float runSpeed = 3.8f;
    [SerializeField] private float detectRange = 6f;
    [Tooltip("Más lejos que esto, corre")]
    [SerializeField] private float runDistance = 2.5f;
    [SerializeField] private float stopDistance = 1.2f;
    [Tooltip("Espacio mínimo entre enemigos")]
    [SerializeField] private float separation = 1f;

    private static readonly List<EnemyMovement> active = new List<EnemyMovement>();

    private EnemyAttack attack;
    private bool chasing;

    public float CurrentSpeed { get; private set; }

    private void Awake() => attack = GetComponent<EnemyAttack>();
    private void OnEnable() => active.Add(this);
    private void OnDisable()
    {
        active.Remove(this);
        CurrentSpeed = 0f;
    }

    private void Update()
    {
        CurrentSpeed = 0f;
        Transform target = attack.Target;
        if (target == null || attack.IsBusy) return;

        Vector2 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude;

        if (distance <= detectRange) chasing = true;
        if (!chasing || distance <= stopDistance) return;

        CurrentSpeed = distance > runDistance ? runSpeed : walkSpeed;
        Vector2 step = toTarget / distance;

        // No encimarse con otros enemigos
        foreach (EnemyMovement other in active)
        {
            Vector2 away = transform.position - other.transform.position;
            if (other != this && away.magnitude < separation)
                step += away.normalized;
        }

        transform.position += (Vector3)(Vector2.ClampMagnitude(step, 1f) * CurrentSpeed * Time.deltaTime);
    }
}
