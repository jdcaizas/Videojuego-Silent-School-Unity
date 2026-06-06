using UnityEngine;
using UnityEngine.InputSystem;

public class InteractableObject : MonoBehaviour
{
    public GameObject contenedorUI;
    public string mensajePrompt = "Revisar escritorio";
    private bool playerNear = false;

    void Update()
    {
        if (playerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Tecla E detectada con nuevo Input System");
            Interact();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            MensajeUI.Instance?.MostrarTexto($"Presiona E para {mensajePrompt}", 1.5f);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            MensajeUI.Instance?.MostrarTexto("", 0f);
        }
    }

    void Interact()
    {
        if (contenedorUI != null)
        {
            SoundEffectManager.Play("DrawerOpen");
            contenedorUI.SetActive(true);

            // Mensaje adicional al abrir el cajón
            MensajeUI.Instance?.MostrarTexto("Busca los dos objetos que te servirán", 2.5f);
        }
        else
            Debug.LogWarning("contenedorUI no asignado en el Inspector");
    }
}