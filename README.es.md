# TaskbarStats

[日本語](README.md) | [English](README.en.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md) | [Русский](README.ru.md) | [Français](README.fr.md) | [한국어](README.ko.md) | [简体中文](README.zh-CN.md)

Versión 1.3.3

TaskbarStats es un monitor ligero para Windows que muestra el uso de la CPU, la memoria y la GPU, así como la actividad de los discos y la red, en el extremo derecho de la barra de tareas. Los indicadores se actualizan cada segundo.

## Captura de pantalla

Gráficas de la versión 1.3.3 con datos de ejemplo. Al situar el puntero sobre un indicador, se abre solo la gráfica de ese indicador.

![Gráficas de ejemplo de 60 segundos para CPU, RAM, GPU, VRAM, dos discos, LAN y Wi-Fi](docs/images/taskbarstats-v1.3.3-hover-example.png)

![TaskbarStats v1.3.2: gráfica de uso de la CPU sobre los indicadores de la barra de tareas](docs/images/taskbarstats-v1.3.2.png)

Al situar el puntero sobre el indicador de la CPU, el panel muestra el uso de los últimos 60 segundos sin ocultar los indicadores de la barra de tareas.

## Descarga y primer inicio

- Requisitos: Windows 10 u 11 en un equipo x64.
- Descarga el ZIP o el EXE independiente desde la sección **Assets** de la página de [versiones](https://github.com/masacgt/taskbar-stats/releases). Si se incluye `SHA256SUMS.txt`, compara el SHA-256 del archivo descargado con el publicado.
- Si eliges el ZIP, extrae todos los archivos antes de abrir `TaskbarStats.exe`. El EXE independiente se puede abrir directamente. Ningún paquete necesita instalador ni requiere instalar por separado .NET 8 Runtime.
- Si aparece Windows SmartScreen, comprueba el origen y el nombre del archivo antes de ejecutarlo.

## Uso

- Sitúa el puntero sobre el nombre o el valor de cualquier indicador visible en la barra de tareas para ver su valor actual y una gráfica de los últimos 60 segundos. La CPU, la RAM, la GPU, la VRAM y cada disco se muestran en porcentajes; la velocidad de LAN y Wi-Fi, en Mbps. Los intervalos sin mediciones aparecen como huecos en la línea. La gráfica se actualiza cada segundo y se cierra al retirar el puntero.
- Haz clic con el botón derecho en el icono del área de notificación o en los indicadores para elegir qué se muestra, mantener el panel encima de otras ventanas, activar el inicio al entrar en Windows o cerrar la aplicación. Abre el historial desde el menú o con un doble clic: muestra unos cinco minutos de CPU, RAM, GPU y VRAM. No se guarda al salir.
- **CPU/RAM/GPU/VRAM** muestran el uso; **Disk1, Disk2…**, el tiempo de actividad de cada disco físico; **LAN/WIFI**, la velocidad de transferencia en Mbps (si la interfaz está desconectada, aparece **--**).
- Los indicadores de GPU dependen del hardware y del controlador. Si no se detecta una GPU compatible, se muestra **-** o **--** en GPU y VRAM, y el resto de los indicadores sigue funcionando.

## Idioma de la interfaz

La aplicación elige el idioma según el idioma de pantalla de Windows: japonés para `ja-*` e inglés para todos los demás. Este README en español no cambia el idioma de la aplicación.

## Si la aplicación no se abre

Comprueba en el Administrador de tareas si la aplicación ya está en ejecución, si se extrajo todo el ZIP y si el archivo está en cuarentena. Si los indicadores no se actualizan, consulta `%LOCALAPPDATA%\TaskbarStats\crash.log`. Si el problema continúa, abre una [incidencia](https://github.com/masacgt/taskbar-stats/issues) con la versión de Windows, el nombre del archivo y el fragmento pertinente del registro.

Consulta las instrucciones de compilación con el SDK de .NET 8 en el [README en inglés](README.en.md#build-for-developers).

## Licencia

[MIT](LICENSE)
