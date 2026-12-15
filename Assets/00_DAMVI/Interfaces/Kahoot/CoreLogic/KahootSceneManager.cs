
using UnityEngine.SceneManagement;

public class KahootSceneManager : Singleton<KahootSceneManager>
{

    // Scene names
    public enum KahootScene
    {
        Kahoot_Main,
        Kahoot_InGame
    }

    protected override void Awake()
    {
        base.Awake();
    }

    // Basic methods
    public void LoadScene(KahootScene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }

    public void ReloadCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Fast access methods
    public void LoadMainMenu()
    {
        LoadScene(KahootScene.Kahoot_Main);
    }
    public void LoadInGameMenu()
    {
        LoadScene(KahootScene.Kahoot_InGame);
    }
}
