# InstallerClean in Español (Spanish)

The text of InstallerClean's interface and command-line tool in English on the left, with the Spanish translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Spanish can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.es.resx`](../../src/InstallerClean.Core/Resources/Strings.es.resx), so do not edit it by hand. The Spanish translation itself lives in [`gen-strings-es.mjs`](../../scripts/translations/gen-strings-es.mjs).

Where Spanish needs a different form of a line for some counts, the form is in a row of its own directly under the line, marked _(one form)_, _(few form)_ or _(many form)_. The app shows it in place of that line at the counts it is written for.

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Español |
| --- | --- |
| InstallerClean | InstallerClean |
| About | Acerca de |
| Files left alone | Archivos que se han dejado en paz |
| Unneeded files that are safe to delete | Archivos innecesarios que puedes eliminar sin riesgo |
| The anonymous report | El informe anónimo |
| InstallerClean couldn't read the report. | InstallerClean no pudo leer el informe. |
| Third-party notices | Avisos de terceros |

## Section headings

| English | Español |
| --- | --- |
| PATCHES | PARCHES |
| PRODUCT DETAILS | DETALLES DEL PRODUCTO |
| BACKUP FOLDER | CARPETA DE COPIA DE SEGURIDAD |
| SAY THANKS | DAR LAS GRACIAS |

## Buttons and actions

| English | Español |
| --- | --- |
| _About | _Acerca de |
| Copy | Copiar |
| Cut | Cortar |
| Paste | Pegar |
| Select all | Seleccionar todo |
| _Browse... | E_xaminar... |
| _Cancel | _Cancelar |
| Carry on _without it | Continuar _sin esperar |
| Check for _updates | _Buscar actualizaciones |
| _Close | _Cerrar |
| _Close without tipping | _Cerrar sin dejar propina |
| _Delete permanently | _Eliminar definitivamente |
| _Done | _Listo |
| Details | Detalles |
| _Leave a tip | _Dejar una propina |
| Leave a tip | Dejar una propina |
| _Leave a tip | _Dejar una propina |
| Leave a _star on GitHub | Deja una e_strella en GitHub |
| Apache 2.0 licence | Licencia Apache 2.0 |
| _Move | _Mover |
| Path to folder if you move rather than delete. | Ruta a la carpeta si mueves en lugar de eliminar. |
| _Re-scan | _Volver a analizar |

## About window

| English | Español |
| --- | --- |
| Guide and FAQ | Guía y preguntas frecuentes |
| What's new in this version | Novedades de esta versión |
| Report a problem | Informar de un problema |
| Third-party notices | Avisos de terceros |
| Check for updates automatically | Buscar actualizaciones automáticamente |

## Field labels

| English | Español |
| --- | --- |
| Reason | Motivo |
| Author | Autor |
| Application | Aplicación |
| Title | Título |
| Subject | Asunto |
| Keywords | Palabras clave |
| Signing certificate | Certificado de firma |
| File size | Tamaño del archivo |
| Comment | Comentario |
| Product name | Nombre del producto |
| File | Archivo |
| Size | Tamaño |
| Patches | Parches |
| (unknown) | (desconocido) |
| (no program) | (sin programa) |
| (patches only) | (solo parches) |
| missing | ausente |

## Status and progress

| English | Español |
| --- | --- |
| Scanning... | Analizando... |
| Cancelling... | Cancelando... |
| Starting scan... | Iniciando el análisis... |
| Asking Windows about installed software... | Consultando a Windows el software instalado... |
| Scanning installer cache folder... | Analizando la carpeta de la caché de instalación... |
| Checking registry for additional packages... | Comprobando el registro en busca de paquetes adicionales... |
| Matching files against installed programs... | Comparando los archivos con los programas instalados... |
| {0} of {1} | {0} de {1} |
| Checking remaining files... | Comprobando los archivos restantes... |
| Waiting for drive {0} to respond... | Esperando a que responda la unidad {0}... |
| Waiting for {0} to respond... | Esperando a que responda {0}... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | Esperando a que InstallerClean termine de devolver archivos de una operación anterior de Mover o Eliminar... |
| Any file InstallerClean can't check without it will be left alone. | Cualquier archivo que InstallerClean no pueda comprobar sin ello se dejará en paz. |
| Scan complete ({0}) | Análisis completado ({0}) |
| Found {0} {1} you can safely delete. | Se encontraron {0} {1} que puedes eliminar sin riesgo. |
| Preparing destination folder... | Preparando la carpeta de destino... |
| Moving unneeded files... | Moviendo archivos innecesarios... |
| Deleting unneeded files... | Eliminando archivos innecesarios... |
| Waiting for Windows Installer to finish... | Esperando a que Windows Installer termine... |
| Waiting for Windows Installer to stop... | Esperando a que Windows Installer se detenga... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer sigue en ejecución en este PC. Normalmente se detiene solo en unos minutos, y entonces InstallerClean continúa. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Si Windows Update está instalando actualizaciones, deja que termine. Si hay abierta una ventana de instalación de algún programa, termina la instalación o ciérrala. |
| Or cancel, and try again later. | O cancela e inténtalo más tarde. |
| Waiting so far: {0} | Tiempo de espera hasta ahora: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | Esperando a una instalación que no ha terminado. Si no se está instalando nada, cancela y reinicia Windows. |
| Checking the remaining files again... | Volviendo a comprobar los archivos restantes... |
| Move cancelled. {0} of {1} {2} processed. | Movimiento cancelado tras procesar {0} de {1} {2}. |
| Delete cancelled. {0} of {1} {2} processed. | Eliminación cancelada tras procesar {0} de {1} {2}. |
| {0}. Details are in {1}. | {0}. Detalles en {1}. |
| {0}. The crash log could not be written. | {0}. No se pudo escribir el archivo crash.log. |
| {0}. Details are in {1}. | {0}. Detalles en {1}. |
| {0}. The crash log could not be written. | {0}. No se pudo escribir el archivo crash.log. |
| Access denied. Windows refused the scan. | Acceso denegado. Windows rechazó el análisis. |
| Scan stopped. | Análisis detenido. |
| Scan cancelled. | Análisis cancelado. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | InstallerClean no pudo leer su configuración guardada esta vez, así que no se muestran tu carpeta de copia de seguridad ni tus demás opciones. Cierra InstallerClean y ábrelo de nuevo para recuperarlas. |
| Ready | Listo |
| Scan failed ({0}). Details in {1}. | Análisis fallido ({0}). Detalles en {1}. |
| Scan failed ({0}). The crash log could not be written. | Análisis fallido ({0}). No se pudo escribir el archivo crash.log. |

## Main screen text

