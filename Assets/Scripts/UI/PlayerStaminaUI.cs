using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Barra de estamina del jugador
/// </summary>
public class PlayerStaminaUI : MonoBehaviour
{
    [SerializeField] private PlayerStamina stamina;
    [SerializeField] private Image fill;

    private void LateUpdate() => fill.fillAmount = stamina.Percent;
}
