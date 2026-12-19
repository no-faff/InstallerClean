# InstallerClean in Français (French)

The text of InstallerClean's interface and command-line tool in English on the left, with the French translation beside it, grouped by where each line appears in the app. It is here so someone who really knows French can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.fr.resx`](../../src/InstallerClean.Core/Resources/Strings.fr.resx), so do not edit it by hand. The French translation itself lives in [`gen-strings-fr.mjs`](../../scripts/translations/gen-strings-fr.mjs).

Where French needs a different form of a line for some counts, the form is in a row of its own directly under the line, marked _(one form)_, _(few form)_ or _(many form)_. The app shows it in place of that line at the counts it is written for.

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Français |
| --- | --- |
| InstallerClean | InstallerClean |
| About | À propos |
| Files left alone | Fichiers laissés de côté |
| Unneeded files that are safe to delete | Fichiers inutiles que vous pouvez supprimer sans risque |
| The anonymous report | Le rapport anonyme |
| InstallerClean couldn't read the report. | InstallerClean n'a pas pu lire le rapport. |
| Third-party notices | Avis de tiers |

## Section headings

| English | Français |
| --- | --- |
| PATCHES | CORRECTIFS |
| PRODUCT DETAILS | DÉTAILS DU PRODUIT |
| BACKUP FOLDER | DOSSIER DE SAUVEGARDE |
| SAY THANKS | DIRE MERCI |

## Buttons and actions

| English | Français |
| --- | --- |
| _About | À pr_opos |
| Copy | Copier |
| Cut | Couper |
| Paste | Coller |
| Select all | Sélectionner tout |
| _Browse... | _Parcourir... |
| _Cancel | _Annuler |
| Carry on _without it | Continuer _sans attendre |
| Check for _updates | Rechercher des _mises à jour |
| _Close | _Fermer |
| _Close without tipping | _Fermer sans laisser de pourboire |
| _Delete permanently | _Supprimer définitivement |
| _Done | _Terminé |
| Details | Détails |
| _Leave a tip | Laisser un _pourboire |
| Leave a tip | Laisser un pourboire |
| _Leave a tip | Laisser un _pourboire |
| Leave a _star on GitHub | _Laisser une étoile sur GitHub |
| Apache 2.0 licence | Licence Apache 2.0 |
| _Move | _Déplacer |
| Path to folder if you move rather than delete. | Chemin du dossier si vous déplacez plutôt que supprimez. |
| _Re-scan | _Réanalyser |

## About window

| English | Français |
| --- | --- |
| Guide and FAQ | Guide et FAQ |
| What's new in this version | Nouveautés de cette version |
| Report a problem | Signaler un problème |
| Third-party notices | Avis de tiers |
| Check for updates automatically | Rechercher des mises à jour automatiquement |

## Field labels

| English | Français |
| --- | --- |
| Reason | Motif |
| Author | Auteur |
| Application | Application |
| Title | Titre |
| Subject | Objet |
| Keywords | Mots-clés |
| Signing certificate | Certificat de signature |
| File size | Taille du fichier |
| Comment | Commentaire |
| Product name | Nom du produit |
| File | Fichier |
| Size | Taille |
| Patches | Correctifs |
| (unknown) | (inconnu) |
| (no program) | (aucun programme) |
| (patches only) | (correctifs uniquement) |
| missing | manquant |

## Status and progress

| English | Français |
| --- | --- |
| Scanning... | Analyse... |
| Cancelling... | Annulation... |
| Starting scan... | Démarrage de l'analyse... |
| Asking Windows about installed software... | Interrogation de Windows sur les logiciels installés... |
| Scanning installer cache folder... | Analyse du dossier de cache d'installation... |
| Checking registry for additional packages... | Vérification du registre pour des paquets supplémentaires... |
| Matching files against installed programs... | Comparaison des fichiers avec les programmes installés... |
| {0} of {1} | {0} sur {1} |
| Checking remaining files... | Vérification des fichiers restants... |
| Waiting for drive {0} to respond... | En attente de la réponse du lecteur {0}... |
| Waiting for {0} to respond... | En attente de la réponse de {0}... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | En attente qu'InstallerClean finisse de remettre en place les fichiers d'une précédente opération Déplacer ou Supprimer... |
| Any file InstallerClean can't check without it will be left alone. | Tout fichier dont la vérification en dépend sera laissé de côté. |
| Scan complete ({0}) | Analyse terminée ({0}) |
| Found {0} {1} you can safely delete. | {0} {1} à supprimer sans risque. |
| Preparing destination folder... | Préparation du dossier de destination... |
| Moving unneeded files... | Déplacement des fichiers inutiles... |
| Deleting unneeded files... | Suppression des fichiers inutiles... |
| Waiting for Windows Installer to finish... | En attente de la fin de Windows Installer... |
| Waiting for Windows Installer to stop... | En attente de l'arrêt de Windows Installer... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer est encore en cours d'exécution sur ce PC. Il s'arrête généralement de lui-même en quelques minutes, et InstallerClean continue alors. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Si Windows Update installe des mises à jour, laissez-le terminer. Si la fenêtre d'installation d'un programme est ouverte, terminez l'installation ou fermez-la. |
| Or cancel, and try again later. | Ou annulez et réessayez plus tard. |
| Waiting so far: {0} | Temps d'attente écoulé : {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | En attente d'une installation qui n'est pas terminée. Si rien n'est en cours d'installation, annulez et redémarrez Windows. |
| Checking the remaining files again... | Nouvelle vérification des fichiers restants... |
| Move cancelled. {0} of {1} {2} processed. | Déplacement annulé après avoir traité {0} sur {1} {2}. |
| Delete cancelled. {0} of {1} {2} processed. | Suppression annulée après avoir traité {0} sur {1} {2}. |
| {0}. Details are in {1}. | {0}. Détails dans {1}. |
| {0}. The crash log could not be written. | {0}. Le crash.log n'a pas pu être écrit. |
| {0}. Details are in {1}. | {0}. Détails dans {1}. |
| {0}. The crash log could not be written. | {0}. Le crash.log n'a pas pu être écrit. |
| Access denied. Windows refused the scan. | Accès refusé. Windows a refusé l'analyse. |
| Scan stopped. | Analyse arrêtée. |
| Scan cancelled. | Analyse annulée. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | InstallerClean n'a pas pu lire ses paramètres enregistrés cette fois, donc votre dossier de sauvegarde et vos autres choix ne sont pas affichés. Fermez InstallerClean et rouvrez-le pour les retrouver. |
| Ready | Prêt |
| Scan failed ({0}). Details in {1}. | Échec de l'analyse ({0}). Détails dans {1}. |
| Scan failed ({0}). The crash log could not be written. | Échec de l'analyse ({0}). Le crash.log n'a pas pu être écrit. |

## Main screen text

