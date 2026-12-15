using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ReportsManager : MonoBehaviour, IPanelLifecycle
{
    [Header("UI References")]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Transform itemContent;

    [Header("Report")]
    [SerializeField] private ReportTextUI reportTextPrefab;

    [Header("Navigation")]
    [SerializeField] private SelectionControllerImproved selectionController;
    [SerializeField] private Button backButton;

    private readonly List<GameObject> spawnedItems = new List<GameObject>();




    private void OnEnable()
    {
        if (KahootEvents.Instance != null)
        {
            KahootEvents.Instance.ReportCreated += OnReportCreated;
        }
    }

    private void OnDisable()
    {
        if (KahootEvents.Instance != null)
        {
            KahootEvents.Instance.ReportCreated -= OnReportCreated;
        }
    }




    // Gets the available reports and creates one selectable item per file.
    public void RefreshReportsList()
    {
        ClearItemList();

        string[] availableReports =
            KahootPersistance.Instance.TXT.GetReports();

        foreach (string reportPath in availableReports)
        {
            GameObject newItem = Instantiate(itemPrefab, itemContent);
            spawnedItems.Add(newItem);

            SelectableItemUI itemUI =
                newItem.GetComponent<SelectableItemUI>();

            string reportId = reportPath;
            string reportName = Path.GetFileName(reportPath);

            itemUI.Initialize(
                reportName,
                reportId,
                LoadReport
            );
        }
    }

    // Reads and displays the selected TXT report.
    private void LoadReport(string reportPath)
    {
        string reportContent =
            KahootPersistance.Instance.TXT.ReadReport(reportPath);

        PopupUI.Instance.ClearContent();



        ReportTextUI newReport = Instantiate(
            reportTextPrefab,
            PopupUI.Instance.ContentContainer
        );

        newReport.Initialize(reportContent);

        PopupUI.Instance.Open(Path.GetFileName(reportPath));
    }

    // Destroys the currently instantiated report items.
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

    public void OnReportCreated()
    {
        RefreshReportsList();
    }

    // Interface implementation
    public void OnPanelOpened()
    {
        RefreshReportsList();

        // Navigation
        selectionController.UpdateSelection(backButton.gameObject);
    }
    public void OnPanelClosed()
    {
        ClearItemList();
    }
}
