using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoginUIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup loginPanel;
    [SerializeField] private CanvasGroup registrationRedirect;
    [SerializeField] private CanvasGroup registerPanel;
    [SerializeField] private CanvasGroup loginRedirect;
    [SerializeField] private CanvasGroup popUpDialog;

    [Header("Login")]
    [SerializeField] private TMP_InputField loginUsernameInput;
    [SerializeField] private TMP_InputField loginPasswordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerRedirectButton;

    [Header("Register")]
    [SerializeField] private TMP_InputField registerUsernameInput;
    [SerializeField] private TMP_InputField registerPasswordInput;
    [SerializeField] private TMP_InputField confirmPasswordInput;
    [SerializeField] private Toggle termsToggle;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button loginRedirectButton;

    [Header("Popup")]
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private float popupDuration = 3f;

    private const int MinimumPasswordLength = 8;

    private UserDatabase userDatabase;
    private bool databaseReady;

    private void Start()
    {
        ShowLogin();
        HidePopup();

        UpdateRegisterButtonState();
    }

    private void OnEnable()
    {
        registerRedirectButton.onClick.AddListener(ShowRegister);
        loginRedirectButton.onClick.AddListener(ShowLogin);

        loginButton.onClick.AddListener(TryLogin);
        continueButton.onClick.AddListener(TryRegister);

        registerUsernameInput.onValueChanged.AddListener(OnRegisterInputChanged);
        registerPasswordInput.onValueChanged.AddListener(OnRegisterInputChanged);
        confirmPasswordInput.onValueChanged.AddListener(OnRegisterInputChanged);
        termsToggle.onValueChanged.AddListener(OnTermsChanged);
    }

    private void OnDisable()
    {
        registerRedirectButton.onClick.RemoveListener(ShowRegister);
        loginRedirectButton.onClick.RemoveListener(ShowLogin);

        loginButton.onClick.RemoveListener(TryLogin);
        continueButton.onClick.RemoveListener(TryRegister);

        registerUsernameInput.onValueChanged.RemoveListener(OnRegisterInputChanged);
        registerPasswordInput.onValueChanged.RemoveListener(OnRegisterInputChanged);
        confirmPasswordInput.onValueChanged.RemoveListener(OnRegisterInputChanged);
        termsToggle.onValueChanged.RemoveListener(OnTermsChanged);

        CancelInvoke(nameof(HidePopup));
    }

    private void Awake()
    {
        IPathsManager pathsManager = new PathsManagerNonStatic();
        PasswordHasher passwordHasher = new PasswordHasher();

        userDatabase = new UserDatabase(pathsManager, passwordHasher);

        databaseReady = userDatabase.Initialize();
    }

    #region Panel Management

    private void ShowLogin()
    {
        SetPanel(loginPanel, true);
        SetPanel(registrationRedirect, true);

        SetPanel(registerPanel, false);
        SetPanel(loginRedirect, false);
    }

    private void ShowRegister()
    {
        SetPanel(loginPanel, false);
        SetPanel(registrationRedirect, false);

        SetPanel(registerPanel, true);
        SetPanel(loginRedirect, true);

        UpdateRegisterButtonState();
    }

    /// <summary>
    /// Auxiliar function to manage panel visibility
    /// </summary>
    /// <param name="panel"></param>
    /// <param name="visible"></param>
    private void SetPanel(CanvasGroup panel, bool visible)
    {
        panel.alpha = visible ? 1f : 0f;
        panel.interactable = visible;
        panel.blocksRaycasts = visible;
    }

    #endregion


    #region Login

    private void TryLogin()
    {
        if (!databaseReady)
        {
            ShowPopup("Database is not available.");
        }
        else
        {
            string username = loginUsernameInput.text.Trim();
            string password = loginPasswordInput.text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                ShowPopup("Please enter your username and password.");
            }
            else
            {
                int userId;

                LoginResult result = userDatabase.AuthenticateUser(
                    username,
                    password,
                    out userId
                );

                if (result == LoginResult.Success)
                {
                    //ShowPopup("Login successful!");

                    UserSession.StartSession(userId, username); // Stores user session data

                    SceneManager.LoadScene("AD_Logged"); // Loads the scene
                }
                else if (result == LoginResult.UserNotFound)
                {
                    ShowPopup("User does not exist.");
                }
                else if (result == LoginResult.IncorrectPassword)
                {
                    ShowPopup("Incorrect password.");
                }
                else if (result == LoginResult.InvalidData)
                {
                    ShowPopup("Please enter valid credentials.");
                }
                else
                {
                    ShowPopup("A database error occurred.");
                }
            }
        }
    }

    #endregion


    #region Register

    private void OnRegisterInputChanged(string _) // Callbacks el guón bajo indica que el parámetro no se utiliza intencionadamente.
    {
        UpdateRegisterButtonState();
    }

    private void OnTermsChanged(bool _) // Callbacks
    {
        UpdateRegisterButtonState();
    }

    private void UpdateRegisterButtonState()
    {
        bool fieldsFilled =
            !string.IsNullOrWhiteSpace(registerUsernameInput.text) &&
            !string.IsNullOrEmpty(registerPasswordInput.text) &&
            !string.IsNullOrEmpty(confirmPasswordInput.text);

        bool termsAccepted = termsToggle.isOn;

        continueButton.interactable = fieldsFilled && termsAccepted;
    }


    private void TryRegister()
    {
        if (!databaseReady)
        {
            ShowPopup("Database is not available.");
        }
        else
        {
            string username = registerUsernameInput.text.Trim();
            string password = registerPasswordInput.text;
            string confirmPassword = confirmPasswordInput.text;

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowPopup("Please enter a username.");
            }
            else if (password.Length < MinimumPasswordLength)
            {
                ShowPopup("Password must contain at least 8 characters.");
            }
            else if (password != confirmPassword)
            {
                ShowPopup("Passwords do not match.");
            }
            else if (!termsToggle.isOn)
            {
                ShowPopup("You must accept the terms to continue.");
            }
            else
            {
                RegisterResult result = userDatabase.RegisterUser(
                    username,
                    password
                );

                if (result == RegisterResult.Success)
                {
                    ShowPopup("Registration successful!");

                    ClearRegisterFields();
                    ShowLogin();
                }
                else if (result == RegisterResult.UsernameAlreadyExists)
                {
                    ShowPopup("This username is already registered.");
                }
                else if (result == RegisterResult.InvalidData)
                {
                    ShowPopup("Please check your registration details.");
                }
                else
                {
                    ShowPopup("Could not create the account. Please try again.");
                }
            }
        }
    }

    private void ClearRegisterFields()
    {
        registerUsernameInput.text = "";
        registerPasswordInput.text = "";
        confirmPasswordInput.text = "";
        termsToggle.isOn = false;

        UpdateRegisterButtonState();
    }

    #endregion

    #region Popup

    private void ShowPopup(string message)
    {
        popupText.text = message;

        SetPanel(popUpDialog, true);

        CancelInvoke(nameof(HidePopup));
        Invoke(nameof(HidePopup), popupDuration);
    }

    private void HidePopup()
    {
        SetPanel(popUpDialog, false);
    }

    #endregion
}
