using TMPro;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public TMP_Text interactText;

    [SerializeField] private Collider skeletonTarget;
    [SerializeField] private GameManager gameManager;

    private Collectible highlightedBone;

    private void Update()
    {
        bool roundActive = gameManager != null && !gameManager.RoundEnded;
        Collider target = roundActive ? FindTarget() : null;
        Collectible bone = target != null
            ? target.GetComponentInParent<Collectible>()
            : null;

        if (bone != null && !bone.CanCollect)
            bone = null;

        SetHighlightedBone(bone);

        bool lookingAtSkeleton = target != null && target == skeletonTarget;

        if (interactText != null)
        {
            interactText.text = bone != null ? "E - Pick up bone"
                : lookingAtSkeleton ? "E - Return bones" : "";
        }

        if (!Input.GetKeyDown(KeyCode.E))
            return;

        if (bone != null)
            bone.Collect();
        else if (lookingAtSkeleton)
            gameManager.ReturnCarriedBones();
    }

    private void OnDisable()
    {
        SetHighlightedBone(null);

        if (interactText != null)
            interactText.text = "";
    }

    private Collider FindTarget()
    {
        Collider closest = null;
        float closestDistance = float.PositiveInfinity;

        RaycastHit[] hits = Physics.RaycastAll(
            transform.position, transform.forward, interactDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

        foreach (RaycastHit hit in hits)
        {
            Collider collider = hit.collider;
            if (collider.isTrigger && collider != skeletonTarget &&
                collider.GetComponentInParent<Collectible>() == null)
                continue;

            if (hit.distance < closestDistance)
            {
                closest = collider;
                closestDistance = hit.distance;
            }
        }

        return closest;
    }

    private void SetHighlightedBone(Collectible bone)
    {
        if (highlightedBone == bone)
            return;

        if (highlightedBone != null)
            highlightedBone.SetHighlighted(false);

        highlightedBone = bone;

        if (highlightedBone != null)
            highlightedBone.SetHighlighted(true);
    }
}