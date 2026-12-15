using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// El prefab solamente sabe que debe llamar al callback y entregarle su ID; desacoplamiento.
/// 1. Usuario pulsa el Button
/// 2. SelectableItemUI.OnItemClicked()
/// 3. SelectionCallback.Invoke(itemId)
/// 4. El Manager recibe el ID y procesa el archivo
/// </summary>
public class SelectableItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button itemButton;
    [SerializeField] private TMP_Text itemText;

    private string itemId;
    private Action<string> selectionCallback;

    private void Awake()
    {
        itemButton.onClick.AddListener(OnItemClicked);
    }

    private void OnDestroy()
    {
        itemButton.onClick.RemoveListener(OnItemClicked);
    }

    public void Initialize(string displayName, string id, Action<string> callback)
    {
        itemText.text = displayName;

        itemId = id;
        selectionCallback = callback;
    }

    private void OnItemClicked()
    {
        if (selectionCallback != null)
        {
            selectionCallback.Invoke(itemId);
        }
    }
}
