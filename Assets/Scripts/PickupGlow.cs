using UnityEngine;
using UnityEngine.UI;

public class PickupGlow : MonoBehaviour
{
    public float speed = 2f;
    public float minAlpha = 0.4f;
    public float maxAlpha = 1f;

    private SpriteRenderer sr;
    private Image img;
    private Color originalColorSR;
    private Color originalColorImg;
    private bool isGlowing = true;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        img = GetComponent<Image>();

        if (sr != null) originalColorSR = sr.color;
        if (img != null) originalColorImg = img.color;
    }

    void Update()
    {
        if (!isGlowing) return;

        float alpha = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        alpha = Mathf.Lerp(minAlpha, maxAlpha, alpha);

        if (sr != null)
            sr.color = new Color(originalColorSR.r, originalColorSR.g, originalColorSR.b, alpha);
        if (img != null)
            img.color = new Color(originalColorImg.r, originalColorImg.g, originalColorImg.b, alpha);
    }

    public void StopGlow()
    {
        isGlowing = false;
        // Restaurar colores originales (sin transparencia)
        if (sr != null) sr.color = originalColorSR;
        if (img != null) img.color = originalColorImg;
        // Opcional: desactivar el componente (comenta la línea siguiente si no quieres)
        // enabled = false;
    }
}