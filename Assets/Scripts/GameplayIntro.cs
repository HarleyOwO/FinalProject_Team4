using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(CanvasGroup))]
public class GameplayIntro : MonoBehaviour
{
    [SerializeField] private GameObject instructions;
    [SerializeField] private Behaviour[] gameplayControls;
    [SerializeField, Min(0.01f)] private float fadeSeconds = 1f;

    private readonly List<Behaviour> pausedControls = new List<Behaviour>();
    private CanvasGroup overlay;
    private bool isDismissing;

    private void Start()
    {
        overlay = GetComponent<CanvasGroup>();
        overlay.alpha = 1f;
        overlay.blocksRaycasts = true;
        overlay.interactable = true;

        Time.timeScale = 0f;

        foreach (Behaviour control in gameplayControls)
        {
            if (control == null || !control.enabled)
                continue;

            control.enabled = false;
            pausedControls.Add(control);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void BeginGameplay()
    {
        if (isDismissing)
            return;

        isDismissing = true;
        overlay.interactable = false;
        instructions.SetActive(false);
        StartCoroutine(RevealMuseum());
    }

    private IEnumerator RevealMuseum()
    {
        float duration = Mathf.Max(0.01f, fadeSeconds);

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            overlay.alpha = 1f - progress;
            yield return null;
        }

        foreach (Behaviour control in pausedControls)
            control.enabled = true;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        gameObject.SetActive(false);
    }
}