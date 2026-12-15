using UnityEngine;
using UnityEngine.SceneManagement;

// This class loads the scene by given string
public class Menu_Scene_Loader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("El nombre de la escena está vacío.");
        }
        else
        {
            // Here we can add a loading screen of a fade out
            SceneManager.LoadScene(sceneName);
        }
    }
}
