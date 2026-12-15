using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PopupUI : Singleton<PopupUI>
{
    [Header("UI References")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button closeButton;
    [SerializeField] private Transform contentContainer;
    [SerializeField] private CanvasGroup canvasGroup;

    public Transform ContentContainer => contentContainer;

    protected override void Awake()
    {
        base.Awake();

        closeButton.onClick.AddListener(Close);

        Close();
    }

    private void OnDestroy()
    {
        closeButton.onClick.RemoveListener(Close);
    }

    public void Open(string title)
    {
        titleText.text = title;

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Close()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        ClearContent();
    }

    public void ClearContent()
    {
        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }
    }
}
