using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Button_UI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button loadButton;

    private Menu_Data_Exercise _data;
    private Menu_Scene_Loader _loader;

    // When button inits, we "inject" the dependencies
    public void Configure(Menu_Data_Exercise data, Menu_Scene_Loader loader)
    {
        _data = data;
        _loader = loader;

        textName.text = _data.VisualName;
        if (iconImage != null && _data.Icon != null)
        {
            iconImage.sprite = _data.Icon;
        }

        loadButton.onClick.RemoveAllListeners();
        loadButton.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        _loader.LoadScene(_data.UnitySceneName);
    }
}
