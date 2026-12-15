using UnityEngine;

/// <summary>
/// Generic Singleton
/// !!** AVISO **¡¡
/// Se puede optimizar
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    private static bool _isQuitting = false;
    private static readonly object _lock = new object();

    // COMPORTAMIENTO HÍBRIDO UNIVERSAL:
    // Caso A (Prefab en escena): Awake() se ejecuta al iniciar, se asigna a '_instance' y se vuelve persistente.
    // Caso B (No está en escena): Al llamarlo por primera vez (Lazy Loading), el código detecta que es nulo,
    // creará un GameObject vacío automáticamente, le añadirá el componente y lo devolverá sin errores.
    public static T Instance
    {
        get
        {
            T result = null;

            // 1. Si el juego se está cerrando, el resultado se queda como null
            if (_isQuitting)
            {
                Debug.LogWarning($"[Singleton] La instancia de '{typeof(T)}' ya se ha destruido al cerrar el juego.");
            }
            // 2. Si el juego funciona normalmente, gestionamos la instancia
            else
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        // Caso A: Buscar prefab en la escena
                        _instance = Object.FindFirstObjectByType<T>();

                        // Caso B: Crear desde cero si no existe
                        if (_instance == null)
                        {
                            GameObject container = new GameObject($"[Singleton] {typeof(T).Name}");
                            _instance = container.AddComponent<T>();
                            DontDestroyOnLoad(container);

                            Debug.Log($"[Singleton] Se ha creado automáticamente la instancia de '{typeof(T)}'.");
                        }
                    }

                    result = _instance;
                }
            }

            // El único punto de salida real de toda la propiedad
            return result;
        }
    }



    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Debug.LogWarning($"[Singleton] Se ha eliminado una instancia duplicada de '{typeof(T)}' en la escena.");
            Destroy(gameObject);
        }
    }

    protected virtual void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    protected virtual void OnDestroy()
    {
        // Si la instància que es destrueix és la principal, alliberem la referència
        if (_instance == this)
        {
            _instance = null;
        }
    }
}
