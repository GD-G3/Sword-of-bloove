using UnityEngine;

/// <summary>
/// Barra de vida sobre la cabeza del enemigo
/// </summary>
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Transform fill;

    private void LateUpdate()
    {
        fill.localScale = new Vector3(health.CurrentHealth / health.MaxHealth, 1f, 1f);
        if (health.IsDead) gameObject.SetActive(false);
    }
}
