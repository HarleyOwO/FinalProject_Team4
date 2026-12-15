using UnityEngine;

[RequireComponent(typeof(Light))]
public class Flashlight : MonoBehaviour
{
    [SerializeField] private Color normalColor = new Color(1f, 0.95f, 0.85f);
    [SerializeField] private Color uvColor = new Color(0.55f, 0.25f, 1f);

    private Light beam;
    private bool uvMode;

    public bool IsUvActive => uvMode && beam != null && beam.isActiveAndEnabled;

    private void Awake()
    {
        beam = GetComponent<Light>();
        beam.color = normalColor;
        beam.enabled = true;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
            beam.enabled = !beam.enabled;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            uvMode = !uvMode;
            beam.color = uvMode ? uvColor : normalColor;
        }
    }
}