using System.Collections;
using UnityEngine;

public class BarkScare : MonoBehaviour
{
    [SerializeField] private GameObject cutout;
    [SerializeField] private AudioSource barkSource;
    [SerializeField] private AudioClip bark;

    [SerializeField, Min(0.1f)] private float visibleSeconds = 0.6f;
    [SerializeField] private Transform hiddenPoint;

    [SerializeField, Min(0.05f)] private float dashSeconds = 0.2f;
    private Vector3 revealPosition;

    private bool hasTriggered;

    private void Awake()
    {
        if (cutout == null)
            return;

        revealPosition = cutout.transform.position;
        cutout.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Bark trigger entered by {other.name} (tag: {other.tag})", this);

        if (hasTriggered || cutout == null || !other.CompareTag("Player"))
            return;

        hasTriggered = true;
        StartCoroutine(PlayScare());
    }

    private IEnumerator PlayScare()
    {
        Vector3 start = hiddenPoint != null ? hiddenPoint.position : revealPosition;

        cutout.transform.position = start;
        cutout.SetActive(true);

        if (barkSource != null && bark != null)
            barkSource.PlayOneShot(bark);

        float duration = Mathf.Max(0.05f, dashSeconds);

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            float progress = elapsed / duration;
            float eased = 1f - (1f - progress) * (1f - progress);
            cutout.transform.position = Vector3.Lerp(start, revealPosition, eased);
            yield return null;
        }

        cutout.transform.position = revealPosition;
        yield return new WaitForSeconds(visibleSeconds);
        cutout.SetActive(false);
    }
}