using System.Collections;
using UnityEngine;

public class BarkScare : MonoBehaviour
{
    [SerializeField] private GameObject cutout;
    [SerializeField] private AudioSource barkSource;
    [SerializeField] private AudioClip bark;
    [SerializeField, Min(0.1f)] private float visibleSeconds = 0.6f;

    private bool hasTriggered;

    private void Awake()
    {
        if (cutout != null)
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
        cutout.SetActive(true);

        if (barkSource != null && bark != null)
            barkSource.PlayOneShot(bark);

        yield return new WaitForSeconds(visibleSeconds);
        cutout.SetActive(false);
    }
}