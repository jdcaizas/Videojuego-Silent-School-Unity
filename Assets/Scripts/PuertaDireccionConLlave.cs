using UnityEngine;

public class PuertaDireccionConLlave : MonoBehaviour
{
    public AudioClip sonidoNegacion;   // Arrastra el mismo sonido de "no" en el Inspector

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("GameManager.Instance es NULL.");
                return;
            }

            // Comprobar si tiene la llave
            if (!GameManager.Instance.Llave)
            {
                // No tiene llave: mostrar mensaje y sonido
                MensajeUI.Instance?.MostrarTexto("La puerta está cerrada con llave. Necesitas encontrar una llave para poder abrirla.", 2f);
                if (sonidoNegacion != null)
                    AudioSource.PlayClipAtPoint(sonidoNegacion, Camera.main.transform.position);
                // Nota: el jugador NO puede pasar porque el collider bloquea físicamente
            }
            else
            {
                // Tiene la llave: destruir el bloqueo de la puerta
                Debug.Log("Llave encontrada. Puerta abierta.");
                Destroy(gameObject);   // Elimina este objeto bloqueador, dejando paso libre

                // Opcional: reproducir sonido de puerta abriéndose
                // SoundEffectManager.Play("PuertaAbierta");
            }
        }
    }
}