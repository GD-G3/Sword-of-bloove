using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Muestra la vida del jugador con corazones que se van rompiendo
/// </summary>
public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image[] hearts;
    [Tooltip("Del corazón vacío al lleno")]
    [SerializeField] private Sprite[] states;

    private void LateUpdate()
    {
        int steps = states.Length - 1;
        int total = Mathf.CeilToInt(health.CurrentHealth / health.MaxHealth * hearts.Length * steps);

        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = states[Mathf.Clamp(total - i * steps, 0, steps)];
    }
}
