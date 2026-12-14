#!/usr/bin/env node
// Spanish (es) satellite generator for InstallerClean. Same proven pattern as
// gen-strings-de.mjs: reads the neutral Strings.resx as the structural base,
// strips ONLY the machine-contract Cli.* keys, replaces every other key's
// <value> from MAP, appends the satellite-only .One overrides, writes LF/UTF-8
// and self-verifies against the neutral.
//
// Spanish plural class: One only at n==1, else Other (same selector as de/it).
// Spanish past participles DO inflect for number (encontrado/encontrados,
// eliminado/eliminados, movido/movidos), so the three CLI completion lines carry
// .One overrides; the gerund progress lines (Moviendo/Eliminando) do not inflect
// and need none. The three Completion.*CancelledSummary lines deliberately do NOT:
// their form is picked by the total while the leading count varies, so they use the
// count-invariant "Cancelaste tras <infinitive>" frame that reads right at any count.
//
// MAP, OVERRIDES and ALSO_KEEP are derived byte-for-byte from the committed
// Strings.es.resx, so regenerating reproduces it: \\ is one backslash (paths),
// \n is a real newline (multi-line values), {0}/{1} are .NET placeholders, and
// &#10; is the XML entity written literally where the neutral uses it.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.es.resx`;

// Universal keeps: keys whose value is the same in every language, the brand names
// and the pure-placeholder announcement string. Their still-English value is NOT a
// miss. Explicit by KEY on purpose: a future brand key then defaults to "flag until
// someone adds it here", never silently passes. Do NOT translate these values. Do
// NOT edit this list per language.
//
// The five size suffixes and the two elapsed suffixes do not belong in this list,
// because they are not universal: French writes To/Go/Mo/Ko/o, Russian and Ukrainian
// write ТБ/ГБ/МБ/КБ/Б and мс/с. Those three carry real
// values in their MAP; the languages that do abbreviate as English does keep them in
// ALSO_KEEP, which is the per-language list. Display.ListSeparator is the same shape,
// for the same reason.
const KEEP_ENGLISH = new Set([
  'Window.Main.Title',
  'Startup.AlreadyRunningTitle',
  'Startup.UnhandledTitle',
  'Automation.ScanResultAnnouncement',
]);

// Per-language keeps: Spanish words byte-identical to the English source that are
// the correct, natural Spanish term ("error" = error), so the still-"English"
// value is not a miss.
const ALSO_KEEP = [
  'Plural.Error.Singular',
  // The list separator Spanish uses is the one English uses. A punctuation
  // mark rather than a word, so there is nothing to translate and nothing to
  // get wrong; only Japanese and Chinese differ, taking the ideographic
  // comma.
  'Display.ListSeparator',       // ", "
  // The stop that ends a heading before the body is the one English uses. A
  // punctuation mark rather than a word, so there is nothing to translate and
  // nothing to get wrong; only Japanese and Chinese differ, taking the
  // ideographic full stop, which carries no space after it.
  'Display.SentenceSeparator',   // ". "
  // The colon between a link's words and its address on the command line is the
  // one English uses. A punctuation mark rather than a word, so there is nothing to
  // translate and nothing to get wrong; French puts a narrow no-break space before
  // it, and Japanese and Chinese take the full-width colon.
  'Cli.UpdateDownloadLink',      // "{0}: {1}"
  // The size and elapsed unit suffixes. Spanish abbreviates them exactly as
  // English does, so there is nothing to translate and nothing to get wrong.
  // A per-language keep rather than a universal one because fr, ru and uk do
  // NOT: French takes To/Go/Mo/Ko/o, Russian and Ukrainian take ТБ/ГБ/МБ/КБ/Б and
  // мс/с, and all three carry real values in their MAP.
  'Display.Size.TB',           // {0} TB
  'Display.Size.GB',           // {0} GB
  'Display.Size.MB',           // {0} MB
  'Display.Size.KB',           // {0} KB
  'Display.Size.B',            // {0} B
  'Display.Elapsed.Ms',        // {0:F0}ms
  'Display.Elapsed.S',         // {0:F1}s
  // The command line's answer letter for no is N, the first letter of this language's
  // word for no.
  'Cli.UpdateAnswerNo',
];

// Satellite-only .One override(s). NOT in the neutral; appended before </root>.
// check-resx-parity.mjs allows each because its base key is in the neutral.
const OVERRIDES = {
  'Cli.FoundOrphans.One': `Se encontró {0} {1} innecesario para limpiar ({2}).`,
  'Cli.DeletingFiles.One': `Eliminando {0} {1} innecesario...`,
  'Cli.DeletedFiles.One': `Se eliminó definitivamente {0} {1} innecesario.`,
  'Cli.MovingFiles.One': `Moviendo {0} {1} innecesario a {2}...`,
  'Cli.MovedFiles.One': `Se movió {0} {1} innecesario.`,
};

