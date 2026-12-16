using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject outlineVisual;
    public bool isCollected = false;

    public bool CanCollect =>
        !isCollected && gameManager != null && !gameManager.RoundEnded;

    private void Awake()
    {
        SetHighlighted(false);
    }

    public void SetHighlighted(bool highlighted)
    {
        if (outlineVisual != null)
            outlineVisual.SetActive(highlighted);
    }

    public void Collect()
    {
        if (!CanCollect)
            return;

        isCollected = true;
        gameManager.AddToCollectibleCount();
        Destroy(gameObject);
    }
}