using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class StartupFade : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float fadeSeconds = 1.25f;

    private IEnumerator Start()
    {
        CanvasGroup overlay = GetComponent<CanvasGroup>();
        overlay.alpha = 1f;
        overlay.blocksRaycasts = false;

        float duration = Mathf.Max(0.01f, fadeSeconds);

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            overlay.alpha = 1f - progress;
            yield return null;
        }

        overlay.alpha = 0f;
    }
}