| English | Français |
| --- | --- |
| Any unneeded files below are safe to delete. | Tous les fichiers inutiles ci-dessous sont supprimables sans risque. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Ils se trouvent dans {InstallerFolder}. InstallerClean interroge Windows sur chaque programme installé : un fichier est placé dans la liste de ceux que vous pouvez supprimer sans risque quand aucun programme ne le revendique ({0}), ou quand un correctif plus récent l'a remplacé et qu'aucun programme ne pourrait revenir à lui ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Déplacez-les vers un dossier de sauvegarde de votre choix, puis supprimez ce dossier dès que vous serez convaincu que vos programmes se mettent toujours à jour et se désinstallent normalement. Les remettre dans {InstallerFolder} restaure tout. Ou supprimez-les définitivement maintenant. |
| Nothing scanned yet. | Rien n'a encore été analysé. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Cliquez sur Réanalyser pour parcourir {InstallerFolder} à la recherche de fichiers d'installation dont aucun programme n'a plus besoin. |
| Nothing to show until the next scan. | Rien à afficher avant la prochaine analyse. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | L'analyse qui suit Déplacer ou Supprimer ne s'est pas terminée, il n'y a donc aucune liste à afficher. Cliquez sur Réanalyser pour analyser de nouveau {InstallerFolder}. |
| What stopped it is recorded in {0}. | Ce qui l'a interrompue est consigné dans {0}. |
| These files can't be cleaned up right now. | Ces fichiers ne peuvent pas être nettoyés pour le moment. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Quelque chose utilise Windows Installer en ce moment, par exemple Windows Update ou un programme en cours d'installation ou de désinstallation. Déplacer et Supprimer sont en pause pendant ce temps, donc InstallerClean ne touchera pas à {InstallerFolder} tant que ce n'est pas terminé. Ensuite, cliquez sur Réanalyser et ils reviennent. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer est occupé, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si Windows refuse toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean n'a pas pu vérifier si Windows Installer est occupé, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. S'il ne peut toujours pas vérifier, ce n'est pas une machine qu'InstallerClean peut nettoyer. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean n'a pas pu vérifier si Windows Installer est occupé, car Windows a renvoyé une erreur : {0} (erreur {1}). Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. S'il ne peut toujours pas vérifier, ce n'est pas une machine qu'InstallerClean peut nettoyer. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer est toujours en cours d'exécution, comme c'est le cas pendant quelques minutes après l'installation, la mise à jour ou la désinstallation d'un programme, et tant que la fenêtre d'un programme d'installation reste ouverte. Tant qu'il ne s'est pas arrêté, InstallerClean ne déplacera ni ne supprimera rien. Fermez tout programme d'installation ouvert, attendez quelques minutes, puis cliquez sur Réanalyser. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Une précédente installation Windows Installer n'est pas terminée, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows. Une installation en attente d'un redémarrage reprend après celui-ci, et la prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows a une modification de {InstallerFolder} en attente du prochain redémarrage, donc Déplacer et Supprimer sont en pause. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows a une modification de fichiers en attente du prochain redémarrage, et InstallerClean ne peut pas savoir quels fichiers elle concerne, il ne peut donc pas exclure qu'ils soient dans {InstallerFolder}. Déplacer et Supprimer sont en pause. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean n'a pas pu lire l'un des paramètres Windows qu'il vérifie avant de toucher à {InstallerFolder}, il ne peut donc pas savoir si Windows Installer est occupé ou a du travail en attente d'un redémarrage. Déplacer et Supprimer sont en pause. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si le paramètre reste illisible, ce n'est pas une machine qu'InstallerClean peut nettoyer. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer a quelque chose d'inachevé, donc Déplacer et Supprimer sont en pause et InstallerClean ne touchera pas à {InstallerFolder}. Une fois que c'est réglé, cliquez sur Réanalyser et ils reviennent. |
| Select a file to view details. | Sélectionnez un fichier pour voir les détails. |
| Select a product to view details. | Sélectionnez un produit pour voir les détails. |
| No metadata available. | Aucune métadonnée disponible. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it either. The README has the steps that will. They should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Ce fichier d'installation est manquant. Il ne cause aucun problème pour l'instant, et n'en causera pas avant le jour où vous essaierez de mettre à jour ou de désinstaller le programme auquel il appartient. Cette étape peut alors échouer, parce que Windows cherche ce fichier et qu'il n'est pas là.<br><br>Pour le remettre, il vous faut l'installateur de la version que vous avez déjà, auprès de l'éditeur du programme. Une version plus récente ne fera pas l'affaire : elle devrait d'abord retirer celle que vous avez, et c'est justement l'étape qui a besoin de ce fichier. Désinstaller d'abord ne marchera pas non plus, pour la même raison. Ouvrir l'installateur de la manière habituelle n'y suffira pas non plus. Le README décrit les étapes qui y parviennent. Elles devraient remettre le fichier et laisser vos réglages intacts, mais Microsoft ne le garantit pas. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | Le README [explique ce dossier], et comment récupérer un fichier, avec les propres mots de Microsoft. |
| (none) | (aucun) |

## Reasons a file is unneeded

| English | Français |
| --- | --- |
| Orphaned | Orphelin |
| Superseded | Remplacé |
| Obsoleted | Obsolète |

## Completion screen

| English | Français |
| --- | --- |
| All clean | Tout est propre |
| Nothing to clean up in {InstallerFolder} | Rien à nettoyer dans {InstallerFolder} |
| Scanned {0} {1} in {2} | Analyse de {0} {1} en {2} |
| No files can be deleted | Aucun fichier ne peut être supprimé |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Un fichier ({2}) a été laissé de côté parce que Windows indique qu'il a changé après le début de l'analyse. Si quelque chose était en cours d'installation ou de mise à jour, relancez une analyse une fois que c'est terminé. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {0} {1} ({2}) ont été laissés de côté parce que Windows indique qu'ils ont changé après le début de l'analyse. Si quelque chose était en cours d'installation ou de mise à jour, relancez une analyse une fois que c'est terminé. |
| Delete that folder when you're satisfied all is well. | Supprimez ce dossier dès que vous serez convaincu que tout va bien. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Supprimez ce dossier dès que vous serez convaincu que tout va bien. Vous ne récupérerez l'espace qu'à ce moment-là. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Vous pouvez supprimer la copie en trop d'un fichier d'installation qu'InstallerClean a laissée dans votre dossier de sauvegarde : {0}<br>Le fichier lui-même n'a pas été déplacé et se trouve toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer la copie. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Vous pouvez supprimer les copies en trop de fichiers d'installation qu'InstallerClean a laissées dans votre dossier de sauvegarde : {0}<br>Les fichiers eux-mêmes n'ont pas été déplacés et se trouvent toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer les copies. |
| {0} freed | {0} libérés |
| {0} moved | {0} déplacés |
| Nothing was moved | Rien n'a été déplacé |
| Nothing was deleted | Rien n'a été supprimé |
| {0} file could not be moved. | {0} fichier n'a pas pu être déplacé. |
| {0} files could not be moved. | {0} fichiers n'ont pas pu être déplacés. |
| {0} file could not be deleted. | {0} fichier n'a pas pu être supprimé. |
| {0} files could not be deleted. | {0} fichiers n'ont pas pu être supprimés. |
| {0} {1} moved to: {2} | Déplacé {0} {1} vers : {2} |
| {0} {1} moved to: {2} | Déplacé {0} {1} vers : {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} fichier laissé de côté. L'analyse l'a placé dans la liste des fichiers que vous pouvez supprimer sans risque, mais la vérification finale avant le déplacement ou la suppression n'a pas pu le confirmer. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} fichiers laissés de côté. L'analyse les a placés dans la liste des fichiers que vous pouvez supprimer sans risque, mais la vérification finale avant le déplacement ou la suppression n'a pas pu le confirmer. |
| Moved {0} of {1} {2} to {3} before you cancelled. | Déplacé {0} sur {1} {2} vers {3} avant votre annulation. |
| Permanently deleted {0} of {1} {2} before you cancelled. | Supprimé définitivement {0} sur {1} {2} avant votre annulation. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | C'est simple à annuler. Redéplacez-les dans {InstallerFolder} et tout redeviendra comme avant. |
| {0} {1} permanently deleted | {0} {1} supprimé définitivement |
| {0} {1} permanently deleted | {0} {1} supprimés définitivement |
| Any tip is much appreciated | Tout pourboire est très apprécié |
| Send _anonymous report | Envoyer un rapport _anonyme |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Ceci est un rapport complémentaire au premier rapport de ce PC. Lors de cette première exécution, certains fichiers ont dû être laissés de côté parce que Windows Installer était peut-être occupé ou avait des opérations en attente d'un redémarrage. Ce rapport montre comment s'est passée l'exécution d'aujourd'hui, pour que je puisse voir si ces fichiers ont pu être nettoyés cette fois. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Le rapport ajoute votre résultat à [ce graphique] sur GitHub, qui montre combien d'espace les gens libèrent avec InstallerClean. Il contient aussi ces détails techniques, qui m'aident à repérer d'éventuels bugs : |
| How much space was freed, and how many files were moved or deleted | La quantité d'espace libérée et le nombre de fichiers déplacés ou supprimés |
| How long the scan took, and how long a Move or Delete took and whether it finished | La durée de l'analyse, ainsi que celle d'une opération Déplacer ou Supprimer et si elle est allée jusqu'au bout |
| How many files were left alone, and why | Le nombre de fichiers laissés de côté, et pourquoi |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Quel Windows vous avez et la langue sur laquelle il est réglé, et quelle version d'InstallerClean vous avez exécutée |
| Anything that went wrong | Tout ce qui a échoué |
| How many files your first run left alone, and why (only in a rare follow-up report) | Le nombre de fichiers laissés de côté lors de votre première exécution, et pourquoi (uniquement dans un rare rapport complémentaire) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Un code aléatoire créé pour ce rapport, afin qu'il ne soit compté qu'une fois s'il est envoyé plusieurs fois |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | À part ce code, chacun de ces éléments est un nombre ou un libellé. Rien dans le rapport ne désigne ni vous, ni votre PC, ni vos fichiers, ni vos programmes, et je ne vois jamais votre adresse IP. |
| See exactly what's sent | Voir exactement ce qui est envoyé |

