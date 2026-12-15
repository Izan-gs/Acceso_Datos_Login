using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// This class creates all the buttons for the exercises that exists
public class Menu_Controller : MonoBehaviour
{
    [Header("System Referenes")]
    [SerializeField] private Menu_Scene_Loader sceneLoader;

    [Header("UI")]
    [SerializeField] private Menu_Button_UI buttonPrefab;

    [Header("Panels")]
    [SerializeField] private Transform Panel_Interfaces;
    [SerializeField] private Transform Panel_ProgMovil;
    [SerializeField] private Transform Panel_AccesoDatos;

    [Header("Content")]
    [SerializeField] private List<Menu_Data_Exercise> exerciseList;

    private void Start()
    {
        GenerateMenu();
    }
    // Generates all the buttons in their corresponding panels
    private void GenerateMenu()
    {
        // Cleaning containers
        ClearContainer(Panel_Interfaces);
        ClearContainer(Panel_ProgMovil);
        ClearContainer(Panel_AccesoDatos);

        // Going through each configured exercise and instantiating it in its corresponding panel
        foreach (var exercise in exerciseList)
        {
            Transform targetContainer = null;

            switch (exercise.Category)
            {
                case Menu_Data_Exercise.ExerciseCategory.Interfaces:
                    targetContainer = Panel_Interfaces;
                    break;
                case Menu_Data_Exercise.ExerciseCategory.ProgMovil:
                    targetContainer = Panel_ProgMovil;
                    break;
                case Menu_Data_Exercise.ExerciseCategory.AccesoDatos:
                    targetContainer = Panel_AccesoDatos;
                    break;
            }

            if (targetContainer != null)
            {
                Menu_Button_UI newButton = Instantiate(buttonPrefab, targetContainer);
                newButton.Configure(exercise, sceneLoader);
            }
        }
    }
    // Cleaning containers
    private void ClearContainer(Transform container)
    {
        if (container != null)
        {
            foreach (Transform child in container)
            {
                if (child.GetComponent<Menu_Button_UI>() != null)
                {
                    Destroy(child.gameObject);
                }
            }
        }
    }
}