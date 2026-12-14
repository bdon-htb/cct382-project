using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private bool loadingScene;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play() => LoadScene("LevelScene");
    public void Tutorial() => LoadScene("TutorialScene");

    private void LoadScene(string sceneName)
    {
        if (loadingScene) return;
        loadingScene = true;
        SceneManager.LoadScene(sceneName);
    }
}
