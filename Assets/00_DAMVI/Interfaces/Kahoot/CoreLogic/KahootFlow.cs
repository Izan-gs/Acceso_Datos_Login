using UnityEngine;

public class KahootFlow : Singleton<KahootFlow>
{
    [Header("System Prefabs")]
    [SerializeField] private GameObject sceneManagerPrefab;// Scene Manager
    [SerializeField] private GameObject eventsPrefab; // Event Bus
    [SerializeField] private GameObject persistencePrefab; // Persistence

    protected override void Awake()
    {
        base.Awake();

        InitializeSystems();

    }

    // Instantiates prefabs that are Singleton
    private void InitializeSystems()
    {
        Instantiate(sceneManagerPrefab);
        Instantiate(eventsPrefab);
        Instantiate(persistencePrefab);
    }
}
