using UnityEngine;

/// <summary>
/// Estamina del jugador: se gasta con TryUse y se recarga sola
/// </summary>
public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float maxStamina = 100f;
    [Tooltip("Cuánto se recarga por segundo")]
    [SerializeField] private float regenPerSecond = 15f;
    [Tooltip("Espera después de gastar, antes de recargar")]
    [SerializeField] private float regenDelay = 1f;

    private float current;
    private float delayTimer;

    // Para la barra: 0 = vacía, 1 = llena
    public float Percent => current / maxStamina;

    private void Awake() => current = maxStamina;

    private void Update()
    {
        if (delayTimer > 0f)
        {
            delayTimer -= Time.deltaTime;
            return;
        }
        current = Mathf.Min(current + regenPerSecond * Time.deltaTime, maxStamina);
    }

    /// <summary>
    /// Gasta estamina. Si no alcanza, no gasta nada y devuelve false
    /// </summary>
    public bool TryUse(float amount)
    {
        if (current < amount) return false;

        current -= amount;
        delayTimer = regenDelay;
        return true;
    }
}
