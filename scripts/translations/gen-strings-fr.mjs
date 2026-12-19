#!/usr/bin/env node
// French (fr) satellite generator for InstallerClean. Copied from
// gen-strings-template.mjs; see that file's header for how it works.
//
// French specifics baked into the values below:
//   - Register: formal "vous" throughout (matches the French README and the
//     settled French desktop-software convention; Windows itself uses vous).
//   - Typography: a narrow no-break space (U+202F, written   so it survives
//     the Edit tool's flattening) before : ; ? ! and as the thousands separator;
//     guillemets « ... » with an inner U+202F for inline quotes,
//     matching the README's "« ... »" style. Straight ' apostrophes
//     (the README uses zero curly apostrophes).
//   - Terms: À propos (About), correctif(s) (patch),
//     fichiers inutiles / encore nécessaires (unneeded / still needed), café
//     (tip jar), journal des événements / journal Application / stratégie de
//     groupe (Cli.EventLogUnavailable). All anchored to the README, the
//     native-reviewed Italian and Windows-FR.
//   - Plurals: fr = 0 and 1 singular (already in DisplayHelpers.CategoryFor). The
//     satellite-only .One overrides live in the OVERRIDES block below, each because
//     a post-nominal adjective or participle has to agree with the count. The block
//     is injected before </root> so a re-run reproduces the file exactly. The
//     cancelled-summary lines take no .One: their leading participle precedes its
//     object and does not inflect.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.fr.resx`;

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
  'Window.Main.Title',                 // InstallerClean
  'Startup.AlreadyRunningTitle',       // InstallerClean
  'Startup.UnhandledTitle',            // InstallerClean
  'Automation.ScanResultAnnouncement', // {0} ({1})
]);

// Per-language keeps: French words byte-identical to English. Both are genuine
// single-token translations, not misses: "Application" and "Version" are the same
// word in French. The self-check prints these so the keep stays honest.
const ALSO_KEEP = [
  'Field.Application',
  'Version.Display',
  // The list separator French uses is the one English uses. A punctuation
  // mark rather than a word, so there is nothing to translate and nothing to
  // get wrong; only Japanese and Chinese differ, taking the ideographic
  // comma.
  'Display.ListSeparator',       // ", "
  // The stop that ends a heading before the body is the one English uses. A
  // punctuation mark rather than a word, so there is nothing to translate and
  // nothing to get wrong; only Japanese and Chinese differ, taking the
  // ideographic full stop, which carries no space after it.
  'Display.SentenceSeparator',   // ". "
  // The elapsed-time suffixes, which stay English where the five size
  // suffixes above do not. "ms" and "s" are the SI symbols and French
  // writes them exactly as English does; To/Go/Mo/Ko/o are abbreviated French
  // words, so those are translated. Russian and Ukrainian localise both.
  'Display.Elapsed.Ms',        // {0:F0}ms
  'Display.Elapsed.S',         // {0:F1}s
  // The command line's answer letter for no is N, the first letter of this language's
  // word for no.
  'Cli.UpdateAnswerNo',
];

