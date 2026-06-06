using UnityEngine;

public class PuertaBloqueoConMensaje : MonoBehaviour
{
    public AudioClip sonidoNegacion;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colisión detectada con: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Es el jugador.");

            if (GameManager.Instance == null)
            {
                Debug.LogError("GameManager.Instance es NULL.");
                return;
            }
            Debug.Log("GameManager existe. notaRecogida = " + GameManager.Instance.notaRecogida);

            if (!GameManager.Instance.notaRecogida)
            {
                Debug.Log("No ha recogido la nota. Mostrando mensaje y sonido.");

                MensajeUI.Instance?.MostrarTexto("Necesitas encontrar algo importante antes para poder salir del aula.", 2f);

                if (sonidoNegacion == null)
                    Debug.LogError("sonidoNegacion es NULL. Asigna un clip en el Inspector.");
                else
                {
                    Debug.Log("Reproduciendo sonido...");
                    AudioSource.PlayClipAtPoint(sonidoNegacion, Camera.main.transform.position);
                }
            }
            else
            {
                Debug.Log("Sí ha recogido la nota. No se muestra mensaje.");
            }
        }
        else
        {
            Debug.Log("No es el jugador, se ignora.");
        }
    }
}