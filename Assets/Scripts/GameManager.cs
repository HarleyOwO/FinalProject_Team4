using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Your Game Manager should keep track of the state of the elements in your game
// This includes things like score and win/lose conditions
public class GameManager : MonoBehaviour
{
    // UI Elements
    public Image blackScreenImage;
    public GameObject winScreen;
    public TMP_Text countText;

    //Timer & Lose Condition
    [SerializeField, Min(1f)] private float roundSeconds = 300f;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject loseScreen;
    [SerializeField] private GameObject completedDinosaur;
    [SerializeField] private OutcomeTransition outcomeTransition;

    private float timeRemaining;
    private bool hasLost;

    public bool RoundEnded => hasWon || hasLost;

    // Counts
    private int collectibleCount;
    public int winCount;

    // Game Elements
    public List<Collectible> collectibles;
    private int returnedBoneCount;
    private bool hasWon;

    // Start is called before the first frame update
    void Start()
    {
        if (blackScreenImage != null)
            blackScreenImage.color = Color.clear;

        if (countText != null)
            countText.text = "Carrying: 0";

        timeRemaining = roundSeconds;
            RefreshTimer();
    }

    private void Update()
    {
        if (RoundEnded)
            return;

        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            RefreshTimer();

        if (timeRemaining > 0f)
            return;

        hasLost = true;
            Debug.Log("Time's up! The thieves got away.");
            outcomeTransition.PlayLoss();
    }

    private void RefreshTimer()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    public void AddToCollectibleCount()
    {
        collectibleCount++;

        if (countText != null)
            countText.text = $"Carrying: {collectibleCount} | Returned: {returnedBoneCount}";

        Debug.Log($"Bones carried: {collectibleCount}");
    }

    public void ReturnCarriedBones()
    {
        if (RoundEnded || collectibleCount == 0)
            return;

        returnedBoneCount += collectibleCount;
        collectibleCount = 0;

        if (countText != null)
            countText.text = $"Carrying: 0 | Returned: {returnedBoneCount}";

        if (winCount > 0 && returnedBoneCount >= winCount)
        {
            hasWon = true;
            if (completedDinosaur != null)
                completedDinosaur.SetActive(true);
            Debug.Log("You win! All bones were returned.");

            outcomeTransition.PlayWin();
        }
    }

    private void GameOver()
    {
        Debug.Log("Game over!");
        winScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    // These three functions can be added to buttons in editor to run them

    public void ExitGame()
    {
        Debug.Log("Exit Game to Main Menu");
        StartCoroutine(SceneLoadTimer(0));
    }
    public void StartGame()
    {
        Debug.Log("Start Game");
        StartCoroutine(SceneLoadTimer(1));
    }

    public void CloseApplication()
    {
        Debug.Log("Close Application");
        Application.Quit();
    }

    // This is a Coroutine! It allows us to execute code over a period of time rather than all at once
    // This one fades the alpha of the blackScreenImage rather than having it pop in
    IEnumerator SceneLoadTimer(int scene)
    {
        float timer = 0f; // Create a float to increment up over time
        float duration = 1f; // How long should the fade last?

        while(timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float lerp = timer / duration;

            blackScreenImage.color = Color.Lerp(Color.clear, Color.black, lerp);

            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.8f);

        SceneManager.LoadScene(scene);
    }
}