## Summaries and counts

| English | Français |
| --- | --- |
| {0} file left alone | {0} fichier laissé de côté |
| {0} files left alone | {0} fichiers laissés de côté |
| {0} unneeded file to clean up | {0} fichier inutile à nettoyer |
| {0} unneeded files to clean up | {0} fichiers inutiles à nettoyer |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows a un enregistrement pour {0} fichier qui n'est pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ce programme peut échouer. Ouvrez Détails pour savoir quoi faire. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows a des enregistrements pour {0} fichiers qui ne sont pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ces programmes peut échouer. Ouvrez Détails pour savoir quoi faire. |
| {0} other program | {0} autre programme |
| {0} other programs | {0} autres programmes |
| {0} file with no program named in the records | {0} fichier sans programme nommé dans les enregistrements |
| {0} files with no program named in the records | {0} fichiers sans programme nommé dans les enregistrements |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean a cessé d'attendre le lecteur {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans ce lecteur. Cliquez sur Réanalyser dès qu'il répond de nouveau normalement. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean a cessé d'attendre {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans cet emplacement. Cliquez sur Réanalyser dès que l'accès redevient normal. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean a cessé d'attendre plusieurs lecteurs ou partages ({0}), il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans eux. Cliquez sur Réanalyser dès qu'ils répondent de nouveau normalement. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Windows Installer était occupé au début de l'analyse, par exemple par Windows Update ou un programme en cours d'installation ou de désinstallation, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Cliquez sur Réanalyser une fois que c'est terminé. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Une précédente installation Windows Installer n'était pas terminée au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette installation n'est pas terminée. Redémarrez Windows. Une installation en attente d'un redémarrage reprend après celui-ci, et la prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Windows avait une modification de {InstallerFolder} en attente du prochain redémarrage au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Windows avait une modification de fichiers en attente du prochain redémarrage au début de l'analyse, et InstallerClean ne pouvait pas savoir quels fichiers elle concerne, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean n'a pas pu lire un paramètre Windows qu'il vérifie, il n'a donc pas pu savoir si Windows Installer était occupé ou avait du travail en attente d'un redémarrage au début de l'analyse. Il a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse. Windows a renvoyé une erreur : {0} (erreur {1}). InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows. La prochaine fois que vous lancerez InstallerClean, il vérifiera de nouveau. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Windows Installer avait quelque chose d'inachevé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que ce n'est pas terminé. Cliquez sur Réanalyser une fois que c'est terminé. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | L'horloge de ce PC a reculé ou pris du retard pendant l'analyse, donc InstallerClean a laissé de côté les fichiers dont il ne pouvait pas savoir s'ils venaient d'être ajoutés ou modifiés. Cliquez sur Réanalyser. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Un fichier ({0}) se trouve dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer l'a laissé là.<br><br>Il doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean n'a pas pu le remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez le remettre en place vous-même. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there.<br><br>They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} fichiers ({0}) se trouvent dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer les a laissés là.<br><br>Ils doivent se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais ils sont maintenant dans {1}. InstallerClean n'a pas pu les remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean n'a pas pu finir de parcourir son propre dossier, {0}, à la recherche de fichiers qu'une précédente opération Déplacer ou Supprimer y a laissés, donc certains sont peut-être encore dans le mauvais dossier. Les fichiers .msi ou .msp qui s'y trouvent doivent être dans {InstallerFolder}, avec les autres fichiers laissés de côté. InstallerClean réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même. |
| {0} of {1} {2} | {0} sur {1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} à nettoyer ({2}) |
| {0} file left alone ({1}) | {0} fichier laissé de côté ({1}) |
| {0} files left alone ({1}) | {0} fichiers laissés de côté ({1}) |
| {0} missing | {0} manquant |
| {0} missing | {0} manquants |

## Confirmation dialogs

| English | Français |
| --- | --- |
| Move {0} {1} ({2})? | Déplacer {0} {1} ({2}) ? |
| This file will be moved to: | Ce fichier sera déplacé vers : |
| These files will be moved to: | Ces fichiers seront déplacés vers : |
| Delete {0} {1} ({2})? | Supprimer {0} {1} ({2}) ? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Ce fichier sera supprimé définitivement. C'est sans risque, mais si vous voulez une sauvegarde, utilisez plutôt Déplacer. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Ces fichiers seront supprimés définitivement. C'est sans risque, mais si vous voulez une sauvegarde, utilisez plutôt Déplacer. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Ce dossier est sur le même lecteur, l'espace ne reviendra donc pas tant que vous ne l'aurez pas supprimé. Choisissez plutôt un dossier sur un autre lecteur si vous voulez l'espace tout de suite. |

## Error messages

