Mejoras a futuro / Bugs
1. Botón de aplicar cambios disables / enabled dinámico
2. Puede que la resolución por defecto de problemas ya que asume que es 1920x1080
3. MAL - 100 llamadas al Slider


FLUJO DEL GESTOR DE CONFIGURACION

CARGA INICIAL
El Cerebro lee PlayerPrefs una sola vez al arrancar el juego en el Awake. Guarda los datos en las variables de RAM y en las variables temporales, que empiezan valiendo lo mismo.
Los scripts de la UI le piden estos datos al Cerebro en el Start para colocar los sliders y los sources en su posición inicial.

MODIFICACION EN PAUSA
Cuando el usuario mueve un slider, el script de la UI cambia el volumen del source en vivo para dar feedback. Luego de un breve retraso por código, notifica al Cerebro y actualiza solo la variable temporal.
Al cambiar este valor, el Cerebro activa automáticamente la bandera de cambios pendientes, lo que activa el botón de Aplicar.

SI EL USUARIO GUARDA
El controlador del menú llama a la función de guardar. El Cerebro revisa la bandera. Si está activa, pasa los valores de las variables temporales a las variables de RAM, escribe en PlayerPrefs, hace el guardado
físico en disco y apaga la bandera. La UI no tiene que hacer nada porque los cambios ya se estaban escuchando en vivo.

SI EL USUARIO CANCELA
El controlador del menú llama a la función de cancelar. El Cerebro borra los cambios temporales copiando los valores originales de la RAM de vuelta a las variables temporales, y apaga la bandera. Luego, el Cerebro
avisa a los scripts de la UI para que ejecuten su función de restauración, devolviendo los sliders y los sources a como estaban antes.

AJUSTES POR DEFECTO
Al pulsar el botón, el Cerebro pone los valores de fábrica en las variables temporales y activa la bandera de cambios pendientes. Después, ordena a los scripts de la UI actualizarse para que los sliders se muevan
solos a la posición por defecto en vivo. Si el usuario se arrepiente, puede darle a cancelar para recuperar su configuración anterior.