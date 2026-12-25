using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Fire", menuName = "Abilities/Fire")]
public class FireAbility : Ability
{
    public float damage = 10f;
    public float radius = 2.5f;
    [Tooltip("Espera hasta el cuadro 6 de la animación, cuando explota")]
    public float hitDelay = 0.45f;
    public LayerMask targetLayers;

    public override void Activate(GameObject caster, Transform firePoint)
    {
        caster.GetComponent<AbilityCaster>().StartCoroutine(Explode(caster));
    }

    // Explosión en un área alrededor del personaje
    private IEnumerator Explode(GameObject caster)
    {
        yield return new WaitForSeconds(hitDelay);
        if (caster.TryGetComponent(out Health health) && health.IsDead) yield break;

        Vector2 center = caster.transform.position;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius, targetLayers))
        {
            if (hit.TryGetComponent(out IDamageable target))
                target.TakeDamage(damage);
        }
    }
}
