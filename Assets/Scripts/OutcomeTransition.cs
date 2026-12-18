using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup), typeof(Image))]
public class OutcomeTransition : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string winningScene;
    [SerializeField] private string losingScene;

    [Header("Timing")]
    [SerializeField, Min(0f)] private float winHoldSeconds = 2f;
    [SerializeField, Min(0f)] private float loseHoldSeconds = 1.5f;
    [SerializeField, Min(0.01f)] private float fadeSeconds = 1f;

    [Header("Gameplay Controls")]
    [SerializeField] private Behaviour[] gameplayControls;

    [Header("Lose Alarm")]
    [SerializeField] private AudioSource alarmSource;
    [SerializeField] private AudioClip alarmClip;

    private CanvasGroup overlay;
    private bool transitioning;

    private void Awake()
    {
        overlay = GetComponent<CanvasGroup>();
        overlay.alpha = 0f;
        overlay.blocksRaycasts = false;
    }

    public void PlayWin()
    {
        BeginTransition(winningScene, winHoldSeconds, false);
    }

    public void PlayLoss()
    {
        BeginTransition(losingScene, 0f, true);
    }

    private void BeginTransition(string sceneName, float holdSeconds, bool playAlarm)
    {
        if (transitioning)
            return;

        if (string.IsNullOrWhiteSpace(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"Assign an outcome scene from the active Build Profile. Scene: '{sceneName}'",
                this);
            return;
        }

        transitioning = true;
        GetComponent<Image>().color = Color.black;
        overlay.alpha = 0f;
        overlay.blocksRaycasts = true;
        Time.timeScale = 0f;

        foreach (Behaviour control in gameplayControls)
        {
            if (control != null)
                control.enabled = false;
        }

        if (playAlarm && alarmSource != null && alarmClip != null)
            alarmSource.PlayOneShot(alarmClip);

        StartCoroutine(FadeAndLoad(sceneName, holdSeconds));
    }

    private IEnumerator FadeAndLoad(string sceneName, float holdSeconds)
    {
        if (holdSeconds > 0f)
            yield return new WaitForSecondsRealtime(holdSeconds);

        float duration = Mathf.Max(0.01f, fadeSeconds);

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            overlay.alpha = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            yield return null;
        }

        overlay.alpha = 1f;
        yield return null;

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}