using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    public bool isCollected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player"))
            return;

        if (gameManager != null && gameManager.RoundEnded)
            return;

        isCollected = true;

        if (gameManager != null)
            gameManager.AddToCollectibleCount();

        Debug.Log($"Collect: {gameObject.name}");
            Destroy(gameObject);
    }
}