| English | Español |
| --- | --- |
| Any unneeded files below are safe to delete. | Cualquier archivo innecesario de los de abajo se puede eliminar sin riesgo. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Están en {InstallerFolder}. InstallerClean pregunta a Windows por cada programa instalado: un archivo aparece en la lista de los que puedes eliminar sin riesgo cuando ningún programa lo reclama ({0}), o cuando un parche más nuevo lo ha sustituido y ningún programa podría volver atrás hasta él ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Muévelos a una carpeta de copia de seguridad que elijas y luego elimina esa carpeta cuando estés convencido de que tus programas siguen actualizándose y desinstalándose con normalidad. Devolverlos a {InstallerFolder} lo restaura todo. O elimínalos definitivamente ahora. |
| Nothing scanned yet. | Aún no se ha analizado nada. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Pulsa Volver a analizar para revisar {InstallerFolder} en busca de archivos de instalación que ya no necesita ningún programa. |
| Nothing to show until the next scan. | Nada que mostrar hasta el próximo análisis. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | El análisis que se ejecuta después de Mover o Eliminar no terminó, así que no hay ninguna lista que mostrar. Pulsa Volver a analizar para analizar {InstallerFolder} otra vez. |
| What stopped it is recorded in {0}. | Lo que lo detuvo queda registrado en {0}. |
| These files can't be cleaned up right now. | Estos archivos no se pueden limpiar ahora mismo. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Algo está usando Windows Installer en este momento, como Windows Update o un programa que se está instalando o desinstalando. Mover y Eliminar están en pausa mientras eso ocurre, así que InstallerClean no tocará {InstallerFolder} hasta que termine. Después, usa Volver a analizar y estarán de nuevo disponibles. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows le negó a InstallerClean el permiso para comprobar si Windows Installer está ocupado, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si Windows sigue negándolo, este no es un equipo que InstallerClean pueda limpiar. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean no pudo comprobar si Windows Installer está ocupado, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si sigue sin poder comprobarlo, este no es un equipo que InstallerClean pueda limpiar. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean no pudo comprobar si Windows Installer está ocupado, porque Windows dio un error: {0} (error {1}). Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si sigue sin poder comprobarlo, este no es un equipo que InstallerClean pueda limpiar. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer sigue en ejecución, como ocurre durante unos minutos después de instalar, actualizar o desinstalar un programa, y mientras quede abierta la ventana de un instalador. Hasta que se detenga, InstallerClean no moverá ni eliminará nada. Cierra cualquier instalador que tengas abierto, espera unos minutos y luego pulsa Volver a analizar. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Una instalación anterior de Windows Installer no ha terminado, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. Una instalación que espera un reinicio continúa tras el reinicio, y la próxima vez que inicies InstallerClean, volverá a comprobarlo. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows tiene un cambio en {InstallerFolder} esperando al próximo reinicio, así que Mover y Eliminar están en pausa. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows tiene un cambio de archivos esperando al próximo reinicio e InstallerClean no puede saber a qué archivos afecta, así que no puede descartar que estén en {InstallerFolder}. Mover y Eliminar están en pausa. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean no pudo leer una de las opciones de Windows que comprueba antes de tocar {InstallerFolder}, así que no puede saber si Windows Installer está ocupado o tiene trabajo esperando a un reinicio. Mover y Eliminar están en pausa. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si la opción sigue sin poder leerse, este no es un equipo que InstallerClean pueda limpiar. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer tiene algo sin terminar, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Cuando se haya resuelto, usa Volver a analizar y estarán de nuevo disponibles. |
| Select a file to view details. | Selecciona un archivo para ver sus detalles. |
| Select a product to view details. | Selecciona un producto para ver sus detalles. |
| No metadata available. | No hay metadatos disponibles. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Falta este archivo de instalación. Ahora mismo no causa ningún problema, y no lo causará hasta el día en que intentes actualizar o desinstalar el programa al que pertenece. Ese paso puede fallar entonces, porque Windows busca este archivo y no está.<br><br>Para reponerlo, necesitas el instalador de la versión que ya tienes. Consíguelo del fabricante del programa y ejecútalo sobre tu copia actual. Una versión más nueva no sirve: tendría que quitar primero la que tienes, y ese es justo el paso que necesita este archivo. Desinstalar primero tampoco funciona, por la misma razón. Esto debería restaurar el archivo y dejar tu configuración intacta, pero Microsoft no lo garantiza. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | El README [explica esta carpeta], y cómo recuperar un archivo, con las propias palabras de Microsoft. |
| (none) | (ninguno) |

## Reasons a file is unneeded

| English | Español |
| --- | --- |
| Orphaned | Huérfano |
| Superseded | Sustituido |
| Obsoleted | Obsoleto |

## Completion screen

| English | Español |
| --- | --- |
| All clean | Todo limpio |
| Nothing to clean up in {InstallerFolder} | Nada que limpiar en {InstallerFolder} |
| Scanned {0} {1} in {2} | Análisis de {0} {1} en {2} |
| No files can be deleted | No se puede eliminar ningún archivo |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Se ha dejado en paz un archivo ({2}) porque Windows indica que cambió después de que empezara el análisis. Si algo se estaba instalando o actualizando, vuelve a analizar cuando haya terminado. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | Se han dejado en paz {0} {1} ({2}) porque Windows indica que cambiaron después de que empezara el análisis. Si algo se estaba instalando o actualizando, vuelve a analizar cuando haya terminado. |
| Delete that folder when you're satisfied all is well. | Elimina esa carpeta cuando estés convencido de que todo va bien. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Elimina esa carpeta cuando estés convencido de que todo va bien. Hasta entonces no recuperarás el espacio. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Puedes eliminar la copia sobrante de un archivo de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}<br>El archivo en sí no se movió y sigue en {InstallerFolder}. Windows no permitió a InstallerClean eliminar la copia. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Puedes eliminar las copias sobrantes de archivos de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}<br>Los archivos en sí no se movieron y siguen en {InstallerFolder}. Windows no permitió a InstallerClean eliminar las copias. |
| {0} freed | {0} liberados |
| {0} moved | {0} movidos |
| Nothing was moved | No se movió nada |
| Nothing was deleted | No se eliminó nada |
| {0} file could not be moved. | No se pudo mover {0} archivo. |
| {0} files could not be moved. | No se pudieron mover {0} archivos. |
| {0} file could not be deleted. | No se pudo eliminar {0} archivo. |
| {0} files could not be deleted. | No se pudieron eliminar {0} archivos. |
| {0} {1} moved to: {2} | {0} {1} movido a: {2} |
| {0} {1} moved to: {2} | {0} {1} movidos a: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} archivo dejado en paz. El análisis lo incluyó en la lista de archivos que puedes eliminar sin riesgo, pero la comprobación final antes de mover o eliminar no pudo confirmarlo. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} archivos dejados en paz. El análisis los incluyó en la lista de archivos que puedes eliminar sin riesgo, pero la comprobación final antes de mover o eliminar no pudo confirmarlo. |
| Moved {0} of {1} {2} to {3} before you cancelled. | Cancelaste tras mover {0} de {1} {2} a {3}. |
| Permanently deleted {0} of {1} {2} before you cancelled. | Cancelaste tras eliminar definitivamente {0} de {1} {2}. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Deshacerlo es sencillo. Muévelos de vuelta a {InstallerFolder} y todo quedará como estaba. |
| {0} {1} permanently deleted | {0} {1} eliminado definitivamente |
| {0} {1} permanently deleted | {0} {1} eliminados definitivamente |
| Any tip is much appreciated | Cualquier propina se agradece mucho |
| Send _anonymous report | Enviar informe _anónimo |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Este es un informe complementario del primer informe de este PC. En aquella primera ejecución hubo que dejar en paz algunos archivos porque puede que Windows Installer estuviera ocupado o tuviera tareas pendientes de un reinicio. Este informe muestra cómo ha ido la ejecución de hoy, para que yo pueda ver si esta vez se pudieron limpiar esos archivos. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | El informe añade tu resultado a [este gráfico] en GitHub, que muestra cuánto espacio están recuperando las personas con InstallerClean. También incluye estos datos técnicos, que me ayudan a detectar errores: |
| How much space was freed, and how many files were moved or deleted | Cuánto espacio se liberó y cuántos archivos se movieron o eliminaron |
| How long the scan took, and how long a Move or Delete took and whether it finished | Cuánto tardó el análisis, y cuánto tardó Mover o Eliminar y si terminó |
| How many files were left alone, and why | Cuántos archivos se dejaron en paz y por qué |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Qué Windows tienes y en qué idioma está configurado, y qué versión de InstallerClean ejecutaste |
| Anything that went wrong | Cualquier cosa que haya fallado |
| How many files your first run left alone, and why (only in a rare follow-up report) | Cuántos archivos dejó en paz tu primera ejecución, y por qué (solo en un informe complementario, que es poco frecuente) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Un código aleatorio creado para este informe, para que solo se cuente una vez si se envía más de una vez |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | Salvo ese código, cada uno de estos datos es un número o una etiqueta. Nada del informe te identifica a ti, a tu PC, tus archivos ni tus programas, y nunca veo tu dirección IP. |
| See exactly what's sent | Ver exactamente qué se envía |