// Satellite-only CLDR plural overrides: keys absent from the neutral, appended
// before </root> and read by name at runtime (DisplayHelpers.Pluralise's
// One/Few/Many branches; an absent one falls back to the base). French counts 0
// and 1 as "one", and the registered-count line's adjective "enregistré" must
// agree with the count, so its singular drops the plural -s. The CLI count lines
// (Cli.FoundOrphans/DeletedFiles/MovedFiles) need NO override: their participle
// (Trouvé/Supprimé/Déplacé) precedes its object and so stays invariable.
const OVERRIDES = {
  'Cli.FoundOrphans.One': `{0} {1} inutile à nettoyer a été trouvé ({2}).`,
  'Cli.DeletingFiles.One': `Suppression de {0} {1} inutile...`,
  'Cli.DeletedFiles.One': `{0} {1} inutile a été supprimé définitivement.`,
  'Cli.MovingFiles.One': `Déplacement de {0} {1} inutile vers {2}...`,
  'Cli.MovedFiles.One': `{0} {1} inutile a été déplacé.`,
};

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `À propos`,
  'Window.Registered.Title': `Fichiers laissés de côté`,
  'Window.Orphaned.Title': `Fichiers inutiles que vous pouvez supprimer sans risque`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `CORRECTIFS`,
  'Section.Registered.Details': `DÉTAILS DU PRODUIT`,
  'Section.Backup.Folder': `DOSSIER DE SAUVEGARDE`,
  'Section.SayThanks': `DIRE MERCI`,

  // Field labels (used in detail panels)
  'Field.Reason': `Motif`,
  'Field.Author': `Auteur`,
  'Field.Application': `Application`,
  'Field.Title': `Titre`,
  'Field.Subject': `Objet`,
  'Field.Keywords': `Mots-clés`,
  'Field.SigningCertificate': `Certificat de signature`,
  'Field.FileSize': `Taille du fichier`,
  'Field.Comment': `Commentaire`,
  'Field.ProductName': `Nom du produit`,
  'Field.File': `Fichier`,
  'Field.Size': `Taille`,
  'Field.Patches': `Correctifs`,

  'Field.UnknownProductName': `(inconnu)`,
  'Field.PatchesOnly': `(correctifs uniquement)`,
  'Field.Missing': `manquant`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `À pr_opos`,
  'Action.Copy': `Copier`,
  'Action.Cut': `Couper`,
  'Action.Paste': `Coller`,
  'Action.SelectAll': `Sélectionner tout`,
  'Action.Browse': `_Parcourir...`,
  'Action.Cancel': `_Annuler`,
  'Action.CheckForUpdates': `Rechercher des _mises à jour`,
  'Action.Close': `_Fermer`,
  'Action.DeletePermanently': `_Supprimer définitivement`,
  'Action.Done': `_Terminé`,
  'Action.Details': `Détails`,
  'Action.LeaveATip': `Laisser un _pourboire`,
  'Action.Donate': `Laisser un _pourboire`,
  'Action.DonateSmall': `Laisser un pourboire`,
  'Action.LeaveStarOnGitHub': `_Laisser une étoile sur GitHub`,
  'Action.Licence': `Licence Apache 2.0`,
  'Action.Move': `_Déplacer`,
  'Action.BackupFolderPlaceholder': `Chemin du dossier si vous déplacez plutôt que supprimez.`,
  'Action.Rescan': `_Réanalyser`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Laisser un pourboire`,
  'Automation.Donate': `Laisser un pourboire`,
  'Automation.DonateSmall': `Laisser un pourboire`,
  'Automation.CancelOperation': `Annuler l'opération`,
  'Automation.CancelScan': `Annuler l'analyse`,
  'Automation.CancelStartupScan': `Annuler l'analyse de démarrage`,
  'Automation.Close': `Fermer`,
  'Automation.CloseWindow': `Fermer la fenêtre`,
  'Automation.CloseResult': `Fermer le résultat et revenir à la fenêtre principale`,
  'Automation.LeaveStarOnGitHub.About': `Laisser une étoile sur github`,
  'Automation.Minimise': `Réduire`,
  'Automation.ConfirmDelete': `Supprimer définitivement retire les fichiers inutiles. Annuler ferme sans rien supprimer.`,
  'Automation.ConfirmMove': `Déplacer place les fichiers inutiles dans le dossier de destination choisi. Annuler les laisse où ils sont.`,
  'Automation.SayThanks': `Dire merci`,
  'Automation.CheckForUpdates': `Rechercher des mises à jour`,
  'Automation.CheckForUpdates.HelpText': `Vérifie sur la page des versions de github s'il existe une version plus récente.`,
  'Automation.Licence.HelpText': `Ouvre le fichier de licence sur github.com dans votre navigateur.`,
  'Automation.Section.BackupFolder': `Dossier de sauvegarde`,
  'Automation.Section.Patches': `Correctifs`,
  'Automation.Section.ProductDetails': `Détails du produit`,
  'Automation.BackupFolder': `Dossier de sauvegarde`,
  'Automation.OperationProgress': `Progression de l'opération`,
  'Automation.RescanInstaller': `Analyser à nouveau {InstallerFolder}`,
  'Automation.ScanningProgress': `Progression de l'analyse`,
  'Automation.StartupScanProgress': `Progression de l'analyse de démarrage`,
  'Automation.ViewOrphanedFiles': `Détails, fichiers inutiles`,
  'Automation.ViewOrphanedFiles.HelpText': `Disponibles pour le nettoyage.`,
  'Automation.ViewRegisteredFiles': `Détails, fichiers laissés de côté`,
  'Automation.ViewRegisteredFiles.HelpText': `Inventaire en lecture seule.`,
  'Automation.SortStatus.Ascending': `Trié par {0}, ordre croissant`,
  'Automation.SortStatus.Descending': `Trié par {0}, ordre décroissant`,
  'Automation.Scroll.ScanResults': `Résultats de l'analyse`,
  'Automation.Scroll.ResultDetails': `Détails du résultat`,
  'Automation.Scroll.FileDetails': `Détails du fichier`,
  'Automation.Scroll.DialogBody': `Texte de la boîte de dialogue`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Fichiers qui n'ont pas pu être traités`,
  'Automation.RegisteredMissingSeeAlso': `Explique ce dossier, et comment récupérer un fichier, dans le README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Tout pourboire est très apprécié`,
  'Tooltip.CancellingPending': `Annulation demandée. InstallerClean attend que l'étape en cours atteigne un point d'arrêt. Cela peut prendre quelques secondes lors d'opérations d'E/S intensives ou d'un appel à la base de données MSI.`,
  'Tooltip.Close': `Fermer`,
  'Tooltip.LeaveStarOnGitHub.About': `Une étoile aide les autres à découvrir InstallerClean`,
  'Tooltip.Minimise': `Réduire`,
  'Tooltip.Move': `Déplace les fichiers inutiles vers le dossier de sauvegarde`,
  'Tooltip.MoveNeedsDestination': `Déplace les fichiers inutiles vers un dossier de sauvegarde. Vous le choisirez juste après.`,
  'Tooltip.Delete': `Supprime définitivement les fichiers inutiles. Utilisez plutôt Déplacer si vous voulez pouvoir vous convaincre que tout va bien.`,
  'Tooltip.SigningCertificate': `Nom du titulaire du certificat Authenticode incorporé. Chaîne non vérifiée.`,

  // Body copy
  'Body.MainExplanation.Lead': `Tous les fichiers inutiles ci-dessous sont supprimables sans risque.`,
  'Body.MainExplanation.Why': `Ils se trouvent dans {InstallerFolder}. InstallerClean interroge Windows sur chaque programme installé : un fichier est placé dans la liste de ceux que vous pouvez supprimer sans risque quand aucun programme ne le revendique ({0}), ou quand un correctif plus récent l'a remplacé et qu'aucun programme ne pourrait revenir à lui ({1}).`,
  'Body.MainExplanation.Action': `Déplacez-les vers un dossier de sauvegarde de votre choix, puis supprimez ce dossier dès que vous serez convaincu que vos programmes se mettent toujours à jour et se désinstallent normalement. Les remettre dans {InstallerFolder} restaure tout. Ou supprimez-les définitivement maintenant.`,
  'Body.PendingReboot.MsiExecuteMutex': `Quelque chose utilise Windows Installer en ce moment, par exemple Windows Update ou un programme en cours d'installation ou de désinstallation. Déplacer et Supprimer sont en pause pendant ce temps, donc InstallerClean ne touchera pas à {InstallerFolder} tant que ce n'est pas terminé. Ensuite, cliquez sur Réanalyser et ils reviennent.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer est occupé, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si Windows refuse toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean n'a pas pu vérifier si Windows Installer est occupé, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. S'il ne peut toujours pas vérifier, ce n'est pas une machine qu'InstallerClean peut nettoyer.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean n'a pas pu vérifier si Windows Installer est occupé, car Windows a renvoyé une erreur : {0} (erreur {1}). Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. S'il ne peut toujours pas vérifier, ce n'est pas une machine qu'InstallerClean peut nettoyer.`,
  'Body.PendingReboot.InstallerInProgress': `Une précédente installation Windows Installer n'est pas terminée, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. Une installation en attente d'un redémarrage reprend après celui-ci, et la prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows a une modification de {InstallerFolder} en attente du prochain redémarrage, donc Déplacer et Supprimer sont en pause. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Body.NoFileSelected': `Sélectionnez un fichier pour voir les détails.`,
  'Body.NoProductSelected': `Sélectionnez un produit pour voir les détails.`,
  'Body.NoMetadata': `Aucune métadonnée disponible.`,
  'Body.RegisteredMissingFromDisk': `Ce fichier d'installation est manquant. Il ne cause aucun problème pour l'instant, et n'en causera pas avant le jour où vous essaierez de mettre à jour ou de désinstaller le programme auquel il appartient. Cette étape peut alors échouer, parce que Windows cherche ce fichier et qu'il n'est pas là.\n\nPour le remettre, il vous faut l'installateur de la version que vous avez déjà, auprès de l'éditeur du programme. Une version plus récente ne fera pas l'affaire : elle devrait d'abord retirer celle que vous avez, et c'est justement l'étape qui a besoin de ce fichier. Désinstaller d'abord ne marchera pas non plus, pour la même raison. Ouvrir l'installateur de la manière habituelle n'y suffira pas non plus. Le README décrit les étapes qui y parviennent. Elles devraient remettre le fichier et laisser vos réglages intacts, mais Microsoft ne le garantit pas.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `Le README [explique ce dossier], et comment récupérer un fichier, avec les propres mots de Microsoft.`,
  'Body.NoPatches': `(aucun)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Orphelin`,
  'Reason.Superseded': `Remplacé`,
  'Reason.Obsoleted': `Obsolète`,

  // Status / progress text
  'Status.Scanning': `Analyse...`,
  'Status.Cancelling': `Annulation...`,
  'Status.StartingScan': `Démarrage de l'analyse...`,
  'Status.QueryingApi': `Interrogation de Windows sur les logiciels installés...`,
  'Status.ScanningCache': `Analyse du dossier de cache d'installation...`,
  'Status.CheckingRegistry': `Vérification du registre pour des paquets supplémentaires...`,
  'Status.RegisteredPackagesFound': `Comparaison des fichiers avec les programmes installés...`,
  'Status.CheckingRemaining': `Vérification des fichiers restants...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Analyse terminée ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `{0} {1} à supprimer sans risque.`,
  'Status.PreparingDestination': `Préparation du dossier de destination...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Déplacement des fichiers inutiles...`,
  'Status.Deleting': `Suppression des fichiers inutiles...`,
  'Status.MoveCancelled.Partial': `Déplacement annulé après avoir traité {0} sur {1} {2}.`,
  'Status.DeleteCancelled.Partial': `Suppression annulée après avoir traité {0} sur {1} {2}.`,
  'Status.MoveFailed': `{0}. Détails dans {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Le crash.log n'a pas pu être écrit.`,
  'Status.DeleteFailed': `{0}. Détails dans {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Le crash.log n'a pas pu être écrit.`,
  'Status.ScanAccessDenied': `Accès refusé. Windows a refusé l'analyse.`,
  'Status.ScanStopped': `Analyse arrêtée.`,
  'Status.ScanCancelled': `Analyse annulée.`,
  'Status.Ready': `Prêt`,
  'Status.ScanFailedDetails': `Échec de l'analyse ({0}). Détails dans {1}.`,
  'Status.ScanFailedDetails.NoLog': `Échec de l'analyse ({0}). Le crash.log n'a pas pu être écrit.`,

  // Completion screen
  'Completion.AllClean': `Tout est propre`,
  'Completion.NothingToCleanUp': `Rien à nettoyer dans {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `Analyse de {0} {1} en {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `{0} libérés`,
  'Completion.Moved': `{0} déplacés`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Rien n'a été déplacé`,
  'Completion.NothingDeleted': `Rien n'a été supprimé`,
  'Completion.FailedCount.Singular': `{0} fichier n'a pas pu être déplacé.`,
  'Completion.FailedCount.Plural': `{0} fichiers n'ont pas pu être déplacés.`,
  'Completion.FailedCountDelete.Singular': `{0} fichier n'a pas pu être supprimé.`,
  'Completion.FailedCountDelete.Plural': `{0} fichiers n'ont pas pu être supprimés.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `Déplacé {0} {1} vers : {2}`,
  'Completion.MoveSummary.Plural': `Déplacé {0} {1} vers : {2}`,

  // 0 = deleted count, 1 = pluralised noun

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `{0} {1} supprimé définitivement`,
  'Completion.PermanentDeleteSummary.Plural': `{0} {1} supprimés définitivement`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} fichier laissé de côté`,
  'Summary.RegisteredStillUsed.Plural': `{0} fichiers laissés de côté`,
  'Summary.OrphanedToCleanUp.Singular': `{0} fichier inutile à nettoyer`,
  'Summary.OrphanedToCleanUp.Plural': `{0} fichiers inutiles à nettoyer`,
  'Summary.MissingFromDisk.Singular': `Windows a un enregistrement pour {0} fichier qui n'est pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ce programme peut échouer. Ouvrez Détails pour savoir quoi faire.`,
  'Summary.MissingFromDisk.Plural': `Windows a des enregistrements pour {0} fichiers qui ne sont pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ces programmes peut échouer. Ouvrez Détails pour savoir quoi faire.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} autre programme`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} autres programmes`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} fichier sans programme nommé dans les enregistrements`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} fichiers sans programme nommé dans les enregistrements`,

  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0} sur {1} {2}`,

  // 0 = orphaned count, 1 = superseded count, 2 = obsoleted count, 3 = size display.
  'Summary.OrphanedWindow': `{0} {1} à nettoyer ({2})`,

  // 0 = count, 1 = size display.
  'Summary.RegisteredWindow.Singular': `{0} fichier laissé de côté ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} fichiers laissés de côté ({1})`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Déplacer {0} {1} ({2}) ?`,

  'Confirm.DeleteTitle': `Supprimer {0} {1} ({2}) ?`,

  // Error messages
  'Error.AdminRequiredTitle': `Accès refusé`,
  'Error.AdminRequiredBody': `Windows a refusé l'accès à InstallerClean, qui s'est donc arrêté. Rien n'a été supprimé.\n\nInstallerClean s'exécutait déjà en tant qu'administrateur, le relancer ainsi n'y changera rien. Windows n'en dit pas plus sur ce qui a refusé l'accès, il n'y a donc rien de précis à essayer.`,
  'Error.StoppedTitle': `InstallerClean s'est arrêté`,
  'Error.ScanFailedTitle': `Échec de l'analyse`,
  'Error.NothingRemoved': `Rien n'a été supprimé.`,
  'Error.NothingOfferedNothingRemoved': `Aucun fichier n'a été placé dans la liste de ceux que vous pouvez supprimer sans risque et rien n'a été retiré.`,
  'Error.InstallerDbEmpty': `Certains des enregistrements de Windows Installer sur ce PC n'ont pas pu être lus, InstallerClean ne peut donc pas savoir quels fichiers de {InstallerFolder} sont encore nécessaires, et s'est arrêté.`,
  'Error.MsiAccessDenied': `Windows Installer a refusé de laisser InstallerClean lister ce qui est installé. InstallerClean s'exécutait déjà en tant qu'administrateur, le relancer en tant qu'administrateur n'y changera rien. Sans cette liste, il n'y a aucun moyen sûr de savoir quels fichiers en cache servent encore, donc InstallerClean s'est arrêté.`,
  'Error.MsiNonSuccess': `Windows Installer n'a pas pu fournir à InstallerClean une liste lisible des programmes installés : il a lu {1} {2}, puis une entrée est revenue illisible (code d'erreur {0}). Plutôt que de travailler sur une liste lue en partie, InstallerClean s'est arrêté.`,
  'Error.InvalidDestinationTitle': `Destination invalide`,
  'Error.DestinationWriteFailedTitle': `Impossible d'utiliser ce dossier de sauvegarde`,
  'Error.MoveFailedTitle': `Échec du déplacement`,
  'Error.DeleteFailedTitle': `Échec de la suppression`,
  'Error.SettingNotSavedTitle': `Paramètre non enregistré`,
  'Error.SettingNotSavedBody': `La modification n'a pas pu être enregistrée. Au prochain démarrage, InstallerClean reviendra au paramètre précédent.`,
  'Error.LanguageNotChangedBody': `La langue n'a pas été changée, car InstallerClean n'a pas pu enregistrer le paramètre.`,
  'Error.DestinationInsideInstaller': `La destination ne peut pas se trouver dans le dossier Windows Installer.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `La destination {0} se résout sous un dossier système de Windows. Choisissez un chemin en dehors de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% et %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Espace insuffisant`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `Il n'y a pas assez de place dans {0}\n\nNécessaire : {1}\nDisponible : {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `Vous n'avez pas l'autorisation d'écrire dans {0}.\nEssayez un dossier dans votre profil utilisateur ou sur un lecteur qui vous appartient.`,
  'Error.PathTooLong': `Le chemin {0} est trop long pour Windows. Choisissez un chemin plus court.`,
  'Error.DestinationMissing': `Le dossier {0} n'existe pas et n'a pas pu être créé. Vérifiez la lettre de lecteur ou le chemin réseau.`,
  'Error.IOWriteDestination': `Windows ne peut pas écrire dans {0}.\nDétails dans {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows ne peut pas écrire dans {0}. Le crash.log n'a pas pu être écrit.`,
  'Error.WriteDestination': `Impossible d'écrire dans {0}.\nDétails dans {1}.`,
  'Error.WriteDestination.NoLog': `Impossible d'écrire dans {0}. Le crash.log n'a pas pu être écrit.`,
  'Error.MissingSourceFile': `Le fichier n'existe plus.`,
  'Error.SourceIsReparsePoint.Singular': `Ce fichier est stocké d'une façon particulière à laquelle InstallerClean ne touche pas, il a donc été laissé de côté.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows a refusé l'accès à InstallerClean, ce fichier a donc été laissé en place.`,
  'Error.AccessDenied.Plural': `Windows a refusé l'accès à InstallerClean, ces fichiers ont donc été laissés en place.`,
  'Error.FileInUse.Singular': `Un autre programme utilise ce fichier, il a donc été laissé en place. Réessayez plus tard.`,
  'Error.FileInUse.Plural': `Un autre programme utilise ces fichiers, ils ont donc été laissés en place. Réessayez plus tard.`,
  'Error.IOFailure.Singular': `La lecture ou l'écriture de ce fichier a échoué, il a donc été laissé en place.`,
  'Error.IOFailure.Plural': `La lecture ou l'écriture de ces fichiers a échoué, ils ont donc été laissés en place.`,
  'Error.UnknownError.Singular': `Un problème inattendu est survenu avec ce fichier, il a donc été laissé en place.`,
  'Error.UnknownError.Plural': `Un problème inattendu est survenu avec ces fichiers, ils ont donc été laissés en place.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Refus de déplacer des fichiers dans le dossier Windows Installer (destination : {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `Le dossier de sauvegarde doit être un chemin complet vers un dossier, commençant par une lettre de lecteur ou un partage réseau (par exemple D:\\Backup, ou \\\\serveur\\backup). InstallerClean ne peut pas utiliser celui-ci : {0}`,
  'BrowserLaunch.FailedTitle': `Impossible d'ouvrir votre navigateur`,
  'UpdateCheck.Title': `Rechercher des mises à jour`,
  'UpdateCheck.Status.Checking': `Vérification...`,
  'UpdateCheck.Status.UpToDate': `À jour.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Impossible de joindre GitHub. Vérifiez votre connexion internet et réessayez.`,
  'UpdateCheck.Failed.ServerError': `La vérification des mises à jour a reçu une erreur au lieu de la page des versions de GitHub. Réessayez plus tard, ou ouvrez [la page des versions] dans votre navigateur.`,
  'UpdateCheck.Failed.ResponseParseError': `La vérification des mises à jour n'a pas pu déterminer, d'après la réponse de GitHub, quelle est la version la plus récente. Réessayez plus tard, ou ouvrez [la page des versions] dans votre navigateur.`,
  'UpdateCheck.Failed.Timeout': `La vérification a expiré. Votre connexion à GitHub est peut-être lente ; réessayez.`,
  'UpdateCheck.Failed.Unknown': `La vérification a échoué pour une raison inconnue. Les détails sont dans {0} si vous devez le signaler.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `Le lien est dans le presse-papiers, vous pouvez donc le coller vous-même :&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean n'a pas pu copier le lien dans le presse-papiers non plus, le voici :&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `InstallerClean n'a plus pu confirmer le dossier de sauvegarde, il s'est donc arrêté. Vérifiez {0}, puis Réanalyser et réessayez.`,
  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Impossible d'écrire dans {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `Un fichier nommé « {0} » est déjà dans le dossier de sauvegarde.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Il est déjà en cours d'exécution.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Une erreur inattendue s'est produite et InstallerClean doit se fermer.\n\n{0}\n\nDétails écrits dans :\n{1}`,
  'Startup.UnhandledBody.NoLog': `Une erreur inattendue s'est produite et InstallerClean doit se fermer.\n\n{0}\n\nLe crash.log n'a pas pu être écrit.`,
  'Startup.ErrorTitle': `Erreur de démarrage`,
  'Startup.FailedToStart': `Échec du démarrage ({0}). Détails écrits dans :\n{1}`,
  'Startup.FailedToStart.NoLog': `Échec du démarrage ({0}). Le crash.log n'a pas pu être écrit.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Choisissez le dossier de destination des fichiers déplacés`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Version {0}`,
  'Plural.File.Singular': `fichier`,
  'Plural.File.Plural': `fichiers`,
  'Plural.Error.Singular': `erreur`,
  'Plural.Error.Plural': `erreurs`,
  'Plural.Package.Singular': `paquet`,
  'Plural.Package.Plural': `paquets`,
  'Plural.Product.Singular': `produit`,
  'Plural.Product.Plural': `produits`,
  'Plural.Patch.Singular': `correctif`,
  'Plural.Patch.Plural': `correctifs`,
  'Display.Size.TB': `{0} To`,
  'Display.Size.GB': `{0} Go`,
  'Display.Size.MB': `{0} Mo`,
  'Display.Size.KB': `{0} Ko`,
  'Display.Size.B': `{0} o`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.ListLastSeparator': ` et `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `moins d'une seconde`,
  'Display.ElapsedLong.Seconds': `{0:F1} secondes`,
  'CrashLog.PrivacyHeader': `# crash.log recueille les exceptions non gérées d'InstallerClean.\n# Avec des privilèges élevés, les messages d'exception du framework\n# peuvent contenir des chemins de fichiers de la session en cours (y\n# compris des profils d'autres utilisateurs énumérés par les requêtes\n# Windows Installer). Les messages d'échec réseau de la vérification\n# des mises à jour ou de l'envoi du journal de résultats peuvent\n# contenir l'URL de destination et l'adresse IP ou proxy résolue. Les\n# entrées sur des enregistrements Windows Installer illisibles peuvent\n# contenir un SID de compte Windows (S-1-5-21-...) et les codes\n# produit des logiciels installés.\n# Supprimez ces trois types d'informations avant de joindre ce fichier\n# à un rapport de bogue public.\n`,
  'Tooltip.ChangeLanguage': `Changer la langue. Le programme redémarrera.`,
  'Automation.ChangeLanguage': `Changer la langue`,
  'Automation.ChangeLanguage.HelpText': `Le programme redémarrera.`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys.
  'Cli.UnknownArgument': `Erreur : argument inconnu '{0}'`,
  'Cli.Cancelling': `Annulation...`,
  'Cli.Cancelled': `Annulé.`,
  'Cli.GenericError': `Erreur : échec inattendu ({0}). Détails écrits dans {1}.`,
  'Cli.GenericError.NoLog': `Erreur : échec inattendu ({0}). Le journal de plantage n'a pas pu être écrit.`,
  'Cli.ScanningInstaller': `Analyse de {InstallerFolder}...`,
  'Cli.FoundOrphans': `{0} {1} inutiles à nettoyer ont été trouvés ({2}).`,
  'Cli.DeletingFiles': `Suppression de {0} {1} inutiles...`,
  'Cli.DeletedFiles': `{0} {1} inutiles ont été supprimés définitivement.`,
  'Cli.NoMoveDestination': `Erreur : aucune destination de déplacement spécifiée. Utilisez /m CHEMIN. (Une valeur par défaut définie dans l'interface est propre à chaque utilisateur et ne s'applique pas aux exécutions planifiées ou par compte de service.)`,
  'Cli.MoveDestinationInsideInstaller': `Erreur : la destination ne peut pas se trouver dans le dossier Windows Installer.`,
  'Cli.MoveDestinationRelative': `Erreur : la destination doit être un chemin entièrement qualifié. Reçu : {0}`,
  'Cli.MoveDestinationInSystemFolder': `Erreur : la destination {0} se résout sous un dossier système de Windows. Choisissez un chemin en dehors de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% et %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Erreur : quelque chose utilise Windows Installer en ce moment, par exemple Windows Update ou un programme en cours d'installation ou de désinstallation. /m et /d sont bloqués pendant ce temps. Réessayez une fois que c'est terminé.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Erreur : une précédente installation Windows Installer n'est pas terminée. /m et /d sont bloqués, donc InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows, puis relancez la commande. Une installation en attente d'un redémarrage reprend après celui-ci. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Erreur : Windows a une modification de {InstallerFolder} en attente du prochain redémarrage ({0}). /m et /d sont bloqués. Redémarrez Windows, puis réessayez.`,
  'Cli.MovingFiles': `Déplacement de {0} {1} inutiles vers {2}...`,
  'Cli.MovedFiles': `{0} {1} inutiles ont été déplacés.`,
  'Cli.MutexBlocked': `Un autre processus InstallerClean détient le verrou d'instance unique (la fenêtre de l'application, une autre exécution en ligne de commande ou le programme de désinstallation d'InstallerClean). Code de sortie 75 (transitoire) ; vous pouvez réessayer plus tard sans risque.`,
  'Cli.EventLogUnavailable': `Remarque : l'écriture dans le journal des événements a échoué. Vérifiez les autorisations du journal Application ou la stratégie de groupe.`,
  'Cli.Help.Header': `InstallerClean - nettoyage de {InstallerFolder}`,
  'Cli.Help.Usage': `Utilisation :`,
  'Cli.Help.Help': `  installerclean-cli --help     Affiche cette aide (accepte aussi /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version  Affiche la version (accepte aussi -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         Analyse seule - liste les inutiles`,
  'Cli.Help.Delete': `  installerclean-cli /d         Supprime définitivement les inutiles`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         Déplace vers le dossier enregistré`,
  'Cli.Help.MovePath': `  installerclean-cli /m CHEMIN  Déplace vers le chemin spécifié`,
  'Cli.Help.NoteLine1': `installerclean-cli bloque l'invite jusqu'à la fin, pour qu'un script ou&#10;une tâche planifiée puisse l'attendre.`,
  'Cli.Help.ExitCodesHeader': `Codes de sortie :`,
  'Cli.Help.ExitCodeOk': `  0   succès : l'exécution a fait ce qui lui était demandé`,
  'Cli.Help.ExitCodeError': `  1   rien de traité : l'exécution a échoué ou a été refusée`,
  'Cli.Help.ExitCodePartial': `  2   partiel : une partie traitée, l'autre non (un échec ou un Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  transitoire : quelque chose a bloqué l'exécution (voir le message)`,
  'Cli.Help.ExitCodeCancelled': `  130 annulé (Ctrl+C)`,
  'Body.NotScanned.Lead': `Rien n'a encore été analysé.`,
  'Body.NotScanned.Why': `Cliquez sur Réanalyser pour parcourir {InstallerFolder} à la recherche de fichiers d'installation dont aucun programme n'a plus besoin.`,
  'Confirm.MoveSameDrive': `Ce dossier est sur le même lecteur, l'espace ne reviendra donc pas tant que vous ne l'aurez pas supprimé. Choisissez plutôt un dossier sur un autre lecteur si vous voulez l'espace tout de suite.`,
  'Error.ScanCorrelationFailed': `InstallerClean n'a pas pu faire correspondre les enregistrements de Windows Installer avec le contenu de {InstallerFolder}. Presque rien de ce que désignent les enregistrements ne s'y trouve réellement, et presque rien de ce qui s'y trouve n'est nommé par un enregistrement, donc aucun fichier n'a pu être montré comme inutile.`,
  'Error.CandidateOutsideCache.Singular': `Ce fichier ne se trouve pas directement dans le dossier Windows Installer, il a donc été laissé de côté.`,
  'Completion.MoveCancelledSummary': `Déplacé {0} sur {1} {2} vers {3} avant votre annulation.`,
  'Completion.PermanentDeleteCancelledSummary': `Supprimé définitivement {0} sur {1} {2} avant votre annulation.`,
  'Body.PendingReboot.Lead': `Ces fichiers ne peuvent pas être nettoyés pour le moment.`,
  'Cli.TooManyArguments': `Erreur : argument supplémentaire inattendu « {0} ». Si votre dossier de destination contient un espace, mettez le chemin entier entre guillemets : /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Dossier propre à l'utilisateur ; tâches planifiées ou SYSTEM : /m CHEMIN.`,
  'Error.ScanRecordsUnreadable': `InstallerClean n'a pas pu lire assez des enregistrements de Windows Installer pour savoir avec certitude ce qui sert encore : la liste des programmes installés est revenue incomplète, et lire ces mêmes enregistrements directement dans le registre a également donné des erreurs. Un fichier pourrait sembler orphelin uniquement parce que l'enregistrement qui le nomme faisait partie des illisibles, donc InstallerClean s'est arrêté.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer n'a jamais signalé la fin de la liste des programmes installés : InstallerClean a lu {2} {3}, puis a renoncé après {0} entrées (dernier code d'erreur {1}). Une liste sans fin n'est pas fiable, donc InstallerClean s'est arrêté.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer n'a jamais signalé la fin de la liste des correctifs d'un programme : InstallerClean a lu {2} {3}, puis a renoncé après {0} entrées (dernier code d'erreur {1}). Une liste sans fin n'est pas fiable, donc InstallerClean s'est arrêté.`,
  'Completion.DonateAsk': `Tout pourboire est très apprécié`,
  'About.Link.Guide': `Guide et FAQ`,
  'About.Link.ReportProblem': `Signaler un problème`,
  'About.AutoUpdateCheck': `Rechercher des mises à jour automatiquement`,
  'Automation.About.Guide.HelpText': `Ouvre le readme sur github dans votre navigateur.`,
  'Automation.About.ReportProblem.HelpText': `Ouvre le suivi des problèmes (Issues) sur github.com dans votre navigateur.`,
  'Automation.AutoUpdateCheck.HelpText': `Si la case est cochée, InstallerClean recherche une version plus récente sur github à son lancement.`,
  'Tooltip.MoveSameDrive': `Déplace les fichiers inutiles vers le dossier de sauvegarde. Il est sur le même disque, vous ne récupérerez donc l'espace qu'après avoir supprimé ce dossier.`,
  'Confirm.DeletePermanently.Singular': `Ce fichier sera supprimé définitivement. C'est sans risque, mais si vous voulez une sauvegarde, utilisez plutôt Déplacer.`,
  'Confirm.DeletePermanently.Plural': `Ces fichiers seront supprimés définitivement. C'est sans risque, mais si vous voulez une sauvegarde, utilisez plutôt Déplacer.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean n'a pas pu obtenir de Windows qu'il résolve le vrai chemin de {InstallerFolder}, donc aucun fichier n'a pu être montré comme s'y trouvant et aucun n'a été placé dans la liste de ceux que vous pouvez supprimer sans risque. Cette analyse n'a rien trouvé parce que cette vérification a échoué, pas parce que le dossier est propre.`,
  'Automation.Scroll.ProductDetails': `Détails du produit`,
  'Body.PendingReboot.Other': `Windows Installer a quelque chose d'inachevé, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Une fois que c'est réglé, cliquez sur Réanalyser et ils reviennent.`,
  'Cli.TooManyArgumentsNoPath': `Erreur : argument supplémentaire inattendu '{0}'. /s et /d n'acceptent aucun autre argument, et un seul indicateur peut être utilisé par exécution.`,
  'Cli.MissingFromDisk.Singular': `Windows a un enregistrement pour {0} fichier qui n'est pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ce programme peut échouer. Pour remettre le fichier, il vous faut l'installateur de la version que vous avez déjà, auprès de l'éditeur du programme. Une version plus récente ne fera pas l'affaire : elle devrait d'abord retirer celle que vous avez, et c'est justement l'étape qui a besoin de ce fichier. Désinstaller d'abord ne marchera pas non plus, pour la même raison. Ouvrir l'installateur de la manière habituelle n'y suffira pas. Pour un installateur .msi, exécutez en tant qu'administrateur msiexec /fv "&lt;chemin de l'installateur&gt;" ; pour un .exe, lancez-le et choisissez Réparer s'il le propose. Cela devrait remettre le fichier et laisser vos réglages intacts, mais Microsoft ne le garantit pas.`,
  'Cli.MissingFromDisk.Plural': `Windows a des enregistrements pour {0} fichiers qui ne sont pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ces programmes peut échouer. Pour remettre un fichier, il vous faut, auprès de l'éditeur du programme, l'installateur de la version que vous avez déjà de ce programme. Une version plus récente ne fera pas l'affaire : elle devrait d'abord retirer celle que vous avez, et c'est justement l'étape qui a besoin du fichier. Désinstaller d'abord ne marchera pas non plus, pour la même raison. Ouvrir l'installateur de la manière habituelle n'y suffira pas. Pour un installateur .msi, exécutez en tant qu'administrateur msiexec /fv "&lt;chemin de l'installateur&gt;" ; pour un .exe, lancez-le et choisissez Réparer s'il le propose. Cela devrait remettre le fichier et laisser vos réglages intacts, mais Microsoft ne le garantit pas.`,
  'Cli.MoveNotEnoughSpace': `Erreur : espace insuffisant dans {0}. Déplacer ces fichiers nécessite {1} et {2} sont libres. Rien n'a été déplacé.`,
  'Cli.PendingRebootBlocked.Other': `Erreur : Windows Installer a quelque chose d'inachevé, donc /m et /d sont bloqués et InstallerClean ne touchera pas à {InstallerFolder}. Réessayez une fois que c'est réglé.`,
  'Cli.ScanSignal.Busy': `Windows Installer était occupé au début de l'analyse, par exemple par Windows Update ou un programme en cours d'installation ou de désinstallation, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Relancez la commande une fois que c'est terminé.`,
  'Cli.ScanSignal.Suspended': `Une précédente installation Windows Installer n'était pas terminée au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette installation n'est pas terminée. Redémarrez Windows, puis relancez la commande. Une installation en attente d'un redémarrage reprend après celui-ci. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée.`,
  'Cli.ScanSignal.RenameInCache': `Windows avait une modification de {InstallerFolder} en attente du prochain redémarrage au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows, puis relancez la commande.`,
  'Cli.ScanSignal.RenameUnresolved': `Windows avait une modification de fichiers en attente du prochain redémarrage au début de l'analyse, et InstallerClean ne pouvait pas savoir quels fichiers elle concerne, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows, puis relancez la commande.`,
  'Cli.ScanSignal.AccessRefused': `Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande.`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean n'a pas pu lire un paramètre Windows qu'il vérifie, il n'a donc pas pu savoir si Windows Installer était occupé ou avait du travail en attente d'un redémarrage au début de l'analyse. Il a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande.`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse. Windows a renvoyé une erreur : {0} (erreur {1}). InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande.`,
  'Cli.ScanSignal.Other': `Windows Installer avait quelque chose d'inachevé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que ce n'est pas terminé. Relancez la commande une fois que c'est terminé.`,
  'Cli.ScanSignal.ClockSetBack': `L'horloge de ce PC a reculé ou pris du retard pendant l'analyse, donc InstallerClean a laissé de côté les fichiers dont il ne pouvait pas savoir s'ils venaient d'être ajoutés ou modifiés. Relancez la commande.`,
  'Cli.FoundNoOrphans': `Aucun fichier inutile identifié.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean n'a plus pu confirmer le dossier de sauvegarde, il s'est donc arrêté. Vérifiez {0}, puis relancez la commande.`,
  'Cli.Help.Summary': `Retire les .msi et .msp en cache dont aucun programme installé n'a besoin.`,
  'Cli.Help.Elevation': `Exige une invite de commandes administrateur ; sinon, aucune analyse.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean n'a pas pu faire correspondre les enregistrements de Windows Installer avec le contenu de {InstallerFolder}. Le dossier contient des fichiers, mais pas un seul enregistrement ne désigne quoi que ce soit dedans, donc aucun fichier n'a pu être montré comme inutile.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean ne peut pas analyser {InstallerFolder} sur ce PC. Windows indique que ce dossier se trouve à {0}, et InstallerClean n'analyse un dossier Installer que si Windows l'indique à son propre chemin.`,
  'Completion.NothingOffered': `Aucun fichier ne peut être supprimé`,
  'Completion.HeldBack.Singular': `{0} fichier laissé de côté. L'analyse l'a placé dans la liste des fichiers que vous pouvez supprimer sans risque, mais la vérification finale avant le déplacement ou la suppression n'a pas pu le confirmer.`,
  'Completion.HeldBack.Plural': `{0} fichiers laissés de côté. L'analyse les a placés dans la liste des fichiers que vous pouvez supprimer sans risque, mais la vérification finale avant le déplacement ou la suppression n'a pas pu le confirmer.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows a une modification de fichiers en attente du prochain redémarrage, et InstallerClean ne peut pas savoir quels fichiers elle concerne, il ne peut donc pas exclure qu'ils soient dans {InstallerFolder}. Déplacer et Supprimer sont en pause. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Completion.MoveRestoreHint': `Supprimez ce dossier dès que vous serez convaincu que tout va bien.`,
  'Completion.MoveRestoreHintSameDrive': `Supprimez ce dossier dès que vous serez convaincu que tout va bien. Vous ne récupérerez l'espace qu'à ce moment-là.`,
  'Confirm.MoveDestination.Singular': `Ce fichier sera déplacé vers :`,
  'Confirm.MoveDestination.Plural': `Ces fichiers seront déplacés vers :`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Erreur : Windows a une modification de fichiers en attente du prochain redémarrage, et InstallerClean ne peut pas savoir quels fichiers elle concerne, il ne peut donc pas exclure qu'ils soient dans {InstallerFolder}. /m et /d sont bloqués. Redémarrez Windows, puis réessayez.`,
  'Cli.MoveRestoreHint': `Vérifiez que vos programmes se mettent toujours à jour et se désinstallent normalement, puis supprimez {0}.`,
  'Error.ScanStoppedDetails': `Cela est également consigné dans {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean n'a pas pu lire l'un des paramètres Windows qu'il vérifie avant de toucher à {InstallerFolder}, il ne peut donc pas savoir si Windows Installer est occupé ou a du travail en attente d'un redémarrage. Déplacer et Supprimer sont en pause. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si le paramètre reste illisible, ce n'est pas une machine qu'InstallerClean peut nettoyer.`,
  'Cli.InstallerLockAccessRefused': `Erreur : Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé, il n'a donc pas pu exclure qu'un fichier devienne nécessaire en cours de route. Rien n'a été supprimé.`,
  'Cli.MoveCancelledRestoreHint': `C'est simple à annuler. Redéplacez-les depuis {0} dans {InstallerFolder} et tout redeviendra comme avant.`,
  'Cli.MoveInstallerLockAccessRefused': `Erreur : Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé, il n'a donc pas pu exclure qu'un fichier devienne nécessaire en cours de route. Rien n'a été déplacé.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Erreur : InstallerClean n'a pas pu lire l'une des valeurs de registre qu'il vérifie avant de toucher à {InstallerFolder}, il ne peut donc pas savoir si Windows Installer est occupé ou a du travail en attente d'un redémarrage. /m et /d sont bloqués. Redémarrez Windows et réessayez. Si la lecture échoue toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Erreur : InstallerClean n'a pas pu vérifier si Windows Installer est occupé, il ne peut donc pas exclure une installation en cours. /m et /d sont bloqués. Redémarrez Windows et réessayez. Si la vérification échoue toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Erreur : InstallerClean n'a pas pu vérifier si Windows Installer est occupé, car Windows a renvoyé une erreur : {0} (erreur {1}), il ne peut donc pas exclure une installation en cours. /m et /d sont bloqués. Redémarrez Windows et réessayez. Si la vérification échoue toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer.`,
  'Completion.MoveCancelledRestoreHint': `C'est simple à annuler. Redéplacez-les dans {InstallerFolder} et tout redeviendra comme avant.`,
  'Error.MoveStoppedTitle': `Déplacement arrêté`,
  'Field.NoNamedProduct': `(aucun programme)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} manquants`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} manquant`,
  'UpdateCheck.Failed.Unknown.NoLog': `La vérification a échoué pour une raison inconnue. Le crash.log n'a pas pu être écrit.`,
  'Startup.AdminRightsNeededTitle': `Droits d'administrateur requis`,
  'Startup.AdminRightsNeededBody': `InstallerClean a besoin des droits d'administrateur pour voir tous les programmes installés sur ce PC, et il ne s'exécute pas en tant qu'administrateur, il ne lancera donc pas d'analyse. Rien n'a été modifié.\n\nRelancez InstallerClean en tant qu'administrateur.`,
  'Cli.AdminRightsNeeded': `InstallerClean a besoin des droits d'administrateur pour voir tous les programmes installés sur ce PC, et il ne s'exécute pas en tant qu'administrateur, il ne lancera donc pas d'analyse. Rien n'a été modifié. Relancez-le depuis une invite de commandes administrateur.`,
  'Error.ScanInstallerFolderNotFound': `Windows indique que {InstallerFolder} n'existe pas sur ce PC, donc InstallerClean s'est arrêté.`,
  'Error.ScanInstallerFolderListFailed': `Windows a signalé une erreur quand InstallerClean a essayé de lister les fichiers de {InstallerFolder}, donc il n'a pas pu en obtenir la liste complète et s'est arrêté.`,
  'Body.RescanNotFinished.Lead': `Rien à afficher avant la prochaine analyse.`,
  'Body.RescanNotFinished.Why': `L'analyse qui suit Déplacer ou Supprimer ne s'est pas terminée, il n'y a donc aucune liste à afficher. Cliquez sur Réanalyser pour analyser de nouveau {InstallerFolder}.`,
  'Body.RescanNotFinished.Recorded': `Ce qui l'a interrompue est consigné dans {0}.`,
  'Status.MatchingCount': `{0} sur {1}`,
  'Status.WaitingForDrive': `En attente de la réponse du lecteur {0}...`,
  'Status.WaitingForPath': `En attente de la réponse de {0}...`,
  'Action.StopWaiting': `Continuer _sans attendre`,
  'Automation.StopWaitingForDrive': `Continuer sans attendre, lecteur {0}`,
  'Automation.StopWaitingForPath': `Continuer sans attendre, {0}`,
  'Status.StopWaitingLeavesAlone': `Tout fichier dont la vérification en dépend sera laissé de côté.`,
  'Automation.WaitingLineWithStopKey': `{0} Appuyez sur Alt+{1} pour continuer sans attendre. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean a cessé d'attendre le lecteur {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans ce lecteur. Cliquez sur Réanalyser dès qu'il répond de nouveau normalement.`,
  'Summary.SourceGivenUp.Path': `InstallerClean a cessé d'attendre {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans cet emplacement. Cliquez sur Réanalyser dès que l'accès redevient normal.`,
  'Summary.SourcesGivenUp': `InstallerClean a cessé d'attendre plusieurs lecteurs ou partages ({0}), il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans eux. Cliquez sur Réanalyser dès qu'ils répondent de nouveau normalement.`,
  'Summary.ScanSignal.Busy': `Windows Installer était occupé au début de l'analyse, par exemple par Windows Update ou un programme en cours d'installation ou de désinstallation, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Cliquez sur Réanalyser une fois que c'est terminé.`,
  'Summary.ScanSignal.Suspended': `Une précédente installation Windows Installer n'était pas terminée au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette installation n'est pas terminée. Redémarrez Windows. Une installation en attente d'un redémarrage reprend après celui-ci, et la prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée.`,
  'Summary.ScanSignal.RenameInCache': `Windows avait une modification de {InstallerFolder} en attente du prochain redémarrage au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Summary.ScanSignal.RenameUnresolved': `Windows avait une modification de fichiers en attente du prochain redémarrage au début de l'analyse, et InstallerClean ne pouvait pas savoir quels fichiers elle concerne, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Summary.ScanSignal.AccessRefused': `Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean n'a pas pu lire un paramètre Windows qu'il vérifie, il n'a donc pas pu savoir si Windows Installer était occupé ou avait du travail en attente d'un redémarrage au début de l'analyse. Il a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse. Windows a renvoyé une erreur : {0} (erreur {1}). InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau.`,
  'Summary.ScanSignal.Other': `Windows Installer avait quelque chose d'inachevé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que ce n'est pas terminé. Cliquez sur Réanalyser une fois que c'est terminé.`,
  'Summary.ScanSignal.ClockSetBack': `L'horloge de ce PC a reculé ou pris du retard pendant l'analyse, donc InstallerClean a laissé de côté les fichiers dont il ne pouvait pas savoir s'ils venaient d'être ajoutés ou modifiés. Cliquez sur Réanalyser.`,
  'Display.DriveName': `lecteur {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean a cessé d'attendre le lecteur {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans ce lecteur. Dès qu'il répond de nouveau normalement, relancez la commande.`,
  'Cli.SourceGivenUp.Path': `InstallerClean a cessé d'attendre {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans cet emplacement. Dès que l'accès redevient normal, relancez la commande.`,
  'Cli.SourcesGivenUp': `InstallerClean a cessé d'attendre plusieurs lecteurs ou partages ({0}), il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans eux. Dès qu'ils répondent de nouveau normalement, relancez la commande.`,
  'Action.CloseWithoutDonating': `_Fermer sans laisser de pourboire`,
  'Tooltip.Donate': `Je devrais vraiment faire payer InstallerClean, car il m'a demandé énormément de travail, mais je veux qu'il reste gratuit pour aider le plus de monde possible. Votre don fait que cela en vaut la peine, et il est très apprécié.`,
  'Cli.DonateAsk': `InstallerClean est gratuit. S'il vous a été utile, un pourboire est très apprécié : {0}`,
  'Completion.SendReport': `Envoyer un rapport _anonyme`,
  'Completion.ReportPanel.Intro': `Le rapport ajoute votre résultat à [ce graphique] sur GitHub, qui montre combien d'espace les gens libèrent avec InstallerClean. Il contient aussi ces détails techniques, qui m'aident à repérer d'éventuels bugs :`,
  'Completion.ReportPanel.Freed': `La quantité d'espace libérée et le nombre de fichiers déplacés ou supprimés`,
  'Completion.ReportPanel.Durations': `La durée de l'analyse, ainsi que celle d'une opération Déplacer ou Supprimer et si elle est allée jusqu'au bout`,
  'Completion.ReportPanel.LeftAlone': `Le nombre de fichiers laissés de côté, et pourquoi`,
  'Completion.ReportPanel.Windows': `Quel Windows vous avez et la langue sur laquelle il est réglé, et quelle version d'InstallerClean vous avez exécutée`,
  'Completion.ReportPanel.Errors': `Tout ce qui a échoué`,
  'Completion.ReportPanel.ReportId': `Un code aléatoire créé pour ce rapport, afin qu'il ne soit compté qu'une fois s'il est envoyé plusieurs fois`,
  'Completion.ReportPanel.Closing': `À part ce code, chacun de ces éléments est un nombre ou un libellé. Rien dans le rapport ne désigne ni vous, ni votre PC, ni vos fichiers, ni vos programmes, et je ne vois jamais votre adresse IP.`,
  'Automation.ReportInfo': `Ce que contient le rapport`,
  'Automation.Scroll.ReportContents': `Ce que contient le rapport`,
  'Completion.ReportPanel.SeeReport': `Voir exactement ce qui est envoyé`,
  'Window.Report.Title': `Le rapport anonyme`,
  'Window.Report.Unreadable': `InstallerClean n'a pas pu lire le rapport.`,
  'Automation.Scroll.Waiting': `En attente d'un lecteur ou d'un partage`,
  'Completion.RecentChange.Singular': `Un fichier ({2}) a été laissé de côté parce que Windows indique qu'il a changé après le début de l'analyse. Si quelque chose était en cours d'installation ou de mise à jour, relancez une analyse une fois que c'est terminé.`,
  'Completion.RecentChange.Plural': `{0} {1} ({2}) ont été laissés de côté parce que Windows indique qu'ils ont changé après le début de l'analyse. Si quelque chose était en cours d'installation ou de mise à jour, relancez une analyse une fois que c'est terminé.`,
  'UpdateNotice.Available': `InstallerClean {0} est disponible. Vous avez la version {1}.`,
  'UpdateNotice.Download': `Le télécharger sur GitHub`,
  'Automation.UpdateNotice.Download': `Le télécharger sur github`,
  'UpdateNotice.Recommended': `Il est vivement recommandé d'utiliser la dernière version.`,
  'UpdateNotice.UpdateNow': `Mettre à jour`,
  'UpdateNotice.Downloading': `Téléchargement d'InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `La mise à jour n'a pas pu être téléchargée.`,
  'UpdateNotice.InstallFailed': `La mise à jour n'a pas pu être installée.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Continuer sans mettre à jour`,
  'Cli.UpdatePrompt': `Mettre à jour maintenant ? Il est vivement recommandé d'utiliser la dernière version. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `O`,
  'Cli.UpdateAnswerNo': `N`,
  'Cli.UpdateListsOnlyAfterDelete': `La nouvelle version va analyser et lister ce qu'elle trouve, sans rien supprimer. Pour supprimer, relancez /d ensuite.`,
  'Cli.UpdateListsOnlyAfterMove': `La nouvelle version va analyser et lister ce qu'elle trouve, sans rien déplacer. Pour déplacer, relancez /m ensuite.`,
  'Cli.UpdateRunningInstead': `Exécution de {0} avec InstallerClean {1} à la place.`,
  'Cli.UpdateDownloadLink': `{0} : {1}`,
  'Cli.Help.UpdateNote': `Avant l'analyse, il vérifie s'il existe une version plus récente&#10;d'InstallerClean, sauf si l'option « Rechercher des mises à jour&#10;automatiquement » est désactivée pour le compte sous lequel il s'exécute.&#10;Lorsque sa fenêtre est affichée à l'écran et que rien n'est redirigé vers&#10;lui ni depuis lui, il demande avant de mettre à jour, et se met à jour si&#10;personne ne répond dans la minute. Partout ailleurs, par exemple dans une&#10;tâche planifiée configurée pour s'exécuter que quelqu'un soit connecté ou&#10;non, il se met à jour sans demander. Ajoutez /noupdate pour ignorer la&#10;vérification.`,
  'UpdateNotice.Scoop': `Cette copie a été installée par Scoop. Pour la mettre à jour, fermez InstallerClean et exécutez :`,
  'UpdateNotice.ScoopGlobal': `Cette copie a été installée par Scoop pour tous les utilisateurs. Pour la mettre à jour, fermez InstallerClean, ouvrez un terminal en tant qu'administrateur et exécutez :`,
  'UpdateNotice.CommandCopied': `Copié`,
  'UpdateNotice.CopyFailed': `Impossible de la copier. Sélectionnez la commande et copiez-la vous-même.`,
  'Automation.UpdateNotice.CopyCommand': `Copier la commande`,
  'Automation.UpdateNotice.ScoopCommand': `Commande de mise à jour de Scoop`,
  'Cli.UpdateInUse': `InstallerClean est en cours d'utilisation, il ne peut donc pas se mettre à jour maintenant.`,
  'Error.FolderWillNotGiveFilesBack': `Vous pouvez enregistrer des fichiers dans {0}, mais pas les rouvrir, donc InstallerClean n'y déplacera pas de fichiers.`,
  'UpdateNotice.NeedsNetFramework48': `Cette version nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis ouvrez InstallerClean pour effectuer la mise à jour.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} ne peut pas être installé automatiquement.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean ne peut pas savoir s'il a été installé par son programme d'installation, il ne peut donc pas se mettre à jour.`,
  'UpdateNotice.DownloadNetFramework48': `Télécharger .NET Framework 4.8 sur le site de Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Télécharger .NET Framework 4.8 sur le site de Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `Cette version nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis exécutez à nouveau InstallerClean pour effectuer la mise à jour.`,
  'Cli.ReportPrompt': `Envoyer un rapport anonyme de cette exécution ? Il est enregistré dans {0}. Tapez ? pour voir ce qu'il contient. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `ce graphique à l'adresse {0}`,
  'Cli.ReportIntro': `Le rapport ajoute votre résultat à {0}, qui montre combien d'espace les gens libèrent avec InstallerClean. Il contient aussi ces détails techniques, qui m'aident à repérer d'éventuels bugs :`,
  'Cli.ReportInFull': `Le rapport complet est affiché ci-dessous.`,
  'Cli.ReportSent': `Rapport envoyé. Merci.`,
  'Cli.ReportNotSent': `Rapport non envoyé.`,
  'Cli.ReportCouldNotBeSent': `Le rapport n'a pas pu être envoyé. Il est conservé dans {0}.`,
  'Cli.ReportWaiting': `Envoi d'un rapport en attente depuis une exécution précédente.`,
  'Cli.UpdateRunningNewer': `Exécution de {0} avec InstallerClean {1}. Cette version prendra la place de cette copie une fois l'exécution terminée.`,
  'Cli.UpdateNotRun': `La version plus récente n'a pas pu être exécutée.`,
  'UpdateNotice.CheckingDownload': `Vérification du téléchargement...`,
  'Cli.MutexLostDelete': `Arrêté après la suppression de {0} sur {1} {2} : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 2 (partiel).`,
  'Cli.MutexLostMove': `Arrêté après le déplacement de {0} sur {1} {2} vers {3} : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 2 (partiel).`,
  'Cli.CoverLostNoWorkDelete': `Arrêté avant d'avoir supprimé le moindre fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 75 (transitoire).`,
  'Cli.CoverLostNoWorkMove': `Arrêté avant d'avoir déplacé le moindre fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 75 (transitoire).`,
  'Cli.UpdateNoAnswer': `Pas de réponse après une minute, donc InstallerClean se met à jour sans demander, comme lorsque personne n'est là pour répondre.`,
  'Cli.ReportNoAnswer': `Pas de réponse après une minute.`,
  'Startup.PlantedConfigRefusal': `InstallerClean ne démarrera pas car un fichier nommé {0} se trouve à côté du programme, et InstallerClean n'en fournit aucun. Supprimez ce fichier, puis rouvrez InstallerClean.\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis rouvrez InstallerClean.`,
  'Cli.NeedsNetFramework48': `InstallerClean nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis exécutez à nouveau InstallerClean.`,
  'Window.Notices.Title': `Avis de tiers`,
  'About.Link.Notices': `Avis de tiers`,
  'Automation.About.Notices.HelpText': `Affiche les licences des polices, des icônes et du code inclus dans InstallerClean.`,
  'Cli.Help.Notices': `  installerclean-cli --notices  Affiche les avis de tiers`,
  'Startup.NeedsWindows10Version1607': `InstallerClean nécessite Windows 10 version 1607 ou ultérieure, ou Windows 11.`,
  'Cli.ReportCancelledWhileSending': `Annulé pendant l’envoi du rapport. Il est peut-être parvenu quand même.`,
  'UpdateNotice.WhatsNew': `Nouveautés`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Ouvre les versions d'InstallerClean sur github dans votre navigateur, de la plus récente à la plus ancienne.`,
  'About.Link.WhatsNew': `Nouveautés de cette version`,
  'Automation.About.WhatsNew.HelpText': `Ouvre la page de cette version sur github dans votre navigateur.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer est toujours en cours d'exécution, comme c'est le cas pendant quelques minutes après l'installation, la mise à jour ou la désinstallation d'un programme, et tant que la fenêtre d'un programme d'installation reste ouverte. Tant qu'il ne s'est pas arrêté, InstallerClean ne déplacera ni ne supprimera rien. Fermez tout programme d'installation ouvert, attendez quelques minutes, puis cliquez sur Réanalyser.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Erreur : Windows Installer est toujours en cours d'exécution, comme c'est le cas pendant quelques minutes après l'installation, la mise à jour ou la désinstallation d'un programme, et tant que la fenêtre d'un programme d'installation reste ouverte. /m et /d sont bloqués tant qu'il ne s'est pas arrêté. Réessayez dans quelques minutes.`,
  'Error.FileLeftInHand': `Un fichier ({0}) s'est retrouvé dans le mauvais dossier. Au dernier moment, InstallerClean a vu qu'il devait le laisser de côté, mais Windows ne l'a pas laissé remettre le fichier en place.\n\nIl doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean essaiera de le remettre en place à la prochaine analyse, ou vous pouvez le remettre en place vous-même.`,
  'Status.WaitingForInstaller': `En attente de la fin de Windows Installer...`,
  'Status.CheckingAgain': `Nouvelle vérification des fichiers restants...`,
  'Error.DeleteStoppedTitle': `Suppression arrêtée`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean s'est arrêté parce que les enregistrements de Windows Installer n'arrêtaient pas de changer pendant qu'il vérifiait les fichiers, ce qui se produit pendant l'installation ou la mise à jour de programmes. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean s'est arrêté parce que Windows ne l'a pas autorisé à surveiller les clés de registre où Windows Installer conserve ses enregistrements, il ne peut donc pas savoir s'ils changent pendant qu'il travaille. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean n'a pas pu créer un dossier dont il a besoin dans {InstallerFolder} (erreur Windows {0}), il n'a donc rien déplacé ni supprimé. Réessayez. Si cela se reproduit, prévenez-moi, s'il vous plaît, via Signaler un problème dans À propos, en indiquant le numéro de l'erreur.`,
  'Cli.WaitingForInstaller': `En attente de la fin de Windows Installer. InstallerClean continuera de lui-même dès que ce sera fait.`,
  'Cli.CheckingAgain': `Nouvelle vérification des fichiers restants.`,
  'Cli.BatchEnded.WaitBoundReached': `Erreur : Windows Installer est resté occupé pendant 30 minutes, donc InstallerClean s'est arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. Relancez la commande plus tard pour continuer.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Erreur : les enregistrements de Windows Installer n'arrêtaient pas de changer pendant qu'InstallerClean vérifiait les fichiers, ce qui se produit pendant l'installation ou la mise à jour de programmes, il s'est donc arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. Réessayez une fois les installations terminées.`,
  'Cli.BatchEnded.WatchUnavailable': `Erreur : Windows n'a pas autorisé InstallerClean à surveiller les clés de registre où Windows Installer conserve ses enregistrements, il ne peut donc pas savoir s'ils changent pendant qu'il travaille, et il s'est arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Erreur : InstallerClean n'a pas pu créer un dossier dont il a besoin dans {InstallerFolder} (erreur Windows {0}), il n'a donc rien déplacé ni supprimé.`,
  'Cli.BatchEnded.AccessRefused': `Erreur : Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé, il s'est donc arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés.`,
  'Status.WaitingForUnfinishedInstall': `En attente d'une installation qui n'est pas terminée. Si rien n'est en cours d'installation, annulez et redémarrez Windows.`,
  'Cli.ScanPutBack.Singular': `Remis dans {InstallerFolder}, là où il doit se trouver : {0}. Une précédente opération Déplacer ou Supprimer l'avait laissé dans le mauvais dossier.`,
  'Cli.ScanPutBack.Plural': `Remis dans {InstallerFolder}, là où ils doivent se trouver : {0}. Une précédente opération Déplacer ou Supprimer les avait laissés dans le mauvais dossier.`,
  'Cli.PutBackPutBack.Singular': `Remis dans {InstallerFolder}, là où il doit se trouver : {0}. Une précédente opération Déplacer ou Supprimer l'avait laissé dans le mauvais dossier.`,
  'Cli.PutBackPutBack.Plural': `Remis dans {InstallerFolder}, là où ils doivent se trouver : {0}. Une précédente opération Déplacer ou Supprimer les avait laissés dans le mauvais dossier.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean a besoin des droits d'administrateur pour remettre des fichiers dans {InstallerFolder}, et il ne s'exécute pas en tant qu'administrateur, il n'a donc rien remis. Rien n'a été modifié. Relancez-le depuis une invite de commandes administrateur.`,
  'Cli.PutBackTooManyArguments': `Erreur : argument supplémentaire inattendu « {0} ». /putback n'accepte aucun autre argument.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean n'a pas pu finir de parcourir son propre dossier, {0}, à la recherche de fichiers qu'une précédente opération Déplacer ou Supprimer y a laissés, donc certains sont peut-être encore dans le mauvais dossier. Les fichiers .msi ou .msp qui s'y trouvent doivent être dans {InstallerFolder}, avec les autres fichiers laissés de côté. InstallerClean réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même.`,
  'Summary.LeftInHand.Singular': `Un fichier ({0}) se trouve dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer l'a laissé là.\n\nIl doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean n'a pas pu le remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez le remettre en place vous-même.`,
  'Summary.LeftInHand.Plural': `{2} fichiers ({0}) se trouvent dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer les a laissés là.\n\nIls doivent se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais ils sont maintenant dans {1}. InstallerClean n'a pas pu les remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même.`,
  'Cli.ScanLeftInHand.Singular': `Un fichier ({0}) se trouve dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer l'a laissé là. Il doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean n'a pas pu le remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez le remettre en place vous-même.`,
  'Cli.ScanLeftInHand.Plural': `{2} fichiers ({0}) se trouvent dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer les a laissés là. Ils doivent se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais ils sont maintenant dans {1}. InstallerClean n'a pas pu les remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même.`,
  'Cli.PutBackLeftInHand.Singular': `Un fichier ({0}) se trouve dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer l'a laissé là. Il doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean n'a pas pu le remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez le remettre en place vous-même.`,
  'Cli.PutBackLeftInHand.Plural': `{2} fichiers ({0}) se trouvent dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer les a laissés là. Ils doivent se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais ils sont maintenant dans {1}. InstallerClean n'a pas pu les remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même.`,
  'Cli.PutBackNoTurn': `Cette exécution n'a rien remis : une autre exécution d'InstallerClean était encore en train de remettre des fichiers dans {InstallerFolder} quand celle-ci a cessé de l'attendre.`,
  'Status.WaitingForAPutBack': `En attente qu'InstallerClean finisse de remettre en place les fichiers d'une précédente opération Déplacer ou Supprimer...`,
  'Cli.WaitingForAPutBack': `En attente qu'une autre exécution d'InstallerClean finisse de remettre des fichiers dans {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Une autre exécution d'InstallerClean était encore en train de remettre des fichiers dans {InstallerFolder}, donc cette analyse a continué sans attendre qu'elle se termine.`,
  'Error.FileKeptChanging.Singular': `Ce fichier n'a pas cessé de changer pendant qu'InstallerClean travaillait dessus, il a donc été laissé en place. Réessayez plus tard.`,
  'Error.FileKeptChanging.Plural': `Ces fichiers n'ont pas cessé de changer pendant qu'InstallerClean travaillait dessus, ils ont donc été laissés en place. Réessayez plus tard.`,
  'Error.SourceIsReparsePoint.Plural': `Ces fichiers sont stockés d'une façon particulière à laquelle InstallerClean ne touche pas, ils ont donc été laissés de côté.`,
  'Error.CandidateOutsideCache.Plural': `Ces fichiers ne se trouvent pas directement dans le dossier Windows Installer, ils ont donc été laissés de côté.`,
  'Completion.SpareCopy.Singular': `Vous pouvez supprimer la copie en trop d'un fichier d'installation qu'InstallerClean a laissée dans votre dossier de sauvegarde : {0}\nLe fichier lui-même n'a pas été déplacé et se trouve toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer la copie.`,
  'Completion.SpareCopy.Plural': `Vous pouvez supprimer les copies en trop de fichiers d'installation qu'InstallerClean a laissées dans votre dossier de sauvegarde : {0}\nLes fichiers eux-mêmes n'ont pas été déplacés et se trouvent toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer les copies.`,
  'Cli.SpareCopy.Singular': `Vous pouvez supprimer la copie en trop d'un fichier d'installation qu'InstallerClean a laissée dans votre dossier de sauvegarde : {0}. Le fichier lui-même n'a pas été déplacé et se trouve toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer la copie.`,
  'Cli.SpareCopy.Plural': `Vous pouvez supprimer les copies en trop de fichiers d'installation qu'InstallerClean a laissées dans votre dossier de sauvegarde : {0}. Les fichiers eux-mêmes n'ont pas été déplacés et se trouvent toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer les copies.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean n'a pas pu déplacer ce fichier, parce que Windows ne l'a pas laissé retirer sa propre copie précédente du dossier de sauvegarde.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean n'a pas pu déplacer ces fichiers, parce que Windows ne l'a pas laissé retirer ses propres copies précédentes du dossier de sauvegarde.`,
  'Completion.FollowUpNote': `Ceci est un rapport complémentaire au premier rapport de ce PC. Lors de cette première exécution, certains fichiers ont dû être laissés de côté parce que Windows Installer était peut-être occupé ou avait des opérations en attente d'un redémarrage. Ce rapport montre comment s'est passée l'exécution d'aujourd'hui, pour que je puisse voir si ces fichiers ont pu être nettoyés cette fois.`,
  'Completion.ReportPanel.FollowUp': `Le nombre de fichiers laissés de côté lors de votre première exécution, et pourquoi (uniquement dans un rare rapport complémentaire)`,
  'Cli.FollowUpReportPrompt': `Envoyer un rapport anonyme complétant le premier rapport de ce PC ? Lors de cette première exécution, certains fichiers ont dû être laissés de côté parce que Windows Installer était peut-être occupé ou avait des opérations en attente d'un redémarrage. Ce rapport montre comment s'est passée l'exécution d'aujourd'hui. Il est enregistré dans {0}. Tapez ? pour voir ce qu'il contient. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean n'a pas pu finir de parcourir son propre dossier, {0}, à la recherche de fichiers qu'une précédente opération Déplacer ou Supprimer y a laissés, donc certains sont peut-être encore dans le mauvais dossier. Les fichiers .msi ou .msp qui s'y trouvent doivent être dans {InstallerFolder}, avec les autres fichiers laissés de côté. InstallerClean réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même.`,
  'Status.WaitingForInstallerService': `En attente de l'arrêt de Windows Installer...`,
  'Status.InstallerService.StillRunning': `Windows Installer est encore en cours d'exécution sur ce PC. Il s'arrête généralement de lui-même en quelques minutes, et InstallerClean continue alors.`,
  'Status.InstallerService.SetupWindow': `Si Windows Update installe des mises à jour, laissez-le terminer. Si la fenêtre d'installation d'un programme est ouverte, terminez l'installation ou fermez-la.`,
  'Status.InstallerService.OrCancel': `Ou annulez et réessayez plus tard.`,
  'Status.WaitingSoFar': `Temps d'attente écoulé : {0}`,
  'Cli.WaitingForInstallerService': `En attente de l'arrêt de Windows Installer. Il s'arrête généralement de lui-même en quelques minutes, et InstallerClean continue alors. Si Windows Update installe des mises à jour, laissez-le terminer. Si la fenêtre d'installation d'un programme est ouverte, terminez l'installation ou fermez-la. Ou appuyez sur Ctrl+C pour annuler et réessayez plus tard.`,
  'Cli.WaitingForUnfinishedInstall': `En attente d'une installation qui n'est pas terminée. Si rien n'est en cours d'installation, appuyez sur Ctrl+C et redémarrez Windows.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean va se fermer, se mettre à jour, puis se rouvrir et réanalyser.`,
  'Error.DestinationLinkRefused': `{0} mène à {1} par un lien, et Windows ne laisse pas InstallerClean utiliser ce type de lien pour le moment. Choisissez plutôt {1} comme dossier de sauvegarde.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} passe par un lien, et Windows ne laisse pas InstallerClean utiliser ce type de lien pour le moment. Fermez InstallerClean, rouvrez-le et choisissez de nouveau le dossier, ou choisissez un dossier qui n'est pas derrière un lien.`,
  'Cli.DestinationLinkRefused': `Impossible d'utiliser {0} comme dossier de sauvegarde : il mène à {1} par un lien que Windows ne laisse pas InstallerClean utiliser pour le moment. Utilisez plutôt {1}.`,
  'Cli.DestinationLinkRefusedNoFolder': `Impossible d'utiliser {0} comme dossier de sauvegarde : il passe par un lien que Windows ne laisse pas InstallerClean utiliser pour le moment. Relancez InstallerClean ou utilisez un dossier qui n'est pas derrière un lien.`,
  'Status.SettingsNotRead': `InstallerClean n'a pas pu lire ses paramètres enregistrés cette fois, donc votre dossier de sauvegarde et vos autres choix ne sont pas affichés. Fermez InstallerClean et rouvrez-le pour les retrouver.`,
  'Cli.CoverLostFailedDelete.Singular': `Arrêté sans avoir supprimé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Le fichier indiqué ci-dessus n'a pas pu être supprimé. Relancez la même commande. Code de sortie 1 (erreur).`,
  'Cli.CoverLostFailedDelete.Plural': `Arrêté sans avoir supprimé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Les {0} fichiers indiqués ci-dessus n'ont pas pu être supprimés. Relancez la même commande. Code de sortie 1 (erreur).`,
  'Cli.CoverLostFailedMove.Singular': `Arrêté sans avoir déplacé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Le fichier indiqué ci-dessus n'a pas pu être déplacé. Relancez la même commande. Code de sortie 1 (erreur).`,
  'Cli.CoverLostFailedMove.Plural': `Arrêté sans avoir déplacé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Les {0} fichiers indiqués ci-dessus n'ont pas pu être déplacés. Relancez la même commande. Code de sortie 1 (erreur).`,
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

