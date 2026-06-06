using System.Collections;
using UnityEngine;
using UnityEngine.UI;          // Si usas UI.Text
using TMPro;                // Si usas TextMeshPro

public class RoomNameDisplay : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject roomNamePanel;      // El panel que contiene el texto
    public TMP_Text roomNameText;   // En lugar de "public Text roomNameText"      // O TMP_Text si usas TextMeshPro
    // public TMP_Text roomNameText;      // Para TextMeshPro

    [Header("Configuración de fade")]
    public float fadeDuration = 0.5f;     // Duración del fade (aparición y desaparición)
    public float displayTime = 2f;        // Tiempo que se ve el texto completo

    private CanvasGroup canvasGroup;
    private Coroutine currentCoroutine;

    void Start()
    {
        // Obtener o añadir CanvasGroup para el fade
        canvasGroup = roomNamePanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = roomNamePanel.AddComponent<CanvasGroup>();

        // Ocultar el panel al inicio
        roomNamePanel.SetActive(false);
    }

    // Este método lo llamarás desde los triggers de cada habitación
    public void ShowRoomName(string roomName)
    {
        // Si ya hay una corrutina en curso, la detenemos
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        roomNameText.text = roomName;
        roomNamePanel.SetActive(true);
        canvasGroup.alpha = 0f; // empezar invisible

        currentCoroutine = StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        // Fade In (de 0 a 1)
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        // Esperar mientras se ve el texto
        yield return new WaitForSeconds(displayTime);

        // Fade Out (de 1 a 0)
        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;

        // Ocultar el panel completamente
        roomNamePanel.SetActive(false);
        currentCoroutine = null;
    }
}