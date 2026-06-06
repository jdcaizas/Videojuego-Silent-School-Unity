using UnityEngine;
using TMPro;
using System.Collections;

public class MensajeUI : MonoBehaviour
{
    public static MensajeUI Instance;

    public TMP_Text textoMensaje;
    public float duracion = 3f;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (textoMensaje != null)
            textoMensaje.gameObject.SetActive(false);
    }

    public void MostrarTexto(string mensaje, float tiempo = -1)
    {
        if (textoMensaje == null) return;

        // Traer este elemento al frente (último hijo del canvas)
        transform.SetAsLastSibling();

        StopAllCoroutines();
        textoMensaje.text = mensaje;
        textoMensaje.gameObject.SetActive(true);

        float duracionFinal = tiempo > 0 ? tiempo : duracion;
        StartCoroutine(OcultarTexto(duracionFinal));
    }

    IEnumerator OcultarTexto(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        if (textoMensaje != null)
            textoMensaje.gameObject.SetActive(false);
    }
}