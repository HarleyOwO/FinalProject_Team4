using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreenMenu : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName;

    public void PlayGame()
    {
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