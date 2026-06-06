using UnityEngine;

public class ItemLlave : Item
{
    [TextArea] public string mensajeLlave = "Has encontrado la llave.";
    public GameObject puertaQueDesbloquea;   // El objeto PuertaDireccionBloqueo

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) PickUp();
    }

    public override void PickUp()
    {
        base.PickUp();  // Esto muestra la UI de recogida (ícono, sonido, etc.)
        MensajeUI.Instance?.MostrarTexto(mensajeLlave, 2f);

        if (puertaQueDesbloquea != null)
            Destroy(puertaQueDesbloquea);   // Elimina la puerta bloqueo

        // Marcar la llave como recogida (para que la puerta sepa)
        if (GameManager.Instance != null)
            GameManager.Instance.Llave = true;

        // NO destruyas la llave si debe ir al inventario. Mejor desactivarla:
        gameObject.SetActive(false);  // O simplemente no hacer nada, si el inventario ya la oculta
    }
}