// Remove ONLY the machine-contract Cli.* <data> elements BY NAME.
const isMachineCliKey = (k) =>
  k.startsWith('Cli.') && k.includes('EventLog') && k !== 'Cli.EventLogUnavailable';
let cliMachineRemoved = 0;
text = text.replace(/[^\S\n]*<data name="(Cli\.[^"]*)"[\s\S]*?<\/data>\n?/g,
  (m, name) => { if (isMachineCliKey(name)) { cliMachineRemoved++; return ''; } return m; });

// Replace each key's inner <value> from MAP.
const escRe = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const notApplied = [];
for (const [key, val] of Object.entries(MAP)) {
  const re = new RegExp('(<data name="' + escRe(key) + '"[^>]*>\\s*<value>)([\\s\\S]*?)(</value>)');
  let applied = false;
  text = text.replace(re, (m, p1, p2, p3) => { applied = true; return p1 + val + p3; });
  if (!applied) notApplied.push(key);
}

// Append the satellite-only override <data> elements before </root>. Values carry
// no XML-special characters (same as the MAP). Empty OVERRIDES means no block, so
// the output is byte-identical to a no-override language (e.g. Korean).
const overrideBlock = Object.entries(OVERRIDES)
  .map(([k, v]) => `  <data name="${k}" xml:space="preserve"><value>${v}</value></data>`)
  .join('\n');