| English | Français |
| --- | --- |
| This is also recorded in {0}. | Cela est également consigné dans {0}. |
| Access denied | Accès refusé |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows a refusé l'accès à InstallerClean, qui s'est donc arrêté. Rien n'a été supprimé.<br><br>InstallerClean s'exécutait déjà en tant qu'administrateur, le relancer ainsi n'y changera rien. Windows n'en dit pas plus sur ce qui a refusé l'accès, il n'y a donc rien de précis à essayer. |
| InstallerClean stopped | InstallerClean s'est arrêté |
| Scan failed | Échec de l'analyse |
| Nothing has been removed. | Rien n'a été supprimé. |
| No file has been listed as safe to delete and nothing has been removed. | Aucun fichier n'a été placé dans la liste de ceux que vous pouvez supprimer sans risque et rien n'a été retiré. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Certains des enregistrements de Windows Installer sur ce PC n'ont pas pu être lus, InstallerClean ne peut donc pas savoir quels fichiers de {InstallerFolder} sont encore nécessaires, et s'est arrêté. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer a refusé de laisser InstallerClean lister ce qui est installé. InstallerClean s'exécutait déjà en tant qu'administrateur, le relancer en tant qu'administrateur n'y changera rien. Sans cette liste, il n'y a aucun moyen sûr de savoir quels fichiers en cache servent encore, donc InstallerClean s'est arrêté. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer n'a pas pu fournir à InstallerClean une liste lisible des programmes installés : il a lu {1} {2}, puis une entrée est revenue illisible (code d'erreur {0}). Plutôt que de travailler sur une liste lue en partie, InstallerClean s'est arrêté. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer n'a jamais signalé la fin de la liste des programmes installés : InstallerClean a lu {2} {3}, puis a renoncé après {0} entrées (dernier code d'erreur {1}). Une liste sans fin n'est pas fiable, donc InstallerClean s'est arrêté. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer n'a jamais signalé la fin de la liste des correctifs d'un programme : InstallerClean a lu {2} {3}, puis a renoncé après {0} entrées (dernier code d'erreur {1}). Une liste sans fin n'est pas fiable, donc InstallerClean s'est arrêté. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean n'a pas pu faire correspondre les enregistrements de Windows Installer avec le contenu de {InstallerFolder}. Presque rien de ce que désignent les enregistrements ne s'y trouve réellement, et presque rien de ce qui s'y trouve n'est nommé par un enregistrement, donc aucun fichier n'a pu être montré comme inutile. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean n'a pas pu faire correspondre les enregistrements de Windows Installer avec le contenu de {InstallerFolder}. Le dossier contient des fichiers, mais pas un seul enregistrement ne désigne quoi que ce soit dedans, donc aucun fichier n'a pu être montré comme inutile. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean ne peut pas analyser {InstallerFolder} sur ce PC. Windows indique que ce dossier se trouve à {0}, et InstallerClean n'analyse un dossier Installer que si Windows l'indique à son propre chemin. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows indique que {InstallerFolder} n'existe pas sur ce PC, donc InstallerClean s'est arrêté. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows a signalé une erreur quand InstallerClean a essayé de lister les fichiers de {InstallerFolder}, donc il n'a pas pu en obtenir la liste complète et s'est arrêté. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean n'a pas pu lire assez des enregistrements de Windows Installer pour savoir avec certitude ce qui sert encore : la liste des programmes installés est revenue incomplète, et lire ces mêmes enregistrements directement dans le registre a également donné des erreurs. Un fichier pourrait sembler orphelin uniquement parce que l'enregistrement qui le nomme faisait partie des illisibles, donc InstallerClean s'est arrêté. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean n'a pas pu obtenir de Windows qu'il résolve le vrai chemin de {InstallerFolder}, donc aucun fichier n'a pu être montré comme s'y trouvant et aucun n'a été placé dans la liste de ceux que vous pouvez supprimer sans risque. Cette analyse n'a rien trouvé parce que cette vérification a échoué, pas parce que le dossier est propre. |
| Invalid destination | Destination invalide |
| Move stopped | Déplacement arrêté |
| Delete stopped | Suppression arrêtée |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean s'est arrêté parce que les enregistrements de Windows Installer n'arrêtaient pas de changer pendant qu'il vérifiait les fichiers, ce qui se produit pendant l'installation ou la mise à jour de programmes. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean s'est arrêté parce que Windows ne l'a pas autorisé à surveiller les clés de registre où Windows Installer conserve ses enregistrements, il ne peut donc pas savoir s'ils changent pendant qu'il travaille. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean n'a pas pu créer un dossier dont il a besoin dans {InstallerFolder} (erreur Windows {0}), il n'a donc rien déplacé ni supprimé. Réessayez. Si cela se reproduit, prévenez-moi, s'il vous plaît, via Signaler un problème dans À propos, en indiquant le numéro de l'erreur. |
| Couldn't use that backup folder | Impossible d'utiliser ce dossier de sauvegarde |
| Move failed | Échec du déplacement |
| Delete failed | Échec de la suppression |
| Setting not saved | Paramètre non enregistré |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | La modification n'a pas pu être enregistrée. Au prochain démarrage, InstallerClean reviendra au paramètre précédent. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | La langue n'a pas été changée, car InstallerClean n'a pas pu enregistrer le paramètre. |
| The destination cannot be inside the Windows Installer folder. | La destination ne peut pas se trouver dans le dossier Windows Installer. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | La destination {0} se résout sous un dossier système de Windows. Choisissez un chemin en dehors de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% et %ProgramData%. |
| Not enough space | Espace insuffisant |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | Il n'y a pas assez de place dans {0}<br><br>Nécessaire : {1}<br>Disponible : {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | Vous n'avez pas l'autorisation d'écrire dans {0}.<br>Essayez un dossier dans votre profil utilisateur ou sur un lecteur qui vous appartient. |
| The path {0} is too long for Windows. Pick a shorter path. | Le chemin {0} est trop long pour Windows. Choisissez un chemin plus court. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | Le dossier {0} n'existe pas et n'a pas pu être créé. Vérifiez la lettre de lecteur ou le chemin réseau. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows ne peut pas écrire dans {0}.<br>Détails dans {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows ne peut pas écrire dans {0}. Le crash.log n'a pas pu être écrit. |
| Cannot write to {0}.<br>Details in {1}. | Impossible d'écrire dans {0}.<br>Détails dans {1}. |
| Cannot write to {0}. The crash log could not be written. | Impossible d'écrire dans {0}. Le crash.log n'a pas pu être écrit. |
| File no longer exists. | Le fichier n'existe plus. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean n'a pas pu déplacer ce fichier, parce que Windows ne l'a pas laissé retirer sa propre copie précédente du dossier de sauvegarde. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean n'a pas pu déplacer ces fichiers, parce que Windows ne l'a pas laissé retirer ses propres copies précédentes du dossier de sauvegarde. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Ce fichier est stocké d'une façon particulière à laquelle InstallerClean ne touche pas, il a donc été laissé de côté. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Ces fichiers sont stockés d'une façon particulière à laquelle InstallerClean ne touche pas, ils ont donc été laissés de côté. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Ce fichier ne se trouve pas directement dans le dossier Windows Installer, il a donc été laissé de côté. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Ces fichiers ne se trouvent pas directement dans le dossier Windows Installer, ils ont donc été laissés de côté. |
| Windows refused InstallerClean access, so this file was left in place. | Windows a refusé l'accès à InstallerClean, ce fichier a donc été laissé en place. |
| Windows refused InstallerClean access, so these files were left in place. | Windows a refusé l'accès à InstallerClean, ces fichiers ont donc été laissés en place. |
| Another program is using this file, so it was left in place. Try again later. | Un autre programme utilise ce fichier, il a donc été laissé en place. Réessayez plus tard. |
| Another program is using these files, so they were left in place. Try again later. | Un autre programme utilise ces fichiers, ils ont donc été laissés en place. Réessayez plus tard. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Ce fichier n'a pas cessé de changer pendant qu'InstallerClean travaillait dessus, il a donc été laissé en place. Réessayez plus tard. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Ces fichiers n'ont pas cessé de changer pendant qu'InstallerClean travaillait dessus, ils ont donc été laissés en place. Réessayez plus tard. |
| Reading or writing this file failed, so it was left in place. | La lecture ou l'écriture de ce fichier a échoué, il a donc été laissé en place. |
| Reading or writing these files failed, so they were left in place. | La lecture ou l'écriture de ces fichiers a échoué, ils ont donc été laissés en place. |
| Something unexpected went wrong with this file, so it was left in place. | Un problème inattendu est survenu avec ce fichier, il a donc été laissé en place. |
| Something unexpected went wrong with these files, so they were left in place. | Un problème inattendu est survenu avec ces fichiers, ils ont donc été laissés en place. |
| One file - {0} - has ended up in the wrong folder. At the last moment InstallerClean saw it had to leave it alone, but Windows wouldn't let it put the file back.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean will try to move it back the next time it scans, or you can move it back yourself. | Un fichier ({0}) s'est retrouvé dans le mauvais dossier. Au dernier moment, InstallerClean a vu qu'il devait le laisser de côté, mais Windows ne l'a pas laissé remettre le fichier en place.<br><br>Il doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean essaiera de le remettre en place à la prochaine analyse, ou vous pouvez le remettre en place vous-même. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Refus de déplacer des fichiers dans le dossier Windows Installer (destination : {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | Le dossier de sauvegarde doit être un chemin complet vers un dossier, commençant par une lettre de lecteur ou un partage réseau (par exemple D:\Backup, ou \\serveur\backup). InstallerClean ne peut pas utiliser celui-ci : {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean n'a plus pu confirmer le dossier de sauvegarde, il s'est donc arrêté. Vérifiez {0}, puis Réanalyser et réessayez. |
| Cannot write to {0}. | Impossible d'écrire dans {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Vous pouvez enregistrer des fichiers dans {0}, mais pas les rouvrir, donc InstallerClean n'y déplacera pas de fichiers. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} mène à {1} par un lien, et Windows ne laisse pas InstallerClean utiliser ce type de lien pour le moment. Choisissez plutôt {1} comme dossier de sauvegarde. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} passe par un lien, et Windows ne laisse pas InstallerClean utiliser ce type de lien pour le moment. Fermez InstallerClean, rouvrez-le et choisissez de nouveau le dossier, ou choisissez un dossier qui n'est pas derrière un lien. |
| A file called '{0}' is already in the backup folder. | Un fichier nommé « {0} » est déjà dans le dossier de sauvegarde. |

## Update check

| English | Français |
| --- | --- |
| Check for updates | Rechercher des mises à jour |
| Checking... | Vérification... |
| Up to date. | À jour. |
| InstallerClean {0} is available. You have {1}. | InstallerClean {0} est disponible. Vous avez la version {1}. |
| It's strongly recommended to use the latest version. | Il est vivement recommandé d'utiliser la dernière version. |
| Download it from GitHub | Le télécharger sur GitHub |
| Download .NET Framework 4.8 from Microsoft | Télécharger .NET Framework 4.8 sur le site de Microsoft |
| Update now | Mettre à jour |
| InstallerClean will close, update, then open and scan again. | InstallerClean va se fermer, se mettre à jour, puis se rouvrir et réanalyser. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Cette copie a été installée par Scoop. Pour la mettre à jour, fermez InstallerClean et exécutez : |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Cette copie a été installée par Scoop pour tous les utilisateurs. Pour la mettre à jour, fermez InstallerClean, ouvrez un terminal en tant qu'administrateur et exécutez : |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Cette version nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis ouvrez InstallerClean pour effectuer la mise à jour. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} ne peut pas être installé automatiquement. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean ne peut pas savoir s'il a été installé par son programme d'installation, il ne peut donc pas se mettre à jour. |
| Copied | Copié |
| Couldn't copy it. Select the command and copy it yourself. | Impossible de la copier. Sélectionnez la commande et copiez-la vous-même. |
| _Continue without updating | _Continuer sans mettre à jour |
| Downloading InstallerClean {0}... | Téléchargement d'InstallerClean {0}... |
| Checking the download... | Vérification du téléchargement... |
| The update couldn't be downloaded. | La mise à jour n'a pas pu être téléchargée. |
| The update couldn't be installed. | La mise à jour n'a pas pu être installée. |
| What's new | Nouveautés |
| Couldn't reach GitHub. Check your internet connection and try again. | Impossible de joindre GitHub. Vérifiez votre connexion internet et réessayez. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | La vérification des mises à jour a reçu une erreur au lieu de la page des versions de GitHub. Réessayez plus tard, ou ouvrez [la page des versions] dans votre navigateur. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | La vérification des mises à jour n'a pas pu déterminer, d'après la réponse de GitHub, quelle est la version la plus récente. Réessayez plus tard, ou ouvrez [la page des versions] dans votre navigateur. |
| The check timed out. Your connection to GitHub may be slow; try again. | La vérification a expiré. Votre connexion à GitHub est peut-être lente ; réessayez. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | La vérification a échoué pour une raison inconnue. Les détails sont dans {0} si vous devez le signaler. |
| The check failed for an unknown reason. The crash log could not be written. | La vérification a échoué pour une raison inconnue. Le crash.log n'a pas pu être écrit. |

## Opening links in your browser

| English | Français |
| --- | --- |
| Couldn't open your browser | Impossible d'ouvrir votre navigateur |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | Le lien est dans le presse-papiers, vous pouvez donc le coller vous-même :<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean n'a pas pu copier le lien dans le presse-papiers non plus, le voici :<br><br>{0} |

## Startup and crashes

| English | Français |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Il est déjà en cours d'exécution. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Une erreur inattendue s'est produite et InstallerClean doit se fermer.<br><br>{0}<br><br>Détails écrits dans :<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Une erreur inattendue s'est produite et InstallerClean doit se fermer.<br><br>{0}<br><br>Le crash.log n'a pas pu être écrit. |
| Startup error | Erreur de démarrage |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean ne démarrera pas car un fichier nommé {0} se trouve à côté du programme, et InstallerClean n'en fournit aucun. Supprimez ce fichier, puis rouvrez InstallerClean.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean nécessite Windows 10 version 1607 ou ultérieure, ou Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis rouvrez InstallerClean. |
| Failed to start ({0}). Details written to:<br>{1} | Échec du démarrage ({0}). Détails écrits dans :<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Échec du démarrage ({0}). Le crash.log n'a pas pu être écrit. |
| Administrator rights needed | Droits d'administrateur requis |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean a besoin des droits d'administrateur pour voir tous les programmes installés sur ce PC, et il ne s'exécute pas en tant qu'administrateur, il ne lancera donc pas d'analyse. Rien n'a été modifié.<br><br>Relancez InstallerClean en tant qu'administrateur. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log recueille les exceptions non gérées d'InstallerClean.<br># Avec des privilèges élevés, les messages d'exception du framework<br># peuvent contenir des chemins de fichiers de la session en cours (y<br># compris des profils d'autres utilisateurs énumérés par les requêtes<br># Windows Installer). Les messages d'échec réseau de la vérification<br># des mises à jour ou de l'envoi du journal de résultats peuvent<br># contenir l'URL de destination et l'adresse IP ou proxy résolue. Les<br># entrées sur des enregistrements Windows Installer illisibles peuvent<br># contenir un SID de compte Windows (S-1-5-21-...) et les codes<br># produit des logiciels installés.<br># Supprimez ces trois types d'informations avant de joindre ce fichier<br># à un rapport de bogue public.<br> |

## Tooltips (hover text)

| English | Français |
| --- | --- |
| Any tip is much appreciated | Tout pourboire est très apprécié |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Annulation demandée. InstallerClean attend que l'étape en cours atteigne un point d'arrêt. Cela peut prendre quelques secondes lors d'opérations d'E/S intensives ou d'un appel à la base de données MSI. |
| Close | Fermer |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Je devrais vraiment faire payer InstallerClean, car il m'a demandé énormément de travail, mais je veux qu'il reste gratuit pour aider le plus de monde possible. Votre don fait que cela en vaut la peine, et il est très apprécié. |
| A star helps other people find it | Une étoile aide les autres à découvrir InstallerClean |
| Minimise | Réduire |
| Move the unneeded files to the backup folder | Déplace les fichiers inutiles vers le dossier de sauvegarde |
| Move the unneeded files to a backup folder. You'll choose it next. | Déplace les fichiers inutiles vers un dossier de sauvegarde. Vous le choisirez juste après. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Déplace les fichiers inutiles vers le dossier de sauvegarde. Il est sur le même disque, vous ne récupérerez donc l'espace qu'après avoir supprimé ce dossier. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Supprime définitivement les fichiers inutiles. Utilisez plutôt Déplacer si vous voulez pouvoir vous convaincre que tout va bien. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Nom du titulaire du certificat Authenticode incorporé. Chaîne non vérifiée. |
| Change language. The program will restart. | Changer la langue. Le programme redémarrera. |

## Screen reader labels

| English | Français |
| --- | --- |
| Leave a tip | Laisser un pourboire |
| Leave a tip | Laisser un pourboire |
| Leave a tip | Laisser un pourboire |
| Cancel operation | Annuler l'opération |
| Cancel scan | Annuler l'analyse |
| Cancel startup scan | Annuler l'analyse de démarrage |
| Carry on without it, drive {0} | Continuer sans attendre, lecteur {0} |
| Carry on without it, {0} | Continuer sans attendre, {0} |
| Close | Fermer |
| Close window | Fermer la fenêtre |
| Close result and return to main window | Fermer le résultat et revenir à la fenêtre principale |
| Leave a star on github | Laisser une étoile sur github |
| Minimise | Réduire |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Supprimer définitivement retire les fichiers inutiles. Annuler ferme sans rien supprimer. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | Déplacer place les fichiers inutiles dans le dossier de destination choisi. Annuler les laisse où ils sont. |
| Say thanks | Dire merci |
| Check for updates | Rechercher des mises à jour |
| Checks github's releases page for a newer version. | Vérifie sur la page des versions de github s'il existe une version plus récente. |
| Opens the readme on github in your browser. | Ouvre le readme sur github dans votre navigateur. |
| Opens this version's release page on github in your browser. | Ouvre la page de cette version sur github dans votre navigateur. |
| Opens the issue tracker on github.com in your browser. | Ouvre le suivi des problèmes (Issues) sur github.com dans votre navigateur. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Affiche les licences des polices, des icônes et du code inclus dans InstallerClean. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Si la case est cochée, InstallerClean recherche une version plus récente sur github à son lancement. |
| Download it from github | Le télécharger sur github |
| Opens InstallerClean's releases on github in your browser, newest first. | Ouvre les versions d'InstallerClean sur github dans votre navigateur, de la plus récente à la plus ancienne. |
| Download .NET Framework 4.8 from Microsoft | Télécharger .NET Framework 4.8 sur le site de Microsoft |
| Copy the command | Copier la commande |
| Scoop's update command | Commande de mise à jour de Scoop |
| Opens the licence file on github.com in your browser. | Ouvre le fichier de licence sur github.com dans votre navigateur. |
| Backup folder | Dossier de sauvegarde |
| Patches | Correctifs |
| Product details | Détails du produit |
| Backup folder | Dossier de sauvegarde |
| Operation progress | Progression de l'opération |
| Scan {InstallerFolder} again | Analyser à nouveau {InstallerFolder} |
| Scanning progress | Progression de l'analyse |
| Startup scan progress | Progression de l'analyse de démarrage |
| Details, unneeded files | Détails, fichiers inutiles |
| Available for cleanup. | Disponibles pour le nettoyage. |
| Details, files left alone | Détails, fichiers laissés de côté |
| Read-only inventory. | Inventaire en lecture seule. |
| Sorted by {0}, ascending | Trié par {0}, ordre croissant |
| Sorted by {0}, descending | Trié par {0}, ordre décroissant |
| Scan results | Résultats de l'analyse |
| Result details | Détails du résultat |
| File details | Détails du fichier |
| Product details | Détails du produit |
| Dialog text | Texte de la boîte de dialogue |
| Waiting for a drive or share | En attente d'un lecteur ou d'un partage |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | Fichiers qui n'ont pas pu être traités |
| Explains this folder, and how to recover a file, in the README | Explique ce dossier, et comment récupérer un fichier, dans le README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Appuyez sur Alt+{1} pour continuer sans attendre. {2} |
| What the report holds | Ce que contient le rapport |
| What the report holds | Ce que contient le rapport |
| Change language | Changer la langue |
| The program will restart. | Le programme redémarrera. |

## File picker

| English | Français |
| --- | --- |
| Choose destination folder for moved files | Choisissez le dossier de destination des fichiers déplacés |

## Version

| English | Français |
| --- | --- |
| Version {0} | Version {0} |

## Word forms (singular and plural)

| English | Français |
| --- | --- |
| file | fichier |
| files | fichiers |
| error | erreur |
| errors | erreurs |
| package | paquet |
| packages | paquets |
| product | produit |
| products | produits |
| patch | correctif |
| patches | correctifs |

## Sizes and times

| English | Français |
| --- | --- |
| ,  | ,  |
|  and  |  et  |
| drive {0} | lecteur {0} |
| .  | .  |
| {0} TB | {0} To |
| {0} GB | {0} Go |
| {0} MB | {0} Mo |
| {0} KB | {0} Ko |
| {0} B | {0} o |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | moins d'une seconde |
| {0:F1} seconds | {0:F1} secondes |

## Command-line tool (installerclean-cli)

| English | Français |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | Impossible d'utiliser {0} comme dossier de sauvegarde : il mène à {1} par un lien que Windows ne laisse pas InstallerClean utiliser pour le moment. Utilisez plutôt {1}. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | Impossible d'utiliser {0} comme dossier de sauvegarde : il passe par un lien que Windows ne laisse pas InstallerClean utiliser pour le moment. Relancez InstallerClean ou utilisez un dossier qui n'est pas derrière un lien. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis exécutez à nouveau InstallerClean. |
| Error: unknown argument '{0}' | Erreur : argument inconnu '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Erreur : argument supplémentaire inattendu « {0} ». Si votre dossier de destination contient un espace, mettez le chemin entier entre guillemets : /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Erreur : argument supplémentaire inattendu '{0}'. /s et /d n'acceptent aucun autre argument, et un seul indicateur peut être utilisé par exécution. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Erreur : argument supplémentaire inattendu « {0} ». /putback n'accepte aucun autre argument. |
| Cancelling... | Annulation... |
| Cancelled. | Annulé. |
| Error: unexpected failure ({0}). Details written to {1}. | Erreur : échec inattendu ({0}). Détails écrits dans {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Erreur : échec inattendu ({0}). Le journal de plantage n'a pas pu être écrit. |
| Scanning {InstallerFolder}... | Analyse de {InstallerFolder}... |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Remis dans {InstallerFolder}, là où il doit se trouver : {0}. Une précédente opération Déplacer ou Supprimer l'avait laissé dans le mauvais dossier. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Remis dans {InstallerFolder}, là où ils doivent se trouver : {0}. Une précédente opération Déplacer ou Supprimer les avait laissés dans le mauvais dossier. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Un fichier ({0}) se trouve dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer l'a laissé là. Il doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean n'a pas pu le remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez le remettre en place vous-même. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} fichiers ({0}) se trouvent dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer les a laissés là. Ils doivent se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais ils sont maintenant dans {1}. InstallerClean n'a pas pu les remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même. |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Remis dans {InstallerFolder}, là où il doit se trouver : {0}. Une précédente opération Déplacer ou Supprimer l'avait laissé dans le mauvais dossier. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Remis dans {InstallerFolder}, là où ils doivent se trouver : {0}. Une précédente opération Déplacer ou Supprimer les avait laissés dans le mauvais dossier. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Un fichier ({0}) se trouve dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer l'a laissé là. Il doit se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais il est maintenant dans {1}. InstallerClean n'a pas pu le remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez le remettre en place vous-même. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} fichiers ({0}) se trouvent dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer les a laissés là. Ils doivent se trouver dans {InstallerFolder}, avec les autres fichiers laissés de côté, mais ils sont maintenant dans {1}. InstallerClean n'a pas pu les remettre en place cette fois et réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean n'a pas pu finir de parcourir son propre dossier, {0}, à la recherche de fichiers qu'une précédente opération Déplacer ou Supprimer y a laissés, donc certains sont peut-être encore dans le mauvais dossier. Les fichiers .msi ou .msp qui s'y trouvent doivent être dans {InstallerFolder}, avec les autres fichiers laissés de côté. InstallerClean réessaiera à la prochaine analyse, ou vous pouvez les remettre en place vous-même. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | En attente qu'une autre exécution d'InstallerClean finisse de remettre des fichiers dans {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Une autre exécution d'InstallerClean était encore en train de remettre des fichiers dans {InstallerFolder}, donc cette analyse a continué sans attendre qu'elle se termine. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Cette exécution n'a rien remis : une autre exécution d'InstallerClean était encore en train de remettre des fichiers dans {InstallerFolder} quand celle-ci a cessé de l'attendre. |
| Found {0} unneeded {1} to clean up ({2}). | {0} {1} inutiles à nettoyer ont été trouvés ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(one form)_ | {0} {1} inutile à nettoyer a été trouvé ({2}). |
| No unneeded files identified. | Aucun fichier inutile identifié. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows a un enregistrement pour {0} fichier qui n'est pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ce programme peut échouer. Pour remettre le fichier, il vous faut l'installateur de la version que vous avez déjà, auprès de l'éditeur du programme. Une version plus récente ne fera pas l'affaire : elle devrait d'abord retirer celle que vous avez, et c'est justement l'étape qui a besoin de ce fichier. Désinstaller d'abord ne marchera pas non plus, pour la même raison. Ouvrir l'installateur de la manière habituelle n'y suffira pas. Pour un installateur .msi, exécutez en tant qu'administrateur msiexec /fv "&lt;chemin de l'installateur&gt;" ; pour un .exe, lancez-le et choisissez Réparer s'il le propose. Cela devrait remettre le fichier et laisser vos réglages intacts, mais Microsoft ne le garantit pas. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows a des enregistrements pour {0} fichiers qui ne sont pas dans {InstallerFolder} : {1}. Cela ne pose aucun problème au quotidien, mais une mise à jour ou une désinstallation de ces programmes peut échouer. Pour remettre un fichier, il vous faut, auprès de l'éditeur du programme, l'installateur de la version que vous avez déjà de ce programme. Une version plus récente ne fera pas l'affaire : elle devrait d'abord retirer celle que vous avez, et c'est justement l'étape qui a besoin du fichier. Désinstaller d'abord ne marchera pas non plus, pour la même raison. Ouvrir l'installateur de la manière habituelle n'y suffira pas. Pour un installateur .msi, exécutez en tant qu'administrateur msiexec /fv "&lt;chemin de l'installateur&gt;" ; pour un .exe, lancez-le et choisissez Réparer s'il le propose. Cela devrait remettre le fichier et laisser vos réglages intacts, mais Microsoft ne le garantit pas. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean a cessé d'attendre le lecteur {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans ce lecteur. Dès qu'il répond de nouveau normalement, relancez la commande. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean a cessé d'attendre {0}, il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans cet emplacement. Dès que l'accès redevient normal, relancez la commande. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean a cessé d'attendre plusieurs lecteurs ou partages ({0}), il a donc laissé de côté tout fichier qu'il ne pouvait pas vérifier sans eux. Dès qu'ils répondent de nouveau normalement, relancez la commande. |
| Deleting {0} unneeded {1}... | Suppression de {0} {1} inutiles... |
| Deleting {0} unneeded {1}...<br>_(one form)_ | Suppression de {0} {1} inutile... |
| Permanently deleted {0} unneeded {1}. | {0} {1} inutiles ont été supprimés définitivement. |
| Permanently deleted {0} unneeded {1}.<br>_(one form)_ | {0} {1} inutile a été supprimé définitivement. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Erreur : aucune destination de déplacement spécifiée. Utilisez /m CHEMIN. (Une valeur par défaut définie dans l'interface est propre à chaque utilisateur et ne s'applique pas aux exécutions planifiées ou par compte de service.) |
| Error: destination cannot be inside the Windows Installer folder. | Erreur : la destination ne peut pas se trouver dans le dossier Windows Installer. |
| Error: destination must be a fully qualified path. Got: {0} | Erreur : la destination doit être un chemin entièrement qualifié. Reçu : {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Erreur : la destination {0} se résout sous un dossier système de Windows. Choisissez un chemin en dehors de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% et %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Erreur : espace insuffisant dans {0}. Déplacer ces fichiers nécessite {1} et {2} sont libres. Rien n'a été déplacé. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Erreur : quelque chose utilise Windows Installer en ce moment, par exemple Windows Update ou un programme en cours d'installation ou de désinstallation. /m et /d sont bloqués pendant ce temps. Réessayez une fois que c'est terminé. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Erreur : une précédente installation Windows Installer n'est pas terminée. /m et /d sont bloqués, donc InstallerClean ne touchera pas à {InstallerFolder}. Redémarrez Windows, puis relancez la commande. Une installation en attente d'un redémarrage reprend après celui-ci. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Erreur : Windows a une modification de {InstallerFolder} en attente du prochain redémarrage ({0}). /m et /d sont bloqués. Redémarrez Windows, puis réessayez. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Erreur : Windows a une modification de fichiers en attente du prochain redémarrage, et InstallerClean ne peut pas savoir quels fichiers elle concerne, il ne peut donc pas exclure qu'ils soient dans {InstallerFolder}. /m et /d sont bloqués. Redémarrez Windows, puis réessayez. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Erreur : InstallerClean n'a pas pu lire l'une des valeurs de registre qu'il vérifie avant de toucher à {InstallerFolder}, il ne peut donc pas savoir si Windows Installer est occupé ou a du travail en attente d'un redémarrage. /m et /d sont bloqués. Redémarrez Windows et réessayez. Si la lecture échoue toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Erreur : InstallerClean n'a pas pu vérifier si Windows Installer est occupé, il ne peut donc pas exclure une installation en cours. /m et /d sont bloqués. Redémarrez Windows et réessayez. Si la vérification échoue toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Erreur : InstallerClean n'a pas pu vérifier si Windows Installer est occupé, car Windows a renvoyé une erreur : {0} (erreur {1}), il ne peut donc pas exclure une installation en cours. /m et /d sont bloqués. Redémarrez Windows et réessayez. Si la vérification échoue toujours, ce n'est pas une machine qu'InstallerClean peut nettoyer. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Erreur : Windows Installer est toujours en cours d'exécution, comme c'est le cas pendant quelques minutes après l'installation, la mise à jour ou la désinstallation d'un programme, et tant que la fenêtre d'un programme d'installation reste ouverte. /m et /d sont bloqués tant qu'il ne s'est pas arrêté. Réessayez dans quelques minutes. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Erreur : Windows Installer a quelque chose d'inachevé, donc /m et /d sont bloqués et InstallerClean ne touchera pas à {InstallerFolder}. Réessayez une fois que c'est réglé. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | En attente de la fin de Windows Installer. InstallerClean continuera de lui-même dès que ce sera fait. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | En attente de l'arrêt de Windows Installer. Il s'arrête généralement de lui-même en quelques minutes, et InstallerClean continue alors. Si Windows Update installe des mises à jour, laissez-le terminer. Si la fenêtre d'installation d'un programme est ouverte, terminez l'installation ou fermez-la. Ou appuyez sur Ctrl+C pour annuler et réessayez plus tard. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | En attente d'une installation qui n'est pas terminée. Si rien n'est en cours d'installation, appuyez sur Ctrl+C et redémarrez Windows. |
| Checking the remaining files again. | Nouvelle vérification des fichiers restants. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Erreur : Windows Installer est resté occupé pendant 30 minutes, donc InstallerClean s'est arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. Relancez la commande plus tard pour continuer. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Erreur : les enregistrements de Windows Installer n'arrêtaient pas de changer pendant qu'InstallerClean vérifiait les fichiers, ce qui se produit pendant l'installation ou la mise à jour de programmes, il s'est donc arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. Réessayez une fois les installations terminées. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Erreur : Windows n'a pas autorisé InstallerClean à surveiller les clés de registre où Windows Installer conserve ses enregistrements, il ne peut donc pas savoir s'ils changent pendant qu'il travaille, et il s'est arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Erreur : InstallerClean n'a pas pu créer un dossier dont il a besoin dans {InstallerFolder} (erreur Windows {0}), il n'a donc rien déplacé ni supprimé. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Erreur : Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé, il s'est donc arrêté. Les fichiers qu'il avait déjà déplacés ou supprimés le restent. Les autres n'ont pas été touchés. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Windows Installer était occupé au début de l'analyse, par exemple par Windows Update ou un programme en cours d'installation ou de désinstallation, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Relancez la commande une fois que c'est terminé. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Une précédente installation Windows Installer n'était pas terminée au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette installation n'est pas terminée. Redémarrez Windows, puis relancez la commande. Une installation en attente d'un redémarrage reprend après celui-ci. Si ce message revient, relancez le programme d'installation du logiciel qui était en cours d'installation ou de désinstallation, et Windows Installer proposera d'annuler les modifications apportées par l'installation qu'il n'a pas terminée. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Windows avait une modification de {InstallerFolder} en attente du prochain redémarrage au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows, puis relancez la commande. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Windows avait une modification de fichiers en attente du prochain redémarrage au début de l'analyse, et InstallerClean ne pouvait pas savoir quels fichiers elle concerne, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que cette modification n'est pas appliquée. Redémarrez Windows, puis relancez la commande. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean n'a pas pu lire un paramètre Windows qu'il vérifie, il n'a donc pas pu savoir si Windows Installer était occupé ou avait du travail en attente d'un redémarrage au début de l'analyse. Il a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse, il a donc laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean n'a pas pu vérifier si Windows Installer était occupé au début de l'analyse. Windows a renvoyé une erreur : {0} (erreur {1}). InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que Windows Installer est occupé. Redémarrez Windows, puis relancez la commande. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Windows Installer avait quelque chose d'inachevé au début de l'analyse, donc InstallerClean a laissé de côté les fichiers qu'il ne peut pas vérifier tant que ce n'est pas terminé. Relancez la commande une fois que c'est terminé. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | L'horloge de ce PC a reculé ou pris du retard pendant l'analyse, donc InstallerClean a laissé de côté les fichiers dont il ne pouvait pas savoir s'ils venaient d'être ajoutés ou modifiés. Relancez la commande. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Erreur : Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé, il n'a donc pas pu exclure qu'un fichier devienne nécessaire en cours de route. Rien n'a été supprimé. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Erreur : Windows a refusé à InstallerClean l'autorisation de vérifier si Windows Installer était occupé, il n'a donc pas pu exclure qu'un fichier devienne nécessaire en cours de route. Rien n'a été déplacé. |
| Moving {0} unneeded {1} to {2}... | Déplacement de {0} {1} inutiles vers {2}... |
| Moving {0} unneeded {1} to {2}...<br>_(one form)_ | Déplacement de {0} {1} inutile vers {2}... |
| Moved {0} unneeded {1}. | {0} {1} inutiles ont été déplacés. |
| Moved {0} unneeded {1}.<br>_(one form)_ | {0} {1} inutile a été déplacé. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Vérifiez que vos programmes se mettent toujours à jour et se désinstallent normalement, puis supprimez {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Vous pouvez supprimer la copie en trop d'un fichier d'installation qu'InstallerClean a laissée dans votre dossier de sauvegarde : {0}. Le fichier lui-même n'a pas été déplacé et se trouve toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer la copie. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Vous pouvez supprimer les copies en trop de fichiers d'installation qu'InstallerClean a laissées dans votre dossier de sauvegarde : {0}. Les fichiers eux-mêmes n'ont pas été déplacés et se trouvent toujours dans {InstallerFolder}. Windows n'a pas laissé InstallerClean supprimer les copies. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean est gratuit. S'il vous a été utile, un pourboire est très apprécié : {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Mettre à jour maintenant ? Il est vivement recommandé d'utiliser la dernière version. [{0}/{1}] |
| Y | O |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Pas de réponse après une minute, donc InstallerClean se met à jour sans demander, comme lorsque personne n'est là pour répondre. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Envoyer un rapport anonyme de cette exécution ? Il est enregistré dans {0}. Tapez ? pour voir ce qu'il contient. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Envoyer un rapport anonyme complétant le premier rapport de ce PC ? Lors de cette première exécution, certains fichiers ont dû être laissés de côté parce que Windows Installer était peut-être occupé ou avait des opérations en attente d'un redémarrage. Ce rapport montre comment s'est passée l'exécution d'aujourd'hui. Il est enregistré dans {0}. Tapez ? pour voir ce qu'il contient. [{1}/{2}/?] |
| the chart at {0} | ce graphique à l'adresse {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Le rapport ajoute votre résultat à {0}, qui montre combien d'espace les gens libèrent avec InstallerClean. Il contient aussi ces détails techniques, qui m'aident à repérer d'éventuels bugs : |
| The full report is printed below. | Le rapport complet est affiché ci-dessous. |
| Report sent. Thank you. | Rapport envoyé. Merci. |
| Report not sent. | Rapport non envoyé. |
| No answer after a minute. | Pas de réponse après une minute. |
| Cancelled while sending the report. It may have arrived anyway. | Annulé pendant l’envoi du rapport. Il est peut-être parvenu quand même. |
| The report could not be sent. It is kept in {0}. | Le rapport n'a pas pu être envoyé. Il est conservé dans {0}. |
| Sending a report left waiting by an earlier run. | Envoi d'un rapport en attente depuis une exécution précédente. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | La nouvelle version va analyser et lister ce qu'elle trouve, sans rien supprimer. Pour supprimer, relancez /d ensuite. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | La nouvelle version va analyser et lister ce qu'elle trouve, sans rien déplacer. Pour déplacer, relancez /m ensuite. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean est en cours d'utilisation, il ne peut donc pas se mettre à jour maintenant. |
| Running {0} with InstallerClean {1} instead. | Exécution de {0} avec InstallerClean {1} à la place. |
| The newer version couldn't be run. | La version plus récente n'a pas pu être exécutée. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | Exécution de {0} avec InstallerClean {1}. Cette version prendra la place de cette copie une fois l'exécution terminée. |
| {0}: {1} | {0} : {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Cette version nécessite .NET Framework 4.8. Installez-le depuis le site de Microsoft, redémarrez le PC, puis exécutez à nouveau InstallerClean pour effectuer la mise à jour. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | C'est simple à annuler. Redéplacez-les depuis {0} dans {InstallerFolder} et tout redeviendra comme avant. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean n'a plus pu confirmer le dossier de sauvegarde, il s'est donc arrêté. Vérifiez {0}, puis relancez la commande. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Un autre processus InstallerClean détient le verrou d'instance unique (la fenêtre de l'application, une autre exécution en ligne de commande ou le programme de désinstallation d'InstallerClean). Code de sortie 75 (transitoire) ; vous pouvez réessayer plus tard sans risque. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Arrêté après la suppression de {0} sur {1} {2} : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 2 (partiel). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Arrêté après le déplacement de {0} sur {1} {2} vers {3} : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 2 (partiel). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Arrêté avant d'avoir supprimé le moindre fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 75 (transitoire). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Arrêté avant d'avoir déplacé le moindre fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Relancez la même commande. Code de sortie 75 (transitoire). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Arrêté sans avoir supprimé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Le fichier indiqué ci-dessus n'a pas pu être supprimé. Relancez la même commande. Code de sortie 1 (erreur). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Arrêté sans avoir supprimé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Les {0} fichiers indiqués ci-dessus n'ont pas pu être supprimés. Relancez la même commande. Code de sortie 1 (erreur). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Arrêté sans avoir déplacé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Le fichier indiqué ci-dessus n'a pas pu être déplacé. Relancez la même commande. Code de sortie 1 (erreur). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Arrêté sans avoir déplacé aucun fichier : InstallerClean ne pouvait plus être certain qu'aucun autre InstallerClean n'était en train d'agir. Les {0} fichiers indiqués ci-dessus n'ont pas pu être déplacés. Relancez la même commande. Code de sortie 1 (erreur). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean a besoin des droits d'administrateur pour voir tous les programmes installés sur ce PC, et il ne s'exécute pas en tant qu'administrateur, il ne lancera donc pas d'analyse. Rien n'a été modifié. Relancez-le depuis une invite de commandes administrateur. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean a besoin des droits d'administrateur pour remettre des fichiers dans {InstallerFolder}, et il ne s'exécute pas en tant qu'administrateur, il n'a donc rien remis. Rien n'a été modifié. Relancez-le depuis une invite de commandes administrateur. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Remarque : l'écriture dans le journal des événements a échoué. Vérifiez les autorisations du journal Application ou la stratégie de groupe. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - nettoyage de {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | Retire les .msi et .msp en cache dont aucun programme installé n'a besoin. |
| Needs an elevated (administrator) prompt and won't scan without one. | Exige une invite de commandes administrateur ; sinon, aucune analyse. |
| Usage: | Utilisation : |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     Affiche cette aide (accepte aussi /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  Affiche la version (accepte aussi -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  Affiche les avis de tiers |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         Analyse seule - liste les inutiles |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         Supprime définitivement les inutiles |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         Déplace vers le dossier enregistré |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m CHEMIN  Déplace vers le chemin spécifié |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli bloque l'invite jusqu'à la fin, pour qu'un script ou<br>une tâche planifiée puisse l'attendre. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Dossier propre à l'utilisateur ; tâches planifiées ou SYSTEM : /m CHEMIN. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Avant l'analyse, il vérifie s'il existe une version plus récente<br>d'InstallerClean, sauf si l'option « Rechercher des mises à jour<br>automatiquement » est désactivée pour le compte sous lequel il s'exécute.<br>Lorsque sa fenêtre est affichée à l'écran et que rien n'est redirigé vers<br>lui ni depuis lui, il demande avant de mettre à jour, et se met à jour si<br>personne ne répond dans la minute. Partout ailleurs, par exemple dans une<br>tâche planifiée configurée pour s'exécuter que quelqu'un soit connecté ou<br>non, il se met à jour sans demander. Ajoutez /noupdate pour ignorer la<br>vérification. |
| Exit codes: | Codes de sortie : |
|   0   success: the run did what it was asked |   0   succès : l'exécution a fait ce qui lui était demandé |
|   1   nothing processed: the run failed or was refused |   1   rien de traité : l'exécution a échoué ou a été refusée |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   partiel : une partie traitée, l'autre non (un échec ou un Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  transitoire : quelque chose a bloqué l'exécution (voir le message) |
|   130 cancelled (Ctrl+C) |   130 annulé (Ctrl+C) |
