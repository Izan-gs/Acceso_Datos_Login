using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardManager : MonoBehaviour, IPanelLifecycle
{
    [Header("UI References")]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Transform itemContent;

    [Header("Leaderboard")]
    [SerializeField] private LeaderboardEntryUI leaderboardEntryPrefab;

    [Header("Navigation")]
    [SerializeField] private SelectionControllerImproved selectionController;
    [SerializeField] private Button backButton;

    private readonly List<GameObject> spawnedItems = new List<GameObject>();




    private void OnEnable()
    {
        if (KahootEvents.Instance != null)
        {
            KahootEvents.Instance.KahootSaved += OnKahootSaved;
        }
    }

    private void OnDisable()
    {
        if (KahootEvents.Instance != null)
        {
            KahootEvents.Instance.KahootSaved -= OnKahootSaved;
        }
    }




    // Gets available Leaderboards and creates one selectable item per Leaderboard.
    public void RefreshLeaderboardList()
    {
        ClearItemList();

        List<LeaderboardInfoDTO> availableLeaderboards =
            KahootPersistance.Instance.XML.GetAvailableLeaderboards();

        foreach (LeaderboardInfoDTO leaderboard in availableLeaderboards)
        {
            GameObject newItem = Instantiate(itemPrefab, itemContent);
            spawnedItems.Add(newItem);

            SelectableItemUI itemUI =
                newItem.GetComponent<SelectableItemUI>();

            itemUI.Initialize(
                leaderboard.kahootTitle,
                leaderboard.kahootId,
                LoadLeaderboard
            );
        }
    }

    // Loads the leaderboard associated with the selected leaderboard.
    private void LoadLeaderboard(string kahootId)
    {
        LeaderboardDTO leaderboard =
            KahootPersistance.Instance.XML.LoadLeaderboard(kahootId);

        List<LeaderboardEntryDTO> sortedEntries =
            leaderboard.entries
                .OrderByDescending(entry => entry.score)
                .ThenBy(entry => entry.completionTime)
                .ToList();

        PopupUI.Instance.ClearContent();

        PopupUI.Instance.Open(leaderboard.kahootTitle);

        int position = 1;

        foreach (LeaderboardEntryDTO entry in sortedEntries)
        {
            LeaderboardEntryUI newEntry = Instantiate(
                leaderboardEntryPrefab,
                PopupUI.Instance.ContentContainer
            );

            newEntry.Initialize(position, entry);

            position++;
        }
    }

    private void OnKahootSaved()
    {
        RefreshLeaderboardList();
    }

    // Destroys the currently instantiated selectable items.
    private void ClearItemList()
    {
        foreach (GameObject item in spawnedItems)
        {
            if (item != null)
            {
                Destroy(item);
            }
        }

        spawnedItems.Clear();
    }

    // Interface implementation
    public void OnPanelOpened()
    {
        RefreshLeaderboardList();

        // Navigation
        selectionController.UpdateSelection(backButton.gameObject);
    }
    public void OnPanelClosed()
    {
        ClearItemList();
    }
}
