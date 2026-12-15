using UnityEngine;

// Esto obliga a Unity a que el objeto TENGA un RectTransform. 
// Evita que arrastres el script al objeto equivocado y no te dejará borrar el RectTransform por error.
[RequireComponent(typeof(RectTransform))]
public class UIRythm : MonoBehaviour
{
    private RectTransform rectTransform;

    [Header("Sincronización de Música")]
    [Tooltip("BPM del lobby de Kahoot! (120 es el estándar)")]
    public float bpm = 120f;

    [Header("Ajustes del Efecto")]
    public float intensidadEscala = 0.08f;  // Qué tanto crece
    public float intensidadGiro = 5f;       // Cuántos grados oscila
    public float intensidadFlote = 15f;     // Desplazamiento arriba/abajo (en píxeles)


    private Vector3 escalaInicial;
    private Vector2 posicionInicial;
    private float factorFrecuencia;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        escalaInicial = rectTransform.localScale;
        posicionInicial = rectTransform.anchoredPosition;

        // Precalculamos el factor de frecuencia en el Start
        factorFrecuencia = (bpm / 60f) * Mathf.PI;
    }

    void Update()
    {
        // 1. Un solo cálculo de tiempo modificado
        float tiempoModificado = Time.time * factorFrecuencia;

        // 2. Simplificación matemática (Mucho más rápido que calcular Sin y Cos por separado)
        // Usamos una sola llamada a Sin para la escala multiplicando el tiempo por 2.
        float ondaEscala = (Mathf.Sin(tiempoModificado * 2f) + 1f) * 0.5f;
        float multiplicadorEscala = ondaEscala * intensidadEscala;

        // 3. Modificación del RectTransform en un solo bloque de memoria
        // Los structs (Vector3) locales no generan basura (Garbage Collection).
        rectTransform.localScale = new Vector3(
            escalaInicial.x + multiplicadorEscala,
            escalaInicial.y + multiplicadorEscala,
            escalaInicial.z
        );

        // 4. Rotación limpia en el eje Z
        // Mathf.Cos(tiempoModificado) nos da el desfase perfecto para el balanceo.
        // Quaternion.Euler(0, 0, ángulo) está altamente optimizado en las versiones modernas de Unity.
        float anguloGiro = Mathf.Cos(tiempoModificado) * intensidadGiro;
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, anguloGiro);

        // 5. Flote vertical utilizando el seno del tiempo base
        float ondaFlote = Mathf.Sin(tiempoModificado) * intensidadFlote;
        rectTransform.anchoredPosition = new Vector2(
            posicionInicial.x,
            posicionInicial.y + ondaFlote
        );
    }
}
