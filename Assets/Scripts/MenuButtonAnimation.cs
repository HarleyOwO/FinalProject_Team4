using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuButtonAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform visual;
    [SerializeField] private UnityEvent afterClick = new UnityEvent();

    private Button button;
    private Vector3 restingScale;
    private Coroutine animationRoutine;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (visual == null)
            visual = (RectTransform)transform;

        restingScale = visual.localScale;
    }

    private void OnEnable()
    {
        button.onClick.AddListener(AnimateClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(AnimateClick);

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = null;
        visual.localScale = restingScale;
    }

    private void AnimateClick()
    {
        if (animationRoutine == null)
            animationRoutine = StartCoroutine(PlayClick());
    }

    private IEnumerator PlayClick()
    {
        yield return ScaleTo(restingScale * 0.92f, 0.06f);
        yield return ScaleTo(restingScale * 1.04f, 0.08f);
        yield return ScaleTo(restingScale, 0.07f);

        animationRoutine = null;
        afterClick.Invoke();
    }

    private IEnumerator ScaleTo(Vector3 target, float duration)
    {
        Vector3 start = visual.localScale;

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            visual.localScale = Vector3.Lerp(start, target, progress);
            yield return null;
        }

        visual.localScale = target;
    }
}