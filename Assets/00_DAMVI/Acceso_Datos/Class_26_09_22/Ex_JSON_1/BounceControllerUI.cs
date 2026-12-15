using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Connects the inputs done on UI with the corresponding SaveSystems functions.
public class BounceControllerUI : MonoBehaviour
{
    [Header("Controller & System")]
    [SerializeField] BounceController bounceController;
    [SerializeField] SaveSystemJSON saveSystemJSON;
    [SerializeField] SaveSystemXML saveSystemXML;
    [SerializeField] SaveSystemCSV saveSystemCSV;
    [SerializeField] SaveSystemBinary saveSystemBinary;

    [Header("Buttons")]
    [SerializeField] Button start;
    [SerializeField] Button stop;
    [SerializeField] Button save_JSON;
    [SerializeField] Button load_JSON;
    [SerializeField] Button save_XML;
    [SerializeField] Button load_XML;
    [SerializeField] Button save_CSV;
    [SerializeField] Button load_CSV;
    [SerializeField] Button save_Binary;
    [SerializeField] Button load_Binary;
    [SerializeField] TMPro.TextMeshProUGUI scoreText;




    private void OnEnable()
    {
        UpdateUI();

        bounceController.onBouncedOffGround.AddListener(UpdateUI);
        // JSON listeners
        if (save_JSON != null) save_JSON.onClick.AddListener(saveSystemJSON.Save);
        if (load_JSON != null) load_JSON.onClick.AddListener(saveSystemJSON.Load);
        // XML listeners
        if (save_XML != null) save_XML.onClick.AddListener(saveSystemXML.SaveManual); // SaveAutomatic
        if (load_XML != null) load_XML.onClick.AddListener(saveSystemXML.LoadManual); // LoadAutomatic
        // CSV listeners
        if (save_CSV != null) save_CSV.onClick.AddListener(saveSystemCSV.Save);
        if (load_CSV != null) load_CSV.onClick.AddListener(saveSystemCSV.Load);
        // Binary listeners
        if (save_Binary != null) save_Binary.onClick.AddListener(saveSystemBinary.Save);
        if (load_Binary != null) load_Binary.onClick.AddListener(saveSystemBinary.Load);
    }
    private void OnDisable()
    {
        bounceController.onBouncedOffGround.RemoveListener(UpdateUI);
        // JSON listeners
        if (save_JSON != null) save_JSON.onClick.RemoveListener(saveSystemJSON.Save);
        if (load_JSON != null) load_JSON.onClick.RemoveListener(saveSystemJSON.Load);
        // XML listeners
        if (save_XML != null) save_XML.onClick.RemoveListener(saveSystemXML.SaveManual);
        if (load_XML != null) load_XML.onClick.RemoveListener(saveSystemXML.LoadManual);
        // CSV listeners
        if (save_CSV != null) save_CSV.onClick.RemoveListener(saveSystemCSV.Save);
        if (load_CSV != null) load_CSV.onClick.RemoveListener(saveSystemCSV.Load);
        // Binary listeners
        if (save_Binary != null) save_Binary.onClick.RemoveListener(saveSystemBinary.Save);
        if (load_Binary != null) load_Binary.onClick.RemoveListener(saveSystemBinary.Load);
    }




    // Updates the UI text score
    void UpdateUI()
    { 
        scoreText.text = bounceController.GetBounces().ToString();
    }




    // Start and Stop Buttons "Connected from Unity UI, not from code"
    public void onButtonStartPressed()
    {
        bounceController.TurnOnGravity();
    }
    public void onButtonStopPressed()
    {
        bounceController.TurnOffGravity();
    }
}
