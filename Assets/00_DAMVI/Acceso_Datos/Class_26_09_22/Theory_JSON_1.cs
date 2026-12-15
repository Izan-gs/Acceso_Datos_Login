using UnityEngine;

public class Theory_JSON_1 : MonoBehaviour
{
    
}
//_________________________________________________________________________________________________//
// JSON - Array - Dictionary - Cola - Pila"STACK" - PlayerPrefs - ScriptableObjects
//_________________________________________________________________________________________________//
// Definición de "Estructura de datos": Tipo de formato en la que podemos almacenar informción.
// 1. DICTIONARY: Clave - Valor ambos <Template>.
// 2. COLA: A nivel interno, existe un puntero que señala al próximo, todo el que entra va al final, se saca el más antiguo. (Queue<Template>), Append / Peek / Dequeue. FIFO"First-In-First-Out".
// 3. PILA"STACK": Puedes sacar el elemento más reciente añadido. LIFO"Last-In-Fast-Out".
// 4. PlayerPrefs: Permiten tener claves para hacer un SetInt(). No están pensados para ser exportables, aunque se puede, están pensados para configuraciones. Se guardan en los registros de windows.
//      La info sensible no está pensada almacenarla ahí en PlayerPrefs, lo que sí podemos guardar ahí es: Idioma preferido, resolución, etc.
//      PlayerPrefs solo admite ints, floats y strings.
// 5. ScriptableObjects: Almacenamiento de datos a nivel de editor. No van a cambiar en runtime.
// ***Coherencia estadísitca

// La clave siempre será un String
// Posibles campos
//      bool = false
//      int = 0
//      String = ""
//      Array = []
//      JSON Obj = {}
// m_Name = Privado
// Parser de UNITY es primitivo, es decir, si no encuentra todos los campos necesarios, se queda todo vacío. Por eso podemos crear un Parser JSON o usar una librería externa.

// JSON es independiente al lenguaje, es como una base de datos. Mientras tengas una herramienta de parser, se puede usar.
// Salto de información entre lenguajes, solo necesitamos que el entorno sea capaz de trabajar con el JSON.

// Podemos guardar unos 4 o 5 JSON para guardar alguna info como: Logros y demás.

// JsonUtility es la forma nativa que tiene Unity de trabajar con JSON
// Serializar = Poder escribir a disco
// Deserialziar = Leer desde disco
// La clase debe de estar marcada como System.Serializable
// Solo se serializarán sus campos públicos, aunque la clase sea pública, si los campos no están especificados como públicos, no se serializará. (O si están marcados como SerializeField)
// <> Estos símbolos se usan a modo de template, podemos pasar cualquier clase que funcione y lo aceptará. (Nos devolverá una instancia de la clase que le hayamos enviado en el Template).

// Ejemplo desacoplado de ?
//      if(TryGetComponent<PlayerController>(out PlayerController p))
//      { p.PickUp(definition); Destroy(this)}
// Out: El out sirve para extraer más de una variable de ella. En C#, tiene la obligación de recibir un valor antes de acabar la llamada.
// Raycast: Se usa en RTS sobretodo, se usa para saber si en una posición A a una posición B, chocamos con algo, devuelve un bool.
// Override:

// PURE CODE con templates
// La clase esa
// public void UseItem<T>(T itemToUse) where T: ItemDefinition {if(itemToUse is ConsumibleItemDefinition)}

// PathFinding, en Unity NavMesh
// Layers




// 02/10/26 Clase INTERFACES
// En un slider debe de ser un float o un double, no un int.
// Llamar a una función con un valor fijo, es absurdo.
// En llamada dinámica recibe el float de entrada del método.
// Podemos hacer un truncate para quedarnos con los valores que queramos.

// Práctica
// Canvas group, tiene un componente de alfa para hacer que se desvaneza el canva o cualquier elemento de UI.
// Playerprefs
// Source ? music
// Filtrar por resolución y herzios