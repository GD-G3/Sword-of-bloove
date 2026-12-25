using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Al quedarse sin vida: muestra la muerte, apaga los controles y permite reintentar con R
/// </summary>
[RequireComponent(typeof(Health))]
public class PlayerDeath : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
        health.Died += OnDied;
    }

    private void OnDestroy() => health.Died -= OnDied;

    private void Update()
    {
        if (!health.IsDead || Keyboard.current == null || !Keyboard.current.rKey.wasPressedThisFrame) return;

#if UNITY_EDITOR
        // En el editor funciona aunque la escena no esté en la lista de Build
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
            gameObject.scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(gameObject.scene.name);
#endif
    }

    private void OnDied()
    {
        foreach (MonoBehaviour script in new MonoBehaviour[] {
            GetComponent<PlayerMovement>(), GetComponent<PlayerAttack>(), GetComponent<PlayerDefense>(),
            GetComponent<PlayerParry>(), GetComponent<AbilityCaster>() })
        {
            if (script != null) script.enabled = false;
        }

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        if (TryGetComponent(out Animator animator)) animator.Play("muerte", 0, 0f);
    }

    // Provisional, hasta tener la interfaz dibujada
    private void OnGUI()
    {
        if (!health.IsDead) return;
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = Screen.height / 16, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0f, Screen.height * 0.15f, Screen.width, Screen.height * 0.15f), "Presiona R para reintentar", style);
    }
}