## Summaries and counts

| English | Español |
| --- | --- |
| {0} file left alone | {0} archivo dejado en paz |
| {0} files left alone | {0} archivos dejados en paz |
| {0} unneeded file to clean up | {0} archivo innecesario para limpiar |
| {0} unneeded files to clean up | {0} archivos innecesarios para limpiar |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows tiene un registro de {0} archivo que no está en {InstallerFolder}: {1}. En el día a día no causa problemas, pero una actualización o desinstalación de ese programa puede fallar. Abre Detalles para saber qué hacer. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows tiene registros de {0} archivos que no están en {InstallerFolder}: {1}. En el día a día no causan problemas, pero una actualización o desinstalación de esos programas puede fallar. Abre Detalles para saber qué hacer. |
| {0} other program | {0} programa más |
| {0} other programs | {0} programas más |
| {0} file with no program named in the records | {0} archivo sin ningún programa nombrado en los registros |
| {0} files with no program named in the records | {0} archivos sin ningún programa nombrado en los registros |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean dejó de esperar a la unidad {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa unidad. Pulsa Volver a analizar cuando vuelva a responder con normalidad. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean dejó de esperar a {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa ubicación. Pulsa Volver a analizar cuando vuelva a responder con normalidad. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean dejó de esperar a más de una unidad o recurso compartido ({0}), así que dejó en paz cualquier archivo que no pudiera comprobar sin ellos. Pulsa Volver a analizar cuando vuelvan a responder con normalidad. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Windows Installer estaba ocupado cuando empezó el análisis, por ejemplo con Windows Update o con un programa que se estaba instalando o desinstalando, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Pulsa Volver a analizar cuando Windows Installer haya terminado. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Una instalación anterior de Windows Installer no había terminado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que esa instalación termine. Reinicia Windows. Una instalación que espera un reinicio continúa tras el reinicio, y la próxima vez que inicies InstallerClean, volverá a comprobarlo. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Windows tenía un cambio en {InstallerFolder} esperando al próximo reinicio cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Windows tenía un cambio de archivos esperando al próximo reinicio cuando empezó el análisis, e InstallerClean no pudo saber a qué archivos afecta, así que dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean no pudo leer una opción de Windows que comprueba, así que no pudo saber si Windows Installer estaba ocupado o tenía trabajo esperando a un reinicio cuando empezó el análisis. InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis. Windows dio un error: {0} (error {1}). InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Windows Installer tenía algo sin terminar cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que eso termine. Pulsa Volver a analizar cuando haya terminado. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | El reloj de este equipo retrocedió o se atrasó mientras se ejecutaba el análisis, así que InstallerClean dejó en paz los archivos de los que no pudo saber si se acababan de añadir o modificar. Pulsa Volver a analizar. |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean no pudo devolver este archivo de instalación a {InstallerFolder}: {0}<br>Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación. Una operación anterior de Mover o Eliminar dejó este archivo allí, y puede que Windows Installer todavía lo necesite para reparar, cambiar o desinstalar un programa.<br>Puedes moverlo tú mismo de vuelta a {InstallerFolder}. Si Windows indica que ya hay allí un archivo con el mismo nombre, elige “Omitir este archivo”. InstallerClean también intenta devolverlo cada vez que hace un análisis. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean no pudo devolver estos archivos de instalación a {InstallerFolder}: {0}<br>Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación. Una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite para reparar, cambiar o desinstalar un programa.<br>Puedes moverlos tú mismo de vuelta a {InstallerFolder}. Si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”. InstallerClean también intenta devolverlos cada vez que hace un análisis. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean no pudo terminar de devolver los archivos de instalación que una operación anterior de Mover o Eliminar había apartado en su carpeta temporal en {InstallerFolder}. Lo vuelve a intentar cada vez que hace un análisis. |
| {0} of {1} {2} | {0} de {1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} para limpiar ({2}) |
| {0} file left alone ({1}) | {0} archivo dejado en paz ({1}) |
| {0} files left alone ({1}) | {0} archivos dejados en paz ({1}) |
| {0} missing | {0} ausente |
| {0} missing | {0} ausentes |

## Confirmation dialogs

| English | Español |
| --- | --- |
| Move {0} {1} ({2})? | ¿Mover {0} {1} ({2})? |
| This file will be moved to: | Este archivo se moverá a: |
| These files will be moved to: | Estos archivos se moverán a: |
| Delete {0} {1} ({2})? | ¿Eliminar {0} {1} ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Este archivo se eliminará definitivamente. Es seguro hacerlo, pero si quieres una copia, usa Mover en su lugar. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Estos archivos se eliminarán definitivamente. Es seguro hacerlo, pero si quieres una copia, usa Mover en su lugar. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Esa carpeta está en la misma unidad, así que el espacio no volverá hasta que la elimines. Elige una carpeta en otra unidad si quieres el espacio de inmediato. |

## Error messages

| English | Español |
| --- | --- |
| This is also recorded in {0}. | Esto también queda registrado en {0}. |
| Access denied | Acceso denegado |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows le negó el acceso a InstallerClean, así que se detuvo. No se ha eliminado nada.<br><br>InstallerClean ya se estaba ejecutando como administrador, así que volver a iniciarlo de esa forma no servirá de nada. Windows no dice nada más sobre qué denegó el acceso, así que no hay nada concreto que puedas probar. |
| InstallerClean stopped | InstallerClean se detuvo |
| Scan failed | Análisis fallido |
| Nothing has been removed. | No se ha eliminado nada. |
| No file has been listed as safe to delete and nothing has been removed. | No se ha incluido ningún archivo en la lista de los que puedes eliminar sin riesgo y no se ha quitado nada. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | No se pudieron leer algunos de los registros de Windows Installer en este PC, así que InstallerClean no puede saber qué archivos de {InstallerFolder} siguen siendo necesarios, y se ha detenido. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer no dejó que InstallerClean enumerara lo que hay instalado. InstallerClean ya se estaba ejecutando como administrador, así que volver a ejecutarlo como administrador no cambiará nada. Sin esa lista no hay forma segura de saber qué archivos en caché siguen haciendo falta, así que InstallerClean se detuvo. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer no pudo darle a InstallerClean una lista legible de los programas instalados: leyó {1} {2} y luego una entrada llegó ilegible (código de error {0}). En lugar de trabajar con una lista leída a medias, InstallerClean se detuvo. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer nunca señaló el final de la lista de programas instalados: InstallerClean leyó {2} {3} y luego se rindió tras {0} entradas (último código de error {1}). De una lista sin final no hay que fiarse, así que InstallerClean se detuvo. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer nunca señaló el final de la lista de parches de un programa: InstallerClean leyó {2} {3} y luego se rindió tras {0} entradas (último código de error {1}). De una lista sin final no hay que fiarse, así que InstallerClean se detuvo. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean no pudo hacer coincidir los registros de Windows Installer con el contenido de {InstallerFolder}. Casi nada de lo que señalan los registros está realmente ahí, y casi nada de lo que hay ahí lo nombra ningún registro, así que no se pudo demostrar que ningún archivo fuera innecesario. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean no pudo hacer coincidir los registros de Windows Installer con el contenido de {InstallerFolder}. La carpeta tiene archivos, pero ni un solo registro señala nada de lo que hay ahí, así que no se pudo demostrar que ningún archivo fuera innecesario. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean no puede analizar {InstallerFolder} en este PC. Windows sitúa esa carpeta en {0}, e InstallerClean solo analiza una carpeta Installer que Windows sitúe en su propia ruta. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows indica que {InstallerFolder} no existe en este PC, así que InstallerClean se detuvo. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows devolvió un error cuando InstallerClean intentó listar los archivos de {InstallerFolder}, así que no pudo obtener una lista completa y se detuvo. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean no pudo leer lo suficiente de los registros de Windows Installer para estar seguro de qué sigue haciendo falta: la lista de programas instalados llegó incompleta, y leer esos mismos registros directamente desde el registro de Windows también dio errores. Un archivo podría parecer huérfano solo porque el registro que lo nombra era uno de los ilegibles, así que InstallerClean se detuvo. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean no consiguió que Windows resolviera la ruta real de {InstallerFolder}, así que no se pudo demostrar que ningún archivo estuviera dentro y no se incluyó ninguno en la lista de los que puedes eliminar sin riesgo. Este análisis no encontró nada porque esa comprobación falló, no porque la carpeta esté limpia. |
| Invalid destination | Destino no válido |
| Move stopped | Movimiento detenido |
| Delete stopped | Eliminación detenida |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean se detuvo porque los registros de Windows Installer no dejaban de cambiar mientras comprobaba los archivos, algo que ocurre mientras se instalan o actualizan programas. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean se detuvo porque Windows no le permitió vigilar las claves del registro donde Windows Installer guarda sus registros, así que no puede saber si cambian mientras trabaja. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean no pudo crear una carpeta que necesita dentro de {InstallerFolder} (error de Windows {0}), así que no movió ni eliminó nada. Vuelve a intentarlo. Si sigue ocurriendo, por favor, cuéntamelo desde Informar de un problema, en Acerca de, indicando el número de error. |
| Couldn't use that backup folder | No se pudo usar esa carpeta de copia de seguridad |
| Move failed | Movimiento fallido |
| Delete failed | Eliminación fallida |
| Setting not saved | Ajuste no guardado |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | No se pudo guardar el cambio. La próxima vez que se inicie, InstallerClean volverá al ajuste anterior. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | No se cambió el idioma porque InstallerClean no pudo guardar el ajuste. |
| The destination cannot be inside the Windows Installer folder. | El destino no puede estar dentro de la carpeta de Windows Installer. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | El destino {0} se resuelve dentro de una carpeta del sistema de Windows. Elige una ruta fuera de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% y %ProgramData%. |
| Not enough space | Espacio insuficiente |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | No hay sitio suficiente en {0}<br><br>Necesario: {1}<br>Disponible: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | No tienes permiso para escribir en {0}.<br>Prueba con una carpeta de tu perfil de usuario o en una unidad de tu propiedad. |
| The path {0} is too long for Windows. Pick a shorter path. | La ruta {0} es demasiado larga para Windows. Elige una ruta más corta. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | La carpeta {0} no existe y no se pudo crear. Comprueba la letra de la unidad o la ruta de red. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows no puede escribir en {0}.<br>Detalles en {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows no puede escribir en {0}. No se pudo escribir el archivo crash.log. |
| Cannot write to {0}.<br>Details in {1}. | No se puede escribir en {0}.<br>Detalles en {1}. |
| Cannot write to {0}. The crash log could not be written. | No se puede escribir en {0}. No se pudo escribir el archivo crash.log. |
| File no longer exists. | El archivo ya no existe. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean no pudo mover este archivo, porque Windows no le permitió quitar su propia copia anterior de la carpeta de copia de seguridad. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean no pudo mover estos archivos, porque Windows no le permitió quitar sus propias copias anteriores de la carpeta de copia de seguridad. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Este archivo está almacenado de una forma especial que InstallerClean no toca, así que se dejó en paz. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Estos archivos están almacenados de una forma especial que InstallerClean no toca, así que se dejaron en paz. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Este archivo no está directamente dentro de la carpeta de Windows Installer, así que se dejó en paz. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Estos archivos no están directamente dentro de la carpeta de Windows Installer, así que se dejaron en paz. |
| Windows refused InstallerClean access, so this file was left in place. | Windows denegó el acceso a InstallerClean, así que este archivo se dejó donde estaba. |
| Windows refused InstallerClean access, so these files were left in place. | Windows denegó el acceso a InstallerClean, así que estos archivos se dejaron donde estaban. |
| Another program is using this file, so it was left in place. Try again later. | Otro programa está usando este archivo, así que se dejó donde estaba. Inténtalo más tarde. |
| Another program is using these files, so they were left in place. Try again later. | Otro programa está usando estos archivos, así que se dejaron donde estaban. Inténtalo más tarde. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Este archivo no dejaba de cambiar mientras InstallerClean trabajaba con él, así que se dejó donde estaba. Inténtalo más tarde. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Estos archivos no dejaban de cambiar mientras InstallerClean trabajaba con ellos, así que se dejaron donde estaban. Inténtalo más tarde. |
| Reading or writing this file failed, so it was left in place. | Falló la lectura o la escritura de este archivo, así que se dejó donde estaba. |
| Reading or writing these files failed, so they were left in place. | Falló la lectura o la escritura de estos archivos, así que se dejaron donde estaban. |
| Something unexpected went wrong with this file, so it was left in place. | Algo inesperado salió mal con este archivo, así que se dejó donde estaba. |
| Something unexpected went wrong with these files, so they were left in place. | Algo inesperado salió mal con estos archivos, así que se dejaron donde estaban. |
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean apartó este archivo para una última comprobación y Windows no le permitió devolverlo a su sitio. Está en {0}. El próximo análisis lo volverá a intentar. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Se rechaza mover archivos a la carpeta de Windows Installer (destino: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | La carpeta de copia de seguridad tiene que ser una ruta completa a una carpeta, empezando por una letra de unidad o un recurso compartido de red (por ejemplo D:\Backup, o \\servidor\backup). InstallerClean no puede usar esta: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean ya no pudo confirmar la carpeta de copia de seguridad, así que se detuvo. Comprueba {0}, luego Volver a analizar e inténtalo de nuevo. |
| Cannot write to {0}. | No se puede escribir en {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Puedes guardar archivos en {0}, pero no volver a abrirlos, así que InstallerClean no moverá archivos allí. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} lleva a {1} a través de un vínculo, y Windows no permite que InstallerClean use vínculos como este por el momento. Elige {1} como carpeta de copia de seguridad. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} pasa por un vínculo, y Windows no permite que InstallerClean use vínculos como este por el momento. Cierra InstallerClean, ábrelo de nuevo y vuelve a elegir la carpeta, o elige una carpeta que no esté detrás de un vínculo. |
| A file called '{0}' is already in the backup folder. | Ya hay un archivo llamado '{0}' en la carpeta de copia de seguridad. |

## Update check

| English | Español |
| --- | --- |
| Check for updates | Buscar actualizaciones |
| Checking... | Buscando... |
| Up to date. | Estás al día. |
| InstallerClean {0} is available. You have {1}. | Está disponible InstallerClean {0}. Tienes la versión {1}. |
| It's strongly recommended to use the latest version. | Se recomienda encarecidamente usar la versión más reciente. |
| Download it from GitHub | Descárgalo de GitHub |
| Download .NET Framework 4.8 from Microsoft | Descarga .NET Framework 4.8 de Microsoft |
| Update now | Actualizar ahora |
| InstallerClean will close, update, then open and scan again. | InstallerClean se cerrará, se actualizará, se abrirá de nuevo y volverá a analizar. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Esta copia se instaló con Scoop. Para actualizarla, cierra InstallerClean y ejecuta: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Esta copia se instaló con Scoop para todos los usuarios. Para actualizarla, cierra InstallerClean, abre un terminal como administrador y ejecuta: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Esta versión necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego abre InstallerClean para actualizar. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} no se puede instalar automáticamente. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean no puede saber si lo instaló su programa de instalación, así que no puede actualizarse. |
| Copied | Copiado |
| Couldn't copy it. Select the command and copy it yourself. | No se pudo copiar. Selecciona el comando y cópialo a mano. |
| _Continue without updating | _Continuar sin actualizar |
| Downloading InstallerClean {0}... | Descargando InstallerClean {0}... |
| Checking the download... | Comprobando la descarga... |
| The update couldn't be downloaded. | No se pudo descargar la actualización. |
| The update couldn't be installed. | No se pudo instalar la actualización. |
| What's new | Novedades |
| Couldn't reach GitHub. Check your internet connection and try again. | No se pudo conectar con GitHub. Comprueba tu conexión a internet y vuelve a intentarlo. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | La comprobación de actualizaciones recibió un error en lugar de la página de versiones de GitHub. Vuelve a intentarlo más tarde o abre [la página de versiones] en tu navegador. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | La comprobación de actualizaciones no pudo saber, a partir de la respuesta de GitHub, cuál es la versión más reciente. Vuelve a intentarlo más tarde o abre [la página de versiones] en tu navegador. |
| The check timed out. Your connection to GitHub may be slow; try again. | Se agotó el tiempo de espera de la comprobación. Tu conexión con GitHub puede ser lenta; vuelve a intentarlo. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | La comprobación falló por un motivo desconocido. Los detalles están en {0} por si necesitas informar del problema. |
| The check failed for an unknown reason. The crash log could not be written. | La comprobación falló por un motivo desconocido. No se pudo escribir el archivo crash.log. |

## Opening links in your browser

| English | Español |
| --- | --- |
| Couldn't open your browser | No se pudo abrir el navegador |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | El enlace está en el portapapeles, así que puedes pegarlo tú mismo:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean tampoco pudo copiar el enlace al portapapeles, así que aquí está:<br><br>{0} |

## Startup and crashes

| English | Español |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Ya se está ejecutando. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Se produjo un error inesperado e InstallerClean debe cerrarse.<br><br>{0}<br><br>Detalles guardados en:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Se produjo un error inesperado e InstallerClean debe cerrarse.<br><br>{0}<br><br>No se pudo escribir el archivo crash.log. |
| Startup error | Error de inicio |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean no se iniciará porque hay un archivo llamado {0} junto a él, y InstallerClean no incluye ninguno. Elimina ese archivo y vuelve a abrir InstallerClean.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean necesita Windows 10 versión 1607 o posterior, o Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego vuelve a abrir InstallerClean. |
| Failed to start ({0}). Details written to:<br>{1} | No se pudo iniciar ({0}). Detalles guardados en:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | No se pudo iniciar ({0}). No se pudo escribir el archivo crash.log. |
| Administrator rights needed | Se necesitan permisos de administrador |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean necesita permisos de administrador para ver todos los programas instalados en este PC, y no se está ejecutando como administrador, así que no hará el análisis. No se ha cambiado nada.<br><br>Vuelve a ejecutar InstallerClean como administrador. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log recoge las excepciones no controladas de InstallerClean.<br># Con permisos elevados, los mensajes de excepción del framework<br># pueden incluir rutas de archivo de la sesión en curso (incluidos<br># perfiles de otros usuarios enumerados por las consultas de Windows<br># Installer). Los mensajes de fallo de red de la comprobación de<br># actualizaciones o del envío del registro de resultados pueden<br># incluir la URL de destino y la IP o el proxy resueltos. Las<br># entradas sobre registros ilegibles de Windows Installer pueden<br># incluir un SID de cuenta de Windows (S-1-5-21-...) y los códigos<br># de producto del software instalado.<br># Quita los tres tipos de dato antes de adjuntar este archivo a un<br># informe de error público.<br> |

## Tooltips (hover text)

| English | Español |
| --- | --- |
| Any tip is much appreciated | Cualquier propina se agradece mucho |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Cancelación solicitada. InstallerClean está esperando a que el paso en curso llegue a un punto en el que pueda detenerse. Puede tardar unos segundos durante operaciones intensas de entrada/salida o una llamada a la base de datos MSI. |
| Close | Cerrar |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | La verdad es que debería cobrar por InstallerClean, porque me ha llevado muchísimo trabajo, pero quiero que siga siendo gratis para que ayude a cuanta más gente mejor. Tu donativo hace que valga la pena y lo agradezco muchísimo. |
| A star helps other people find it | Una estrella ayuda a otras personas a encontrar InstallerClean |
| Minimise | Minimizar |
| Move the unneeded files to the backup folder | Mueve los archivos innecesarios a la carpeta de copia de seguridad |
| Move the unneeded files to a backup folder. You'll choose it next. | Mueve los archivos innecesarios a una carpeta de copia de seguridad. La elegirás a continuación. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Mueve los archivos innecesarios a la carpeta de copia de seguridad. Está en la misma unidad, así que no recuperarás el espacio hasta que elimines esa carpeta. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Elimina definitivamente los archivos innecesarios. Usa Mover en su lugar si quieres la oportunidad de convencerte de que todo va bien. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Nombre del firmante del certificado Authenticode incorporado. La cadena no está verificada. |
| Change language. The program will restart. | Cambia el idioma. El programa se reiniciará. |

## Screen reader labels

| English | Español |
| --- | --- |
| Leave a tip | Dejar una propina |
| Leave a tip | Dejar una propina |
| Leave a tip | Dejar una propina |
| Cancel operation | Cancelar la operación |
| Cancel scan | Cancelar el análisis |
| Cancel startup scan | Cancelar el análisis de inicio |
| Carry on without it, drive {0} | Continuar sin esperar, unidad {0} |
| Carry on without it, {0} | Continuar sin esperar, {0} |
| Close | Cerrar |
| Close window | Cerrar la ventana |
| Close result and return to main window | Cerrar el resultado y volver a la ventana principal |
| Leave a star on github | Deja una estrella en github |
| Minimise | Minimizar |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Eliminar definitivamente quita los archivos innecesarios. Cancelar cierra sin eliminar nada. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | Mover coloca los archivos innecesarios en la carpeta de destino elegida. Cancelar los deja donde están. |
| Say thanks | Dar las gracias |
| Check for updates | Buscar actualizaciones |
| Checks github's releases page for a newer version. | Consulta la página de versiones de github en busca de una versión más reciente. |
| Opens the readme on github in your browser. | Abre el readme en github en tu navegador. |
| Opens this version's release page on github in your browser. | Abre la página de esta versión en github en tu navegador. |
| Opens the issue tracker on github.com in your browser. | Abre el rastreador de problemas (Issues) en github.com en tu navegador. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Muestra las licencias de las fuentes, los iconos y el código que incluye InstallerClean. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Si está marcada, InstallerClean busca en github una versión más reciente cuando lo ejecutas. |
| Download it from github | Descárgalo de github |
| Opens InstallerClean's releases on github in your browser, newest first. | Abre las versiones de InstallerClean en github en tu navegador, de la más reciente a la más antigua. |
| Download .NET Framework 4.8 from Microsoft | Descarga .NET Framework 4.8 de Microsoft |
| Copy the command | Copiar el comando |
| Scoop's update command | Comando de actualización de Scoop |
| Opens the licence file on github.com in your browser. | Abre el archivo de la licencia en github.com en tu navegador. |
| Backup folder | Carpeta de copia de seguridad |
| Patches | Parches |
| Product details | Detalles del producto |
| Backup folder | Carpeta de copia de seguridad |
| Operation progress | Progreso de la operación |
| Scan {InstallerFolder} again | Volver a analizar {InstallerFolder} |
| Scanning progress | Progreso del análisis |
| Startup scan progress | Progreso del análisis de inicio |
| Details, unneeded files | Detalles, archivos innecesarios |
| Available for cleanup. | Disponibles para limpiar. |
| Details, files left alone | Detalles, archivos que se han dejado en paz |
| Read-only inventory. | Inventario de solo lectura. |
| Sorted by {0}, ascending | Ordenado por {0}, ascendente |
| Sorted by {0}, descending | Ordenado por {0}, descendente |
| Scan results | Resultados del análisis |
| Result details | Detalles del resultado |
| File details | Detalles del archivo |
| Product details | Detalles del producto |
| Dialog text | Texto del cuadro de diálogo |
| Waiting for a drive or share | Esperando a una unidad o recurso compartido |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | Archivos que no se pudieron procesar |
| Explains this folder, and how to recover a file, in the README | Explica esta carpeta, y cómo recuperar un archivo, en el README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Pulsa Alt+{1} para continuar sin esperar. {2} |
| What the report holds | Qué contiene el informe |
| What the report holds | Qué contiene el informe |
| Change language | Cambiar el idioma |
| The program will restart. | El programa se reiniciará. |

## File picker

| English | Español |
| --- | --- |
| Choose destination folder for moved files | Elige la carpeta de destino para los archivos movidos |

## Version

| English | Español |
| --- | --- |
| Version {0} | Versión {0} |

## Word forms (singular and plural)

| English | Español |
| --- | --- |
| file | archivo |
| files | archivos |
| error | error |
| errors | errores |
| package | paquete |
| packages | paquetes |
| product | producto |
| products | productos |
| patch | parche |
| patches | parches |

## Sizes and times

| English | Español |
| --- | --- |
| ,  | ,  |
| drive {0} | unidad {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | menos de un segundo |
| {0:F1} seconds | {0:F1} segundos |

## Command-line tool (installerclean-cli)

| English | Español |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | No se puede usar {0} como carpeta de copia de seguridad: lleva a {1} a través de un vínculo que Windows no permite que InstallerClean use por el momento. Usa {1} en su lugar. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | No se puede usar {0} como carpeta de copia de seguridad: pasa por un vínculo que Windows no permite que InstallerClean use por el momento. Ejecuta InstallerClean de nuevo o usa una carpeta que no esté detrás de un vínculo. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego vuelve a ejecutar InstallerClean. |
| Error: unknown argument '{0}' | Error: argumento desconocido '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Error: argumento extra inesperado '{0}'. Si la carpeta de destino tiene un espacio, escribe toda la ruta entre comillas: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Error: argumento extra inesperado '{0}'. /s y /d no admiten más argumentos, y solo se puede usar un modificador por ejecución. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Error: argumento extra inesperado '{0}'. /putback no admite más argumentos. |
| Cancelling... | Cancelando... |
| Cancelled. | Operación cancelada. |
| Error: unexpected failure ({0}). Details written to {1}. | Error: fallo inesperado ({0}). Detalles escritos en {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Error: fallo inesperado ({0}). No se pudo escribir el registro de fallos. |
| Scanning {InstallerFolder}... | Analizando {InstallerFolder}... |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | Este análisis devolvió a {InstallerFolder} archivos de instalación que una operación anterior de Mover o Eliminar había apartado y no había devuelto: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | Este análisis no pudo devolver este archivo de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar dejó este archivo allí, y puede que Windows Installer todavía lo necesite. Puedes moverlo tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí un archivo con el mismo nombre, elige “Omitir este archivo”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis. |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | Este análisis no pudo devolver estos archivos de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite. Puedes moverlos tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis. |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean devolvió a {InstallerFolder} archivos de instalación que una operación anterior de Mover o Eliminar había apartado y no había devuelto: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean no pudo devolver este archivo de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar dejó este archivo allí, y puede que Windows Installer todavía lo necesite. Puedes moverlo tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí un archivo con el mismo nombre, elige “Omitir este archivo”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean no pudo devolver estos archivos de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite. Puedes moverlos tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean no pudo terminar de devolver los archivos de instalación que una operación anterior de Mover o Eliminar había apartado en su carpeta temporal en {InstallerFolder}. Lo vuelve a intentar cada vez que hace un análisis. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | Esperando a que otra ejecución de InstallerClean termine de devolver archivos a {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Otra ejecución de InstallerClean seguía devolviendo archivos a {InstallerFolder}, así que este análisis continuó sin esperar a que terminara. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Esta ejecución no devolvió nada: otra ejecución de InstallerClean seguía devolviendo archivos a {InstallerFolder} cuando esta dejó de esperarla. |
| Found {0} unneeded {1} to clean up ({2}). | Se encontraron {0} {1} innecesarios para limpiar ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(one form)_ | Se encontró {0} {1} innecesario para limpiar ({2}). |
| No unneeded files identified. | No se identificaron archivos innecesarios. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows tiene un registro de {0} archivo que no está en {InstallerFolder}: {1}. En el día a día no causa problemas, pero una actualización o desinstalación de ese programa puede fallar. Para reponer el archivo, necesitas el instalador de la versión que ya tienes. Consíguelo del fabricante del programa y ejecútalo sobre tu copia actual. Una versión más nueva no sirve: tendría que quitar primero la que tienes, y ese es justo el paso que necesita este archivo. Desinstalar primero tampoco funciona, por la misma razón. Esto debería restaurar el archivo y dejar tu configuración intacta, pero Microsoft no lo garantiza. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows tiene registros de {0} archivos que no están en {InstallerFolder}: {1}. En el día a día no causan problemas, pero una actualización o desinstalación de esos programas puede fallar. Para reponer un archivo, necesitas el instalador de la versión que ya tienes de ese programa. Consíguelo del fabricante del programa y ejecútalo sobre tu copia actual. Una versión más nueva no sirve: tendría que quitar primero la que tienes, y ese es justo el paso que necesita el archivo. Desinstalar primero tampoco funciona, por la misma razón. Esto debería restaurar el archivo y dejar tu configuración intacta, pero Microsoft no lo garantiza. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean dejó de esperar a la unidad {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa unidad. Cuando vuelva a responder con normalidad, vuelve a ejecutar el comando. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean dejó de esperar a {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa ubicación. Cuando vuelva a responder con normalidad, vuelve a ejecutar el comando. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean dejó de esperar a más de una unidad o recurso compartido ({0}), así que dejó en paz cualquier archivo que no pudiera comprobar sin ellos. Cuando vuelvan a responder con normalidad, vuelve a ejecutar el comando. |
| Deleting {0} unneeded {1}... | Eliminando {0} {1} innecesarios... |
| Deleting {0} unneeded {1}...<br>_(one form)_ | Eliminando {0} {1} innecesario... |
| Permanently deleted {0} unneeded {1}. | Se eliminaron definitivamente {0} {1} innecesarios. |
| Permanently deleted {0} unneeded {1}.<br>_(one form)_ | Se eliminó definitivamente {0} {1} innecesario. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Error: no se ha especificado un destino para mover. Usa /m RUTA. (Una ubicación predeterminada configurada en la GUI se guarda por usuario y no se aplica a las ejecuciones programadas ni a las de cuenta de servicio.) |
| Error: destination cannot be inside the Windows Installer folder. | Error: el destino no puede estar dentro de la carpeta de Windows Installer. |
| Error: destination must be a fully qualified path. Got: {0} | Error: el destino debe ser una ruta completa. Recibido: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Error: el destino {0} se resuelve dentro de una carpeta del sistema de Windows. Elige una ruta fuera de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% y %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Error: espacio insuficiente en {0}. Mover estos archivos necesita {1} y hay {2} libres. No se ha movido nada. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Error: algo está usando Windows Installer en este momento, como Windows Update o un programa que se está instalando o desinstalando. /m y /d están bloqueados mientras eso ocurre. Inténtalo de nuevo cuando haya terminado. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Error: una instalación anterior de Windows Installer no ha terminado. /m y /d están bloqueados, así que InstallerClean no tocará {InstallerFolder}. Reinicia Windows y luego vuelve a ejecutar el comando. Una instalación que espera un reinicio continúa tras el reinicio. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Error: Windows tiene un cambio en {InstallerFolder} esperando al próximo reinicio ({0}). /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Error: Windows tiene un cambio de archivos esperando al próximo reinicio e InstallerClean no puede saber a qué archivos afecta, así que no puede descartar que estén en {InstallerFolder}. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Error: InstallerClean no pudo leer uno de los valores del registro que comprueba antes de tocar {InstallerFolder}, así que no puede saber si Windows Installer está ocupado o tiene trabajo esperando a un reinicio. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. Si la lectura sigue fallando, este no es un equipo que InstallerClean pueda limpiar. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Error: InstallerClean no pudo comprobar si Windows Installer está ocupado, así que no puede descartar una instalación en curso. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. Si la comprobación sigue fallando, este no es un equipo que InstallerClean pueda limpiar. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Error: InstallerClean no pudo comprobar si Windows Installer está ocupado, porque Windows dio un error: {0} (error {1}), así que no puede descartar una instalación en curso. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. Si la comprobación sigue fallando, este no es un equipo que InstallerClean pueda limpiar. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Error: Windows Installer sigue en ejecución, como ocurre durante unos minutos después de instalar, actualizar o desinstalar un programa, y mientras quede abierta la ventana de un instalador. /m y /d están bloqueados hasta que se detenga. Inténtalo de nuevo dentro de unos minutos. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Error: Windows Installer tiene algo sin terminar, así que /m y /d están bloqueados e InstallerClean no tocará {InstallerFolder}. Inténtalo de nuevo cuando se haya resuelto. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Esperando a que Windows Installer termine. InstallerClean continuará por sí solo cuando lo haga. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Esperando a que Windows Installer se detenga. Normalmente se detiene solo en unos minutos, y entonces InstallerClean continúa. Si Windows Update está instalando actualizaciones, deja que termine. Si hay abierta una ventana de instalación de algún programa, termina la instalación o ciérrala. O pulsa Ctrl+C para cancelar e inténtalo más tarde. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Esperando a una instalación que no ha terminado. Si no se está instalando nada, pulsa Ctrl+C y reinicia Windows. |
| Checking the remaining files again. | Volviendo a comprobar los archivos restantes. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Error: Windows Installer estuvo ocupado durante 30 minutos, así que InstallerClean se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. Vuelve a ejecutar el comando más tarde para continuar. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Error: los registros de Windows Installer no dejaban de cambiar mientras InstallerClean comprobaba los archivos, algo que ocurre mientras se instalan o actualizan programas, así que se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. Vuelve a intentarlo cuando hayan terminado las instalaciones. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Error: Windows no permitió a InstallerClean vigilar las claves del registro donde Windows Installer guarda sus registros, así que no puede saber si cambian mientras trabaja, y se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Error: InstallerClean no pudo crear una carpeta que necesita dentro de {InstallerFolder} (error de Windows {0}), así que no movió ni eliminó nada. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Error: Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado, así que se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Windows Installer estaba ocupado cuando empezó el análisis, por ejemplo con Windows Update o con un programa que se estaba instalando o desinstalando, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Vuelve a ejecutar el comando cuando Windows Installer haya terminado. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Una instalación anterior de Windows Installer no había terminado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que esa instalación termine. Reinicia Windows y luego vuelve a ejecutar el comando. Una instalación que espera un reinicio continúa tras el reinicio. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Windows tenía un cambio en {InstallerFolder} esperando al próximo reinicio cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows y luego vuelve a ejecutar el comando. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Windows tenía un cambio de archivos esperando al próximo reinicio cuando empezó el análisis, e InstallerClean no pudo saber a qué archivos afecta, así que dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows y luego vuelve a ejecutar el comando. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean no pudo leer una opción de Windows que comprueba, así que no pudo saber si Windows Installer estaba ocupado o tenía trabajo esperando a un reinicio cuando empezó el análisis. InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis. Windows dio un error: {0} (error {1}). InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Windows Installer tenía algo sin terminar cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que eso termine. Vuelve a ejecutar el comando cuando haya terminado. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | El reloj de este equipo retrocedió o se atrasó mientras se ejecutaba el análisis, así que InstallerClean dejó en paz los archivos de los que no pudo saber si se acababan de añadir o modificar. Vuelve a ejecutar el comando. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Error: Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado, así que no pudo descartar que un archivo hiciera falta a mitad del proceso. No se ha eliminado nada. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Error: Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado, así que no pudo descartar que un archivo hiciera falta a mitad del proceso. No se ha movido nada. |
| Moving {0} unneeded {1} to {2}... | Moviendo {0} {1} innecesarios a {2}... |
| Moving {0} unneeded {1} to {2}...<br>_(one form)_ | Moviendo {0} {1} innecesario a {2}... |
| Moved {0} unneeded {1}. | Se movieron {0} {1} innecesarios. |
| Moved {0} unneeded {1}.<br>_(one form)_ | Se movió {0} {1} innecesario. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Comprueba que tus programas siguen actualizándose y desinstalándose con normalidad, y luego elimina {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Puedes eliminar la copia sobrante de un archivo de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}. El archivo en sí no se movió y sigue en {InstallerFolder}. Windows no permitió a InstallerClean eliminar la copia. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Puedes eliminar las copias sobrantes de archivos de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}. Los archivos en sí no se movieron y siguen en {InstallerFolder}. Windows no permitió a InstallerClean eliminar las copias. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean es gratis. Si te ha ayudado, se agradece mucho una propina: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | ¿Actualizar ahora? Se recomienda encarecidamente usar la versión más reciente. [{0}/{1}] |
| Y | S |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Sin respuesta tras un minuto, así que InstallerClean se actualiza sin preguntar, como cuando no hay nadie para responder. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | ¿Enviar un informe anónimo de esta ejecución? Está guardado en {0}. Escribe ? para ver qué contiene. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | ¿Enviar un informe anónimo complementario del primer informe de este PC? En aquella primera ejecución hubo que dejar en paz algunos archivos porque puede que Windows Installer estuviera ocupado o tuviera tareas pendientes de un reinicio. Este informe muestra cómo ha ido la ejecución de hoy. Está guardado en {0}. Escribe ? para ver qué contiene. [{1}/{2}/?] |
| the chart at {0} | este gráfico en {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | El informe añade tu resultado a {0}, que muestra cuánto espacio están recuperando las personas con InstallerClean. También incluye estos datos técnicos, que me ayudan a detectar errores: |
| The full report is printed below. | El informe completo se muestra a continuación. |
| Report sent. Thank you. | Informe enviado. Gracias. |
| Report not sent. | Informe no enviado. |
| No answer after a minute. | Sin respuesta tras un minuto. |
| Cancelled while sending the report. It may have arrived anyway. | Cancelado mientras se enviaba el informe. Puede que haya llegado de todos modos. |
| The report could not be sent. It is kept in {0}. | No se pudo enviar el informe. Se conserva en {0}. |
| Sending a report left waiting by an earlier run. | Se envía un informe que esperaba desde una ejecución anterior. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | La nueva versión analizará y mostrará lo que encuentre, sin eliminar nada. Para eliminar, vuelve a ejecutar /d después. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | La nueva versión analizará y mostrará lo que encuentre, sin mover nada. Para mover, vuelve a ejecutar /m después. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean está en uso, así que no puede actualizarse ahora. |
| Running {0} with InstallerClean {1} instead. | En su lugar, se ejecuta {0} con InstallerClean {1}. |
| The newer version couldn't be run. | No se pudo ejecutar la versión más reciente. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | Se ejecuta {0} con InstallerClean {1}. Ocupará el lugar de esta copia cuando termine la ejecución. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Esta versión necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego vuelve a ejecutar InstallerClean para actualizar. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Deshacerlo es sencillo. Muévelos de vuelta desde {0} a {InstallerFolder} y todo quedará como estaba. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean ya no pudo confirmar la carpeta de copia de seguridad, así que se detuvo. Comprueba {0} y vuelve a ejecutar el comando. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Otro proceso de InstallerClean mantiene el bloqueo de instancia única (la ventana de la aplicación, otra ejecución desde la línea de comandos o el desinstalador de InstallerClean). Código de salida 75 (transitorio); es seguro reintentar más tarde. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Detenido tras eliminar {0} de {1} {2}: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 2 (parcial). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Detenido tras mover {0} de {1} {2} a {3}: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 2 (parcial). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Detenido antes de eliminar ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 75 (transitorio). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Detenido antes de mover ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 75 (transitorio). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Detenido sin eliminar ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. El archivo indicado arriba no se pudo eliminar. Vuelve a ejecutar el mismo comando. Código de salida 1 (error). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Detenido sin eliminar ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Los {0} archivos indicados arriba no se pudieron eliminar. Vuelve a ejecutar el mismo comando. Código de salida 1 (error). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Detenido sin mover ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. El archivo indicado arriba no se pudo mover. Vuelve a ejecutar el mismo comando. Código de salida 1 (error). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Detenido sin mover ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Los {0} archivos indicados arriba no se pudieron mover. Vuelve a ejecutar el mismo comando. Código de salida 1 (error). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean necesita permisos de administrador para ver todos los programas instalados en este PC, y no se está ejecutando como administrador, así que no hará el análisis. No se ha cambiado nada. Vuelve a ejecutarlo desde un símbolo del sistema como administrador. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean necesita permisos de administrador para devolver archivos a {InstallerFolder}, y no se está ejecutando como administrador, así que no ha devuelto nada. No se ha cambiado nada. Vuelve a ejecutarlo desde un símbolo del sistema como administrador. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Nota: error al escribir en el registro de eventos. Comprueba los permisos del registro Aplicación o las directivas de grupo. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - limpiar {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | Quita archivos .msi/.msp en caché que ningún programa instalado necesita. |
| Needs an elevated (administrator) prompt and won't scan without one. | Requiere símbolo del sistema como administrador; sin él no analiza. |
| Usage: | Uso: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     Muestra esta ayuda (acepta también /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  Muestra la versión (acepta también -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  Muestra los avisos de terceros |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         Solo analizar - lista los innecesarios |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         Elimina definitivamente los innecesarios |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         Mueve a la carpeta de copia de seguridad |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m RUTA    Mueve a la ruta especificada |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli bloquea el símbolo del sistema hasta terminar,<br>para que un script o una tarea programada pueda esperarlo. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Carpeta por usuario; ejecuciones programadas o SYSTEM: /m RUTA. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Antes de analizar, comprueba si hay una versión más reciente de<br>InstallerClean, a menos que la opción “Buscar actualizaciones<br>automáticamente” esté desactivada para la cuenta con la que se ejecuta. Si<br>su ventana está en pantalla y su entrada y su salida no están redirigidas,<br>pregunta antes de actualizar, y se actualiza si nadie responde en un<br>minuto. En cualquier otro caso, por ejemplo una tarea programada<br>configurada para ejecutarse con o sin sesión iniciada, se actualiza sin<br>preguntar. Añade /noupdate para omitir la comprobación. |
| Exit codes: | Códigos de salida: |
|   0   success: the run did what it was asked |   0   correcto: hizo lo que se le pidió |
|   1   nothing processed: the run failed or was refused |   1   nada procesado: la ejecución falló o fue rechazada |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   parcial: unos procesados y otros no (un fallo o un Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  transitorio: algo temporal bloqueó la ejecución (ver el mensaje) |
|   130 cancelled (Ctrl+C) |   130 cancelado (Ctrl+C) |
