using UnityEngine;
using TMPro;

public class ReportTextUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text reportText;

    public void Initialize(string content)
    {
        reportText.text = content;
    }
}
