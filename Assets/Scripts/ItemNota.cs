using UnityEngine;

public class ItemNota : Item
{
    [TextArea] public string mensajeNota = "Mensaje por defecto";
    public GameObject puertaBloqueo;
    public MensajeUI mensajeUI;
    public SombraController sombraAlRecoger;   // <--- AÑADIDO

    public static bool NotaRecogida { get; internal set; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            PickUp();
    }

    public override void PickUp()
    {
        base.PickUp();
        MostrarMensajeNota();

        if (puertaBloqueo != null)
            Destroy(puertaBloqueo);

        // Detener brillo (si el objeto no se destruye)
        PickupGlow glow = GetComponent<PickupGlow>();
        if (glow != null)
        {
            glow.StopGlow();
            Destroy(glow);
        }

        // Activar sombra si está asignada
        if (sombraAlRecoger != null)
            sombraAlRecoger.Appear();

        if (GameManager.Instance != null)
            GameManager.Instance.notaRecogida = true;
    }

    private void MostrarMensajeNota()
    {
        if (mensajeUI != null)
            mensajeUI.MostrarTexto(mensajeNota, 4f);
        else
            Debug.Log("Nota: " + mensajeNota);
    }
}