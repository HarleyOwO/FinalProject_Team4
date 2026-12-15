using System.Collections;
using UnityEngine;

public class CornerPeek : MonoBehaviour
{
    [SerializeField] private Transform cutoutPivot;
    [SerializeField] private Transform hiddenPoint;
    [SerializeField] private Transform peekPoint;

    [SerializeField, Min(0.1f)] private float delay = 4f;
    [SerializeField, Min(0.05f)] private float slideSeconds = 0.25f;
    [SerializeField, Min(0f)] private float holdSeconds = 0.8f;

    private void OnEnable()
    {
        if (cutoutPivot == null || hiddenPoint == null || peekPoint == null)
            return;

        cutoutPivot.position = hiddenPoint.position;
        StartCoroutine(PeekLoop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (cutoutPivot != null && hiddenPoint != null)
            cutoutPivot.position = hiddenPoint.position;
    }

    private IEnumerator PeekLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            yield return Slide(hiddenPoint.position, peekPoint.position);
            yield return new WaitForSeconds(holdSeconds);
            yield return Slide(peekPoint.position, hiddenPoint.position);
        }
    }

    private IEnumerator Slide(Vector3 from, Vector3 to)
    {
        for (float elapsed = 0f; elapsed < slideSeconds; elapsed += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / slideSeconds);
            cutoutPivot.position = Vector3.Lerp(from, to, progress);
            yield return null;
        }

        cutoutPivot.position = to;
    }
}