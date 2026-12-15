using UnityEngine;

public class UvPawprint : MonoBehaviour
{
    [SerializeField] private Flashlight flashlight;
    [SerializeField] private Renderer pawprintRenderer;

    private Light beam;

    private void Awake()
    {
        if (pawprintRenderer == null)
            pawprintRenderer = GetComponent<Renderer>();

        if (flashlight != null)
            beam = flashlight.GetComponent<Light>();

        if (pawprintRenderer != null)
            pawprintRenderer.enabled = false;
    }

    private void LateUpdate()
    {
        if (pawprintRenderer != null)
            pawprintRenderer.enabled = IsInUvBeam();
    }

    private bool IsInUvBeam()
    {
        if (beam == null || !flashlight.IsUvActive)
            return false;

        Vector3 center = pawprintRenderer.bounds.center;
        Vector3 offset = center - beam.transform.position;
        float distance = offset.magnitude;

        if (distance <= 0.001f || distance > beam.range)
            return false;

        if (Vector3.Angle(beam.transform.forward, offset) > beam.spotAngle * 0.5f)
            return false;

        return !Physics.Raycast(
            beam.transform.position,
            offset / distance,
            Mathf.Max(0f, distance - 0.02f),
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);
    }
}