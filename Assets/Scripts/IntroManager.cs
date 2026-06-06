using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    public Image imagenHistoria;
    public Sprite[] imagenes;
    public CanvasGroup canvasGroup;

    public float fadeDuration = 1f;
    public float zoomDuration = 2f;
    public float maxZoomScale = 1.2f;   // Factor de zoom relativo al tamaño original

    private int indice = 0;
    private bool cambiando = false;
    private Coroutine zoomCoroutine;
    private Vector3 escalaOriginal;     // Guardamos la escala que ya tenía la imagen

    public AudioSource audioSource;
    public float soundFadeOutDuration = 1f;

    void Start()
    {
        // Guardamos la escala original
        escalaOriginal = imagenHistoria.rectTransform.localScale;

        imagenHistoria.sprite = imagenes[indice];
        canvasGroup.alpha = 1f;
        ResetScale();
        StartZoom();

        // 👇 NUEVO: Reproducir sonido de fondo en loop (si no se ha asignado, lo busca)
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    // 👇 NUEVA: Corrutina para hacer fade out del sonido y luego cargar escena
    IEnumerator FadeOutSoundAndLoadScene()
    {
        if (audioSource != null)
        {
            float volumenInicial = audioSource.volume;
            float tiempo = 0f;

            while (tiempo < soundFadeOutDuration)
            {
                tiempo += Time.deltaTime;
                float t = tiempo / soundFadeOutDuration;
                audioSource.volume = Mathf.Lerp(volumenInicial, 0f, t);
                yield return null;
            }

            audioSource.volume = 0f;
            audioSource.Stop();
        }

        // Pequeña pausa opcional para asegurar que se escuche el silencio (1 frame)
        yield return null;

        SceneManager.LoadScene("Veridico");
    }

    void Update()
    {
        if (!cambiando &&
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(CambiarImagen());
        }
    }

    void ResetScale()
    {
        imagenHistoria.rectTransform.localScale = escalaOriginal;
    }

    void StartZoom()
    {
        if (zoomCoroutine != null)
            StopCoroutine(zoomCoroutine);
        zoomCoroutine = StartCoroutine(ZoomImagen());
    }

    void StopZoom()
    {
        if (zoomCoroutine != null)
        {
            StopCoroutine(zoomCoroutine);
            zoomCoroutine = null;
        }
    }

    IEnumerator ZoomImagen()
    {
        float tiempo = 0f;
        Vector3 escalaInicial = escalaOriginal;
        Vector3 escalaFinal = escalaOriginal * maxZoomScale;  // Multiplicamos la original

        while (tiempo < zoomDuration)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / zoomDuration;
            imagenHistoria.rectTransform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, t);
            yield return null;
        }

        imagenHistoria.rectTransform.localScale = escalaFinal;
    }

    IEnumerator CambiarImagen()
    {
        cambiando = true;

        // Fade Out de la imagen actual
        while (canvasGroup.alpha > 0)
        {
            canvasGroup.alpha -= Time.deltaTime / fadeDuration;
            yield return null;
        }

        indice++;

        // 👇 NUEVO: Si no hay más imágenes, hacemos fade out del sonido y cargamos
        if (indice >= imagenes.Length)
        {
            // Iniciamos el fade out del sonido (esto cargará la escena al terminar)
            yield return StartCoroutine(FadeOutSoundAndLoadScene());
            yield break; // Salimos de la corrutina porque ya se cargará la escena
        }

        // Si hay más imágenes, cambiamos a la siguiente
        imagenHistoria.sprite = imagenes[indice];
        ResetScale();

        // Fade In
        while (canvasGroup.alpha < 1)
        {
            canvasGroup.alpha += Time.deltaTime / fadeDuration;
            yield return null;
        }

        // Reiniciamos el zoom para la nueva imagen
        StartZoom();

        cambiando = false;
    }
}