if (overrideBlock) text = text.replace('</root>', overrideBlock + '\n</root>');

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
const neutralRequired = [...neutral.keys()].filter((k) => !isMachineCliKey(k));

// Satellite-only overrides: present, and each sharing its base key's {N} set
// (base = the <Prefix>.Plural sibling if the neutral has one, else the flat key).
const overrideKeys = Object.keys(OVERRIDES);
const overrideMissing = overrideKeys.filter((k) => !output.has(k));
const overrideArityMismatch = overrideKeys.filter((k) => {
  if (!output.has(k)) return true;
  const base = k.replace(/\.(?:One|Few|Many)$/, '');
  const ref = neutral.has(`${base}.Plural`) ? `${base}.Plural` : base;
  if (!neutral.has(ref)) return true; // base must exist in the neutral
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
  if (!output.has(k)) return false;
  const a = placeholders(neutral.get(k)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});
const crlf = (written.match(/\r/g) || []).length;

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
}

const structuralOk = !notApplied.length && !missingFromMap.length && !strayMapKeys.length &&
  !missingFromOutput.length && !arityMismatch.length && !machineLeaked.length &&
  !humanCliStripped &&
  !overrideMissing.length && !overrideArityMismatch.length &&
  output.size === neutralRequired.length + overrideKeys.length && cliMachineRemoved === cliMachineExpected && crlf === 0;
const ok = structuralOk && !untranslated.length;
console.log(ok ? '\nGENERATION OK' : '\nGENERATION HAS ISSUES (see above)');
