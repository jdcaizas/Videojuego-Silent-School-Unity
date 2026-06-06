using UnityEngine;
using System.Collections;

public class SombraController : MonoBehaviour
{
    public float appearDuration = 1f;   // Tiempo de fade in
    public float disappearDuration = 0.5f;
    public float waitBeforeDisappear = 2f; // Tiempo visible antes de esfumarse (opcional)
    public bool destroyAfterDisappear = true;
    public string soundOnAppear = "Exclamacion";   // nombre del sonido en tu SoundEffectLibrary

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        }
    }

    public void Appear()
    {
        if (!string.IsNullOrEmpty(soundOnAppear))
            SoundEffectManager.Play(soundOnAppear);

        StopAllCoroutines();
        StartCoroutine(FadeIn());
    }

    public void Disappear()
    {
        StopAllCoroutines();
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeIn()
    {
        float timer = 0f;
        Color c = sr.color;
        while (timer < appearDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, originalColor.a, timer / appearDuration);
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }
        sr.color = originalColor;

        if (waitBeforeDisappear > 0)
        {
            yield return new WaitForSeconds(waitBeforeDisappear);
            Disappear();
        }
    }

    IEnumerator FadeOut()
    {
        float timer = 0f;
        Color c = sr.color;
        while (timer < disappearDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(originalColor.a, 0f, timer / disappearDuration);
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }
        sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        if (destroyAfterDisappear) Destroy(gameObject, 0.1f);
    }
}