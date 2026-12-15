using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
// Explicación de UnityEvents, Canva y EventSystem.
public class Interfaces_18_09_26 : MonoBehaviour //SelfDeactivatingButton
{
    public UnityEvent miEvento= new UnityEvent();

    [SerializeField] Button button;

    private void Start()
    {
        miEvento.Invoke();
    }

    private void OnEnable()
    {
        //button = GetComponent<Button>();
        //button.onClick.AddListener(DeactivateButton);
        //button.onClick.AddListener(() => { gameObject.SetActive(false);  }); // función anónima, lambda
        //miEvento.AddListener(() => { gameObject.SetActive(false);  });
        miEvento.AddListener(DeactivateButton);
        miEvento.AddListener(SayHi);
    }

    private void OnDisable()
    {
        //button.onClick.RemoveListener(DeactivateButton);
        miEvento.RemoveListener(DeactivateButton);
        miEvento.RemoveListener(SayHi);
    }

    void DeactivateButton()
    {
        gameObject.SetActive(false);
    }
    void SayHi()
    {
        Debug.Log("Hi");
    }

}

// Rect Transform es lo que usan los elementos dentro del canva, no un transform típico de cualquier GameObject.

// CANVA (Da info)
// Overlay: Pegatina pegada a la cámara activa, es decir, el cuadrado invisible de la pantalla.
// Camera: Se pega a una cámara en concreto, y le sigue.
// World: Se coloca en el mundo. Inconveniente: El canva es muy grande, es como 800 veces más grande.

// CANVA SCALER
// Constant Pixel Size:
// Scale With Scren Size: Más usado
    // Match With or Height: Cambia su tamaño en función del screen size en horizontal y vertical.
    // Shrink y Expand: Hacen cosas raras.
// Constant Physical Size:
// Resolución de referencia, en general es 1920 x 1080

// EventSystem (Recibe info, generalmente de inputs, sirve para navegar e interaccionar)

// ELEMENTOS DE UI
// Selectable, puedes navegar.
// Interactable