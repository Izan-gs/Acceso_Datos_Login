using UnityEngine;

[CreateAssetMenu(fileName = "New_Exercise", menuName = "Config/Exercise")]
public class Menu_Data_Exercise : ScriptableObject
{
    public enum ExerciseCategory { Interfaces, ProgMovil, AccesoDatos }

    [SerializeField] private string visualName;
    [SerializeField] private string unitySceneName;
    [SerializeField] private Sprite icon;
    [SerializeField] private ExerciseCategory category;

    public string VisualName => visualName;
    public string UnitySceneName => unitySceneName;
    public Sprite Icon => icon;
    public ExerciseCategory Category => category;
}
