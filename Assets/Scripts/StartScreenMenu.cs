using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartScreenMenu : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName;
    [SerializeField] private StartupFade startupFade;

    private bool isLoading;

    public void PlayGame()
    {
        if (isLoading)
            return;

        isLoading = true;
        StartCoroutine(LoadMuseum());
    }

    private IEnumerator LoadMuseum()
    {
        if (startupFade != null)
            yield return startupFade.FadeToBlack();

        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}