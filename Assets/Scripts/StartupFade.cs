using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class StartupFade : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float fadeSeconds = 1.25f;

    private CanvasGroup overlay;
    private Coroutine startupRoutine;

    private void Awake()
    {
        overlay = GetComponent<CanvasGroup>();
        overlay.alpha = 1f;
        overlay.blocksRaycasts = true;
    }

    private void Start()
    {
        startupRoutine = StartCoroutine(RevealTitle());
    }

    private IEnumerator RevealTitle()
    {
        yield return FadeTo(0f);
        overlay.blocksRaycasts = false;
        startupRoutine = null;
    }

    public IEnumerator FadeToBlack()
    {
        if (startupRoutine != null)
        {
            StopCoroutine(startupRoutine);
            startupRoutine = null;
        }

        overlay.blocksRaycasts = true;
        yield return FadeTo(1f);
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = overlay.alpha;
        float duration = Mathf.Max(0.01f, fadeSeconds);

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            overlay.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
            yield return null;
        }

        overlay.alpha = targetAlpha;
    }
}