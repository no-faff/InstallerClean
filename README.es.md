<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <strong>Español</strong> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Una herramienta de código abierto para limpiar con seguridad <code>C:\Windows\Installer</code>, la carpeta oculta de Windows que se va comiendo tu espacio en disco sin que te des cuenta.</strong></p>

<p align="center"><em>Úsala muy de vez en cuando. Quizá liberes algo de espacio. Y a otra cosa, con todo limpio.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Licencia: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.0-blue" alt="Versión de GitHub"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-158k-brightgreen" alt="Descargas totales"></a>
</p>

- **Qué es:** `C:\Windows\Installer` es una carpeta oculta donde Windows guarda los instaladores y las actualizaciones de los programas instalados desde un paquete `.msi`, como Adobe Acrobat Reader, LibreOffice y los runtimes de Visual C++ que traen consigo otros programas. Con el tiempo acumula archivos que ya no hacen falta en el equipo. El Liberador de espacio en disco y el Sensor de almacenamiento, que vienen con Windows, no la tocan, y los limpiadores de terceros como CCleaner y BleachBit tampoco. InstallerClean hace ese único trabajo: encuentra esos archivos y los elimina o los mueve a una copia de seguridad.

- **Merece un par de minutos:** Ejecútalo, sobre todo si una herramienta de espacio en disco como [WinDirStat](https://github.com/windirstat/windirstat), WizTree o TreeSize te ha mostrado que `C:\Windows\Installer` ocupa mucho, o si simplemente necesitas más espacio en tu unidad C:. Analiza por sí solo al abrirse, normalmente en unos segundos, y muestra cuánto puede liberar. Eliminar los archivos es un clic y otro más para confirmar. Pruébalo y verás: la mayoría de los equipos tienen algo de espacio que liberar, y no hace falta que sepas qué es ninguno de los archivos.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/es-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/es-1-light.svg"><img src="docs/quotes/es-1-light.svg" width="400" alt="Legally_Alienated, YouTube (traducido del inglés): Vaya, acabo de liberar casi 200GB de espacio en disco - pasé horas intentando averiguar adónde se iba el espacio de mi equipo de casi 10 años - ahora lo sé y puedo arreglarlo, muchísimas gracias"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/es-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/es-2-light.svg"><img src="docs/quotes/es-2-light.svg" width="400" alt="Un amable donante (traducido del inglés): Fácil de instalar y de usar, y las instrucciones son claras. ¡Bien hecho!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/es-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/es-3-light.svg"><img src="docs/quotes/es-3-light.svg" width="400" alt="Un amable donante (traducido del inglés): Me liberó 12 GB en 1 minuto. Brutal."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/es-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/es-4-light.svg"><img src="docs/quotes/es-4-light.svg" width="400" alt="BSRider, r/sysadmin (traducido del inglés): Yo recomendaría usar InstallerClean [...] porque tiene una opción solo CLI (o portable si quieres interfaz gráfica) que puedes automatizar con una tarea programada [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/es-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/es-5-light.svg"><img src="docs/quotes/es-5-light.svg" width="400" alt="leehelck4606, YouTube (traducido del inglés): recuperé 4 gb con esto. no es mucho, pero todo suma."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/es-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/es-6-light.svg"><img src="docs/quotes/es-6-light.svg" width="400" alt="Un amable donante (traducido del inglés): ¡Gracias por la app! ¡Ahora puedo seguir usando mi portátil!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-es-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-es-light.svg" />
    <img alt="Gráfico de barras del número de informes que liberaron espacio y de cuánto liberaron" src="docs/reports-es-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Cuánto espacio:** El gráfico de arriba muestra los resultados de los informes opcionales enviados desde la aplicación (gracias a todos). Del <!-- reports-freedpct-start -->64 %<!-- reports-freedpct-end --> que liberó espacio, la mediana liberada es de <!-- reports-median-start -->1,5 GB<!-- reports-median-end -->. Son archivos que probablemente no sabías que existían, ahí ocupando espacio sin más. El <!-- reports-over5gb-start -->20,6 %<!-- reports-over5gb-end --> de *todos* los equipos recuperó 5 GB o más, y algunos liberaron cientos de GB. Cuanto más software basado en MSI instales, más archivos innecesarios tendrás.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Haz clic para ver</kbd> cómo sería el gráfico si los informes fueran un reflejo exacto de todas las 158.144 descargas</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-es-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-es-scaled-light.svg" />
      <img alt="Gráfico de barras de cuántas descargas habrían liberado espacio y de cuánto habrían liberado, ampliado a partir de los informes" src="docs/reports-es-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**¿Es seguro?** Sí. Solo incluye un archivo en la lista cuando los registros de Windows Installer, leídos de dos maneras, muestran que nada de lo instalado en el equipo lo necesita, y vuelve a comprobar cada archivo justo antes de moverlo o eliminarlo. Todo lo que no consigue resolver, lo deja en paz. [Cómo funciona](#cómo-funciona) lo explica en detalle. InstallerClean se ha descargado más de 150.000 veces, y más de 6.000 equipos han enviado el informe opcional y detallado de cómo fue su primera ejecución. De los [issues](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) que ha abierto la gente, ninguno trata de que haya roto nada; cuando se ha equivocado con los archivos, ha sido por exceso de prudencia, y eso ya está corregido. Si gestionas equipos mediante WSUS o un punto de instalación compartido, [lee esto primero](#sysadmins).
- **Nada sobre ti:** Código abierto (Apache 2.0). Sin cuenta, sin anuncios, sin seguimiento, y nada ejecutándose en segundo plano, salvo que un Mover o un Eliminar definitivamente se interrumpa: entonces una tarea de inicio devuelve los archivos a su sitio. Comprueba en GitHub si hay una versión más reciente cuando lo ejecutas, cosa que puedes desactivar, y la primera vez que lo ejecutas en un PC envía un informe anónimo de cómo fue la ejecución (y, en raras ocasiones, un informe de seguimiento), a menos que desmarques la casilla en la pantalla de resultados.
- **Cómo obtenerlo:** [Descarga la última versión](../../releases/latest). Ejecútala; acepta [el aviso que muestre Windows](#unknown-publisher) y [la solicitud de administrador](#admin). Lo que encuentre, muévelo o elimínalo. Listo.

[![Apóyame en Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Contenido

- [La carpeta de la que nadie te habla](#la-carpeta-de-la-que-nadie-te-habla)
- [La búsqueda de ayuda](#la-búsqueda-de-ayuda)
- [Qué hace InstallerClean](#qué-hace-installerclean)
- [Capturas de pantalla](#capturas-de-pantalla)
- [Cómo funciona](#cómo-funciona)
- [Descarga](#descarga)
  - [Comprobar la descarga en sí](#comprobar-la-descarga-en-sí)
- [Preguntas frecuentes](#preguntas-frecuentes)
- [Línea de comandos](#línea-de-comandos)
  - [Si gestionas equipos mediante WSUS o un punto de instalación compartido](#sysadmins)
- [Accesibilidad](#accesibilidad)
- [Política de firma de código](#política-de-firma-de-código)
- [Privacidad](#privacidad)
- [Lo que no hace](#lo-que-no-hace)
- [Alternativas](#alternativas)
- [Si te llega a faltar un archivo de C:\Windows\Installer](#recovery)
- [Requisitos](#requisitos)
- [Compilar desde el código fuente](#compilar-desde-el-código-fuente)
- [Contribuir](#contribuir)
- [Apoyar el proyecto](#apoyar-el-proyecto)
- [Historial de estrellas](#historial-de-estrellas)
- [Licencia](#licencia)

---

## La carpeta de la que nadie te habla

En todo PC con Windows existe una carpeta oculta llamada `C:\Windows\Installer`. Cada vez que instalas software que usa el sistema Windows Installer, o aplicas un parche a Microsoft Office, Adobe Acrobat, Visual Studio o cualquier otra aplicación basada en `.msi`, una copia de ese instalador o de ese archivo de parche `.msp` va a parar a esta carpeta, y allí se queda.

Cuando un parche más nuevo sustituye a uno antiguo, los dos se quedan. Igual que los instaladores del software que desinstalaste hace mucho. DISM se ocupa de una carpeta completamente distinta. Con el tiempo, la carpeta crece: 1 GB, 5 GB, 20 GB, 50 GB. En equipos con software que hace un uso intensivo de MSI (Acrobat es un culpable frecuente), puede [superar los 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

No son archivos temporales que se regeneran solos. Son peso muerto de verdad: instaladores antiguos de software que ya no está y parches que se han sustituido varias veces. Una vez fuera, no vuelven.

InstallerClean encuentra los archivos innecesarios y los quita sin riesgo.

## La búsqueda de ayuda

Si alguna vez has buscado ayuda con esta carpeta, seguramente ya sabes cómo va la cosa. Alguien con 180 GB en `C:\Windows\Installer` pregunta cómo limpiarla. Le [dicen que ejecute el Liberador de espacio en disco](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Lo prueba. Libera 600 MB, ninguno de esa carpeta (porque el Liberador de espacio en disco no toca `C:\Windows\Installer`). Y el hilo se queda ahí.

> *«Todos los hilos que he encontrado suelen recomendar las mismas cosas, que no resuelven el problema, y luego mueren.»*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (traducido del inglés)

O bien le dicen que ni la toque. En un hilo, a alguien con una carpeta Installer de 60 GB le respondieron [«no la toques»](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/). Cuando preguntó qué debía hacer entonces, la respuesta fue: *«Acabo de decírtelo.»*

El consejo habitual confunde dos cosas distintas. Borrar archivos al azar te deja sin poder actualizar ni desinstalar los programas a los que pertenecían esos archivos. Quitar solo los archivos que nada del equipo reclama, o que Windows registra como sustituidos, no. InstallerClean hace lo segundo.

## Qué hace InstallerClean

1. **Analiza** `C:\Windows\Installer` en busca de archivos `.msi` y `.msp`
2. **Le pregunta** a Windows Installer qué sigue haciendo falta, y lee además esos mismos datos directamente del Registro de Windows
3. **Deja en paz** todo archivo que un programa sigue necesitando, y todo lo que las dos lecturas no consiguen resolver entre ellas
4. **Te dice cuánto puedes liberar**, y cuánto está dejando en paz, con ventanas de detalle opcionales que muestran la lista de todos los archivos
5. **Quita los archivos innecesarios**: muévelos a una carpeta de copia de seguridad que tú elijas, o elimínalos definitivamente

## Capturas de pantalla

<p>
  <img src="docs/screenshots/es/01-initial-scan.webp" alt="Pantalla de bienvenida con el logotipo de InstallerClean cuando termina el análisis" width="900"><br>
  <em>Análisis inicial.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/es/02-main-window.webp" alt="Ventana principal con 109 archivos innecesarios para limpiar (5,56 GB) y 34 archivos dejados en paz (785,8 MB), con un cuadro para la carpeta de copia de seguridad y los botones Eliminar definitivamente y Mover" width="900"><br>
  <em>Resultados: cuánto se puede quitar, cuánto se ha dejado en paz.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/es/03-details-safe-to-delete.webp" alt="Ventana «Archivos innecesarios que puedes eliminar sin riesgo» con los archivos que se pueden quitar ordenados por tamaño, el motivo de cada uno y los detalles del archivo seleccionado" width="900"><br>
  <em>Detalle de los archivos que pueden irse: el motivo por el que cada uno ya no hace falta, y lo que el archivo dice de sí mismo.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/es/04-details-left-alone.webp" alt="Ventana «Archivos que se han dejado en paz» con los programas instalados y los detalles que el paquete seleccionado lleva sobre sí mismo" width="900"><br>
  <em>Detalle de los archivos dejados en paz: el programa al que Windows dice que pertenece cada uno, y lo que el archivo dice de sí mismo.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/es/05-move-dialog.webp" alt="Confirmación de movimiento que pregunta si mover 109 archivos (5,56 GB) a la carpeta de copia de seguridad elegida" width="900"><br>
  <em>Una confirmación antes de cualquiera de las dos acciones. Mover hace una copia de seguridad de los archivos en la carpeta que tú elijas. O elimínalos definitivamente.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/es/06-moving.webp" alt="Superposición de progreso mientras se mueven los archivos: 74 de 109 archivos (62 %), el archivo que se está moviendo y un botón Cancelar" width="900"><br>
  <em>El movimiento en curso. A la misma unidad es instantáneo. A otra unidad, cuantos más GB, más tarda.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/es/07-success-done.webp" alt="Superposición de éxito con 5,56 GB liberados, 109 archivos movidos a la carpeta de copia de seguridad y un recordatorio de eliminar esa carpeta cuando todo vaya bien" width="900"><br>
  <em>Listo. Espacio recuperado. Archivos a buen recaudo hasta que te convenzas de que todo va bien. Después, elimina la carpeta de copia de seguridad.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/es/08-scanned-again-all-clean.webp" alt="Superposición de «todo limpio» tras volver a analizar: no queda nada que limpiar en C:\Windows\Installer" width="900"><br>
  <em>Tras volver a analizar. No queda nada que limpiar.</em>
  <br><br>
</p>

## Cómo funciona

Cuando Windows Installer instala un programa, guarda una copia del instalador (un archivo `.msi`) en `C:\Windows\Installer` y, cuando aplica una actualización (un parche `.msp`), guarda también una copia de ella. Trabaja a partir de esas copias siempre que el programa se repara, se actualiza o se desinstala más adelante, y por eso siguen ahí mucho después de que la instalación haya terminado. También se quedan las copias que ya no hacen falta, por ejemplo las de programas desinstalados desde entonces y las de actualizaciones antiguas que otra más nueva ha sustituido.

InstallerClean incluye un archivo en la lista de los que puedes eliminar sin riesgo por uno de dos motivos:

- **Huérfano:** nada del equipo lo reclama. Ningún programa instalado y ninguna actualización registrada lo nombra.
- **Sustituido:** Windows registra que una actualización más nueva lo sustituyó, y ningún programa de aquí podría volver a él. Windows conserva un archivo así hasta que se han desinstalado todos los programas a los que pertenece, o se ha quitado la actualización de todos ellos, así que un equipo que lleve un tiempo con Adobe Acrobat puede estar guardando varios.

InstallerClean conoce los programas de los que Windows Installer tiene un registro en el equipo cuando analiza, y todo lo que sigue trata de ellos.

### Cómo decide qué archivos no hacen falta

**Le pregunta a Windows Installer, y lee esos mismos registros de una segunda forma.** Le pide a Windows Installer, mediante su API de `msi.dll`, todos los programas instalados en el equipo, en todas las cuentas, y todas las actualizaciones registradas para cada uno, con el archivo en caché que cada una nombra. Windows los va entregando de uno en uno hasta que dice que ya no quedan más, y una lista que se corta antes de tiempo tiene el mismo aspecto que una que llegó al final. Por eso InstallerClean lee también esos mismos registros directamente del Registro, para todas las cuentas, donde una clave entrega su lista entera de una vez, y consulta cualquier programa que el Registro nombre y que la primera lectura haya pasado por alto. La segunda lectura solo puede añadir a lo que sigue haciendo falta.

**Empareja cada registro con el archivo en sí, no con cómo está escrito su nombre.** Un registro nombra su archivo en caché con una ruta, y el mismo archivo puede alcanzarse por varias (un nombre corto, un vínculo, otro camino a la misma carpeta). InstallerClean le pregunta a Windows qué archivo del disco es realmente cada ruta, y compara archivos, no nombres. Si Windows no identifica el archivo de un registro, o no dice adónde apunta una ruta registrada, esa vez no entra en la lista ningún archivo encontrado al enumerar la carpeta, porque cualquiera de ellos podría ser aquel al que se refería ese registro.

**Pregunta también desde el otro extremo.** Que un archivo es huérfano se deduce de una ausencia, y que InstallerClean no encontrara un registro se vería exactamente igual. Así que, antes de incluir en la lista un instalador sin reclamar, abre el archivo, lee para qué programa es y le pregunta a Windows si ese programa está instalado. Si lo está, el archivo se queda, salvo que se pueda demostrar que cada instalación de ese programa usa un archivo distinto. También compara el archivo con los lugares desde donde se instaló cada programa, ya que un programa puede volver a ellos. A un archivo de actualización sin reclamar se le pregunta de qué actualización se trata, y se queda mientras Windows siga teniéndola registrada, salvo que la copia en caché de la propia actualización registrada sea otro archivo y esté allí. Un archivo que no se puede abrir, identificar ni comparar se queda. Si una unidad o un recurso compartido de red no responde a tiempo, ese análisis deja de esperarlo: todos los archivos que dependían de él se quedan, e InstallerClean nombra la unidad o el recurso compartido para que puedas volver a analizar cuando responda.

**Una actualización sustituida entra en la lista solo cuando ningún programa podría volver a ella.** Una actualización puede estar registrada para varios programas y sustituida solo en uno. Así que un archivo Sustituido entra en la lista solo cuando:

- Windows registra que la actualización no se puede desinstalar;
- se ha preguntado a todos los programas del equipo si la tienen, y ninguno la tiene ya aplicada;
- también se ha preguntado a los programas que nombra el propio archivo de la actualización;
- ninguno de los programas que tienen la actualización, o que ella nombra, tiene ninguna actualización que Windows diga que se puede desinstalar, porque deshacer una puede echar mano del archivo antiguo;
- no hay ningún programa instalado al que la actualización aún pueda aplicarse y que no la tenga.

Si algo de eso no se puede responder, el archivo se queda y, si el análisis no pudo resolver en absoluto un programa o un registro, esa vez no entra en la lista ningún archivo Sustituido.

**Si no puede leer lo suficiente, no incluye nada.** Una lista de programas o de actualizaciones que llega ilegible, que Windows rechaza o que no termina nunca detiene el análisis, después de haberlo intentado de nuevo. Lo mismo ocurre con una carpeta que no se puede enumerar entera, y con registros que no apuntan para nada a los archivos de la carpeta. InstallerClean dice por qué, y no incluye nada.

**Deja en paz todo lo que pueda estar cambiando.** Enumera la carpeta antes de leer los registros, así que un archivo añadido después no es candidato. Si Windows Installer está ocupado cuando empieza el análisis (con Windows Update, o con un programa que se instala o se quita), si una instalación no ha terminado, o si un cambio en la carpeta espera a un reinicio, esa vez deja en paz todos los archivos sin reclamar y te dice que analices de nuevo. Un archivo sin reclamar que cambió después de empezar el análisis también se queda, según sus fechas y según el diario de cambios de NTFS, que además detecta un archivo copiado con fechas antiguas. Si el reloj del equipo retrocedió durante el análisis, solo entran en la lista los archivos sin reclamar que el diario de cambios muestra sin modificar.

**Solo toca archivos `.msi` y `.msp` que estén directamente en `C:\Windows\Installer`.** No entra en las subcarpetas, y deja en paz cualquier archivo que sea un vínculo, o que Windows resuelva a algún sitio fuera de la carpeta.

<details>
<summary>Las llamadas a Windows Installer que usa</summary>

- `MsiEnumProductsEx` para enumerar todos los programas instalados, y otra vez con un solo código de producto para preguntar si un programa concreto está instalado
- `MsiEnumPatchesEx` para enumerar las actualizaciones registradas, tanto por programa como en todo el equipo
- `MsiGetProductInfoEx` para leer el nombre de un programa, el archivo en caché que ese programa nombra y si es una de varias instalaciones del mismo programa
- `MsiGetPatchInfoEx` para leer el estado de una actualización, si Windows puede desinstalarla y el archivo en caché que esa actualización nombra
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` y `MsiSourceListGetInfo` para leer desde dónde se instaló cada programa
- `MsiDeterminePatchSequence` para preguntar si una actualización sustituida aún se aplicaría a un programa que no la tiene
- `MsiGetSummaryInformation` y `MsiSummaryInfoGetProperty` para leer de un archivo de actualización a qué programas se puede aplicar
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` y `MsiRecordGetString` para leer de un archivo de instalación para qué programa es

</details>

### Cuando pulsas Mover o Eliminar definitivamente

**Vuelve a comprobar antes.** No pasa nada hasta que confirmas. Entonces InstallerClean espera a que Windows Installer no esté ocupado y vuelve a ejecutar toda la decisión sobre cada archivo de la lista, leyendo los registros de nuevo, mientras vigila los registros de Windows Installer en el Registro. Si cambian durante la comprobación, vuelve a comprobar. Un archivo que la segunda comprobación no confirma se deja en paz, y la pantalla final dice cuántos. La ventana espera a Windows Installer todo el tiempo que haga falta, con Cancelar a mano; la línea de comandos espera hasta 30 minutos ([Antes de meterlo en un script](#antes-de-meterlo-en-un-script)).

**Después va archivo por archivo.** Con cada archivo:

1. lo abre de modo que nada más pueda abrirlo, y comprueba que sigue siendo el archivo que leyó la comprobación;
2. lo saca de su sitio a la carpeta temporal de InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, y vuelve a mirar los registros y a Windows Installer. Windows Installer registra que va a usar un archivo antes de buscarlo, así que, si un archivo está fuera de su sitio y los registros siguen igual, nadie ha empezado a usarlo;
3. lo elimina, o lo mueve a tu carpeta de copia de seguridad.

Si algo ha cambiado o sale mal por el camino, el archivo vuelve enseguida a donde estaba, e InstallerClean comprueba de nuevo antes de seguir. Solo hay un archivo fuera de su sitio a la vez, y solo entre los pasos 2 y 3. InstallerClean no toma el bloqueo propio de Windows Installer mientras trabaja, así que una instalación que empiece entretanto no se queda bloqueada: InstallerClean la detecta la siguiente vez que mira, devuelve cualquier archivo que tenga fuera y espera.

**Mantiene el PC activo mientras se ejecuta un Mover o un Eliminar.** Pide a Windows que no deje que el PC entre en suspensión por sí solo y retira la petición cuando termina la ejecución. La pantalla puede seguir apagándose, y cerrar la tapa o elegir «Suspender» sigue suspendiendo el PC.

**Mover es una copia de seguridad que puedes devolver a su sitio.** Antes de empezar, InstallerClean comprueba la carpeta de copia de seguridad: una ruta completa, que no esté dentro de `C:\Windows\Installer` ni de una carpeta de sistema de Windows, en un sitio donde pueda escribir un archivo y volver a leerlo, con espacio para los archivos si van a otra unidad. En la misma unidad, Mover es un cambio de nombre, así que el espacio no se recupera hasta que eliminas la copia de seguridad. A otra unidad, copia cada archivo, comprueba que la copia está completa y en el disco, y solo entonces quita el original. Si la carpeta de copia de seguridad ya tiene un archivo con el mismo nombre, no sustituye nada: deja los dos donde están y nombra ese archivo, de modo que cada archivo que mueve pueda volver con su propio nombre. Si una instalación, actualización o reparación posterior llegara a necesitar alguno de ellos, devolverías los archivos a `C:\Windows\Installer`.

### Si un Mover o un Eliminar se interrumpe

Si se va la luz, se cierra la aplicación o Windows no deja devolver un archivo, puede quedar un archivo en la carpeta temporal de InstallerClean, `C:\Windows\Installer\InstallerClean-temp`. Windows Installer no puede usar un archivo que esté ahí y puede que aún lo necesite, así que no lo elimines. InstallerClean lo devuelve a su sitio:

- en el siguiente análisis, antes de incluir nada en la lista;
- en el siguiente inicio o inicio de sesión, mediante una tarea programada que cada Mover o Eliminar crea donde puede, abras o no InstallerClean otra vez. La tarea desaparece cuando ya no queda nada que devolver, o a los 30 días;
- cuando se desinstala InstallerClean.

Devolver un archivo no sustituye nada. Si uno no puede volver, InstallerClean dice de qué archivo se trata, por qué está ahí y cómo devolverlo tú mismo.

## Descarga

Tres variantes, elige una:

- **Portable** (`InstallerClean-portable.exe`): un solo archivo. Sin instalación, sin desinstalador: haz doble clic y funciona. Guárdalo en algún sitio para la próxima vez, o bórralo cuando termines.
- **Setup** (`InstallerClean-3.8.0-setup.exe`): un instalador clásico de Windows. Añade una entrada al menú Inicio y un desinstalador. Bien guardado en Programas, fácil de encontrar dentro de seis meses, o de ejecutar más a menudo si instalas y desinstalas mucho software.
- **CLI** (`installerclean-cli.exe`): la versión de línea de comandos por sí sola, un solo archivo. Sin instalación, sin desinstalador. Déjalo en un equipo cliente, ejecuta un análisis o una limpieza, y bórralo. Pensado para scripts, tareas programadas y despliegue masivo, cuando quieres las operaciones sin una aplicación de escritorio en el cliente. Consulta [Línea de comandos](#línea-de-comandos) para los argumentos y los códigos de salida.

El nombre de archivo del instalador lleva su número de versión, así que una copia descargada dice lo que es. La versión de línea de comandos conserva su nombre simple, `installerclean-cli.exe`,, para que las tareas programadas y los scripts que apuntan a ella sigan funcionando entre actualizaciones.

Descárgala desde la [página de versiones](../../releases/latest) y ejecútala. No está firmada, así que Windows muestra un aviso de «editor desconocido»; las [preguntas frecuentes](#unknown-publisher) explican lo que verás y por qué es seguro.

La aplicación analiza automáticamente al arrancar. Revisa los resultados y pulsa **Mover** o **Eliminar definitivamente**.

O instálalo con [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

O instálalo con [Scoop](https://scoop.sh):

```
scoop install installerclean
```

O instálalo con [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Comprobar la descarga en sí

InstallerClean no está firmado. Esto es lo que puedes comprobar antes de ejecutarlo:

- El SHA-256 de cada descarga está en su página de versión.
- VirusTotal: cada compilación se analiza antes de salir, y la página de la versión lleva el resultado completo por motor de cada descarga.
- El código fuente está aquí, en [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). Los servicios de análisis, consulta, movimiento, eliminación, configuración y comprobación de reinicio pendiente están cubiertos por una batería de pruebas automatizadas que se ejecuta en Windows en cada push a `main` y en cada pull request, y la insignia de CI de arriba informa del resultado.
- Las versiones publicadas se compilan de forma determinista: el mismo código fuente, el mismo SDK y los mismos parámetros de publicación producen los mismos bytes, y una versión no se puede etiquetar si algún elemento de la compilación no coincide con el código fuente de esa etiqueta. Así que puedes hacer checkout de la etiqueta, compilarla tú mismo y comparar los hashes con los publicados. Las notas de cada versión llevan lo que hace falta para eso: la versión del SDK con la que se compiló, y los parámetros de publicación de cualquier descarga que no se compilara con los valores por defecto. El instalador lo compila Inno Setup y no el SDK, así que reproducir su hash necesita además la misma versión de Inno Setup y compilarlo con `scripts/compile-setup.ps1`, que da a cada archivo que empaqueta la fecha y la hora del commit.
- <!-- downloads-start -->158.000+<!-- downloads-end --> descargas entre GitHub, MajorGeeks y Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) prueba cada envío en una máquina virtual y solo lo publica si pasa su revisión.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Certificado 100 % limpio por MajorGeeks" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) lo revisó y lo certificó libre de spyware, adware y virus.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Premio 100 % gratis de Softpedia, certificado sin spyware, sin adware y sin virus" width="190"></a>

## Preguntas frecuentes

<a id="admin"></a>

**¿Por qué pide permisos de administrador?** Por dos razones. Cualquiera puede leer `C:\Windows\Installer`, pero solo un administrador puede cambiarla: mover o eliminar archivos de ahí, y crear en ella la carpeta temporal de InstallerClean, necesitan derechos de administrador. Y un administrador puede preguntarle a Windows por los programas instalados bajo cualquier cuenta del equipo, cosa que no puede hacer quien no lo sea: sin permisos de administrador, Windows diría que un programa no está instalado cuando sí lo está, justo dentro de la comprobación que decide si un archivo sigue haciendo falta.

<a id="unknown-publisher"></a>

**¿Por qué dice Windows «Editor desconocido»?** InstallerClean no está firmado digitalmente y Windows marca los archivos descargados de internet, así que en la primera ejecución SmartScreen suele mostrar «Windows protegió su PC» con el editor como desconocido. Un certificado de firma de pago cuesta dinero todos los años y prefiero mantener la aplicación gratuita antes que pagar por uno, así que presenté una solicitud a la SignPath Foundation, que firma software de código abierto sin cobrar nada, e InstallerClean ha sido aceptado (consulta [Política de firma de código](#política-de-firma-de-código)). El certificado todavía no se ha emitido, así que, por ahora, pulsa **Más información** y luego **Ejecutar de todas formas**. Hacerlo es seguro: el código fuente es público, y cada versión lleva enlaces a VirusTotal y hashes SHA-256 que puedes comprobar antes.

**¿Funciona en Windows 7 u 8?** No. Necesita Windows 10 versión 1607 o posterior, o Windows 11. El instalador se niega a instalarse en algo anterior, y la versión portable y la línea de comandos lo dicen y se detienen.

## Línea de comandos

`installerclean-cli.exe` es la versión de línea de comandos: el mismo análisis, el mismo Mover y el mismo Eliminar, sin ventana. Espera hasta que ha terminado antes de devolver el control, así que un script o una tarea programada pueden esperar a que acabe.

### Opciones

| Opción | Qué hace | También acepta |
|---|---|---|
| `/s` | Solo analiza. Enumera lo que quitaría, con el nombre, el tamaño y el motivo de cada archivo. No quita nada. | |
| `/d` | Analiza, vuelve a comprobar y luego elimina definitivamente los archivos innecesarios. | |
| `/m` | Analiza, vuelve a comprobar y luego los mueve a la carpeta guardada en la interfaz gráfica. | |
| `/m RUTA` | Analiza, vuelve a comprobar y luego los mueve a `RUTA`, una ruta completa fuera de `C:\Windows\Installer` y de las carpetas de sistema de Windows. Ponla entre comillas si tiene algún espacio. | |
| `--help` | Muestra el uso y sale con `0`. | `/?`, `-h` |
| `--version` | Muestra la versión y sale con `0`. | `-v` |
| `--notices` | Muestra los avisos y las licencias del trabajo de terceros incluido en InstallerClean, y sale con `0`. | |

Las opciones no distinguen mayúsculas de minúsculas, así que `/S` y `/D` funcionan igual que `/s` y `/d`. Solo una de estas opciones por ejecución: no se pueden combinar, y `/s` y `/d` no llevan ninguna ruta detrás. `/noupdate` se puede añadir a cualquiera de ellas, antes o después ([Antes de meterlo en un script](#antes-de-meterlo-en-un-script)).

Toda ejecución que analiza, `/s` incluido, empieza devolviendo a su sitio cualquier archivo de instalación que un Mover o un Eliminar interrumpido haya dejado en la carpeta temporal de InstallerClean, donde Windows lo permita, y lo dice. Después `/d` y `/m` vuelven a comprobar cada archivo antes de actuar, igual que la ventana ([Cómo funciona](#cómo-funciona)).

Si se ejecuta sin argumentos, muestra el uso y sale con `1`, de modo que una tarea programada que pierda su opción falla de forma visible en lugar de no hacer nada en silencio. Una opción que no reconoce imprime una línea de error, luego el uso, y también sale con `1`. Una ruta de destino con un espacio y sin comillas se rechaza de la misma forma, en lugar de truncarse en silencio, y el mensaje te dice que la pongas entre comillas.

### Códigos de salida

Estos son los códigos que la propia herramienta documenta en `--help`:

| Código | Significa |
|---|---|
| `0` | Éxito. La ejecución hizo lo que se le pidió y nada falló. |
| `1` | Nada procesado. La ejecución falló, o se rechazó. |
| `2` | Parcial. Una parte procesada y otra no, incluido un Ctrl+C a mitad de camino, o que Windows Installer siga ocupado 30 minutos después de haber procesado algunos archivos. |
| `75` | Transitorio. Algo que se resuelve solo bloqueó la ejecución antes de procesar nada: la ventana u otra ejecución de InstallerClean tiene el bloqueo, Windows Installer sigue ocupado 30 minutos, sus registros cambian en cada comprobación, o un cambio en la carpeta espera a un reinicio. El mensaje que se imprime dice cuál. |
| `130` | Cancelado con Ctrl+C antes de procesar nada. |

`1` cubre tanto un rechazo como un fallo, y un rechazo no es un defecto: un destino que simplemente está lleno, o un valor del Registro que la aplicación no pudo leer antes de tocar nada, acaban los dos aquí. `0` significa que nada falló, no que no quede nada: `--help`, `--version` y una ejecución de solo análisis salen los tres con `0`, tanto si el análisis encontró sesenta y ocho archivos como si no encontró ninguno, y un archivo que la comprobación previa a actuar ya no confirma se deja en paz y se informa, no se cuenta como fallo.

### El registro de eventos

Cada análisis, Eliminar o Mover escribe una entrada de resultado en el registro de aplicaciones, y puede añadir uno o más avisos junto a ella. El identificador de evento es un contrato estable para las máquinas, así que un RMM puede filtrar por el número sin analizar ningún texto:

| ID | Significa |
|---|---|
| `1000` | Éxito |
| `1002` | Parcial |
| `2000` | Omitido, transitorio |
| `4000` | Fallo grave |
| `3000` | Aviso: el análisis no pudo abarcar todos los productos instalados |
| `3001` | Aviso: faltan en la carpeta archivos que Windows espera encontrar |
| `3002` | Aviso: se dejaron en paz archivos sobre los que InstallerClean no pudo estar seguro |
| `3003` | Aviso: se dejaron en paz archivos sustituidos sobre los que InstallerClean no pudo estar seguro |
| `3004` | Aviso: el análisis, o una comprobación hecha antes o durante un Mover o un Eliminar, dejó de esperar a una unidad o a un recurso compartido de red y dejó en paz los archivos que aún tenía que comprobar contra él |
| `3005` | Aviso: la herramienta de línea de comandos encontró una versión más reciente y ejecuta el comando con ella |
| `3006` | Aviso: la herramienta de línea de comandos no pudo actualizarse a una versión más reciente, y por qué |
| `3007` | Aviso: no se instaló una versión más reciente de InstallerClean en lugar de la copia que se estaba actualizando |
| `3008` | Aviso: se devolvieron a la carpeta Installer archivos que un Mover o un Eliminar anterior había dejado en la carpeta temporal de InstallerClean |
| `3009` | Aviso: aún no se pudieron devolver a su sitio archivos que un Mover o un Eliminar anterior había dejado en la carpeta temporal de InstallerClean |
| `3010` | Aviso: InstallerClean no guardó su configuración, su informe ni su registro de fallos, porque su carpeta, o la carpeta NoFaff que la contiene, es una unión de directorios o un vínculo simbólico |

El rango `3000` es un aviso y no un resultado, y no cuenta como resultado de la ejecución, con una excepción: una ejecución cancelada después de que falle su actualización escribe su `3006` como única entrada. La ventana de la aplicación y la tarea programada que devuelve los archivos a su sitio escriben también `3008` y `3009`, la ventana puede escribir `3010` igual que la línea de comandos, y la versión más reciente que arranca una actualización de cualquiera de las dos escribe `3007`. El tipo de entrada es Información cuando nada salió mal en la ejecución, y Advertencia cuando sí, `4000` incluido: no se escribe nada con nivel Error. **El registro de eventos siempre está en inglés**, sea cual sea el idioma en el que esté el equipo, para que una búsqueda de una expresión conocida tenga un objetivo estable. Lo que sí está traducido es la consola: sigue el idioma del propio equipo, y da los tamaños y las fechas según su región.

### Recetas

Guardar una auditoría en un archivo, sin quitar nada:

```
installerclean-cli /s > audit.txt
```

Movimiento mensual a `D:\InstallerBackup`, con la CLI copiada en `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

La tarea espera a que la ejecución termine y registra el código de salida como su Resultado de la última ejecución, así que un RMM puede guiarse por los códigos de arriba.

Desde PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Hecho, nada falló' }
    2       { 'Parcial, revisa la salida' }
    75      { 'Bloqueado, inténtalo más tarde' }
    default { "Fallo ($LASTEXITCODE)" }
}
```

### Antes de meterlo en un script

- **Actualizaciones antiguas entregadas a instalaciones nuevas.** Si tus equipos reciben las actualizaciones mediante WSUS o un punto de instalación compartido, lee primero [esta nota](#sysadmins).
- **Necesita permisos elevados.** Todos los modos, `/s` incluido. Desde un símbolo del sistema sin elevar, Windows se niega a iniciarlo y le devuelve `740` a tu shell.
- **La carpeta guardada en la interfaz gráfica es por usuario.** Una tarea que se ejecute como SYSTEM o con una cuenta de servicio no la verá, así que esas ejecuciones tienen que pasar `/m RUTA`.
- **SYSTEM llega a la red como la cuenta del equipo**, así que un destino `\\servidor\recurso` necesita que se le den derechos a esa cuenta.
- **Se actualiza a sí mismo.** Antes de analizar, comprueba en GitHub si hay una versión más reciente y, si la hay, la descarga y ejecuta el comando con ella. Sin nadie en una consola a quien preguntar (una tarea programada, o la salida redirigida), se actualiza sin preguntar. Añade `/noupdate` para quedarte con la versión que tienes, o desactiva la comprobación automática de actualizaciones en Acerca de para la cuenta con la que se ejecuta la tarea.
- **`/d` y `/m` esperan a Windows Installer.** Si está ocupado (una instalación en curso o sin terminar, o su servicio todavía en marcha tras una), esperan, antes del primer archivo y de nuevo cada vez que se ocupa durante la ejecución. Si sigue ocupado 30 minutos sin interrupción, la ejecución se detiene: con `75` si aún no se había intentado ningún archivo, con `1` si un archivo falló y ninguno se había procesado, con `2` si ya se habían procesado algunos archivos. Un cambio en la carpeta que espera a un reinicio no se espera: la ejecución sale con `75` enseguida. Dale a una tarea programada o a un trabajo de RMM un límite de tiempo bastante superior a 30 minutos.
- **`/s` se ejecuta junto a la aplicación de escritorio.** No toma el bloqueo de todo el equipo, así que puedes analizar con la aplicación abierta. Si otra ejecución de InstallerClean está devolviendo archivos a su sitio en ese momento, `/s` la espera hasta un minuto y luego analiza de todos modos. `/d` y `/m` toman el bloqueo y salen con `75` enseguida si la ventana de la aplicación está abierta, o si lo tiene otra ejecución de InstallerClean o el desinstalador.
- **Todo va a stdout**, los errores incluidos, una vez que ha arrancado. Guíate por el código de salida en lugar de analizar el texto. Los rechazos en un equipo donde no puede ejecutarse (Windows 10 anterior a la versión 1607, o sin .NET Framework 4.8), y el de un archivo de configuración colocado a su lado, van a stderr y salen con `1`.
- **Mover rechaza en lugar de renombrar.** Si el destino ya tiene un archivo con ese nombre, ese archivo se queda en la caché y se nombra en la salida, y el resto del lote se mueve igualmente. Una ejecución en la que todos los archivos chocan no procesa nada y sale con `1`.
- **Nada vacía la carpeta de copia de seguridad.** `/m` solo añade. Vaciarla te toca a ti.
- **`taskkill /pid` no es una cancelación limpia.** La siguiente ejecución recupera el bloqueo de instancia única. Una ejecución terminada a la fuerza mientras un archivo está en la carpeta temporal de InstallerClean lo deja ahí hasta que el siguiente análisis o el siguiente inicio lo devuelva a su sitio.
- **La primera ejecución da de alta un origen del registro de eventos**, en `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Déjalo ahí: el Visor de eventos lee la descripción de una entrada a través de su origen, así que quitarlo convierte cada entrada que la herramienta ya ha escrito en un error de origen desconocido.

### Por qué `installerclean-cli` y no `installerclean.exe`

`InstallerClean.exe` es la ventana y no hace caso de los argumentos de línea de comandos. `installerclean-cli.exe` es un proceso de consola de verdad, así que bloquea el símbolo del sistema hasta que termina, y admite redirecciones y canalizaciones como cualquier otro. El instalador instala los dos. La descarga portable es solo la interfaz gráfica; descarga `installerclean-cli.exe` por separado desde la [página de versiones](../../releases/latest) si quieres la línea de comandos sin la ventana.

<a id="sysadmins"></a>
### Si gestionas equipos mediante WSUS o un punto de instalación compartido

*Si tus equipos reciben sus actualizaciones solo de Windows Update o de los actualizadores propios de los programas, esto no va contigo: le dan a un programa la actualización más reciente, y la más reciente funciona.*

**Qué podría pasar.** InstallerClean comprueba los programas del equipo cuando analiza. Un programa instalado o reinstalado después, si luego recibe una actualización antigua que otra más nueva había sustituido, podría no instalarse, porque la copia que Windows conservó de esa actualización antigua ya no está. Solo afecta a los archivos que aparecen en la lista como Sustituidos. Solo se ha conseguido que ocurra con programas de prueba creados para ello, y nadie ha informado de que haya ocurrido.

**Si va contigo.** Va contigo si las instalaciones nuevas de tus equipos reciben sus actualizaciones de algún sitio que aún conserva otras más antiguas, ya sustituidas:

- un punto de instalación compartido con una carpeta Updates (Office 2007, 2010, 2013 y 2016 se pueden configurar así);
- WSUS o Configuration Manager, con actualizaciones sustituidas que siguen aprobadas;
- un script o un paquete que instala una lista fija de actualizaciones `.msp`;
- un archivo de actualización antiguo aplicado a mano a un programa instalado después de la limpieza.

**Qué hacer.** Una de estas opciones:

- primero quita las actualizaciones antiguas y sustituidas de la carpeta de instalación, de las aprobaciones de WSUS o de la lista de actualizaciones, dejando solo las actuales, y luego ejecuta InstallerClean. WSUS permite rechazar las actualizaciones sustituidas, Configuration Manager las hace caducar pasado un tiempo, y para Office 2013 y 2016 Microsoft publica una lista de las últimas actualizaciones;
- o usa Mover, y conserva la copia de seguridad: si una instalación falla entonces, devuelve los archivos a `C:\Windows\Installer` y vuelve a ejecutar la instalación;
- o no uses InstallerClean en esos equipos.

## Accesibilidad

InstallerClean está hecho para ser plenamente utilizable con el teclado y con un lector de pantalla.

- **Manejable por completo con el teclado.** Todo lo que hace la aplicación se alcanza desde el teclado, y las columnas de las ventanas de detalle también se ordenan desde el teclado, así que aquí nada necesita ratón. Los botones de la barra de título se comportan como los de Windows y se alcanzan con Alt+Espacio o Alt+F4. El foco del teclado permanece visible dondequiera que esté.
- **Narrador y Acceso por voz.** Cada control está etiquetado, y la palabra visible en un botón es la palabra que lo activa por voz. Cuando termina un Mover o un Eliminar, el resultado se lee en voz alta.
- **Hecho para leerse.** El texto cumple el contraste WCAG AA en todo el tema oscuro.

Si algo de aquí te estorba, [abre un issue](../../issues). Trato cualquier problema de accesibilidad como un bug.

## Política de firma de código

InstallerClean ha sido aceptado por la [SignPath Foundation](https://signpath.org) para la firma de código gratuita, un programa que firma software de código abierto para que deje de llegar a tu equipo de un editor desconocido. El certificado en sí todavía no se ha emitido, así que hoy las descargas de aquí no están firmadas y Windows avisará de ello.

Cuando se emita, cada versión llevará la línea que pide SignPath: «free code signing provided by SignPath.io, certificate by SignPath Foundation». El certificado pertenece a la fundación y no a mí, porque un certificado tiene que emitirse a nombre de una entidad jurídica y un proyecto de una sola persona no lo es. Eso no significa que InstallerClean sea suyo, ni que participen en él más allá de la firma.

**Roles.** InstallerClean tiene un solo responsable. Quienes hacen commits y quienes revisan, es decir, quién puede meter código en el proyecto: yo. Quienes aprueban, es decir, quién puede autorizar que se firme una versión: yo.

## Privacidad

La primera vez que ejecutas InstallerClean en un PC, la pantalla de resultados tiene una casilla «Enviar informe anónimo», y el informe se envía cuando cierras esa pantalla, a menos que la desmarques. En raras ocasiones, una ejecución posterior ofrece un único informe de seguimiento, para que yo pueda ver si los archivos que la primera ejecución tuvo que dejar en paz se pudieron limpiar la segunda vez. El informe dice qué encontró el análisis, qué dejó en paz y por qué, si moviste o eliminaste, cuánto espacio liberó eso, cuánto tardó y lo que haya fallado, junto con la versión de la aplicación, el idioma en el que la lees, el idioma en el que está configurado Windows, tu versión de Windows y un código aleatorio creado para el informe, para que solo se cuente una vez si se envía más de una vez. Ningún nombre de archivo, ningún nombre de carpeta, ningún nombre de cuenta, nada que identifique tu equipo y nada que permita relacionar dos informes entre sí. La pequeña «i» junto a la casilla enumera lo que contiene el informe, y «Ver exactamente qué se envía» te muestra el propio informe. Con los informes se dibuja el gráfico de la parte superior de esta página, para que cualquiera pueda ver cuánto espacio recupera realmente la gente. También me dicen si la aplicación funciona, y qué está dejando en paz, en equipos que no son el mío.

Sin anuncios. Las únicas otras conexiones son una comprobación de versión al arrancar la aplicación (una petición a GitHub que puedes desactivar en la ventana Acerca de) y los botones que enlazan a GitHub y a una página donde puedes donar si te sientes generoso. La [política de privacidad](PRIVACY.md) completa (en inglés).

## Lo que no hace

- WinSxS (`C:\Windows\WinSxS`) es una carpeta distinta con reglas distintas. Para esa, ejecuta `Dism /Online /Cleanup-Image /StartComponentCleanup` desde un símbolo del sistema elevado.
- Sin servicio en segundo plano y sin limpieza automática. La aplicación se ejecuta solo cuando tú la inicias. Si un Mover o un Eliminar se interrumpe, una tarea de inicio devuelve los archivos a su sitio y luego desaparece.
- No cambia tus programas instalados ni la base de datos de Windows Installer, solo los lee. Escribe dos cosas en el Registro: el alta única del origen de eventos que permite que sus entradas aparezcan en el registro de eventos de Windows, que hace el primero que escriba una entrada (la herramienta de línea de comandos, la aplicación o la tarea programada que devuelve los archivos a su sitio), y un valor que deja constancia de que el PC ha tenido su primera ejecución, para que el primer informe anónimo se ofrezca una sola vez.
- Hace dos tipos de conexión por su cuenta: una comprobación rápida de la página de versiones de GitHub cuando lo ejecutas, para ver si hay una más reciente (puedes desactivarla en Acerca de), y un informe anónimo de la primera ejecución en un PC y, en raras ocasiones, uno de seguimiento (números sobre la ejecución, nada que te nombre a ti ni a tus archivos), a menos que desmarques su casilla. Todo lo demás solo ocurre cuando se lo pides: enlaces a la documentación de GitHub y a una página de donaciones, que se abren en tu navegador si los pulsas.
- Sin barras de herramientas, sin software incluido, sin adware.

## Alternativas

Si ya has buscado esta carpeta antes, lo más probable es que la herramienta que hayas encontrado sea [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Hizo este trabajo primero, lo hizo durante una década antes de que InstallerClean existiera, sigue funcionando bien, e InstallerClean no existiría sin él.

Hice InstallerClean porque PatchCleaner es de código cerrado, no se actualiza desde marzo de 2016 y excluye los archivos de Adobe por defecto. Esa exclusión está ahí por un buen motivo, y HomeDev lo dijo claramente en las notas de la versión de entonces:

> *«Hay un problema conocido en versiones anteriores por el que PatchCleaner identifica erróneamente los parches de Adobe Acrobat Reader como no necesarios. Adobe hace algo propio en su actualización automática, de modo que, si PatchCleaner quita los parches "huérfanos" del directorio del instalador, las actualizaciones automáticas de Adobe Reader ya no se instalan correctamente.»*
>
> [Notas de la versión 1.4.0.0 de PatchCleaner](https://www.homedev.com.au/free/patchcleaner) (traducido del inglés)

El filtro que entró con esa versión busca la palabra «Acrobat» en los metadatos de un archivo y en su firma. En los equipos donde Acrobat es el que más ocupa, ahí puede estar la mayor parte del espacio:

> *«He descargado PatchCleaner para borrar los archivos `.msp` huérfanos, pero al parecer esto solo liberaría 250 MB de espacio. 29 GB de los archivos están "excluidos por filtros", así que PatchCleaner no parece servir de ayuda.»*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (traducido del inglés)

La diferencia entre las dos herramientas está en lo que cada una le pide a Windows, no en una diferencia de opinión sobre Adobe. La lista que Windows Installer lleva de los parches *aplicados* de un producto deja fuera los que un parche más nuevo ha sustituido, así que una herramienta que lea esa lista se encuentra el archivo de un parche sustituido como un archivo sin reclamar, igual que cualquier otro. El filtro de exclusión es lo que atrapa los de Adobe por el nombre. En cambio, InstallerClean le pregunta a Windows por el estado de los parches, de modo que un parche sustituido llega etiquetado como tal, y lo que se hace con él se decide por lo que Windows registra sobre él y no por lo que diga su nombre. Así es como se comparan las dos:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Última actualización | 2026 (activo) | 3 de marzo de 2016 |
| Código fuente | Código abierto (Apache 2.0) | Código cerrado |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | API de Windows Installer de `msi.dll` (en proceso) | COM de Windows Installer (fuera de proceso, mediante VBScript) |
| Parches sustituidos | Se identifican a partir de los registros de parches de Windows Installer | No se distinguen de los archivos sin reclamar |
| Archivos de Adobe | Los parches sustituidos se detectan y se etiquetan | Excluidos por un filtro de nombre, activado por defecto |

> **Nota sobre `Win32_Product`:** El enfoque común pero defectuoso para enumerar los productos instalados es `Win32_Product` (WMI), que [desencadena operaciones de reparación de MSI](https://gregramsey.net/2012/02/20/win32_product-is-evil/) en cada producto durante la enumeración. Tanto InstallerClean como PatchCleaner lo evitan. InstallerClean llama a la API de Windows Installer de `msi.dll`; PatchCleaner ejecuta un script auxiliar que usa el objeto COM de Windows Installer. Ese script se llama `WMIProducts.vbs`, lo que hace pensar lo contrario, pero el archivo es el script de ejemplo de la propia Microsoft con una modificación, y pregunta a Windows Installer y no a WMI. Su nombre es lo único engañoso que tiene.

<a id="recovery"></a>
## Si te llega a faltar un archivo de `C:\Windows\Installer`

Si te falta un archivo de esa carpeta, el programa al que pertenecía sigue funcionando con normalidad. Pero cuando intentes actualizar o desinstalar ese programa lo más probable es que falle. Windows va a buscar el archivo, no lo encuentra, y el paso se detiene.

InstallerClean incluye un archivo en la lista de los que puedes eliminar sin riesgo solo cuando no hace falta, pero la aplicación sí sabe cuándo falta un archivo, así que señala los que encuentra con un triángulo de advertencia y un enlace que apunta aquí. Esto es lo que hay que hacer para intentar reparar el programa:

- Averigua el número de versión de tu programa instalado (Configuración, Aplicaciones, Aplicaciones instaladas)
- Descarga el instalador **de esa versión** de su fabricante. Uno más nuevo no servirá, y desinstalar primero tampoco: los dos tienen que quitar lo que está instalado antes de poder seguir, y quitarlo es justo el paso que necesita el archivo que falta.
- Ejecuta ese instalador
- Eso debería restaurar el archivo y dejar tu configuración intacta. Pulsa **Volver a analizar** en InstallerClean y, si ha funcionado, el aviso habrá desaparecido.

Aun así, Microsoft no garantiza que vaya a funcionar. Lo que sigue es su propia versión, más completa:

<details>
<summary>La posición más completa de Microsoft</summary>

*Las citas de Microsoft que aparecen a continuación se reproducen en su versión original en inglés.*

Guía completa: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Puede que no se manifieste de inmediato:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*Los archivos son únicos en cada equipo, así que no puedes copiar uno desde otro PC:*
> "Missing files cannot be copied between computers because the files are unique."

*Si tienes una copia de seguridad hecha antes de que el archivo desapareciera, Microsoft enumera cuatro vías, en este orden:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*Y el pero de las cuatro. Esto se refiere a una copia de seguridad del sistema, no de una carpeta a la que hayas movido archivos tú: esos puedes volver a copiarlos sin más, confirmando la solicitud de administrador que Windows muestra al copiar dentro de la carpeta.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*La recuperación recomendada, y sus límites sin rodeos:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Si InstallerClean llega a ser el motivo de que falte un archivo, quiero saberlo. [Abre un issue](../../issues) y lo arreglaré.

## Requisitos

- Windows 10 (versión 1607 / compilación 14393 o posterior) o Windows 11
- .NET Framework 4.8, que Windows 10 incluye desde la versión 1903 y Windows 11 siempre tiene. En un Windows 10 anterior que no lo tenga, el instalador y la aplicación lo dicen y enlazan a la descarga de Microsoft.
- Windows de 64 bits. El instalador no se instalará en 32 bits y te lo dirá.
- Derechos de administrador, para el instalador y para la aplicación (solo un administrador puede cambiar `C:\Windows\Installer`)

Consulta [Descarga](#descarga) para las variantes setup, portable y CLI.

## Compilar desde el código fuente

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Ejecutar las pruebas:

```
dotnet test src/InstallerClean.Tests/
```

## Contribuir

¿Has encontrado un bug o tienes una sugerencia? [Abre un issue](../../issues) o inicia una [discusión](../../discussions). Las pull requests son bienvenidas. Ejecuta `dotnet test` antes de enviar.

La aplicación, el instalador, la línea de comandos y este README están en 17 idiomas, y además hay un README en árabe. En la aplicación, el instalador y la línea de comandos, el japonés y el neerlandés los aportaron completos coolvitto y RijckAlex, y el italiano es una traducción automática mía corregida y aprobada por bovirus, los tres hablantes nativos; el resto son traducciones automáticas mías. Todos los README son míos, en todos los idiomas. Les he dedicado mucho esfuerzo, pero no serán perfectos, y decidí publicarlos tal cual en lugar de retenerlos hasta que un hablante nativo pudiera revisar cada uno. Si hablas inglés y uno de estos idiomas y ves algo que se pueda mejorar, me encantaría saberlo, en un [issue](../../issues/new?template=translation_review.md), una pull request o una [discusión](../../discussions).

## Apoyar el proyecto

Si InstallerClean te libera algo de espacio y te sientes generoso, agradecería mucho una [pequeña donación](https://nofaff.netlify.app/support). Hay un botón ❤️ en la aplicación que lleva al mismo sitio. Cualquier cantidad se recibirá con gratitud. Muchísimas gracias a todos los que han donado hasta ahora. Ha sido una enorme cantidad de trabajo y me alegra que haya merecido la pena.

## Historial de estrellas

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Gráfico de líneas de las estrellas de InstallerClean en GitHub a lo largo del tiempo" src="docs/star-history-light.svg" width="800" />
</picture>

## Licencia

[Apache 2.0](LICENSE)

InstallerClean incluye fuentes, iconos y código de otros proyectos, cada uno con su propia licencia, todos enumerados en [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Cada descarga lleva el texto de ese archivo: la aplicación lo muestra desde su ventana «Acerca de», e `installerclean-cli --notices` lo imprime.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). ¡Que la disfrutes!