const MAP = {
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `Acerca de`,
  'Window.Registered.Title': `Archivos que se han dejado en paz`,
  'Window.Orphaned.Title': `Archivos innecesarios que puedes eliminar sin riesgo`,
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `PARCHES`,
  'Section.Registered.Details': `DETALLES DEL PRODUCTO`,
  'Section.Backup.Folder': `CARPETA DE COPIA DE SEGURIDAD`,
  'Section.SayThanks': `DAR LAS GRACIAS`,
  'Field.Reason': `Motivo`,
  'Field.Author': `Autor`,
  'Field.Application': `Aplicación`,
  'Field.Title': `Título`,
  'Field.Subject': `Asunto`,
  'Field.Keywords': `Palabras clave`,
  'Field.SigningCertificate': `Certificado de firma`,
  'Field.FileSize': `Tamaño del archivo`,
  'Field.Comment': `Comentario`,
  'Field.ProductName': `Nombre del producto`,
  'Field.File': `Archivo`,
  'Field.Size': `Tamaño`,
  'Field.Patches': `Parches`,
  'Field.UnknownProductName': `(desconocido)`,
  'Field.PatchesOnly': `(solo parches)`,
  'Field.Missing': `ausente`,
  'Action.About': `_Acerca de`,
  'Action.Copy': `Copiar`,
  'Action.Cut': `Cortar`,
  'Action.Paste': `Pegar`,
  'Action.SelectAll': `Seleccionar todo`,
  'Action.Browse': `E_xaminar...`,
  'Action.Cancel': `_Cancelar`,
  'Action.CheckForUpdates': `_Buscar actualizaciones`,
  'Action.Close': `_Cerrar`,
  'Action.DeletePermanently': `_Eliminar definitivamente`,
  'Action.Done': `_Listo`,
  'Action.Details': `Detalles`,
  'Action.LeaveATip': `_Dejar una propina`,
  'Action.Donate': `_Dejar una propina`,
  'Action.DonateSmall': `Dejar una propina`,
  'Action.LeaveStarOnGitHub': `Deja una e_strella en GitHub`,
  'Action.Licence': `Licencia Apache 2.0`,
  'Action.Move': `_Mover`,
  'Action.BackupFolderPlaceholder': `Ruta a la carpeta si mueves en lugar de eliminar.`,
  'Action.Rescan': `_Volver a analizar`,
  'Automation.LeaveATip.About': `Dejar una propina`,
  'Automation.Donate': `Dejar una propina`,
  'Automation.DonateSmall': `Dejar una propina`,
  'Automation.CancelOperation': `Cancelar la operación`,
  'Automation.CancelScan': `Cancelar el análisis`,
  'Automation.CancelStartupScan': `Cancelar el análisis de inicio`,
  'Automation.Close': `Cerrar`,
  'Automation.CloseWindow': `Cerrar la ventana`,
  'Automation.CloseResult': `Cerrar el resultado y volver a la ventana principal`,
  'Automation.LeaveStarOnGitHub.About': `Deja una estrella en github`,
  'Automation.Minimise': `Minimizar`,
  'Automation.ConfirmDelete': `Eliminar definitivamente quita los archivos innecesarios. Cancelar cierra sin eliminar nada.`,
  'Automation.ConfirmMove': `Mover coloca los archivos innecesarios en la carpeta de destino elegida. Cancelar los deja donde están.`,
  'Automation.SayThanks': `Dar las gracias`,
  'Automation.CheckForUpdates': `Buscar actualizaciones`,
  'Automation.CheckForUpdates.HelpText': `Consulta la página de versiones de github en busca de una versión más reciente.`,
  'Automation.Licence.HelpText': `Abre el archivo de la licencia en github.com en tu navegador.`,
  'Automation.Section.BackupFolder': `Carpeta de copia de seguridad`,
  'Automation.Section.Patches': `Parches`,
  'Automation.Section.ProductDetails': `Detalles del producto`,
  'Automation.BackupFolder': `Carpeta de copia de seguridad`,
  'Automation.OperationProgress': `Progreso de la operación`,
  'Automation.RescanInstaller': `Volver a analizar {InstallerFolder}`,
  'Automation.ScanningProgress': `Progreso del análisis`,
  'Automation.StartupScanProgress': `Progreso del análisis de inicio`,
  'Automation.ViewOrphanedFiles': `Detalles, archivos innecesarios`,
  'Automation.ViewOrphanedFiles.HelpText': `Disponibles para limpiar.`,
  'Automation.ViewRegisteredFiles': `Detalles, archivos que se han dejado en paz`,
  'Automation.ViewRegisteredFiles.HelpText': `Inventario de solo lectura.`,
  'Automation.SortStatus.Ascending': `Ordenado por {0}, ascendente`,
  'Automation.SortStatus.Descending': `Ordenado por {0}, descendente`,
  'Automation.Scroll.ScanResults': `Resultados del análisis`,
  'Automation.Scroll.ResultDetails': `Detalles del resultado`,
  'Automation.Scroll.FileDetails': `Detalles del archivo`,
  'Automation.Scroll.DialogBody': `Texto del cuadro de diálogo`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Archivos que no se pudieron procesar`,
  'Automation.RegisteredMissingSeeAlso': `Explica esta carpeta, y cómo recuperar un archivo, en el README`,
  'Tooltip.LeaveATip.About': `Cualquier propina se agradece mucho`,
  'Tooltip.CancellingPending': `Cancelación solicitada. InstallerClean está esperando a que el paso en curso llegue a un punto en el que pueda detenerse. Puede tardar unos segundos durante operaciones intensas de entrada/salida o una llamada a la base de datos MSI.`,
  'Tooltip.Close': `Cerrar`,
  'Tooltip.LeaveStarOnGitHub.About': `Una estrella ayuda a otras personas a encontrar InstallerClean`,
  'Tooltip.Minimise': `Minimizar`,
  'Tooltip.Move': `Mueve los archivos innecesarios a la carpeta de copia de seguridad`,
  'Tooltip.MoveNeedsDestination': `Mueve los archivos innecesarios a una carpeta de copia de seguridad. La elegirás a continuación.`,
  'Tooltip.Delete': `Elimina definitivamente los archivos innecesarios. Usa Mover en su lugar si quieres la oportunidad de convencerte de que todo va bien.`,
  'Tooltip.SigningCertificate': `Nombre del firmante del certificado Authenticode incorporado. La cadena no está verificada.`,
  'Body.MainExplanation.Lead': `Cualquier archivo innecesario de los de abajo se puede eliminar sin riesgo.`,
  'Body.MainExplanation.Why': `Están en {InstallerFolder}. InstallerClean pregunta a Windows por cada programa instalado: un archivo aparece en la lista de los que puedes eliminar sin riesgo cuando ningún programa lo reclama ({0}), o cuando un parche más nuevo lo ha sustituido y ningún programa podría volver atrás hasta él ({1}).`,
  'Body.MainExplanation.Action': `Muévelos a una carpeta de copia de seguridad que elijas y luego elimina esa carpeta cuando estés convencido de que tus programas siguen actualizándose y desinstalándose con normalidad. Devolverlos a {InstallerFolder} lo restaura todo. O elimínalos definitivamente ahora.`,
  'Body.PendingReboot.MsiExecuteMutex': `Algo está usando Windows Installer en este momento, como Windows Update o un programa que se está instalando o desinstalando. Mover y Eliminar están en pausa mientras eso ocurre, así que InstallerClean no tocará {InstallerFolder} hasta que termine. Después, usa Volver a analizar y estarán de nuevo disponibles.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows le negó a InstallerClean el permiso para comprobar si Windows Installer está ocupado, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si Windows sigue negándolo, este no es un equipo que InstallerClean pueda limpiar.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean no pudo comprobar si Windows Installer está ocupado, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si sigue sin poder comprobarlo, este no es un equipo que InstallerClean pueda limpiar.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean no pudo comprobar si Windows Installer está ocupado, porque Windows dio un error: {0} (error {1}). Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si sigue sin poder comprobarlo, este no es un equipo que InstallerClean pueda limpiar.`,
  'Body.PendingReboot.InstallerInProgress': `Una instalación anterior de Windows Installer no ha terminado, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Reinicia Windows. Una instalación que espera un reinicio continúa tras el reinicio, y la próxima vez que inicies InstallerClean, volverá a comprobarlo. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows tiene un cambio en {InstallerFolder} esperando al próximo reinicio, así que Mover y Eliminar están en pausa. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Body.NoFileSelected': `Selecciona un archivo para ver sus detalles.`,
  'Body.NoProductSelected': `Selecciona un producto para ver sus detalles.`,
  'Body.NoMetadata': `No hay metadatos disponibles.`,
  'Body.RegisteredMissingFromDisk': `Falta este archivo de instalación. Ahora mismo no causa ningún problema, y no lo causará hasta el día en que intentes actualizar o desinstalar el programa al que pertenece. Ese paso puede fallar entonces, porque Windows busca este archivo y no está.\n\nPara reponerlo, necesitas el instalador de la versión que ya tienes. Consíguelo del fabricante del programa y ejecútalo sobre tu copia actual. Una versión más nueva no sirve: tendría que quitar primero la que tienes, y ese es justo el paso que necesita este archivo. Desinstalar primero tampoco funciona, por la misma razón. Esto debería restaurar el archivo y dejar tu configuración intacta, pero Microsoft no lo garantiza.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `El README [explica esta carpeta], y cómo recuperar un archivo, con las propias palabras de Microsoft.`,
  'Body.NoPatches': `(ninguno)`,
  'Reason.Orphaned': `Huérfano`,
  'Reason.Superseded': `Sustituido`,
  'Reason.Obsoleted': `Obsoleto`,
  'Status.Scanning': `Analizando...`,
  'Status.Cancelling': `Cancelando...`,
  'Status.StartingScan': `Iniciando el análisis...`,
  'Status.QueryingApi': `Consultando a Windows el software instalado...`,
  'Status.ScanningCache': `Analizando la carpeta de la caché de instalación...`,
  'Status.CheckingRegistry': `Comprobando el registro en busca de paquetes adicionales...`,
  'Status.RegisteredPackagesFound': `Comparando los archivos con los programas instalados...`,
  'Status.CheckingRemaining': `Comprobando los archivos restantes...`,
  'Status.ScanComplete': `Análisis completado ({0})`,
  'Status.FoundUnused': `Se encontraron {0} {1} que puedes eliminar sin riesgo.`,
  'Status.PreparingDestination': `Preparando la carpeta de destino...`,
  'Status.Moving': `Moviendo archivos innecesarios...`,
  'Status.Deleting': `Eliminando archivos innecesarios...`,
  'Status.MoveCancelled.Partial': `Movimiento cancelado tras procesar {0} de {1} {2}.`,
  'Status.DeleteCancelled.Partial': `Eliminación cancelada tras procesar {0} de {1} {2}.`,
  'Status.MoveFailed': `{0}. Detalles en {1}.`,
  'Status.MoveFailed.NoLog': `{0}. No se pudo escribir el archivo crash.log.`,
  'Status.DeleteFailed': `{0}. Detalles en {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. No se pudo escribir el archivo crash.log.`,
  'Status.ScanAccessDenied': `Acceso denegado. Windows rechazó el análisis.`,
  'Status.ScanStopped': `Análisis detenido.`,
  'Status.ScanCancelled': `Análisis cancelado.`,
  'Status.Ready': `Listo`,
  'Status.ScanFailedDetails': `Análisis fallido ({0}). Detalles en {1}.`,
  'Status.ScanFailedDetails.NoLog': `Análisis fallido ({0}). No se pudo escribir el archivo crash.log.`,
  'Completion.AllClean': `Todo limpio`,
  'Completion.NothingToCleanUp': `Nada que limpiar en {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `Análisis de {0} {1} en {2}`,
  'Completion.Freed': `{0} liberados`,
  'Completion.Moved': `{0} movidos`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `No se movió nada`,
  'Completion.NothingDeleted': `No se eliminó nada`,
  'Completion.FailedCount.Singular': `No se pudo mover {0} archivo.`,
  'Completion.FailedCount.Plural': `No se pudieron mover {0} archivos.`,
  'Completion.FailedCountDelete.Singular': `No se pudo eliminar {0} archivo.`,
  'Completion.FailedCountDelete.Plural': `No se pudieron eliminar {0} archivos.`,
  'Completion.MoveSummary.Singular': `{0} {1} movido a: {2}`,
  'Completion.MoveSummary.Plural': `{0} {1} movidos a: {2}`,
  'Completion.PermanentDeleteSummary.Singular': `{0} {1} eliminado definitivamente`,
  'Completion.PermanentDeleteSummary.Plural': `{0} {1} eliminados definitivamente`,
  'Summary.RegisteredStillUsed.Singular': `{0} archivo dejado en paz`,
  'Summary.RegisteredStillUsed.Plural': `{0} archivos dejados en paz`,
  'Summary.OrphanedToCleanUp.Singular': `{0} archivo innecesario para limpiar`,
  'Summary.OrphanedToCleanUp.Plural': `{0} archivos innecesarios para limpiar`,
  'Summary.MissingFromDisk.Singular': `Windows tiene un registro de {0} archivo que no está en {InstallerFolder}: {1}. En el día a día no causa problemas, pero una actualización o desinstalación de ese programa puede fallar. Abre Detalles para saber qué hacer.`,
  'Summary.MissingFromDisk.Plural': `Windows tiene registros de {0} archivos que no están en {InstallerFolder}: {1}. En el día a día no causan problemas, pero una actualización o desinstalación de esos programas puede fallar. Abre Detalles para saber qué hacer.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} programa más`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} programas más`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} archivo sin ningún programa nombrado en los registros`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} archivos sin ningún programa nombrado en los registros`,
  'Summary.OperationFiles': `{0} de {1} {2}`,
  'Summary.OrphanedWindow': `{0} {1} para limpiar ({2})`,
  'Summary.RegisteredWindow.Singular': `{0} archivo dejado en paz ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} archivos dejados en paz ({1})`,
  'Confirm.MoveTitle': `¿Mover {0} {1} ({2})?`,
  'Confirm.DeleteTitle': `¿Eliminar {0} {1} ({2})?`,
  'Error.AdminRequiredTitle': `Acceso denegado`,
  'Error.AdminRequiredBody': `Windows le negó el acceso a InstallerClean, así que se detuvo. No se ha eliminado nada.\n\nInstallerClean ya se estaba ejecutando como administrador, así que volver a iniciarlo de esa forma no servirá de nada. Windows no dice nada más sobre qué denegó el acceso, así que no hay nada concreto que puedas probar.`,
  'Error.StoppedTitle': `InstallerClean se detuvo`,
  'Error.ScanFailedTitle': `Análisis fallido`,
  'Error.NothingRemoved': `No se ha eliminado nada.`,
  'Error.NothingOfferedNothingRemoved': `No se ha incluido ningún archivo en la lista de los que puedes eliminar sin riesgo y no se ha quitado nada.`,
  'Error.InstallerDbEmpty': `No se pudieron leer algunos de los registros de Windows Installer en este PC, así que InstallerClean no puede saber qué archivos de {InstallerFolder} siguen siendo necesarios, y se ha detenido.`,
  'Error.MsiAccessDenied': `Windows Installer no dejó que InstallerClean enumerara lo que hay instalado. InstallerClean ya se estaba ejecutando como administrador, así que volver a ejecutarlo como administrador no cambiará nada. Sin esa lista no hay forma segura de saber qué archivos en caché siguen haciendo falta, así que InstallerClean se detuvo.`,
  'Error.MsiNonSuccess': `Windows Installer no pudo darle a InstallerClean una lista legible de los programas instalados: leyó {1} {2} y luego una entrada llegó ilegible (código de error {0}). En lugar de trabajar con una lista leída a medias, InstallerClean se detuvo.`,
  'Error.InvalidDestinationTitle': `Destino no válido`,
  'Error.DestinationWriteFailedTitle': `No se pudo usar esa carpeta de copia de seguridad`,
  'Error.MoveFailedTitle': `Movimiento fallido`,
  'Error.DeleteFailedTitle': `Eliminación fallida`,
  'Error.SettingNotSavedTitle': `Ajuste no guardado`,
  'Error.SettingNotSavedBody': `No se pudo guardar el cambio. La próxima vez que se inicie, InstallerClean volverá al ajuste anterior.`,
  'Error.LanguageNotChangedBody': `No se cambió el idioma porque InstallerClean no pudo guardar el ajuste.`,
  'Error.DestinationInsideInstaller': `El destino no puede estar dentro de la carpeta de Windows Installer.`,
  'Error.DestinationInSystemFolder': `El destino {0} se resuelve dentro de una carpeta del sistema de Windows. Elige una ruta fuera de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% y %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Espacio insuficiente`,
  'Error.NotEnoughSpaceBody': `No hay sitio suficiente en {0}\n\nNecesario: {1}\nDisponible: {2}`,
  'Error.AccessDeniedDestination': `No tienes permiso para escribir en {0}.\nPrueba con una carpeta de tu perfil de usuario o en una unidad de tu propiedad.`,
  'Error.PathTooLong': `La ruta {0} es demasiado larga para Windows. Elige una ruta más corta.`,
  'Error.DestinationMissing': `La carpeta {0} no existe y no se pudo crear. Comprueba la letra de la unidad o la ruta de red.`,
  'Error.IOWriteDestination': `Windows no puede escribir en {0}.\nDetalles en {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows no puede escribir en {0}. No se pudo escribir el archivo crash.log.`,
  'Error.WriteDestination': `No se puede escribir en {0}.\nDetalles en {1}.`,
  'Error.WriteDestination.NoLog': `No se puede escribir en {0}. No se pudo escribir el archivo crash.log.`,
  'Error.MissingSourceFile': `El archivo ya no existe.`,
  'Error.SourceIsReparsePoint.Singular': `Este archivo está almacenado de una forma especial que InstallerClean no toca, así que se dejó en paz.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows denegó el acceso a InstallerClean, así que este archivo se dejó donde estaba.`,
  'Error.AccessDenied.Plural': `Windows denegó el acceso a InstallerClean, así que estos archivos se dejaron donde estaban.`,
  'Error.FileInUse.Singular': `Otro programa está usando este archivo, así que se dejó donde estaba. Inténtalo más tarde.`,
  'Error.FileInUse.Plural': `Otro programa está usando estos archivos, así que se dejaron donde estaban. Inténtalo más tarde.`,
  'Error.IOFailure.Singular': `Falló la lectura o la escritura de este archivo, así que se dejó donde estaba.`,
  'Error.IOFailure.Plural': `Falló la lectura o la escritura de estos archivos, así que se dejaron donde estaban.`,
  'Error.UnknownError.Singular': `Algo inesperado salió mal con este archivo, así que se dejó donde estaba.`,
  'Error.UnknownError.Plural': `Algo inesperado salió mal con estos archivos, así que se dejaron donde estaban.`,
  'Error.MoveIntoInstaller': `Se rechaza mover archivos a la carpeta de Windows Installer (destino: {0}).`,
  'Error.DestinationNotFullyQualified': `La carpeta de copia de seguridad tiene que ser una ruta completa a una carpeta, empezando por una letra de unidad o un recurso compartido de red (por ejemplo D:\\Backup, o \\\\servidor\\backup). InstallerClean no puede usar esta: {0}`,
  'BrowserLaunch.FailedTitle': `No se pudo abrir el navegador`,
  'UpdateCheck.Title': `Buscar actualizaciones`,
  'UpdateCheck.Status.Checking': `Buscando...`,
  'UpdateCheck.Status.UpToDate': `Estás al día.`,
  'UpdateCheck.Failed.NetworkUnavailable': `No se pudo conectar con GitHub. Comprueba tu conexión a internet y vuelve a intentarlo.`,
  'UpdateCheck.Failed.ServerError': `La comprobación de actualizaciones recibió un error en lugar de la página de versiones de GitHub. Vuelve a intentarlo más tarde o abre [la página de versiones] en tu navegador.`,
  'UpdateCheck.Failed.ResponseParseError': `La comprobación de actualizaciones no pudo saber, a partir de la respuesta de GitHub, cuál es la versión más reciente. Vuelve a intentarlo más tarde o abre [la página de versiones] en tu navegador.`,
  'UpdateCheck.Failed.Timeout': `Se agotó el tiempo de espera de la comprobación. Tu conexión con GitHub puede ser lenta; vuelve a intentarlo.`,
  'UpdateCheck.Failed.Unknown': `La comprobación falló por un motivo desconocido. Los detalles están en {0} por si necesitas informar del problema.`,
  'BrowserLaunch.ClipboardOk': `El enlace está en el portapapeles, así que puedes pegarlo tú mismo:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean tampoco pudo copiar el enlace al portapapeles, así que aquí está:&#10;&#10;{0}`,
  'Error.DestinationChangedMidBatch': `InstallerClean ya no pudo confirmar la carpeta de copia de seguridad, así que se detuvo. Comprueba {0}, luego Volver a analizar e inténtalo de nuevo.`,
  'Error.CannotWriteFolder': `No se puede escribir en {0}.`,
  'Error.DestinationCollision': `Ya hay un archivo llamado '{0}' en la carpeta de copia de seguridad.`,
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Ya se está ejecutando.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Se produjo un error inesperado e InstallerClean debe cerrarse.\n\n{0}\n\nDetalles guardados en:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Se produjo un error inesperado e InstallerClean debe cerrarse.\n\n{0}\n\nNo se pudo escribir el archivo crash.log.`,
  'Startup.ErrorTitle': `Error de inicio`,
  'Startup.FailedToStart': `No se pudo iniciar ({0}). Detalles guardados en:\n{1}`,
  'Startup.FailedToStart.NoLog': `No se pudo iniciar ({0}). No se pudo escribir el archivo crash.log.`,
  'FilePicker.ChooseDestinationTitle': `Elige la carpeta de destino para los archivos movidos`,
  'Version.Display': `Versión {0}`,
  'Plural.File.Singular': `archivo`,
  'Plural.File.Plural': `archivos`,
  'Plural.Error.Singular': `error`,
  'Plural.Error.Plural': `errores`,
  'Plural.Package.Singular': `paquete`,
  'Plural.Package.Plural': `paquetes`,
  'Plural.Product.Singular': `producto`,
  'Plural.Product.Plural': `productos`,
  'Plural.Patch.Singular': `parche`,
  'Plural.Patch.Plural': `parches`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `menos de un segundo`,
  'Display.ElapsedLong.Seconds': `{0:F1} segundos`,
  'Cli.UnknownArgument': `Error: argumento desconocido '{0}'`,
  'Cli.Cancelling': `Cancelando...`,
  'Cli.Cancelled': `Operación cancelada.`,
  'Cli.GenericError': `Error: fallo inesperado ({0}). Detalles escritos en {1}.`,
  'Cli.GenericError.NoLog': `Error: fallo inesperado ({0}). No se pudo escribir el registro de fallos.`,
  'Cli.ScanningInstaller': `Analizando {InstallerFolder}...`,
  'Cli.FoundOrphans': `Se encontraron {0} {1} innecesarios para limpiar ({2}).`,
  'Cli.DeletingFiles': `Eliminando {0} {1} innecesarios...`,
  'Cli.DeletedFiles': `Se eliminaron definitivamente {0} {1} innecesarios.`,
  'Cli.NoMoveDestination': `Error: no se ha especificado un destino para mover. Usa /m RUTA. (Una ubicación predeterminada configurada en la GUI se guarda por usuario y no se aplica a las ejecuciones programadas ni a las de cuenta de servicio.)`,
  'Cli.MoveDestinationInsideInstaller': `Error: el destino no puede estar dentro de la carpeta de Windows Installer.`,
  'Cli.MoveDestinationRelative': `Error: el destino debe ser una ruta completa. Recibido: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Error: el destino {0} se resuelve dentro de una carpeta del sistema de Windows. Elige una ruta fuera de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% y %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Error: algo está usando Windows Installer en este momento, como Windows Update o un programa que se está instalando o desinstalando. /m y /d están bloqueados mientras eso ocurre. Inténtalo de nuevo cuando haya terminado.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Error: una instalación anterior de Windows Installer no ha terminado. /m y /d están bloqueados, así que InstallerClean no tocará {InstallerFolder}. Reinicia Windows y luego vuelve a ejecutar el comando. Una instalación que espera un reinicio continúa tras el reinicio. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Error: Windows tiene un cambio en {InstallerFolder} esperando al próximo reinicio ({0}). /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo.`,
  'Cli.MovingFiles': `Moviendo {0} {1} innecesarios a {2}...`,
  'Cli.MovedFiles': `Se movieron {0} {1} innecesarios.`,
  'Cli.MutexBlocked': `Otro proceso de InstallerClean mantiene el bloqueo de instancia única (la ventana de la aplicación, otra ejecución desde la línea de comandos o el desinstalador de InstallerClean). Código de salida 75 (transitorio); es seguro reintentar más tarde.`,
  'Cli.EventLogUnavailable': `Nota: error al escribir en el registro de eventos. Comprueba los permisos del registro Aplicación o las directivas de grupo.`,
  'CrashLog.PrivacyHeader': `# crash.log recoge las excepciones no controladas de InstallerClean.\n# Con permisos elevados, los mensajes de excepción del framework\n# pueden incluir rutas de archivo de la sesión en curso (incluidos\n# perfiles de otros usuarios enumerados por las consultas de Windows\n# Installer). Los mensajes de fallo de red de la comprobación de\n# actualizaciones o del envío del registro de resultados pueden\n# incluir la URL de destino y la IP o el proxy resueltos. Las\n# entradas sobre registros ilegibles de Windows Installer pueden\n# incluir un SID de cuenta de Windows (S-1-5-21-...) y los códigos\n# de producto del software instalado.\n# Quita los tres tipos de dato antes de adjuntar este archivo a un\n# informe de error público.\n`,
  'Cli.Help.Header': `InstallerClean - limpiar {InstallerFolder}`,
  'Cli.Help.Usage': `Uso:`,
  'Cli.Help.Help': `  installerclean-cli --help     Muestra esta ayuda (acepta también /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version  Muestra la versión (acepta también -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         Solo analizar - lista los innecesarios`,
  'Cli.Help.Delete': `  installerclean-cli /d         Elimina definitivamente los innecesarios`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         Mueve a la carpeta de copia de seguridad`,
  'Cli.Help.MovePath': `  installerclean-cli /m RUTA    Mueve a la ruta especificada`,
  'Cli.Help.NoteLine1': `installerclean-cli bloquea el símbolo del sistema hasta terminar,&#10;para que un script o una tarea programada pueda esperarlo.`,
  'Cli.Help.ExitCodesHeader': `Códigos de salida:`,
  'Cli.Help.ExitCodeOk': `  0   correcto: hizo lo que se le pidió`,
  'Cli.Help.ExitCodeError': `  1   nada procesado: la ejecución falló o fue rechazada`,
  'Cli.Help.ExitCodePartial': `  2   parcial: unos procesados y otros no (un fallo o un Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  transitorio: algo temporal bloqueó la ejecución (ver el mensaje)`,
  'Cli.Help.ExitCodeCancelled': `  130 cancelado (Ctrl+C)`,
  'Tooltip.ChangeLanguage': `Cambia el idioma. El programa se reiniciará.`,
  'Automation.ChangeLanguage': `Cambiar el idioma`,
  'Automation.ChangeLanguage.HelpText': `El programa se reiniciará.`,
  'Body.NotScanned.Lead': `Aún no se ha analizado nada.`,
  'Body.NotScanned.Why': `Pulsa Volver a analizar para revisar {InstallerFolder} en busca de archivos de instalación que ya no necesita ningún programa.`,
  'Confirm.MoveSameDrive': `Esa carpeta está en la misma unidad, así que el espacio no volverá hasta que la elimines. Elige una carpeta en otra unidad si quieres el espacio de inmediato.`,
  'Error.ScanCorrelationFailed': `InstallerClean no pudo hacer coincidir los registros de Windows Installer con el contenido de {InstallerFolder}. Casi nada de lo que señalan los registros está realmente ahí, y casi nada de lo que hay ahí lo nombra ningún registro, así que no se pudo demostrar que ningún archivo fuera innecesario.`,
  'Error.CandidateOutsideCache.Singular': `Este archivo no está directamente dentro de la carpeta de Windows Installer, así que se dejó en paz.`,
  'Completion.MoveCancelledSummary': `Cancelaste tras mover {0} de {1} {2} a {3}.`,
  'Completion.PermanentDeleteCancelledSummary': `Cancelaste tras eliminar definitivamente {0} de {1} {2}.`,
  'Body.PendingReboot.Lead': `Estos archivos no se pueden limpiar ahora mismo.`,
  'Cli.TooManyArguments': `Error: argumento extra inesperado '{0}'. Si la carpeta de destino tiene un espacio, escribe toda la ruta entre comillas: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Carpeta por usuario; ejecuciones programadas o SYSTEM: /m RUTA.`,
  'Error.ScanRecordsUnreadable': `InstallerClean no pudo leer lo suficiente de los registros de Windows Installer para estar seguro de qué sigue haciendo falta: la lista de programas instalados llegó incompleta, y leer esos mismos registros directamente desde el registro de Windows también dio errores. Un archivo podría parecer huérfano solo porque el registro que lo nombra era uno de los ilegibles, así que InstallerClean se detuvo.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer nunca señaló el final de la lista de programas instalados: InstallerClean leyó {2} {3} y luego se rindió tras {0} entradas (último código de error {1}). De una lista sin final no hay que fiarse, así que InstallerClean se detuvo.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer nunca señaló el final de la lista de parches de un programa: InstallerClean leyó {2} {3} y luego se rindió tras {0} entradas (último código de error {1}). De una lista sin final no hay que fiarse, así que InstallerClean se detuvo.`,
  'Completion.DonateAsk': `Cualquier propina se agradece mucho`,
  'About.Link.Guide': `Guía y preguntas frecuentes`,
  'About.Link.ReportProblem': `Informar de un problema`,
  'About.AutoUpdateCheck': `Buscar actualizaciones automáticamente`,
  'Automation.About.Guide.HelpText': `Abre el readme en github en tu navegador.`,
  'Automation.About.ReportProblem.HelpText': `Abre el rastreador de problemas (Issues) en github.com en tu navegador.`,
  'Automation.AutoUpdateCheck.HelpText': `Si está marcada, InstallerClean busca en github una versión más reciente cuando lo ejecutas.`,
  'Tooltip.MoveSameDrive': `Mueve los archivos innecesarios a la carpeta de copia de seguridad. Está en la misma unidad, así que no recuperarás el espacio hasta que elimines esa carpeta.`,
  'Confirm.DeletePermanently.Singular': `Este archivo se eliminará definitivamente. Es seguro hacerlo, pero si quieres una copia, usa Mover en su lugar.`,
  'Confirm.DeletePermanently.Plural': `Estos archivos se eliminarán definitivamente. Es seguro hacerlo, pero si quieres una copia, usa Mover en su lugar.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean no consiguió que Windows resolviera la ruta real de {InstallerFolder}, así que no se pudo demostrar que ningún archivo estuviera dentro y no se incluyó ninguno en la lista de los que puedes eliminar sin riesgo. Este análisis no encontró nada porque esa comprobación falló, no porque la carpeta esté limpia.`,
  'Automation.Scroll.ProductDetails': `Detalles del producto`,
  'Body.PendingReboot.Other': `Windows Installer tiene algo sin terminar, así que Mover y Eliminar están en pausa e InstallerClean no tocará {InstallerFolder}. Cuando se haya resuelto, usa Volver a analizar y estarán de nuevo disponibles.`,
  'Cli.TooManyArgumentsNoPath': `Error: argumento extra inesperado '{0}'. /s y /d no admiten más argumentos, y solo se puede usar un modificador por ejecución.`,
  'Cli.MissingFromDisk.Singular': `Windows tiene un registro de {0} archivo que no está en {InstallerFolder}: {1}. En el día a día no causa problemas, pero una actualización o desinstalación de ese programa puede fallar. Para reponer el archivo, necesitas el instalador de la versión que ya tienes. Consíguelo del fabricante del programa y ejecútalo sobre tu copia actual. Una versión más nueva no sirve: tendría que quitar primero la que tienes, y ese es justo el paso que necesita este archivo. Desinstalar primero tampoco funciona, por la misma razón. Esto debería restaurar el archivo y dejar tu configuración intacta, pero Microsoft no lo garantiza.`,
  'Cli.MissingFromDisk.Plural': `Windows tiene registros de {0} archivos que no están en {InstallerFolder}: {1}. En el día a día no causan problemas, pero una actualización o desinstalación de esos programas puede fallar. Para reponer un archivo, necesitas el instalador de la versión que ya tienes de ese programa. Consíguelo del fabricante del programa y ejecútalo sobre tu copia actual. Una versión más nueva no sirve: tendría que quitar primero la que tienes, y ese es justo el paso que necesita el archivo. Desinstalar primero tampoco funciona, por la misma razón. Esto debería restaurar el archivo y dejar tu configuración intacta, pero Microsoft no lo garantiza.`,
  'Cli.MoveNotEnoughSpace': `Error: espacio insuficiente en {0}. Mover estos archivos necesita {1} y hay {2} libres. No se ha movido nada.`,
  'Cli.PendingRebootBlocked.Other': `Error: Windows Installer tiene algo sin terminar, así que /m y /d están bloqueados e InstallerClean no tocará {InstallerFolder}. Inténtalo de nuevo cuando se haya resuelto.`,
  'Cli.ScanSignal.Busy': `Windows Installer estaba ocupado cuando empezó el análisis, por ejemplo con Windows Update o con un programa que se estaba instalando o desinstalando, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Vuelve a ejecutar el comando cuando Windows Installer haya terminado.`,
  'Cli.ScanSignal.Suspended': `Una instalación anterior de Windows Installer no había terminado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que esa instalación termine. Reinicia Windows y luego vuelve a ejecutar el comando. Una instalación que espera un reinicio continúa tras el reinicio. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó.`,
  'Cli.ScanSignal.RenameInCache': `Windows tenía un cambio en {InstallerFolder} esperando al próximo reinicio cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows y luego vuelve a ejecutar el comando.`,
  'Cli.ScanSignal.RenameUnresolved': `Windows tenía un cambio de archivos esperando al próximo reinicio cuando empezó el análisis, e InstallerClean no pudo saber a qué archivos afecta, así que dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows y luego vuelve a ejecutar el comando.`,
  'Cli.ScanSignal.AccessRefused': `Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando.`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean no pudo leer una opción de Windows que comprueba, así que no pudo saber si Windows Installer estaba ocupado o tenía trabajo esperando a un reinicio cuando empezó el análisis. InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando.`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis. Windows dio un error: {0} (error {1}). InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows y luego vuelve a ejecutar el comando.`,
  'Cli.ScanSignal.Other': `Windows Installer tenía algo sin terminar cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que eso termine. Vuelve a ejecutar el comando cuando haya terminado.`,
  'Cli.ScanSignal.ClockSetBack': `El reloj de este equipo retrocedió o se atrasó mientras se ejecutaba el análisis, así que InstallerClean dejó en paz los archivos de los que no pudo saber si se acababan de añadir o modificar. Vuelve a ejecutar el comando.`,
  'Cli.FoundNoOrphans': `No se identificaron archivos innecesarios.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean ya no pudo confirmar la carpeta de copia de seguridad, así que se detuvo. Comprueba {0} y vuelve a ejecutar el comando.`,
  'Cli.Help.Summary': `Quita archivos .msi/.msp en caché que ningún programa instalado necesita.`,
  'Cli.Help.Elevation': `Requiere símbolo del sistema como administrador; sin él no analiza.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean no pudo hacer coincidir los registros de Windows Installer con el contenido de {InstallerFolder}. La carpeta tiene archivos, pero ni un solo registro señala nada de lo que hay ahí, así que no se pudo demostrar que ningún archivo fuera innecesario.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean no puede analizar {InstallerFolder} en este PC. Windows sitúa esa carpeta en {0}, e InstallerClean solo analiza una carpeta Installer que Windows sitúe en su propia ruta.`,
  'Completion.NothingOffered': `No se puede eliminar ningún archivo`,
  'Completion.HeldBack.Singular': `{0} archivo dejado en paz. El análisis lo incluyó en la lista de archivos que puedes eliminar sin riesgo, pero la comprobación final antes de mover o eliminar no pudo confirmarlo.`,
  'Completion.HeldBack.Plural': `{0} archivos dejados en paz. El análisis los incluyó en la lista de archivos que puedes eliminar sin riesgo, pero la comprobación final antes de mover o eliminar no pudo confirmarlo.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows tiene un cambio de archivos esperando al próximo reinicio e InstallerClean no puede saber a qué archivos afecta, así que no puede descartar que estén en {InstallerFolder}. Mover y Eliminar están en pausa. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Completion.MoveRestoreHint': `Elimina esa carpeta cuando estés convencido de que todo va bien.`,
  'Completion.MoveRestoreHintSameDrive': `Elimina esa carpeta cuando estés convencido de que todo va bien. Hasta entonces no recuperarás el espacio.`,
  'Confirm.MoveDestination.Singular': `Este archivo se moverá a:`,
  'Confirm.MoveDestination.Plural': `Estos archivos se moverán a:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Error: Windows tiene un cambio de archivos esperando al próximo reinicio e InstallerClean no puede saber a qué archivos afecta, así que no puede descartar que estén en {InstallerFolder}. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo.`,
  'Cli.MoveRestoreHint': `Comprueba que tus programas siguen actualizándose y desinstalándose con normalidad, y luego elimina {0}.`,
  'Error.ScanStoppedDetails': `Esto también queda registrado en {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean no pudo leer una de las opciones de Windows que comprueba antes de tocar {InstallerFolder}, así que no puede saber si Windows Installer está ocupado o tiene trabajo esperando a un reinicio. Mover y Eliminar están en pausa. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo. Si la opción sigue sin poder leerse, este no es un equipo que InstallerClean pueda limpiar.`,
  'Cli.InstallerLockAccessRefused': `Error: Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado, así que no pudo descartar que un archivo hiciera falta a mitad del proceso. No se ha eliminado nada.`,
  'Cli.MoveCancelledRestoreHint': `Deshacerlo es sencillo. Muévelos de vuelta desde {0} a {InstallerFolder} y todo quedará como estaba.`,
  'Cli.MoveInstallerLockAccessRefused': `Error: Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado, así que no pudo descartar que un archivo hiciera falta a mitad del proceso. No se ha movido nada.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Error: InstallerClean no pudo leer uno de los valores del registro que comprueba antes de tocar {InstallerFolder}, así que no puede saber si Windows Installer está ocupado o tiene trabajo esperando a un reinicio. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. Si la lectura sigue fallando, este no es un equipo que InstallerClean pueda limpiar.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Error: InstallerClean no pudo comprobar si Windows Installer está ocupado, así que no puede descartar una instalación en curso. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. Si la comprobación sigue fallando, este no es un equipo que InstallerClean pueda limpiar.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Error: InstallerClean no pudo comprobar si Windows Installer está ocupado, porque Windows dio un error: {0} (error {1}), así que no puede descartar una instalación en curso. /m y /d están bloqueados. Reinicia Windows y vuelve a intentarlo. Si la comprobación sigue fallando, este no es un equipo que InstallerClean pueda limpiar.`,
  'Completion.MoveCancelledRestoreHint': `Deshacerlo es sencillo. Muévelos de vuelta a {InstallerFolder} y todo quedará como estaba.`,
  'Error.MoveStoppedTitle': `Movimiento detenido`,
  'Field.NoNamedProduct': `(sin programa)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} ausentes`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} ausente`,
  'UpdateCheck.Failed.Unknown.NoLog': `La comprobación falló por un motivo desconocido. No se pudo escribir el archivo crash.log.`,
  'Startup.AdminRightsNeededTitle': `Se necesitan permisos de administrador`,
  'Startup.AdminRightsNeededBody': `InstallerClean necesita permisos de administrador para ver todos los programas instalados en este PC, y no se está ejecutando como administrador, así que no hará el análisis. No se ha cambiado nada.\n\nVuelve a ejecutar InstallerClean como administrador.`,
  'Cli.AdminRightsNeeded': `InstallerClean necesita permisos de administrador para ver todos los programas instalados en este PC, y no se está ejecutando como administrador, así que no hará el análisis. No se ha cambiado nada. Vuelve a ejecutarlo desde un símbolo del sistema como administrador.`,
  'Error.ScanInstallerFolderNotFound': `Windows indica que {InstallerFolder} no existe en este PC, así que InstallerClean se detuvo.`,
  'Error.ScanInstallerFolderListFailed': `Windows devolvió un error cuando InstallerClean intentó listar los archivos de {InstallerFolder}, así que no pudo obtener una lista completa y se detuvo.`,
  'Body.RescanNotFinished.Lead': `Nada que mostrar hasta el próximo análisis.`,
  'Body.RescanNotFinished.Why': `El análisis que se ejecuta después de Mover o Eliminar no terminó, así que no hay ninguna lista que mostrar. Pulsa Volver a analizar para analizar {InstallerFolder} otra vez.`,
  'Body.RescanNotFinished.Recorded': `Lo que lo detuvo queda registrado en {0}.`,
  'Status.MatchingCount': `{0} de {1}`,
  'Status.WaitingForDrive': `Esperando a que responda la unidad {0}...`,
  'Status.WaitingForPath': `Esperando a que responda {0}...`,
  'Action.StopWaiting': `Continuar _sin esperar`,
  'Automation.StopWaitingForDrive': `Continuar sin esperar, unidad {0}`,
  'Automation.StopWaitingForPath': `Continuar sin esperar, {0}`,
  'Status.StopWaitingLeavesAlone': `Cualquier archivo que InstallerClean no pueda comprobar sin ello se dejará en paz.`,
  'Automation.WaitingLineWithStopKey': `{0} Pulsa Alt+{1} para continuar sin esperar. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean dejó de esperar a la unidad {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa unidad. Pulsa Volver a analizar cuando vuelva a responder con normalidad.`,
  'Summary.SourceGivenUp.Path': `InstallerClean dejó de esperar a {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa ubicación. Pulsa Volver a analizar cuando vuelva a responder con normalidad.`,
  'Summary.SourcesGivenUp': `InstallerClean dejó de esperar a más de una unidad o recurso compartido ({0}), así que dejó en paz cualquier archivo que no pudiera comprobar sin ellos. Pulsa Volver a analizar cuando vuelvan a responder con normalidad.`,
  'Summary.ScanSignal.Busy': `Windows Installer estaba ocupado cuando empezó el análisis, por ejemplo con Windows Update o con un programa que se estaba instalando o desinstalando, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Pulsa Volver a analizar cuando Windows Installer haya terminado.`,
  'Summary.ScanSignal.Suspended': `Una instalación anterior de Windows Installer no había terminado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que esa instalación termine. Reinicia Windows. Una instalación que espera un reinicio continúa tras el reinicio, y la próxima vez que inicies InstallerClean, volverá a comprobarlo. Si este mensaje vuelve a aparecer, vuelve a ejecutar el instalador del programa que se estaba instalando o desinstalando, y Windows Installer te ofrecerá deshacer los cambios realizados por la instalación que no terminó.`,
  'Summary.ScanSignal.RenameInCache': `Windows tenía un cambio en {InstallerFolder} esperando al próximo reinicio cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Summary.ScanSignal.RenameUnresolved': `Windows tenía un cambio de archivos esperando al próximo reinicio cuando empezó el análisis, e InstallerClean no pudo saber a qué archivos afecta, así que dejó en paz los archivos que no puede comprobar hasta que se aplique ese cambio. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Summary.ScanSignal.AccessRefused': `Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean no pudo leer una opción de Windows que comprueba, así que no pudo saber si Windows Installer estaba ocupado o tenía trabajo esperando a un reinicio cuando empezó el análisis. InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis, así que dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean no pudo comprobar si Windows Installer estaba ocupado cuando empezó el análisis. Windows dio un error: {0} (error {1}). InstallerClean dejó en paz los archivos que no puede comprobar mientras Windows Installer esté ocupado. Reinicia Windows. La próxima vez que inicies InstallerClean, volverá a comprobarlo.`,
  'Summary.ScanSignal.Other': `Windows Installer tenía algo sin terminar cuando empezó el análisis, así que InstallerClean dejó en paz los archivos que no puede comprobar hasta que eso termine. Pulsa Volver a analizar cuando haya terminado.`,
  'Summary.ScanSignal.ClockSetBack': `El reloj de este equipo retrocedió o se atrasó mientras se ejecutaba el análisis, así que InstallerClean dejó en paz los archivos de los que no pudo saber si se acababan de añadir o modificar. Pulsa Volver a analizar.`,
  'Display.DriveName': `unidad {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean dejó de esperar a la unidad {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa unidad. Cuando vuelva a responder con normalidad, vuelve a ejecutar el comando.`,
  'Cli.SourceGivenUp.Path': `InstallerClean dejó de esperar a {0}, así que dejó en paz cualquier archivo que no pudiera comprobar sin esa ubicación. Cuando vuelva a responder con normalidad, vuelve a ejecutar el comando.`,
  'Cli.SourcesGivenUp': `InstallerClean dejó de esperar a más de una unidad o recurso compartido ({0}), así que dejó en paz cualquier archivo que no pudiera comprobar sin ellos. Cuando vuelvan a responder con normalidad, vuelve a ejecutar el comando.`,
  'Action.CloseWithoutDonating': `_Cerrar sin dejar propina`,
  'Tooltip.Donate': `La verdad es que debería cobrar por InstallerClean, porque me ha llevado muchísimo trabajo, pero quiero que siga siendo gratis para que ayude a cuanta más gente mejor. Tu donativo hace que valga la pena y lo agradezco muchísimo.`,
  'Cli.DonateAsk': `InstallerClean es gratis. Si te ha ayudado, se agradece mucho una propina: {0}`,
  'Completion.SendReport': `Enviar informe _anónimo`,
  'Completion.ReportPanel.Intro': `El informe añade tu resultado a [este gráfico] en GitHub, que muestra cuánto espacio están recuperando las personas con InstallerClean. También incluye estos datos técnicos, que me ayudan a detectar errores:`,
  'Completion.ReportPanel.Freed': `Cuánto espacio se liberó y cuántos archivos se movieron o eliminaron`,
  'Completion.ReportPanel.Durations': `Cuánto tardó el análisis, y cuánto tardó Mover o Eliminar y si terminó`,
  'Completion.ReportPanel.LeftAlone': `Cuántos archivos se dejaron en paz y por qué`,
  'Completion.ReportPanel.Windows': `Qué Windows tienes y en qué idioma está configurado, y qué versión de InstallerClean ejecutaste`,
  'Completion.ReportPanel.Errors': `Cualquier cosa que haya fallado`,
  'Completion.ReportPanel.ReportId': `Un código aleatorio creado para este informe, para que solo se cuente una vez si se envía más de una vez`,
  'Completion.ReportPanel.Closing': `Salvo ese código, cada uno de estos datos es un número o una etiqueta. Nada del informe te identifica a ti, a tu PC, tus archivos ni tus programas, y nunca veo tu dirección IP.`,
  'Automation.ReportInfo': `Qué contiene el informe`,
  'Automation.Scroll.ReportContents': `Qué contiene el informe`,
  'Completion.ReportPanel.SeeReport': `Ver exactamente qué se envía`,
  'Window.Report.Title': `El informe anónimo`,
  'Window.Report.Unreadable': `InstallerClean no pudo leer el informe.`,
  'Automation.Scroll.Waiting': `Esperando a una unidad o recurso compartido`,
  'Completion.RecentChange.Singular': `Se ha dejado en paz un archivo ({2}) porque Windows indica que cambió después de que empezara el análisis. Si algo se estaba instalando o actualizando, vuelve a analizar cuando haya terminado.`,
  'Completion.RecentChange.Plural': `Se han dejado en paz {0} {1} ({2}) porque Windows indica que cambiaron después de que empezara el análisis. Si algo se estaba instalando o actualizando, vuelve a analizar cuando haya terminado.`,
  'UpdateNotice.Available': `Está disponible InstallerClean {0}. Tienes la versión {1}.`,
  'UpdateNotice.Download': `Descárgalo de GitHub`,
  'Automation.UpdateNotice.Download': `Descárgalo de github`,
  'UpdateNotice.Recommended': `Se recomienda encarecidamente usar la versión más reciente.`,
  'UpdateNotice.UpdateNow': `Actualizar ahora`,
  'UpdateNotice.Downloading': `Descargando InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `No se pudo descargar la actualización.`,
  'UpdateNotice.InstallFailed': `No se pudo instalar la actualización.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Continuar sin actualizar`,
  'Cli.UpdatePrompt': `¿Actualizar ahora? Se recomienda encarecidamente usar la versión más reciente. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `S`,
  'Cli.UpdateAnswerNo': `N`,
  'Cli.UpdateListsOnlyAfterDelete': `La nueva versión analizará y mostrará lo que encuentre, sin eliminar nada. Para eliminar, vuelve a ejecutar /d después.`,
  'Cli.UpdateListsOnlyAfterMove': `La nueva versión analizará y mostrará lo que encuentre, sin mover nada. Para mover, vuelve a ejecutar /m después.`,
  'Cli.UpdateRunningInstead': `En su lugar, se ejecuta {0} con InstallerClean {1}.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Antes de analizar, comprueba si hay una versión más reciente de&#10;InstallerClean, a menos que la opción “Buscar actualizaciones&#10;automáticamente” esté desactivada para la cuenta con la que se ejecuta. Si&#10;su ventana está en pantalla y su entrada y su salida no están redirigidas,&#10;pregunta antes de actualizar, y se actualiza si nadie responde en un&#10;minuto. En cualquier otro caso, por ejemplo una tarea programada&#10;configurada para ejecutarse con o sin sesión iniciada, se actualiza sin&#10;preguntar. Añade /noupdate para omitir la comprobación.`,
  'UpdateNotice.Scoop': `Esta copia se instaló con Scoop. Para actualizarla, cierra InstallerClean y ejecuta:`,
  'UpdateNotice.ScoopGlobal': `Esta copia se instaló con Scoop para todos los usuarios. Para actualizarla, cierra InstallerClean, abre un terminal como administrador y ejecuta:`,
  'UpdateNotice.CommandCopied': `Copiado`,
  'UpdateNotice.CopyFailed': `No se pudo copiar. Selecciona el comando y cópialo a mano.`,
  'Automation.UpdateNotice.CopyCommand': `Copiar el comando`,
  'Automation.UpdateNotice.ScoopCommand': `Comando de actualización de Scoop`,
  'Cli.UpdateInUse': `InstallerClean está en uso, así que no puede actualizarse ahora.`,
  'Error.FolderWillNotGiveFilesBack': `Puedes guardar archivos en {0}, pero no volver a abrirlos, así que InstallerClean no moverá archivos allí.`,
  'UpdateNotice.NeedsNetFramework48': `Esta versión necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego abre InstallerClean para actualizar.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} no se puede instalar automáticamente.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean no puede saber si lo instaló su programa de instalación, así que no puede actualizarse.`,
  'UpdateNotice.DownloadNetFramework48': `Descarga .NET Framework 4.8 de Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Descarga .NET Framework 4.8 de Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `Esta versión necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego vuelve a ejecutar InstallerClean para actualizar.`,
  'Cli.ReportPrompt': `¿Enviar un informe anónimo de esta ejecución? Está guardado en {0}. Escribe ? para ver qué contiene. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `este gráfico en {0}`,
  'Cli.ReportIntro': `El informe añade tu resultado a {0}, que muestra cuánto espacio están recuperando las personas con InstallerClean. También incluye estos datos técnicos, que me ayudan a detectar errores:`,
  'Cli.ReportInFull': `El informe completo se muestra a continuación.`,
  'Cli.ReportSent': `Informe enviado. Gracias.`,
  'Cli.ReportNotSent': `Informe no enviado.`,
  'Cli.ReportCouldNotBeSent': `No se pudo enviar el informe. Se conserva en {0}.`,
  'Cli.ReportWaiting': `Se envía un informe que esperaba desde una ejecución anterior.`,
  'Cli.UpdateRunningNewer': `Se ejecuta {0} con InstallerClean {1}. Ocupará el lugar de esta copia cuando termine la ejecución.`,
  'Cli.UpdateNotRun': `No se pudo ejecutar la versión más reciente.`,
  'UpdateNotice.CheckingDownload': `Comprobando la descarga...`,
  'Cli.MutexLostDelete': `Detenido tras eliminar {0} de {1} {2}: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 2 (parcial).`,
  'Cli.MutexLostMove': `Detenido tras mover {0} de {1} {2} a {3}: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 2 (parcial).`,
  'Cli.CoverLostNoWorkDelete': `Detenido antes de eliminar ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 75 (transitorio).`,
  'Cli.CoverLostNoWorkMove': `Detenido antes de mover ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Vuelve a ejecutar el mismo comando. Código de salida 75 (transitorio).`,
  'Cli.UpdateNoAnswer': `Sin respuesta tras un minuto, así que InstallerClean se actualiza sin preguntar, como cuando no hay nadie para responder.`,
  'Cli.ReportNoAnswer': `Sin respuesta tras un minuto.`,
  'Startup.PlantedConfigRefusal': `InstallerClean no se iniciará porque hay un archivo llamado {0} junto a él, y InstallerClean no incluye ninguno. Elimina ese archivo y vuelve a abrir InstallerClean.\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego vuelve a abrir InstallerClean.`,
  'Cli.NeedsNetFramework48': `InstallerClean necesita .NET Framework 4.8. Instálalo desde Microsoft, reinicia el PC y luego vuelve a ejecutar InstallerClean.`,
  'Window.Notices.Title': `Avisos de terceros`,
  'About.Link.Notices': `Avisos de terceros`,
  'Automation.About.Notices.HelpText': `Muestra las licencias de las fuentes, los iconos y el código que incluye InstallerClean.`,
  'Cli.Help.Notices': `  installerclean-cli --notices  Muestra los avisos de terceros`,
  'Startup.NeedsWindows10Version1607': `InstallerClean necesita Windows 10 versión 1607 o posterior, o Windows 11.`,
  'Cli.ReportCancelledWhileSending': `Cancelado mientras se enviaba el informe. Puede que haya llegado de todos modos.`,
  'UpdateNotice.WhatsNew': `Novedades`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Abre las versiones de InstallerClean en github en tu navegador, de la más reciente a la más antigua.`,
  'About.Link.WhatsNew': `Novedades de esta versión`,
  'Automation.About.WhatsNew.HelpText': `Abre la página de esta versión en github en tu navegador.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer sigue en ejecución, como ocurre durante unos minutos después de instalar, actualizar o desinstalar un programa, y mientras quede abierta la ventana de un instalador. Hasta que se detenga, InstallerClean no moverá ni eliminará nada. Cierra cualquier instalador que tengas abierto, espera unos minutos y luego pulsa Volver a analizar.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Error: Windows Installer sigue en ejecución, como ocurre durante unos minutos después de instalar, actualizar o desinstalar un programa, y mientras quede abierta la ventana de un instalador. /m y /d están bloqueados hasta que se detenga. Inténtalo de nuevo dentro de unos minutos.`,
  'Error.FileLeftInHand': `InstallerClean apartó este archivo para una última comprobación y Windows no le permitió devolverlo a su sitio. Está en {0}. El próximo análisis lo volverá a intentar.`,
  'Status.WaitingForInstaller': `Esperando a que Windows Installer termine...`,
  'Status.CheckingAgain': `Volviendo a comprobar los archivos restantes...`,
  'Error.DeleteStoppedTitle': `Eliminación detenida`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean se detuvo porque los registros de Windows Installer no dejaban de cambiar mientras comprobaba los archivos, algo que ocurre mientras se instalan o actualizan programas. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean se detuvo porque Windows no le permitió vigilar las claves del registro donde Windows Installer guarda sus registros, así que no puede saber si cambian mientras trabaja. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean no pudo crear una carpeta que necesita dentro de {InstallerFolder} (error de Windows {0}), así que no movió ni eliminó nada. Vuelve a intentarlo. Si sigue ocurriendo, por favor, cuéntamelo desde Informar de un problema, en Acerca de, indicando el número de error.`,
  'Cli.WaitingForInstaller': `Esperando a que Windows Installer termine. InstallerClean continuará por sí solo cuando lo haga.`,
  'Cli.CheckingAgain': `Volviendo a comprobar los archivos restantes.`,
  'Cli.BatchEnded.WaitBoundReached': `Error: Windows Installer estuvo ocupado durante 30 minutos, así que InstallerClean se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. Vuelve a ejecutar el comando más tarde para continuar.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Error: los registros de Windows Installer no dejaban de cambiar mientras InstallerClean comprobaba los archivos, algo que ocurre mientras se instalan o actualizan programas, así que se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó. Vuelve a intentarlo cuando hayan terminado las instalaciones.`,
  'Cli.BatchEnded.WatchUnavailable': `Error: Windows no permitió a InstallerClean vigilar las claves del registro donde Windows Installer guarda sus registros, así que no puede saber si cambian mientras trabaja, y se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Error: InstallerClean no pudo crear una carpeta que necesita dentro de {InstallerFolder} (error de Windows {0}), así que no movió ni eliminó nada.`,
  'Cli.BatchEnded.AccessRefused': `Error: Windows le negó a InstallerClean el permiso para comprobar si Windows Installer estaba ocupado, así que se detuvo. Los archivos que ya había movido o eliminado siguen movidos o eliminados. El resto no se tocó.`,
  'Status.WaitingForUnfinishedInstall': `Esperando a una instalación que no ha terminado. Si no se está instalando nada, cancela y reinicia Windows.`,
  'Cli.ScanPutBack': `Este análisis devolvió a {InstallerFolder} archivos de instalación que una operación anterior de Mover o Eliminar había apartado y no había devuelto: {0}`,
  'Cli.PutBackPutBack': `InstallerClean devolvió a {InstallerFolder} archivos de instalación que una operación anterior de Mover o Eliminar había apartado y no había devuelto: {0}`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean necesita permisos de administrador para devolver archivos a {InstallerFolder}, y no se está ejecutando como administrador, así que no ha devuelto nada. No se ha cambiado nada. Vuelve a ejecutarlo desde un símbolo del sistema como administrador.`,
  'Cli.PutBackTooManyArguments': `Error: argumento extra inesperado '{0}'. /putback no admite más argumentos.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean no pudo terminar de devolver los archivos de instalación que una operación anterior de Mover o Eliminar había apartado en su carpeta temporal en {InstallerFolder}. Lo vuelve a intentar cada vez que hace un análisis.`,
  'Summary.LeftInHand.Singular': `InstallerClean no pudo devolver este archivo de instalación a {InstallerFolder}: {0}\nAntes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación. Una operación anterior de Mover o Eliminar dejó este archivo allí, y puede que Windows Installer todavía lo necesite para reparar, cambiar o desinstalar un programa.\nPuedes moverlo tú mismo de vuelta a {InstallerFolder}. Si Windows indica que ya hay allí un archivo con el mismo nombre, elige “Omitir este archivo”. InstallerClean también intenta devolverlo cada vez que hace un análisis.`,
  'Summary.LeftInHand.Plural': `InstallerClean no pudo devolver estos archivos de instalación a {InstallerFolder}: {0}\nAntes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación. Una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite para reparar, cambiar o desinstalar un programa.\nPuedes moverlos tú mismo de vuelta a {InstallerFolder}. Si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”. InstallerClean también intenta devolverlos cada vez que hace un análisis.`,
  'Cli.ScanLeftInHand.Singular': `Este análisis no pudo devolver este archivo de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar dejó este archivo allí, y puede que Windows Installer todavía lo necesite. Puedes moverlo tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí un archivo con el mismo nombre, elige “Omitir este archivo”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis.`,
  'Cli.ScanLeftInHand.Plural': `Este análisis no pudo devolver estos archivos de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite. Puedes moverlos tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis.`,
  'Cli.PutBackLeftInHand.Singular': `InstallerClean no pudo devolver este archivo de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar dejó este archivo allí, y puede que Windows Installer todavía lo necesite. Puedes moverlo tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí un archivo con el mismo nombre, elige “Omitir este archivo”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis.`,
  'Cli.PutBackLeftInHand.Plural': `InstallerClean no pudo devolver estos archivos de instalación a {InstallerFolder}: {0}. Antes de mover o eliminar un archivo, InstallerClean lo aparta en su carpeta temporal allí para una última comprobación; una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite. Puedes moverlos tú mismo de vuelta a {InstallerFolder}; si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”. InstallerClean también lo vuelve a intentar cada vez que hace un análisis.`,
  'Cli.PutBackNoTurn': `Esta ejecución no devolvió nada: otra ejecución de InstallerClean seguía devolviendo archivos a {InstallerFolder} cuando esta dejó de esperarla.`,
  'Status.WaitingForAPutBack': `Esperando a que InstallerClean termine de devolver archivos de una operación anterior de Mover o Eliminar...`,
  'Cli.WaitingForAPutBack': `Esperando a que otra ejecución de InstallerClean termine de devolver archivos a {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Otra ejecución de InstallerClean seguía devolviendo archivos a {InstallerFolder}, así que este análisis continuó sin esperar a que terminara.`,
  'Error.FileKeptChanging.Singular': `Este archivo no dejaba de cambiar mientras InstallerClean trabajaba con él, así que se dejó donde estaba. Inténtalo más tarde.`,
  'Error.FileKeptChanging.Plural': `Estos archivos no dejaban de cambiar mientras InstallerClean trabajaba con ellos, así que se dejaron donde estaban. Inténtalo más tarde.`,
  'Error.SourceIsReparsePoint.Plural': `Estos archivos están almacenados de una forma especial que InstallerClean no toca, así que se dejaron en paz.`,
  'Error.CandidateOutsideCache.Plural': `Estos archivos no están directamente dentro de la carpeta de Windows Installer, así que se dejaron en paz.`,
  'Completion.SpareCopy.Singular': `Puedes eliminar la copia sobrante de un archivo de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}\nEl archivo en sí no se movió y sigue en {InstallerFolder}. Windows no permitió a InstallerClean eliminar la copia.`,
  'Completion.SpareCopy.Plural': `Puedes eliminar las copias sobrantes de archivos de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}\nLos archivos en sí no se movieron y siguen en {InstallerFolder}. Windows no permitió a InstallerClean eliminar las copias.`,
  'Cli.SpareCopy.Singular': `Puedes eliminar la copia sobrante de un archivo de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}. El archivo en sí no se movió y sigue en {InstallerFolder}. Windows no permitió a InstallerClean eliminar la copia.`,
  'Cli.SpareCopy.Plural': `Puedes eliminar las copias sobrantes de archivos de instalación que InstallerClean dejó en tu carpeta de copia de seguridad: {0}. Los archivos en sí no se movieron y siguen en {InstallerFolder}. Windows no permitió a InstallerClean eliminar las copias.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean no pudo mover este archivo, porque Windows no le permitió quitar su propia copia anterior de la carpeta de copia de seguridad.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean no pudo mover estos archivos, porque Windows no le permitió quitar sus propias copias anteriores de la carpeta de copia de seguridad.`,
  'Completion.FollowUpNote': `Este es un informe complementario del primer informe de este PC. En aquella primera ejecución hubo que dejar en paz algunos archivos porque puede que Windows Installer estuviera ocupado o tuviera tareas pendientes de un reinicio. Este informe muestra cómo ha ido la ejecución de hoy, para que yo pueda ver si esta vez se pudieron limpiar esos archivos.`,
  'Completion.ReportPanel.FollowUp': `Cuántos archivos dejó en paz tu primera ejecución, y por qué (solo en un informe complementario, que es poco frecuente)`,
  'Cli.FollowUpReportPrompt': `¿Enviar un informe anónimo complementario del primer informe de este PC? En aquella primera ejecución hubo que dejar en paz algunos archivos porque puede que Windows Installer estuviera ocupado o tuviera tareas pendientes de un reinicio. Este informe muestra cómo ha ido la ejecución de hoy. Está guardado en {0}. Escribe ? para ver qué contiene. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean no pudo terminar de devolver los archivos de instalación que una operación anterior de Mover o Eliminar había apartado en su carpeta temporal en {InstallerFolder}. Lo vuelve a intentar cada vez que hace un análisis.`,
  'Status.WaitingForInstallerService': `Esperando a que Windows Installer se detenga...`,
  'Status.InstallerService.StillRunning': `Windows Installer sigue en ejecución en este PC. Normalmente se detiene solo en unos minutos, y entonces InstallerClean continúa.`,
  'Status.InstallerService.SetupWindow': `Si Windows Update está instalando actualizaciones, deja que termine. Si hay abierta una ventana de instalación de algún programa, termina la instalación o ciérrala.`,
  'Status.InstallerService.OrCancel': `O cancela e inténtalo más tarde.`,
  'Status.WaitingSoFar': `Tiempo de espera hasta ahora: {0}`,
  'Cli.WaitingForInstallerService': `Esperando a que Windows Installer se detenga. Normalmente se detiene solo en unos minutos, y entonces InstallerClean continúa. Si Windows Update está instalando actualizaciones, deja que termine. Si hay abierta una ventana de instalación de algún programa, termina la instalación o ciérrala. O pulsa Ctrl+C para cancelar e inténtalo más tarde.`,
  'Cli.WaitingForUnfinishedInstall': `Esperando a una instalación que no ha terminado. Si no se está instalando nada, pulsa Ctrl+C y reinicia Windows.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean se cerrará, se actualizará, se abrirá de nuevo y volverá a analizar.`,
  'Error.DestinationLinkRefused': `{0} lleva a {1} a través de un vínculo, y Windows no permite que InstallerClean use vínculos como este por el momento. Elige {1} como carpeta de copia de seguridad.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} pasa por un vínculo, y Windows no permite que InstallerClean use vínculos como este por el momento. Cierra InstallerClean, ábrelo de nuevo y vuelve a elegir la carpeta, o elige una carpeta que no esté detrás de un vínculo.`,
  'Cli.DestinationLinkRefused': `No se puede usar {0} como carpeta de copia de seguridad: lleva a {1} a través de un vínculo que Windows no permite que InstallerClean use por el momento. Usa {1} en su lugar.`,
  'Cli.DestinationLinkRefusedNoFolder': `No se puede usar {0} como carpeta de copia de seguridad: pasa por un vínculo que Windows no permite que InstallerClean use por el momento. Ejecuta InstallerClean de nuevo o usa una carpeta que no esté detrás de un vínculo.`,
  'Status.SettingsNotRead': `InstallerClean no pudo leer su configuración guardada esta vez, así que no se muestran tu carpeta de copia de seguridad ni tus demás opciones. Cierra InstallerClean y ábrelo de nuevo para recuperarlas.`,
  'Cli.CoverLostFailedDelete.Singular': `Detenido sin eliminar ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. El archivo indicado arriba no se pudo eliminar. Vuelve a ejecutar el mismo comando. Código de salida 1 (error).`,
  'Cli.CoverLostFailedDelete.Plural': `Detenido sin eliminar ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Los {0} archivos indicados arriba no se pudieron eliminar. Vuelve a ejecutar el mismo comando. Código de salida 1 (error).`,
  'Cli.CoverLostFailedMove.Singular': `Detenido sin mover ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. El archivo indicado arriba no se pudo mover. Vuelve a ejecutar el mismo comando. Código de salida 1 (error).`,
  'Cli.CoverLostFailedMove.Plural': `Detenido sin mover ningún archivo: InstallerClean ya no podía tener la certeza de que ningún otro InstallerClean estuviera actuando. Los {0} archivos indicados arriba no se pudieron mover. Vuelve a ejecutar el mismo comando. Código de salida 1 (error).`,
};

// PARSE CONTROL. About the READING and not about the content, and it exits 2,
// which is a code no ordinary run of this generator can produce: a generator is
// red by intent for the whole gap between a string landing in English and its
// translation round, so its verdict lines and its exit 0 are load-bearing in
// ci.yml and are deliberately untouched here. This says something different from
// "the translation is not done". It says the file could not be read.
//
// BOTH LEGS. raw === 0 catches a file that declares no entry at all, which the
// equality cannot see on its own because 0 === 0 holds. parsed !== raw catches
// entries the reader dropped, which one <comment> moved above its <value> does to
// any regex wanting <value> on the same whitespace run, and the Visual Studio resx
// editor writes that shape. Counted with <data\b so a tab after the tag name is
// not read as an empty file, and neither figure is written down, so a string added
// to the resx cannot make this go stale.
//
// WHY IT IS HERE WHEN THE SELF-CHECK BELOW ALREADY REDDENS. The self-check reaches
// the right verdict through what it happens to compare, not through knowing it
// read anything: with the neutral's attribute order changed, this generator wrote a
// 389-entry file and its own self-check parsed THREE entries out of it, said
// GENERATION HAS ISSUES, and was right for a reason with nothing to do with the
// truth. A tool reasoning over three entries of a 389-entry artefact should say so.
const parseControl = (where, xml, parsed) => {
  const raw = (xml.match(/<data\b/g) || []).length;
  if (raw !== 0 && parsed === raw) return;
  console.error(`PARSE CONTROL FAILED for ${where}: ${raw} '<data' occurrence(s), ${parsed} parsed.`);
  console.error('Refusing to report on a file this generator cannot show it read.');
  process.exit(2);
};

let text = readFileSync(BASE, 'utf8');
// The transform below reaches every entry through '<data name="', one space and no
// \s+, which is NOT the spelling the self-check's parse() uses further down. A
// control that exercises a pattern the reader does not use proves the file has
// structure and proves nothing about whether this reader can reach it, so the
// source is controlled in its own spelling before a single value is replaced.
parseControl(BASE, text,
  [...text.matchAll(/<data name="([^"]+)"[^>]*>\s*<value>/g)].length);

// Remove ONLY the machine-contract Cli.* <data> elements BY NAME (the
// Cli.EventLog* set bar Cli.EventLogUnavailable). The human Cli keys stay and
// are translated from MAP. Same predicate as scripts/check-resx-parity.mjs.
const isMachineCliKey = (k) =>
  k.startsWith('Cli.') && k.includes('EventLog') && k !== 'Cli.EventLogUnavailable';
let cliMachineRemoved = 0;
text = text.replace(/[^\S\n]*<data name="(Cli\.[^"]*)"[\s\S]*?<\/data>\n?/g,
  (m, name) => { if (isMachineCliKey(name)) { cliMachineRemoved++; return ''; } return m; });

// Replace each key's inner <value> from MAP. The closing quote anchors the name,
// so Status.MoveFailed never matches Status.MoveFailed.NoLog. A function
// replacement keeps $-sequences in a value from being read as backreferences.
const escRe = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const notApplied = [];
for (const [key, val] of Object.entries(MAP)) {
  const re = new RegExp('(<data name="' + escRe(key) + '"[^>]*>\\s*<value>)([\\s\\S]*?)(</value>)');
  let applied = false;
  text = text.replace(re, (m, p1, p2, p3) => { applied = true; return p1 + val + p3; });
  if (!applied) notApplied.push(key);
}

// Append the satellite-only .One override <data> elements before </root>.
const overrideBlock = Object.entries(OVERRIDES)
  .map(([k, v]) => `  <data name="${k}" xml:space="preserve"><value>${v}</value></data>`)
  .join('\n') + '\n';
text = text.replace('</root>', overrideBlock + '</root>');

// Normalise to LF with exactly one trailing newline.
text = text.replace(/\r\n/g, '\n');
if (!text.endsWith('\n')) text += '\n';

writeFileSync(OUT, text, 'utf8');

// ---------------- self-check the written file against the neutral ----------------
const placeholders = (s) => new Set([...s.matchAll(/\{(\d+)(?::[^}]*)?\}/g)].map((p) => p[1]));
const parse = (xml, where) => {
  const map = new Map();
  const re = /<data\s+name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g;
  let m;
  while ((m = re.exec(xml)) !== null) map.set(m[1], m[2]);
  parseControl(where, xml, map.size);
  return map;
};
const neutral = parse(readFileSync(BASE, 'utf8'), BASE);
// Derived, never pinned: the machine set grows whenever the command line
// gains an event-log string, and a literal here would fail every generator
// at once while asserting nothing about what was actually stripped.
const cliMachineExpected = [...neutral.keys()].filter(isMachineCliKey).length;
const written = readFileSync(OUT, 'utf8');
const output = parse(written, OUT);
// Required = the non-Cli keys plus the human-facing Cli keys.
const neutralRequired = [...neutral.keys()].filter((k) => !isMachineCliKey(k));

// The output also carries the satellite-only .One override key(s). Each must be
// present and share its base key's placeholder set (base = the .Plural sibling if
// it exists, else the flat key itself; mirrors check-resx-parity.mjs).
const overrideKeys = Object.keys(OVERRIDES);
const overrideMissing = overrideKeys.filter((k) => !output.has(k));
const overrideArityMismatch = overrideKeys.filter((k) => {
  if (!output.has(k)) return true;
  const base = k.replace(/\.(?:One|Few|Many)$/, '');
  const ref = neutral.has(`${base}.Plural`) ? `${base}.Plural` : base;
  if (!neutral.has(ref)) return true;
  const a = placeholders(neutral.get(ref)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});

const missingFromMap = neutralRequired.filter((k) => !(k in MAP));
const strayMapKeys = Object.keys(MAP).filter((k) => !neutral.has(k));
const machineLeaked = [...output.keys()].filter(isMachineCliKey);

// The one human-facing Cli.EventLog* key, asserted present rather than left to
// the counts: a predicate that stopped discriminating it takes it out of the
// output AND out of the required set, so every figure above still agrees. The
// MAP substitution notices today only through the order the two run in.
const humanCliStripped = !output.has('Cli.EventLogUnavailable');
const missingFromOutput = neutralRequired.filter((k) => !output.has(k));
const arityMismatch = neutralRequired.filter((k) => {
  if (!output.has(k)) return false; // already counted by missingFromOutput
  const a = placeholders(neutral.get(k)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});
const crlf = (written.match(/\r/g) || []).length;

// Untranslated-phrase gate (KEY-based, HARD): a value still byte-identical to the
// English neutral is a miss, UNLESS its key is a universal keep or in ALSO_KEEP.
const alsoKeep = new Set(ALSO_KEEP);
const untranslated = neutralRequired.filter((k) =>
  output.has(k) && output.get(k) === neutral.get(k) && !KEEP_ENGLISH.has(k) && !alsoKeep.has(k));

// Breakdown computed, never pinned: the non-Cli and human-Cli totals both grow with
// every string the app gains, and a hardcoded pair goes stale silently while the
// checked figure beside it stays right.
const nonCliRequired = neutralRequired.filter((k) => !k.startsWith('Cli.')).length;
console.log('translatable <data> in output:', output.size,
  '(expect', neutralRequired.length + overrideKeys.length,
  '=', nonCliRequired, 'non-Cli +', neutralRequired.length - nonCliRequired, 'Cli +',
  overrideKeys.length, 'override)');
console.log('machine Cli <data> removed:', cliMachineRemoved, `(expect ${cliMachineExpected})`);
console.log('MAP entries:', Object.keys(MAP).length, '| override keys:', overrideKeys.length, '| CRLF:', crlf, '(expect 0)');

// ALSO_KEEP audit roster, so a lazy "force it green" dump is visible at a glance.
if (alsoKeep.size) {
  console.log('ALSO_KEEP (' + alsoKeep.size + '), kept identical to English:');
  for (const k of alsoKeep) {
    const v = output.get(k);
    const words = v == null ? 0 : v.replace(/\{\d+(?::[^}]*)?\}/g, ' ').trim().split(/\s+/).filter(Boolean).length;
    const suspicious = v != null && (words > 2 || v.length > 24);
    console.log('   ' + (suspicious ? '!! suspicious (longer than a word or two) ' : '') + k + ' = ' + JSON.stringify(v));
  }
}

if (notApplied.length) console.log('!! value not applied (regex miss):', notApplied);
if (missingFromMap.length) console.log('!! in neutral but missing from MAP:', missingFromMap);
if (strayMapKeys.length) console.log('!! in MAP but not in neutral:', strayMapKeys);
if (missingFromOutput.length) console.log('!! required key missing from output:', missingFromOutput);
if (arityMismatch.length) console.log('!! placeholder arity differs from neutral:', arityMismatch);
if (machineLeaked.length) console.log('!! machine Cli keys leaked into output:', machineLeaked);
if (humanCliStripped) console.log('!! Cli.EventLogUnavailable stripped: that key is human-facing and must stay');
if (overrideMissing.length) console.log('!! override key missing from output:', overrideMissing);
if (overrideArityMismatch.length) console.log('!! override arity differs from its base key:', overrideArityMismatch);
if (untranslated.length) {
  const show = untranslated.slice(0, 40).join(', ');
  console.log('!! still English (untranslated), ' + untranslated.length + ': ' + show +
    (untranslated.length > 40 ? ', ...and ' + (untranslated.length - 40) + ' more' : ''));
  if (untranslated.length > 50)
    console.log('   (that is most of the file: this is the untranslated template. Translate the MAP values, then a real miss is listed on its own.)');
}

const structuralOk = !notApplied.length && !missingFromMap.length && !strayMapKeys.length &&
  !missingFromOutput.length && !arityMismatch.length && !machineLeaked.length &&
  !humanCliStripped &&
  !overrideMissing.length && !overrideArityMismatch.length &&
  output.size === neutralRequired.length + overrideKeys.length && cliMachineRemoved === cliMachineExpected && crlf === 0;
const ok = structuralOk && !untranslated.length;
console.log(ok ? '\nGENERATION OK' : '\nGENERATION HAS ISSUES (see above)');
