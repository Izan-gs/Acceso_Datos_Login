using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Manages the logged-in scene UI and logout functionality.
/// </summary>
public class LoggedUIManager : MonoBehaviour
{
    [Header("User Information")]
    [SerializeField] private TMP_Text welcomeText;

    [Header("Navigation")]
    [SerializeField] private Button logoutButton;

    private const string LoginSceneName = "AD_Login";

    private void OnEnable()
    {
        logoutButton.onClick.AddListener(Logout);
    }

    private void OnDisable()
    {
        logoutButton.onClick.RemoveListener(Logout);
    }

    private void Start()
    {
        if (UserSession.HasActiveSession)
        {
            welcomeText.text = $"Welcome, {UserSession.Username}!";
        }
        else
        {
            // Prevent access to Logged without authentication.
            SceneManager.LoadScene(LoginSceneName);
        }
    }

    private void Logout()
    {
        UserSession.EndSession();

        SceneManager.LoadScene(LoginSceneName);
    }
}
