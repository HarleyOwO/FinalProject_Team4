using TMPro;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public TMP_Text interactText;

    [SerializeField] private Collider skeletonTarget;
    [SerializeField] private GameManager gameManager;

    private void Update()
    {
        bool lookingAtSkeleton = skeletonTarget != null &&
            Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
                interactDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            hit.collider == skeletonTarget;

        if (interactText != null)
            interactText.text = lookingAtSkeleton ? "E - Return bones" : "";

        if (lookingAtSkeleton && gameManager != null && Input.GetKeyDown(KeyCode.E))
            gameManager.ReturnCarriedBones();
    }
}