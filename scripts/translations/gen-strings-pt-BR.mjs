#!/usr/bin/env node
// Brazilian Portuguese (pt-BR) satellite generator for InstallerClean. Forked from
// gen-strings-template.mjs and reconciled to the CLI-aware pattern (model:
// gen-strings-de.mjs). It works FROM THE ENGLISH SOURCE (Strings.resx): it reads
// the neutral as the structural base, strips ONLY the machine-contract Cli.*
// keys, replaces the inner <value> of every other key (the non-Cli set plus the human Cli set)
// from the MAP, appends the satellite-only .One override(s), writes LF/UTF-8 and
// self-verifies against the neutral.
//
// pt-BR plural class: CategoryFor returns One at n==0 and n==1, else Other (the
// fr/pt branch). Past participles inflect for number, so the three CLI completion
// lines take a singular .One override (Cli.FoundOrphans / DeletedFiles / MovedFiles:
// Encontrado/Excluido/Movido vs the plural base). The count-bearing PROGRESS lines (Cli/Status
// Deleting/Moving) are gerunds, invariant, so they need no override.
//
// MAP escaping (template literals): \\ is one backslash (the paths), \n is a real
// newline (the multi-line values), {0}/{1} are .NET placeholders left verbatim,
// and &#10; is written literally where the neutral uses the XML entity.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = 'src/InstallerClean.Core/Resources/Strings.pt-BR.resx';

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

// Per-language keeps: keys pt-BR deliberately keeps identical to English. The
// "patch" loanword is standard Brazilian tech usage (README.pt-BR keeps it
// throughout, e.g. "Patches substituídos"), so the patch family stays English.
// All single short tokens; the self-check prints this roster to keep it honest.
const ALSO_KEEP = [
  'Plural.Patch.Singular',       // patch
  'Plural.Patch.Plural',         // patches
  'Field.Patches',               // Patches
  'Section.Registered.Patches',  // PATCHES
  'Automation.Section.Patches',  // Patches
  // The list separator Portuguese uses is the one English uses. A punctuation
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
  // The size and elapsed unit suffixes. Brazilian Portuguese abbreviates them exactly as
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

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `Sobre`,
  'Window.Registered.Title': `Arquivos deixados de lado`,
  'Window.Orphaned.Title': `Arquivos desnecessários que podem ser excluídos com segurança`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `PATCHES`,
  'Section.Registered.Details': `DETALHES DO PRODUTO`,
  'Section.Backup.Folder': `PASTA DE BACKUP`,
  'Section.SayThanks': `AGRADEÇA`,

  // Field labels (used in detail panels)
  'Field.Reason': `Motivo`,
  'Field.Author': `Autor`,
  'Field.Application': `Aplicativo`,
  'Field.Title': `Título`,
  'Field.Subject': `Assunto`,
  'Field.Keywords': `Palavras-chave`,
  'Field.SigningCertificate': `Certificado de assinatura`,
  'Field.FileSize': `Tamanho do arquivo`,
  'Field.Comment': `Comentário`,
  'Field.ProductName': `Nome do produto`,
  'Field.File': `Arquivo`,
  'Field.Size': `Tamanho`,
  'Field.Patches': `Patches`,

  // Placeholder shown for a registered package whose API ProductName is empty.
  'Field.UnknownProductName': `(desconhecido)`,
  'Field.PatchesOnly': `(apenas patches)`,
  'Field.Missing': `ausente`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `_Sobre`,
  'Action.Copy': `Copiar`,
  'Action.Cut': `Recortar`,
  'Action.Paste': `Colar`,
  'Action.SelectAll': `Selecionar tudo`,
  'Action.Browse': `_Procurar...`,
  'Action.Cancel': `_Cancelar`,
  'Action.CheckForUpdates': `Verificar _atualizações`,
  'Action.Close': `_Fechar`,
  'Action.DeletePermanently': `_Excluir permanentemente`,
  'Action.Done': `_Concluído`,
  'Action.Details': `Detalhes`,
  'Action.LeaveATip': `Deixar uma _gorjeta`,
  'Action.Donate': `Deixar uma _gorjeta`,
  'Action.DonateSmall': `Deixar uma gorjeta`,
  'Action.LeaveStarOnGitHub': `_Deixe uma estrela no GitHub`,
  'Action.Licence': `Licença Apache 2.0`,
  'Action.Move': `_Mover`,
  'Action.BackupFolderPlaceholder': `Caminho da pasta se você mover em vez de excluir.`,
  'Action.Rescan': `_Reanalisar`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Deixar uma gorjeta`,
  'Automation.Donate': `Deixar uma gorjeta`,
  'Automation.DonateSmall': `Deixar uma gorjeta`,
  'Automation.CancelOperation': `Cancelar a operação`,
  'Automation.CancelScan': `Cancelar a análise`,
  'Automation.CancelStartupScan': `Cancelar a análise inicial`,
  'Automation.Close': `Fechar`,
  'Automation.CloseWindow': `Fechar a janela`,
  'Automation.CloseResult': `Fechar o resultado e voltar para a janela principal`,
  'Automation.LeaveStarOnGitHub.About': `Deixe uma estrela no github`,
  'Automation.Minimise': `Minimizar`,
  'Automation.ConfirmDelete': `Excluir permanentemente remove os arquivos desnecessários. Cancelar fecha sem excluir nada.`,
  'Automation.ConfirmMove': `Mover coloca os arquivos desnecessários na pasta de destino escolhida. Cancelar os deixa onde estão.`,
  'Automation.SayThanks': `Agradeça`,
  'Automation.CheckForUpdates': `Verificar atualizações`,
  'Automation.CheckForUpdates.HelpText': `Consulta a página de versões do github em busca de uma versão mais recente.`,
  'Automation.Licence.HelpText': `Abre o arquivo da licença em github.com no seu navegador.`,
  'Automation.Section.BackupFolder': `Pasta de backup`,
  'Automation.Section.Patches': `Patches`,
  'Automation.Section.ProductDetails': `Detalhes do produto`,
  'Automation.BackupFolder': `Pasta de backup`,
  'Automation.OperationProgress': `Progresso da operação`,
  'Automation.RescanInstaller': `Analisar {InstallerFolder} novamente`,
  'Automation.ScanningProgress': `Progresso da análise`,
  'Automation.StartupScanProgress': `Progresso da análise inicial`,
  'Automation.ViewOrphanedFiles': `Detalhes, arquivos desnecessários`,
  'Automation.ViewOrphanedFiles.HelpText': `Disponíveis para limpeza.`,
  'Automation.ViewRegisteredFiles': `Detalhes, arquivos deixados de lado`,
  'Automation.ViewRegisteredFiles.HelpText': `Inventário somente leitura.`,
  'Automation.SortStatus.Ascending': `Classificado por {0}, crescente`,
  'Automation.SortStatus.Descending': `Classificado por {0}, decrescente`,
  'Automation.Scroll.ScanResults': `Resultados da análise`,
  'Automation.Scroll.ResultDetails': `Detalhes do resultado`,
  'Automation.Scroll.FileDetails': `Detalhes do arquivo`,
  'Automation.Scroll.DialogBody': `Texto da caixa de diálogo`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Arquivos que não puderam ser processados`,
  'Automation.RegisteredMissingSeeAlso': `Explica esta pasta, e como recuperar um arquivo, no README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Qualquer gorjeta é muito bem-vinda`,
  'Tooltip.CancellingPending': `Cancelamento solicitado. O InstallerClean está esperando o passo atual chegar a um ponto em que possa parar. Isso pode levar alguns segundos durante operações intensas de E/S ou uma chamada ao banco de dados MSI.`,
  'Tooltip.Close': `Fechar`,
  'Tooltip.LeaveStarOnGitHub.About': `Uma estrela ajuda outras pessoas a encontrar o InstallerClean`,
  'Tooltip.Minimise': `Minimizar`,
  'Tooltip.Move': `Move os arquivos desnecessários para a pasta de backup`,
  'Tooltip.MoveNeedsDestination': `Move os arquivos desnecessários para uma pasta de backup. Você a escolhe em seguida.`,
  'Tooltip.Delete': `Exclui permanentemente os arquivos desnecessários. Use Mover se quiser a chance de se convencer de que está tudo bem.`,
  'Tooltip.SigningCertificate': `Nome do titular do certificado Authenticode incorporado. Cadeia não verificada.`,

  // Body copy
  'Body.MainExplanation.Lead': `Qualquer arquivo desnecessário abaixo pode ser excluído com segurança.`,
  'Body.MainExplanation.Why': `Eles ficam em {InstallerFolder}. O InstallerClean pergunta ao Windows sobre cada programa instalado: um arquivo entra na lista dos que podem ser excluídos com segurança quando nenhum programa o reivindica ({0}), ou quando um patch mais novo o substituiu e nenhum programa poderia voltar a ele ({1}).`,
  'Body.MainExplanation.Action': `Mova-os para uma pasta de backup que você escolher e depois exclua essa pasta quando estiver convencido de que seus programas ainda atualizam e desinstalam normalmente. Colocá-los de volta em {InstallerFolder} restaura tudo. Ou exclua-os permanentemente agora.`,
  'Body.PendingReboot.MsiExecuteMutex': `Algo está usando o Windows Installer neste momento, como o Windows Update ou um programa sendo instalado ou removido. Mover e Excluir ficam pausados enquanto isso acontece, para que o InstallerClean não toque em {InstallerFolder} até isso terminar. Depois, clique em Reanalisar e eles voltam.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `O Windows negou ao InstallerClean permissão para verificar se o Windows Installer está ocupado, então Mover e Excluir ficam pausados e o InstallerClean não vai tocar em {InstallerFolder}. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo. Se o Windows continuar negando, este não é um computador que o InstallerClean possa limpar.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `O InstallerClean não conseguiu verificar se o Windows Installer está ocupado, então Mover e Excluir ficam pausados e o InstallerClean não vai tocar em {InstallerFolder}. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo. Se ele continuar sem conseguir verificar, este não é um computador que o InstallerClean possa limpar.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `O InstallerClean não conseguiu verificar se o Windows Installer está ocupado, porque o Windows deu um erro: {0} (erro {1}). Mover e Excluir ficam pausados e o InstallerClean não vai tocar em {InstallerFolder}. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo. Se ele continuar sem conseguir verificar, este não é um computador que o InstallerClean possa limpar.`,
  'Body.PendingReboot.InstallerInProgress': `Uma instalação anterior do Windows Installer não terminou, então Mover e Excluir ficam pausados e o InstallerClean não vai tocar em {InstallerFolder}. Reinicie o Windows. Uma instalação que aguarda uma reinicialização continua após a reinicialização, e na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo. Se esta mensagem voltar, execute de novo o instalador do programa que estava sendo instalado ou removido, e o Windows Installer vai oferecer a opção de desfazer as alterações feitas pela instalação que não foi concluída.`,
  'Body.PendingReboot.PendingRenameInCache': `O Windows tem uma alteração em {InstallerFolder} aguardando a próxima reinicialização, então Mover e Excluir ficam pausados. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Body.NoFileSelected': `Selecione um arquivo para ver os detalhes.`,
  'Body.NoProductSelected': `Selecione um produto para ver os detalhes.`,
  'Body.NoMetadata': `Nenhum metadado disponível.`,
  'Body.RegisteredMissingFromDisk': `Este arquivo de instalação está faltando. Agora não causa problema nenhum, e não vai causar até o dia em que você tentar atualizar ou desinstalar o programa a que ele pertence. Essa etapa pode falhar então, porque o Windows procura este arquivo e ele não está lá.\n\nPara recolocá-lo, você precisa do instalador da versão que já tem. Consiga-o com o fabricante do programa e execute-o por cima da sua cópia atual. Uma versão mais nova não serve: ela teria que remover primeiro a que você tem, e é justamente essa etapa que precisa deste arquivo. Desinstalar primeiro também não funciona, pelo mesmo motivo. Isso deve restaurar o arquivo e deixar suas configurações intactas, mas a Microsoft não garante.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `O README [explica esta pasta], e como recuperar um arquivo, com as próprias palavras da Microsoft.`,
  'Body.NoPatches': `(nenhum)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Órfão`,
  'Reason.Superseded': `Substituído`,
  'Reason.Obsoleted': `Obsoleto`,

  // Status / progress text
  'Status.Scanning': `Analisando...`,
  'Status.Cancelling': `Cancelando...`,
  'Status.StartingScan': `Iniciando a análise...`,
  'Status.QueryingApi': `Consultando o Windows sobre o software instalado...`,
  'Status.ScanningCache': `Analisando a pasta do cache de instalação...`,
  'Status.CheckingRegistry': `Verificando o registro em busca de pacotes adicionais...`,
  'Status.RegisteredPackagesFound': `Comparando os arquivos com os programas instalados...`,
  'Status.CheckingRemaining': `Verificando os arquivos restantes...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Análise concluída ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `Encontrados {0} {1} que você pode excluir com segurança.`,
  'Status.PreparingDestination': `Preparando a pasta de destino...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Movendo arquivos desnecessários...`,
  'Status.Deleting': `Excluindo arquivos desnecessários...`,
  'Status.MoveCancelled.Partial': `Movimentação cancelada após processar {0} de {1} {2}.`,
  'Status.DeleteCancelled.Partial': `Exclusão cancelada após processar {0} de {1} {2}.`,
  'Status.MoveFailed': `{0}. Detalhes em {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Não foi possível gravar o crash.log.`,
  'Status.DeleteFailed': `{0}. Detalhes em {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Não foi possível gravar o crash.log.`,
  'Status.ScanAccessDenied': `Acesso negado. O Windows recusou a análise.`,
  'Status.ScanStopped': `Análise interrompida.`,
  'Status.ScanCancelled': `Análise cancelada.`,
  'Status.Ready': `Pronto`,
  'Status.ScanFailedDetails': `Falha na análise ({0}). Detalhes em {1}.`,
  'Status.ScanFailedDetails.NoLog': `Falha na análise ({0}). Não foi possível gravar o crash.log.`,

  // Completion screen
  'Completion.AllClean': `Tudo limpo`,
  'Completion.NothingToCleanUp': `Nada para limpar em {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `Análise de {0} {1} em {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `{0} liberados`,
  'Completion.Moved': `{0} movidos`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Nada foi movido`,
  'Completion.NothingDeleted': `Nada foi excluído`,
  'Completion.FailedCount.Singular': `{0} arquivo não pôde ser movido.`,
  'Completion.FailedCount.Plural': `{0} arquivos não puderam ser movidos.`,
  'Completion.FailedCountDelete.Singular': `{0} arquivo não pôde ser excluído.`,
  'Completion.FailedCountDelete.Plural': `{0} arquivos não puderam ser excluídos.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `{0} {1} movido para: {2}`,
  'Completion.MoveSummary.Plural': `{0} {1} movidos para: {2}`,

  // 0 = deleted count, 1 = pluralised noun

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `{0} {1} excluído permanentemente`,
  'Completion.PermanentDeleteSummary.Plural': `{0} {1} excluídos permanentemente`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} arquivo deixado de lado`,
  'Summary.RegisteredStillUsed.Plural': `{0} arquivos deixados de lado`,
  'Summary.OrphanedToCleanUp.Singular': `{0} arquivo desnecessário para limpar`,
  'Summary.OrphanedToCleanUp.Plural': `{0} arquivos desnecessários para limpar`,
  'Summary.MissingFromDisk.Singular': `O Windows tem um registro de {0} arquivo que não está em {InstallerFolder}: {1}. No dia a dia não causa problema, mas uma atualização ou desinstalação desse programa pode falhar. Abra Detalhes para saber o que fazer.`,
  'Summary.MissingFromDisk.Plural': `O Windows tem registros de {0} arquivos que não estão em {InstallerFolder}: {1}. No dia a dia não causam problema, mas uma atualização ou desinstalação desses programas pode falhar. Abra Detalhes para saber o que fazer.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} outro programa`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} outros programas`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} arquivo sem nenhum programa nomeado nos registros`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} arquivos sem nenhum programa nomeado nos registros`,

  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0} de {1} {2}`,

  // 0 = orphaned count, 1 = superseded count, 2 = obsoleted count, 3 = size display
  'Summary.OrphanedWindow': `{0} {1} para limpar ({2})`,
  // 0 = count, 1 = size display. Singular/plural split so the noun and verb agree.
  'Summary.RegisteredWindow.Singular': `{0} arquivo deixado de lado ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} arquivos deixados de lado ({1})`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Mover {0} {1} ({2})?`,

  'Confirm.DeleteTitle': `Excluir {0} {1} ({2})?`,

  // Error messages
  'Error.AdminRequiredTitle': `Acesso negado`,
  'Error.AdminRequiredBody': `O Windows negou acesso ao InstallerClean, que por isso parou. Nada foi removido.\n\nO InstallerClean já estava em execução como administrador, então iniciá-lo de novo dessa forma não vai ajudar. O Windows não diz mais nada sobre o que negou o acesso, então não há nada específico para tentar.`,
  'Error.StoppedTitle': `O InstallerClean parou`,
  'Error.ScanFailedTitle': `Falha na análise`,
  'Error.NothingRemoved': `Nada foi removido.`,
  'Error.NothingOfferedNothingRemoved': `Nenhum arquivo foi incluído na lista dos que podem ser excluídos com segurança e nada foi removido.`,
  'Error.InstallerDbEmpty': `Não foi possível ler alguns dos registros do Windows Installer neste PC, então o InstallerClean não tem como saber quais arquivos em {InstallerFolder} ainda são necessários, e parou.`,
  'Error.MsiAccessDenied': `O Windows Installer não deixou o InstallerClean listar o que está instalado. O InstallerClean já estava em execução como administrador, então executá-lo de novo como administrador não muda nada. Sem essa lista não há como saber com segurança quais arquivos em cache ainda são necessários, então o InstallerClean parou.`,
  'Error.MsiNonSuccess': `O Windows Installer não conseguiu dar ao InstallerClean uma lista legível dos programas instalados: ele leu {1} {2} e depois uma entrada voltou ilegível (código de erro {0}). Em vez de trabalhar com uma lista lida pela metade, o InstallerClean parou.`,
  'Error.InvalidDestinationTitle': `Destino inválido`,
  'Error.DestinationWriteFailedTitle': `Não foi possível usar essa pasta de backup`,
  'Error.MoveFailedTitle': `Falha na movimentação`,
  'Error.DeleteFailedTitle': `Falha na exclusão`,
  'Error.SettingNotSavedTitle': `Configuração não salva`,
  'Error.SettingNotSavedBody': `Não foi possível salvar a alteração. Na próxima vez que for iniciado, o InstallerClean voltará à configuração anterior.`,
  'Error.LanguageNotChangedBody': `O idioma não foi alterado porque o InstallerClean não conseguiu salvar a configuração.`,
  'Error.DestinationInsideInstaller': `O destino não pode estar dentro da pasta do Windows Installer.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `O destino {0} é resolvido dentro de uma pasta de sistema do Windows. Escolha um caminho fora de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% e %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Espaço insuficiente`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `Não cabe em {0}\n\nNecessário: {1}\nDisponível: {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `Você não tem permissão para gravar em {0}.\nTente uma pasta no seu perfil de usuário ou em uma unidade sua.`,
  'Error.PathTooLong': `O caminho {0} é longo demais para o Windows. Escolha um caminho mais curto.`,
  'Error.DestinationMissing': `A pasta {0} não existe e não foi possível criá-la. Verifique a letra da unidade ou o caminho de rede.`,
  'Error.IOWriteDestination': `O Windows não consegue gravar em {0}.\nDetalhes em {1}.`,
  'Error.IOWriteDestination.NoLog': `O Windows não consegue gravar em {0}. Não foi possível gravar o crash.log.`,
  'Error.WriteDestination': `Não é possível gravar em {0}.\nDetalhes em {1}.`,
  'Error.WriteDestination.NoLog': `Não é possível gravar em {0}. Não foi possível gravar o crash.log.`,
  'Error.MissingSourceFile': `O arquivo não existe mais.`,
  'Error.SourceIsReparsePoint.Singular': `Este arquivo está armazenado de um jeito especial em que o InstallerClean não mexe, então foi deixado de lado.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `O Windows negou o acesso ao InstallerClean, então este arquivo foi deixado onde estava.`,
  'Error.AccessDenied.Plural': `O Windows negou o acesso ao InstallerClean, então estes arquivos foram deixados onde estavam.`,
  'Error.FileInUse.Singular': `Outro programa está usando este arquivo, então ele foi deixado onde estava. Tente mais tarde.`,
  'Error.FileInUse.Plural': `Outro programa está usando estes arquivos, então eles foram deixados onde estavam. Tente mais tarde.`,
  'Error.IOFailure.Singular': `A leitura ou a gravação deste arquivo falhou, então ele foi deixado onde estava.`,
  'Error.IOFailure.Plural': `A leitura ou a gravação destes arquivos falhou, então eles foram deixados onde estavam.`,
  'Error.UnknownError.Singular': `Algo inesperado deu errado com este arquivo, então ele foi deixado onde estava.`,
  'Error.UnknownError.Plural': `Algo inesperado deu errado com estes arquivos, então eles foram deixados onde estavam.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Recusando mover arquivos para a pasta do Windows Installer (destino: {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `A pasta de backup precisa ser um caminho completo até uma pasta, começando por uma letra de unidade ou um compartilhamento de rede (por exemplo D:\\Backup, ou \\\\servidor\\backup). O InstallerClean não pode usar esta: {0}`,
  'BrowserLaunch.FailedTitle': `Não foi possível abrir o navegador`,
  'UpdateCheck.Title': `Verificar atualizações`,
  'UpdateCheck.Status.Checking': `Verificando...`,
  'UpdateCheck.Status.UpToDate': `Tudo atualizado.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Não foi possível acessar o GitHub. Verifique a sua conexão com a internet e tente de novo.`,
  'UpdateCheck.Failed.ServerError': `A verificação de atualizações recebeu um erro em vez da página de versões do GitHub. Tente de novo mais tarde, ou abra [a página de versões] no navegador.`,
  'UpdateCheck.Failed.ResponseParseError': `A verificação de atualizações não conseguiu saber, pela resposta do GitHub, qual é a versão mais recente. Tente de novo mais tarde, ou abra [a página de versões] no navegador.`,
  'UpdateCheck.Failed.Timeout': `A verificação expirou. A sua conexão com o GitHub pode estar lenta; tente de novo.`,
  'UpdateCheck.Failed.Unknown': `A verificação falhou por um motivo desconhecido. Os detalhes estão em {0}, se você precisar relatar o problema.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `O link está na área de transferência, então você pode colá-lo:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `O InstallerClean também não conseguiu copiar o link para a área de transferência, então aqui está:&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `O InstallerClean não pôde mais confirmar a pasta de backup, então parou. Verifique {0}, depois Reanalisar e tente de novo.`,
  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Não é possível gravar em {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `Já existe um arquivo chamado '{0}' na pasta de backup.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Já está em execução.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Ocorreu um erro inesperado e o InstallerClean precisa fechar.\n\n{0}\n\nDetalhes gravados em:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Ocorreu um erro inesperado e o InstallerClean precisa fechar.\n\n{0}\n\nNão foi possível gravar o crash.log.`,
  'Startup.ErrorTitle': `Erro de inicialização`,
  'Startup.FailedToStart': `Falha ao iniciar ({0}). Detalhes gravados em:\n{1}`,
  'Startup.FailedToStart.NoLog': `Falha ao iniciar ({0}). Não foi possível gravar o crash.log.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Escolha a pasta de destino para os arquivos movidos`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Versão {0}`,
  'Plural.File.Singular': `arquivo`,
  'Plural.File.Plural': `arquivos`,
  'Plural.Error.Singular': `erro`,
  'Plural.Error.Plural': `erros`,
  'Plural.Package.Singular': `pacote`,
  'Plural.Package.Plural': `pacotes`,
  'Plural.Product.Singular': `produto`,
  'Plural.Product.Plural': `produtos`,
  'Plural.Patch.Singular': `patch`,
  'Plural.Patch.Plural': `patches`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `menos de um segundo`,
  'Display.ElapsedLong.Seconds': `{0:F1} segundos`,
  'CrashLog.PrivacyHeader': `# O crash.log registra exceções não tratadas do InstallerClean.\n# Com privilégios elevados, as mensagens de exceção do framework podem\n# incluir caminhos de arquivo da sessão em execução (inclusive perfis\n# de outros usuários enumerados pelas consultas do Windows Installer).\n# Mensagens de falha de rede da verificação de atualizações ou do envio\n# do log de resultados podem incluir a URL de destino e o IP ou proxy\n# resolvido. Entradas sobre registros ilegíveis do Windows Installer\n# podem incluir um SID de conta do Windows (S-1-5-21-...) e os códigos\n# de produto do software instalado.\n# Remova os três tipos de dado antes de anexar este arquivo a um\n# relatório de erro público.\n`,
  'Tooltip.ChangeLanguage': `Alterar idioma. O programa será reiniciado.`,
  'Automation.ChangeLanguage': `Alterar idioma`,
  'Automation.ChangeLanguage.HelpText': `O programa será reiniciado.`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys.
  // The machine-contract Cli.EventLog* keys (bar EventLogUnavailable) are
  // stripped and stay English at the emit site; they are not in this MAP.
  'Cli.UnknownArgument': `Erro: argumento desconhecido '{0}'`,
  'Cli.Cancelling': `Cancelando...`,
  'Cli.Cancelled': `Cancelado.`,
  'Cli.GenericError': `Erro: falha inesperada ({0}). Detalhes gravados em {1}.`,
  'Cli.GenericError.NoLog': `Erro: falha inesperada ({0}). Não foi possível gravar o log de falhas.`,
  'Cli.ScanningInstaller': `Analisando {InstallerFolder}...`,
  'Cli.FoundOrphans': `Foram encontrados {0} {1} desnecessários para limpar ({2}).`,
  'Cli.DeletingFiles': `Excluindo {0} {1} desnecessários...`,
  'Cli.DeletedFiles': `Foram excluídos permanentemente {0} {1} desnecessários.`,
  'Cli.NoMoveDestination': `Erro: nenhum destino de movimentação especificado. Use /m CAMINHO. (Um padrão definido na GUI é por usuário e não se aplica a execuções agendadas ou em contas de serviço.)`,
  'Cli.MoveDestinationInsideInstaller': `Erro: o destino não pode estar dentro da pasta do Windows Installer.`,
  'Cli.MoveDestinationRelative': `Erro: o destino deve ser um caminho totalmente qualificado. Recebido: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Erro: o destino {0} é resolvido dentro de uma pasta de sistema do Windows. Escolha um caminho fora de %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% e %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Erro: algo está usando o Windows Installer neste momento, como o Windows Update ou um programa sendo instalado ou removido. /m e /d ficam bloqueados enquanto isso acontece. Tente de novo quando terminar.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Erro: uma instalação anterior do Windows Installer não terminou. /m e /d ficam bloqueados, então o InstallerClean não vai tocar em {InstallerFolder}. Reinicie o Windows e depois execute o comando de novo. Uma instalação que aguarda uma reinicialização continua após a reinicialização. Se esta mensagem voltar, execute de novo o instalador do programa que estava sendo instalado ou removido, e o Windows Installer vai oferecer a opção de desfazer as alterações feitas pela instalação que não foi concluída.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Erro: o Windows tem uma alteração em {InstallerFolder} aguardando a próxima reinicialização ({0}). /m e /d ficam bloqueados. Reinicie o Windows e tente de novo.`,
  'Cli.MovingFiles': `Movendo {0} {1} desnecessários para {2}...`,
  'Cli.MovedFiles': `Foram movidos {0} {1} desnecessários.`,
  'Cli.MutexBlocked': `Outro processo do InstallerClean mantém o bloqueio de instância única (a janela do aplicativo, outra execução pela linha de comando ou o desinstalador do InstallerClean). Código de saída 75 (transitório); seguro tentar novamente mais tarde.`,
  'Cli.EventLogUnavailable': `Observação: falha ao gravar no Log de Eventos. Verifique as permissões do log de Aplicativo ou a Política de Grupo.`,
  'Cli.Help.Header': `InstallerClean - limpeza de {InstallerFolder}`,
  'Cli.Help.Usage': `Uso:`,
  'Cli.Help.Help': `  installerclean-cli --help      Mostra esta ajuda (aceita também /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version   Mostra a versão (aceita também -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s          Somente analisar - lista os supérfluos`,
  'Cli.Help.Delete': `  installerclean-cli /d          Exclui permanentemente os supérfluos`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m          Move para a pasta de backup salva`,
  'Cli.Help.MovePath': `  installerclean-cli /m CAMINHO  Move para o caminho especificado`,
  'Cli.Help.NoteLine1': `O installerclean-cli bloqueia o prompt até terminar, para que um script&#10;ou uma tarefa agendada possa esperar por ele.`,
  'Cli.Help.ExitCodesHeader': `Códigos de saída:`,
  'Cli.Help.ExitCodeOk': `  0   êxito: a execução fez o que foi pedido`,
  'Cli.Help.ExitCodeError': `  1   nada processado: a execução falhou ou foi recusada`,
  'Cli.Help.ExitCodePartial': `  2   parcial: alguns processados, outros não (falha ou Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  transitório: algo temporário bloqueou a execução (veja a mensagem)`,
  'Cli.Help.ExitCodeCancelled': `  130 cancelado (Ctrl+C)`,
  'Body.NotScanned.Lead': `Nada foi analisado ainda.`,
  'Body.NotScanned.Why': `Clique em Reanalisar para procurar em {InstallerFolder} arquivos de instalação que nenhum programa ainda precisa.`,
  'Confirm.MoveSameDrive': `Essa pasta está na mesma unidade, então o espaço não volta enquanto você não excluí-la. Escolha uma pasta em outra unidade se quiser o espaço na hora.`,
  'Error.ScanCorrelationFailed': `O InstallerClean não conseguiu casar os registros do Windows Installer com o conteúdo de {InstallerFolder}. Quase nada do que os registros apontam está de fato lá, e quase nada do que está lá é nomeado por algum registro, então não foi possível mostrar que algum arquivo fosse desnecessário.`,
  'Error.CandidateOutsideCache.Singular': `Este arquivo não está diretamente dentro da pasta do Windows Installer, então foi deixado de lado.`,
  'Completion.MoveCancelledSummary': `Movimentação cancelada após mover {0} de {1} {2} para {3}.`,
  'Completion.PermanentDeleteCancelledSummary': `Exclusão permanente cancelada após remover {0} de {1} {2}.`,
  'Body.PendingReboot.Lead': `Estes arquivos não podem ser limpos agora.`,
  'Cli.TooManyArguments': `Erro: argumento extra inesperado '{0}'. Se a sua pasta de destino tiver um espaço no nome, coloque aspas em todo o caminho: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Pasta salva por usuário; execuções agendadas ou SYSTEM: /m CAMINHO.`,
  'Error.ScanRecordsUnreadable': `O InstallerClean não conseguiu ler o suficiente dos registros do Windows Installer para ter certeza do que ainda é necessário: a lista de programas instalados voltou incompleta, e ler esses mesmos registros direto do registro do Windows também deu erros. Um arquivo poderia parecer órfão só porque o registro que o nomeia era um dos ilegíveis, então o InstallerClean parou.`,
  'Error.MsiEnumerationNeverEnded': `O Windows Installer nunca sinalizou o fim da lista de programas instalados: o InstallerClean leu {2} {3} e depois desistiu após {0} entradas (último código de erro {1}). Não dá para confiar em uma lista sem fim, então o InstallerClean parou.`,
  'Error.MsiPatchEnumerationNeverEnded': `O Windows Installer nunca sinalizou o fim da lista de patches de um programa: o InstallerClean leu {2} {3} e depois desistiu após {0} entradas (último código de erro {1}). Não dá para confiar em uma lista sem fim, então o InstallerClean parou.`,
  'Completion.DonateAsk': `Qualquer gorjeta é muito bem-vinda`,
  'About.Link.Guide': `Guia e perguntas frequentes`,
  'About.Link.ReportProblem': `Relatar um problema`,
  'About.AutoUpdateCheck': `Verificar atualizações automaticamente`,
  'Automation.About.Guide.HelpText': `Abre o readme no github no seu navegador.`,
  'Automation.About.ReportProblem.HelpText': `Abre o rastreador de problemas (Issues) em github.com no seu navegador.`,
  'Automation.AutoUpdateCheck.HelpText': `Se marcada, o InstallerClean consulta o github em busca de uma versão mais recente quando você o executa.`,
  'Tooltip.MoveSameDrive': `Move os arquivos desnecessários para a pasta de backup. Ela está na mesma unidade, então você só recupera o espaço depois de excluir essa pasta.`,
  'Confirm.DeletePermanently.Singular': `Este arquivo será excluído permanentemente. É seguro fazer isso, mas se você quiser uma cópia, use Mover.`,
  'Confirm.DeletePermanently.Plural': `Estes arquivos serão excluídos permanentemente. É seguro fazer isso, mas se você quiser uma cópia, use Mover.`,
  'Error.ScanCacheRootUnresolved': `O InstallerClean não conseguiu que o Windows resolvesse o caminho verdadeiro de {InstallerFolder}, então não foi possível mostrar que algum arquivo estivesse dentro dela e nenhum foi incluído na lista dos que podem ser excluídos com segurança. Esta análise não encontrou nada porque essa verificação falhou, não porque a pasta esteja limpa.`,
  'Automation.Scroll.ProductDetails': `Detalhes do produto`,
  'Body.PendingReboot.Other': `O Windows Installer tem algo não concluído, então Mover e Excluir ficam pausados e o InstallerClean não vai tocar em {InstallerFolder}. Quando isso se resolver, clique em Reanalisar e eles voltam.`,
  'Cli.TooManyArgumentsNoPath': `Erro: argumento extra inesperado '{0}'. /s e /d não aceitam mais argumentos, e só se pode usar um sinalizador por execução.`,
  'Cli.MissingFromDisk.Singular': `O Windows tem um registro de {0} arquivo que não está em {InstallerFolder}: {1}. No dia a dia não causa problema, mas uma atualização ou desinstalação desse programa pode falhar. Para recolocar o arquivo, você precisa do instalador da versão que já tem. Consiga-o com o fabricante do programa e execute-o por cima da sua cópia atual. Uma versão mais nova não serve: ela teria que remover primeiro a que você tem, e é justamente essa etapa que precisa deste arquivo. Desinstalar primeiro também não funciona, pelo mesmo motivo. Isso deve restaurar o arquivo e deixar suas configurações intactas, mas a Microsoft não garante.`,
  'Cli.MissingFromDisk.Plural': `O Windows tem registros de {0} arquivos que não estão em {InstallerFolder}: {1}. No dia a dia não causam problema, mas uma atualização ou desinstalação desses programas pode falhar. Para recolocar um arquivo, você precisa do instalador da versão desse programa que já tem. Consiga-o com o fabricante do programa e execute-o por cima da sua cópia atual. Uma versão mais nova não serve: ela teria que remover primeiro a que você tem, e é justamente essa etapa que precisa do arquivo. Desinstalar primeiro também não funciona, pelo mesmo motivo. Isso deve restaurar o arquivo e deixar suas configurações intactas, mas a Microsoft não garante.`,
  'Cli.MoveNotEnoughSpace': `Erro: espaço insuficiente em {0}. Mover estes arquivos precisa de {1} e há {2} livres. Nada foi movido.`,
  'Cli.PendingRebootBlocked.Other': `Erro: o Windows Installer tem algo não concluído, então /m e /d ficam bloqueados e o InstallerClean não vai tocar em {InstallerFolder}. Tente de novo quando isso se resolver.`,
  'Cli.ScanSignal.Busy': `O Windows Installer estava ocupado quando a análise começou, por exemplo com o Windows Update ou um programa sendo instalado ou removido, então o InstallerClean deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Execute o comando de novo quando o Windows Installer terminar.`,
  'Cli.ScanSignal.Suspended': `Uma instalação anterior do Windows Installer não tinha terminado quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar até que essa instalação termine. Reinicie o Windows e depois execute o comando de novo. Uma instalação que aguarda uma reinicialização continua após a reinicialização. Se esta mensagem voltar, execute de novo o instalador do programa que estava sendo instalado ou removido, e o Windows Installer vai oferecer a opção de desfazer as alterações feitas pela instalação que não foi concluída.`,
  'Cli.ScanSignal.RenameInCache': `O Windows tinha uma alteração em {InstallerFolder} aguardando a próxima reinicialização quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar até que essa alteração seja aplicada. Reinicie o Windows e depois execute o comando de novo.`,
  'Cli.ScanSignal.RenameUnresolved': `O Windows tinha uma alteração de arquivos aguardando a próxima reinicialização quando a análise começou, e o InstallerClean não conseguiu saber quais arquivos ela afeta, então deixou de lado os arquivos que não consegue verificar até que essa alteração seja aplicada. Reinicie o Windows e depois execute o comando de novo.`,
  'Cli.ScanSignal.AccessRefused': `O Windows negou ao InstallerClean permissão para verificar se o Windows Installer estava ocupado quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows e depois execute o comando de novo.`,
  'Cli.ScanSignal.RegistryUnreadable': `O InstallerClean não conseguiu ler uma configuração do Windows que ele verifica, então não conseguiu saber se o Windows Installer estava ocupado ou tinha trabalho aguardando uma reinicialização quando a análise começou. Ele deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows e depois execute o comando de novo.`,
  'Cli.ScanSignal.LockUnreadable': `O InstallerClean não conseguiu verificar se o Windows Installer estava ocupado quando a análise começou, então deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows e depois execute o comando de novo.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `O InstallerClean não conseguiu verificar se o Windows Installer estava ocupado quando a análise começou. O Windows deu um erro: {0} (erro {1}). O InstallerClean deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows e depois execute o comando de novo.`,
  'Cli.ScanSignal.Other': `O Windows Installer tinha algo não concluído quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar até que isso termine. Execute o comando de novo quando isso terminar.`,
  'Cli.ScanSignal.ClockSetBack': `O relógio deste PC voltou atrás ou atrasou durante a análise, então o InstallerClean deixou de lado os arquivos dos quais não conseguiu saber se tinham acabado de ser adicionados ou alterados. Execute o comando de novo.`,
  'Cli.FoundNoOrphans': `Nenhum arquivo desnecessário identificado.`,
  'Cli.DestinationChangedMidBatch': `O InstallerClean não pôde mais confirmar a pasta de backup, então parou. Verifique {0} e execute o comando de novo.`,
  'Cli.Help.Summary': `Remove arquivos .msi/.msp em cache que nenhum programa instalado precisa.`,
  'Cli.Help.Elevation': `Exige um prompt como administrador; sem ele, não faz a análise.`,
  'Error.ScanNoRegisteredFileInFolder': `O InstallerClean não conseguiu casar os registros do Windows Installer com o conteúdo de {InstallerFolder}. A pasta tem arquivos, mas nenhum registro aponta para nada lá dentro, então não foi possível mostrar que algum arquivo fosse desnecessário.`,
  'Error.ScanInstallerFolderElsewhere': `O InstallerClean não pode analisar {InstallerFolder} neste PC. O Windows informa essa pasta como {0}, e o InstallerClean só analisa uma pasta Installer que o Windows informe em seu próprio caminho.`,
  'Completion.NothingOffered': `Nenhum arquivo pode ser excluído`,
  'Completion.HeldBack.Singular': `{0} arquivo deixado de lado. A análise o incluiu na lista dos que podem ser excluídos com segurança, mas a verificação final antes de mover ou excluir não pôde confirmar isso.`,
  'Completion.HeldBack.Plural': `{0} arquivos deixados de lado. A análise os incluiu na lista dos que podem ser excluídos com segurança, mas a verificação final antes de mover ou excluir não pôde confirmar isso.`,
  'Body.PendingReboot.PendingRenameUnresolved': `O Windows tem uma alteração de arquivos aguardando a próxima reinicialização, e o InstallerClean não consegue saber quais arquivos ela afeta, então não dá para descartar que estejam em {InstallerFolder}. Mover e Excluir ficam pausados. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Completion.MoveRestoreHint': `Exclua essa pasta quando estiver convencido de que está tudo bem.`,
  'Completion.MoveRestoreHintSameDrive': `Exclua essa pasta quando estiver convencido de que está tudo bem. Só então o espaço é realmente recuperado.`,
  'Confirm.MoveDestination.Singular': `Este arquivo será movido para:`,
  'Confirm.MoveDestination.Plural': `Estes arquivos serão movidos para:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Erro: o Windows tem uma alteração de arquivos aguardando a próxima reinicialização, e o InstallerClean não consegue saber quais arquivos ela afeta, então não dá para descartar que estejam em {InstallerFolder}. /m e /d ficam bloqueados. Reinicie o Windows e tente de novo.`,
  'Cli.MoveRestoreHint': `Confirme que seus programas ainda atualizam e desinstalam normalmente e depois exclua {0}.`,
  'Error.ScanStoppedDetails': `Isso também fica registrado em {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `O InstallerClean não conseguiu ler uma das configurações do Windows que verifica antes de tocar em {InstallerFolder}, então não dá para saber se o Windows Installer está ocupado ou tem trabalho aguardando uma reinicialização. Mover e Excluir ficam pausados. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo. Se a configuração continuar ilegível, este não é um computador que o InstallerClean possa limpar.`,
  'Cli.InstallerLockAccessRefused': `Erro: o Windows negou ao InstallerClean permissão para verificar se o Windows Installer estava ocupado, então não deu para descartar que um arquivo viesse a ser necessário no meio do caminho. Nada foi excluído.`,
  'Cli.MoveCancelledRestoreHint': `É simples de desfazer. Mova-os de volta de {0} para {InstallerFolder} e tudo voltará a ser como era.`,
  'Cli.MoveInstallerLockAccessRefused': `Erro: o Windows negou ao InstallerClean permissão para verificar se o Windows Installer estava ocupado, então não deu para descartar que um arquivo viesse a ser necessário no meio do caminho. Nada foi movido.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Erro: o InstallerClean não conseguiu ler um dos valores de registro que verifica antes de tocar em {InstallerFolder}, então não dá para saber se o Windows Installer está ocupado ou tem trabalho aguardando uma reinicialização. /m e /d ficam bloqueados. Reinicie o Windows e tente de novo. Se a leitura continuar falhando, este não é um computador que o InstallerClean possa limpar.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Erro: o InstallerClean não conseguiu verificar se o Windows Installer está ocupado, então não dá para descartar uma instalação em andamento. /m e /d estão bloqueados. Reinicie o Windows e tente de novo. Se a verificação continuar falhando, este não é um computador que o InstallerClean possa limpar.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Erro: o InstallerClean não conseguiu verificar se o Windows Installer está ocupado, porque o Windows deu um erro: {0} (erro {1}), então não dá para descartar uma instalação em andamento. /m e /d estão bloqueados. Reinicie o Windows e tente de novo. Se a verificação continuar falhando, este não é um computador que o InstallerClean possa limpar.`,
  'Completion.MoveCancelledRestoreHint': `É simples de desfazer. Mova-os de volta para {InstallerFolder} e tudo voltará a ser como era.`,
  'Error.MoveStoppedTitle': `Movimentação interrompida`,
  'Field.NoNamedProduct': `(sem programa)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} ausentes`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} ausente`,
  'UpdateCheck.Failed.Unknown.NoLog': `A verificação falhou por um motivo desconhecido. Não foi possível gravar o crash.log.`,
  'Startup.AdminRightsNeededTitle': `São necessários privilégios de administrador`,
  'Startup.AdminRightsNeededBody': `O InstallerClean precisa de privilégios de administrador para ver todos os programas instalados neste PC e não está sendo executado como administrador, então não vai fazer a análise. Nada foi alterado.\n\nExecute o InstallerClean novamente como administrador.`,
  'Cli.AdminRightsNeeded': `O InstallerClean precisa de privilégios de administrador para ver todos os programas instalados neste PC e não está sendo executado como administrador, então não vai fazer a análise. Nada foi alterado. Execute-o novamente a partir de um prompt como administrador.`,
  'Error.ScanInstallerFolderNotFound': `O Windows informa que {InstallerFolder} não existe neste PC, então o InstallerClean parou.`,
  'Error.ScanInstallerFolderListFailed': `O Windows informou um erro quando o InstallerClean tentou listar os arquivos em {InstallerFolder}, então ele não conseguiu obter uma lista completa e parou.`,
  'Body.RescanNotFinished.Lead': `Nada para mostrar até a próxima análise.`,
  'Body.RescanNotFinished.Why': `A análise feita depois de Mover ou Excluir não terminou, então não há nenhuma lista para mostrar. Clique em Reanalisar para analisar {InstallerFolder} de novo.`,
  'Body.RescanNotFinished.Recorded': `O que a interrompeu fica registrado em {0}.`,
  'Status.MatchingCount': `{0} de {1}`,
  'Status.WaitingForDrive': `Aguardando a unidade {0} responder...`,
  'Status.WaitingForPath': `Aguardando {0} responder...`,
  'Action.StopWaiting': `Continuar _sem esperar`,
  'Automation.StopWaitingForDrive': `Continuar sem esperar, unidade {0}`,
  'Automation.StopWaitingForPath': `Continuar sem esperar, {0}`,
  'Status.StopWaitingLeavesAlone': `Qualquer arquivo cuja verificação dependa disso será deixado de lado.`,
  'Automation.WaitingLineWithStopKey': `{0} Pressione Alt+{1} para continuar sem esperar. {2}`,
  'Summary.SourceGivenUp.Drive': `O InstallerClean parou de esperar pela unidade {0}, então deixou de lado qualquer arquivo que não conseguisse verificar sem essa unidade. Clique em Reanalisar quando ela voltar a responder normalmente.`,
  'Summary.SourceGivenUp.Path': `O InstallerClean parou de esperar por {0}, então deixou de lado qualquer arquivo que não conseguisse verificar sem esse local. Clique em Reanalisar quando o acesso voltar ao normal.`,
  'Summary.SourcesGivenUp': `O InstallerClean parou de esperar por mais de uma unidade ou compartilhamento ({0}), então deixou de lado qualquer arquivo que não conseguisse verificar sem eles. Clique em Reanalisar quando voltarem a responder normalmente.`,
  'Summary.ScanSignal.Busy': `O Windows Installer estava ocupado quando a análise começou, por exemplo com o Windows Update ou um programa sendo instalado ou removido, então o InstallerClean deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Clique em Reanalisar quando o Windows Installer terminar.`,
  'Summary.ScanSignal.Suspended': `Uma instalação anterior do Windows Installer não tinha terminado quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar até que essa instalação termine. Reinicie o Windows. Uma instalação que aguarda uma reinicialização continua após a reinicialização, e na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo. Se esta mensagem voltar, execute de novo o instalador do programa que estava sendo instalado ou removido, e o Windows Installer vai oferecer a opção de desfazer as alterações feitas pela instalação que não foi concluída.`,
  'Summary.ScanSignal.RenameInCache': `O Windows tinha uma alteração em {InstallerFolder} aguardando a próxima reinicialização quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar até que essa alteração seja aplicada. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Summary.ScanSignal.RenameUnresolved': `O Windows tinha uma alteração de arquivos aguardando a próxima reinicialização quando a análise começou, e o InstallerClean não conseguiu saber quais arquivos ela afeta, então deixou de lado os arquivos que não consegue verificar até que essa alteração seja aplicada. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Summary.ScanSignal.AccessRefused': `O Windows negou ao InstallerClean permissão para verificar se o Windows Installer estava ocupado quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Summary.ScanSignal.RegistryUnreadable': `O InstallerClean não conseguiu ler uma configuração do Windows que ele verifica, então não conseguiu saber se o Windows Installer estava ocupado ou tinha trabalho aguardando uma reinicialização quando a análise começou. Ele deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Summary.ScanSignal.LockUnreadable': `O InstallerClean não conseguiu verificar se o Windows Installer estava ocupado quando a análise começou, então deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `O InstallerClean não conseguiu verificar se o Windows Installer estava ocupado quando a análise começou. O Windows deu um erro: {0} (erro {1}). O InstallerClean deixou de lado os arquivos que não consegue verificar enquanto o Windows Installer estiver ocupado. Reinicie o Windows. Na próxima vez que você iniciar o InstallerClean, ele vai verificar de novo.`,
  'Summary.ScanSignal.Other': `O Windows Installer tinha algo não concluído quando a análise começou, então o InstallerClean deixou de lado os arquivos que não consegue verificar até que isso termine. Clique em Reanalisar quando isso terminar.`,
  'Summary.ScanSignal.ClockSetBack': `O relógio deste PC voltou atrás ou atrasou durante a análise, então o InstallerClean deixou de lado os arquivos dos quais não conseguiu saber se tinham acabado de ser adicionados ou alterados. Clique em Reanalisar.`,
  'Display.DriveName': `unidade {0}`,
  'Cli.SourceGivenUp.Drive': `O InstallerClean parou de esperar pela unidade {0}, então deixou de lado qualquer arquivo que não conseguisse verificar sem essa unidade. Quando ela voltar a responder normalmente, execute o comando de novo.`,
  'Cli.SourceGivenUp.Path': `O InstallerClean parou de esperar por {0}, então deixou de lado qualquer arquivo que não conseguisse verificar sem esse local. Quando o acesso voltar ao normal, execute o comando de novo.`,
  'Cli.SourcesGivenUp': `O InstallerClean parou de esperar por mais de uma unidade ou compartilhamento ({0}), então deixou de lado qualquer arquivo que não conseguisse verificar sem eles. Quando voltarem a responder normalmente, execute o comando de novo.`,
  'Action.CloseWithoutDonating': `_Fechar sem dar gorjeta`,
  'Tooltip.Donate': `Eu realmente deveria cobrar pelo InstallerClean, porque deu um trabalho enorme, mas quero mantê-lo gratuito para que ajude o maior número possível de pessoas. Sua doação faz o esforço valer a pena, e eu agradeço muito.`,
  'Cli.DonateAsk': `O InstallerClean é gratuito. Se ele ajudou, uma gorjeta é muito bem-vinda: {0}`,
  'Completion.SendReport': `Enviar relatório _anônimo`,
  'Completion.ReportPanel.Intro': `O relatório adiciona o seu resultado a [este gráfico] no GitHub, que mostra quanto espaço as pessoas estão recuperando com o InstallerClean. Ele também contém estes detalhes técnicos, que me ajudam a encontrar bugs:`,
  'Completion.ReportPanel.Freed': `Quanto espaço foi liberado e quantos arquivos foram movidos ou excluídos`,
  'Completion.ReportPanel.Durations': `Quanto tempo a análise levou, e quanto tempo Mover ou Excluir levou e se terminou`,
  'Completion.ReportPanel.LeftAlone': `Quantos arquivos foram deixados de lado e por quê`,
  'Completion.ReportPanel.Windows': `Qual Windows você tem e em que idioma ele está configurado, e qual versão do InstallerClean você executou`,
  'Completion.ReportPanel.Errors': `Qualquer coisa que tenha dado errado`,
  'Completion.ReportPanel.ReportId': `Um código aleatório criado para este relatório, para que ele seja contado só uma vez se for enviado mais de uma vez`,
  'Completion.ReportPanel.Closing': `Tirando esse código, cada um desses itens é um número ou um rótulo. Nada no relatório identifica você, seu PC, seus arquivos ou seus programas, e eu nunca vejo seu endereço IP.`,
  'Automation.ReportInfo': `O que o relatório contém`,
  'Automation.Scroll.ReportContents': `O que o relatório contém`,
  'Completion.ReportPanel.SeeReport': `Ver exatamente o que é enviado`,
  'Window.Report.Title': `O relatório anônimo`,
  'Window.Report.Unreadable': `O InstallerClean não conseguiu ler o relatório.`,
  'Automation.Scroll.Waiting': `Aguardando uma unidade ou compartilhamento`,
  'Completion.RecentChange.Singular': `Um arquivo ({2}) foi deixado de lado porque o Windows indica que ele mudou depois que a análise começou. Se algo estava sendo instalado ou atualizado, faça uma nova análise quando terminar.`,
  'Completion.RecentChange.Plural': `{0} {1} ({2}) foram deixados de lado porque o Windows indica que eles mudaram depois que a análise começou. Se algo estava sendo instalado ou atualizado, faça uma nova análise quando terminar.`,
  'UpdateNotice.Available': `O InstallerClean {0} está disponível. Você tem a versão {1}.`,
  'UpdateNotice.Download': `Baixe no GitHub`,
  'Automation.UpdateNotice.Download': `Baixe no github`,
  'UpdateNotice.Recommended': `É altamente recomendável usar a versão mais recente.`,
  'UpdateNotice.UpdateNow': `Atualizar agora`,
  'UpdateNotice.Downloading': `Baixando o InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `Não foi possível baixar a atualização.`,
  'UpdateNotice.InstallFailed': `Não foi possível instalar a atualização.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Continuar sem atualizar`,
  'Cli.UpdatePrompt': `Atualizar agora? É altamente recomendável usar a versão mais recente. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `S`,
  'Cli.UpdateAnswerNo': `N`,
  'Cli.UpdateListsOnlyAfterDelete': `A nova versão vai analisar e listar o que encontrar, sem excluir nada. Para excluir, execute /d novamente depois.`,
  'Cli.UpdateListsOnlyAfterMove': `A nova versão vai analisar e listar o que encontrar, sem mover nada. Para mover, execute /m novamente depois.`,
  'Cli.UpdateRunningInstead': `Em vez disso, {0} será executado com o InstallerClean {1}.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Antes de analisar, ele verifica se há uma versão mais recente do&#10;InstallerClean, a menos que a opção “Verificar atualizações&#10;automaticamente” esteja desativada para a conta em que ele é executado.&#10;Quando a janela dele está na tela e sua entrada e saída não estão&#10;redirecionadas, ele pergunta antes de atualizar, e atualiza se ninguém&#10;responder em um minuto. Em qualquer outro caso, como uma tarefa agendada&#10;configurada para rodar com ou sem usuário conectado, ele atualiza sem&#10;perguntar. Adicione /noupdate para pular a verificação.`,
  'UpdateNotice.Scoop': `Esta cópia foi instalada pelo Scoop. Para atualizá-la, feche o InstallerClean e execute:`,
  'UpdateNotice.ScoopGlobal': `Esta cópia foi instalada pelo Scoop para todos os usuários. Para atualizá-la, feche o InstallerClean, abra um terminal como administrador e execute:`,
  'UpdateNotice.CommandCopied': `Copiado`,
  'UpdateNotice.CopyFailed': `Não foi possível copiar. Selecione o comando e copie-o manualmente.`,
  'Automation.UpdateNotice.CopyCommand': `Copiar o comando`,
  'Automation.UpdateNotice.ScoopCommand': `Comando de atualização do Scoop`,
  'Cli.UpdateInUse': `O InstallerClean está em uso, então não pode se atualizar agora.`,
  'Error.FolderWillNotGiveFilesBack': `Você pode salvar arquivos em {0}, mas não pode abri-los de novo, então o InstallerClean não vai mover arquivos para lá.`,
  'UpdateNotice.NeedsNetFramework48': `Esta versão precisa do .NET Framework 4.8. Instale-o pelo site da Microsoft, reinicie o PC e depois abra o InstallerClean para atualizar.`,
  'UpdateNotice.CannotInstallAutomatically': `O InstallerClean {0} não pode ser instalado automaticamente.`,
  'UpdateNotice.CopyCannotTell': `O InstallerClean não consegue saber se foi instalado pelo próprio instalador, então não pode se atualizar.`,
  'UpdateNotice.DownloadNetFramework48': `Baixe o .NET Framework 4.8 no site da Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Baixe o .NET Framework 4.8 no site da Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `Esta versão precisa do .NET Framework 4.8. Instale-o pelo site da Microsoft, reinicie o PC e depois execute o InstallerClean de novo para atualizar.`,
  'Cli.ReportPrompt': `Enviar um relatório anônimo desta execução? Ele está salvo em {0}. Digite ? para ver o que ele contém. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `este gráfico em {0}`,
  'Cli.ReportIntro': `O relatório adiciona o seu resultado a {0}, que mostra quanto espaço as pessoas estão recuperando com o InstallerClean. Ele também contém estes detalhes técnicos, que me ajudam a encontrar bugs:`,
  'Cli.ReportInFull': `O relatório completo é exibido abaixo.`,
  'Cli.ReportSent': `Relatório enviado. Obrigado.`,
  'Cli.ReportNotSent': `Relatório não enviado.`,
  'Cli.ReportCouldNotBeSent': `Não foi possível enviar o relatório. Ele está guardado em {0}.`,
  'Cli.ReportWaiting': `Enviando um relatório pendente desde uma execução anterior.`,
  'Cli.UpdateRunningNewer': `{0} será executado com o InstallerClean {1}. Ao final da execução, ele substituirá esta cópia.`,
  'Cli.UpdateNotRun': `Não foi possível executar a versão mais recente.`,
  'UpdateNotice.CheckingDownload': `Verificando o download...`,
  'Cli.MutexLostDelete': `Interrompido após excluir {0} de {1} {2}: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. Execute o mesmo comando novamente. Código de saída 2 (parcial).`,
  'Cli.MutexLostMove': `Interrompido após mover {0} de {1} {2} para {3}: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. Execute o mesmo comando novamente. Código de saída 2 (parcial).`,
  'Cli.CoverLostNoWorkDelete': `Interrompido antes de excluir qualquer arquivo: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. Execute o mesmo comando novamente. Código de saída 75 (transitório).`,
  'Cli.CoverLostNoWorkMove': `Interrompido antes de mover qualquer arquivo: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. Execute o mesmo comando novamente. Código de saída 75 (transitório).`,
  'Cli.UpdateNoAnswer': `Sem resposta após um minuto, então o InstallerClean se atualiza sem perguntar, como quando não há ninguém para responder.`,
  'Cli.ReportNoAnswer': `Sem resposta após um minuto.`,
  'Startup.PlantedConfigRefusal': `O InstallerClean não vai iniciar porque há um arquivo chamado {0} ao lado dele, e o InstallerClean não vem com nenhum. Exclua esse arquivo e abra o InstallerClean novamente.\n\n{1}`,
  'Startup.NeedsNetFramework48': `O InstallerClean precisa do .NET Framework 4.8. Instale-o pelo site da Microsoft, reinicie o PC e depois abra o InstallerClean de novo.`,
  'Cli.NeedsNetFramework48': `O InstallerClean precisa do .NET Framework 4.8. Instale-o pelo site da Microsoft, reinicie o PC e depois execute o InstallerClean de novo.`,
  'Window.Notices.Title': `Avisos de terceiros`,
  'About.Link.Notices': `Avisos de terceiros`,
  'Automation.About.Notices.HelpText': `Mostra as licenças das fontes, dos ícones e do código que o InstallerClean inclui.`,
  'Cli.Help.Notices': `  installerclean-cli --notices   Mostra os avisos de terceiros`,
  'Startup.NeedsWindows10Version1607': `O InstallerClean precisa do Windows 10 versão 1607 ou posterior, ou do Windows 11.`,
  'Cli.ReportCancelledWhileSending': `Cancelado durante o envio do relatório. Ele pode ter chegado mesmo assim.`,
  'UpdateNotice.WhatsNew': `Novidades`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Abre as versões do InstallerClean no github no seu navegador, da mais recente para a mais antiga.`,
  'About.Link.WhatsNew': `Novidades desta versão`,
  'Automation.About.WhatsNew.HelpText': `Abre a página desta versão no github no seu navegador.`,
  'Body.PendingReboot.InstallerServiceRunning': `O Windows Installer ainda está em execução, como acontece por alguns minutos depois que um programa é instalado, atualizado ou removido, e enquanto a janela de um instalador continuar aberta. Até que ele pare, o InstallerClean não vai mover nem excluir nada. Feche qualquer instalador que esteja aberto, aguarde alguns minutos e depois clique em Reanalisar.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Erro: o Windows Installer ainda está em execução, como acontece por alguns minutos depois que um programa é instalado, atualizado ou removido, e enquanto a janela de um instalador continuar aberta. /m e /d ficam bloqueados até que ele pare. Tente de novo daqui a alguns minutos.`,
  'Error.FileLeftInHand': `O InstallerClean separou este arquivo para uma última verificação, e o Windows não o deixou devolver o arquivo ao lugar. Ele está em {0}. A próxima análise tenta de novo.`,
  'Status.WaitingForInstaller': `Aguardando o Windows Installer terminar...`,
  'Status.CheckingAgain': `Verificando de novo os arquivos restantes...`,
  'Error.DeleteStoppedTitle': `Exclusão interrompida`,
  'Error.BatchEnded.RecordsKeptChanging': `O InstallerClean parou porque os registros do Windows Installer mudavam o tempo todo enquanto ele verificava os arquivos, o que acontece enquanto programas estão sendo instalados ou atualizados. Os arquivos que ele já tinha movido ou excluído continuam movidos ou excluídos. O restante não foi tocado.`,
  'Error.BatchEnded.WatchUnavailable': `O InstallerClean parou porque o Windows não o deixou monitorar as chaves do registro onde o Windows Installer guarda seus registros, então ele não consegue saber se esses registros mudam enquanto trabalha. Os arquivos que ele já tinha movido ou excluído continuam movidos ou excluídos. O restante não foi tocado.`,
  'Error.BatchEnded.InHandFolderUnavailable': `O InstallerClean não conseguiu criar uma pasta de que precisa dentro de {InstallerFolder} (erro do Windows {0}), então não moveu nem excluiu nada. Tente de novo. Se isso continuar acontecendo, por favor, me conte usando Relatar um problema em Sobre, informando o número do erro.`,
  'Cli.WaitingForInstaller': `Aguardando o Windows Installer terminar. O InstallerClean continua sozinho quando ele terminar.`,
  'Cli.CheckingAgain': `Verificando de novo os arquivos restantes.`,
  'Cli.BatchEnded.WaitBoundReached': `Erro: o Windows Installer ficou ocupado por 30 minutos, então o InstallerClean parou. Os arquivos que ele já tinha movido ou excluído continuam movidos ou excluídos. O restante não foi tocado. Execute o comando de novo mais tarde para continuar.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Erro: os registros do Windows Installer mudavam o tempo todo enquanto o InstallerClean verificava os arquivos, o que acontece enquanto programas estão sendo instalados ou atualizados, então ele parou. Os arquivos que ele já tinha movido ou excluído continuam movidos ou excluídos. O restante não foi tocado. Tente de novo quando as instalações terminarem.`,
  'Cli.BatchEnded.WatchUnavailable': `Erro: o Windows não deixou o InstallerClean monitorar as chaves do registro onde o Windows Installer guarda seus registros, então ele não consegue saber se esses registros mudam enquanto trabalha, e parou. Os arquivos que ele já tinha movido ou excluído continuam movidos ou excluídos. O restante não foi tocado.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Erro: o InstallerClean não conseguiu criar uma pasta de que precisa dentro de {InstallerFolder} (erro do Windows {0}), então não moveu nem excluiu nada.`,
  'Cli.BatchEnded.AccessRefused': `Erro: o Windows negou ao InstallerClean permissão para verificar se o Windows Installer estava ocupado, então ele parou. Os arquivos que ele já tinha movido ou excluído continuam movidos ou excluídos. O restante não foi tocado.`,
  'Status.WaitingForUnfinishedInstall': `Aguardando uma instalação que não terminou. Se nada estiver sendo instalado, cancele e reinicie o Windows.`,
  'Cli.ScanPutBack': `Esta análise devolveu para {InstallerFolder} arquivos de instalação que uma operação anterior de Mover ou Excluir tinha separado e não tinha devolvido: {0}`,
  'Cli.PutBackPutBack': `O InstallerClean devolveu para {InstallerFolder} arquivos de instalação que uma operação anterior de Mover ou Excluir tinha separado e não tinha devolvido: {0}`,
  'Cli.PutBackAdminRightsNeeded': `O InstallerClean precisa de privilégios de administrador para devolver arquivos para {InstallerFolder} e não está sendo executado como administrador, então não devolveu nada. Nada foi alterado. Execute-o novamente a partir de um prompt como administrador.`,
  'Cli.PutBackTooManyArguments': `Erro: argumento extra inesperado '{0}'. /putback não aceita outros argumentos.`,
  'Cli.PutBackStoppedPartWay': `O InstallerClean não conseguiu terminar de devolver os arquivos de instalação que uma operação anterior de Mover ou Excluir tinha separado na pasta temporária dele em {InstallerFolder}. Ele tenta de novo sempre que faz uma análise.`,
  'Summary.LeftInHand.Singular': `O InstallerClean não conseguiu devolver este arquivo de instalação para {InstallerFolder}: {0}\nAntes de mover ou excluir um arquivo, o InstallerClean o separa na pasta temporária dele ali para uma última verificação. Uma operação anterior de Mover ou Excluir deixou este arquivo ali, e o Windows Installer ainda pode precisar dele para reparar, alterar ou remover um programa.\nVocê mesmo pode movê-lo de volta para {InstallerFolder}. Se o Windows disser que já existe ali um arquivo com o mesmo nome, escolha “Ignorar este arquivo”. O InstallerClean também tenta devolvê-lo sempre que faz uma análise.`,
  'Summary.LeftInHand.Plural': `O InstallerClean não conseguiu devolver estes arquivos de instalação para {InstallerFolder}: {0}\nAntes de mover ou excluir um arquivo, o InstallerClean o separa na pasta temporária dele ali para uma última verificação. Uma operação anterior de Mover ou Excluir deixou estes arquivos ali, e o Windows Installer ainda pode precisar deles para reparar, alterar ou remover um programa.\nVocê mesmo pode movê-los de volta para {InstallerFolder}. Se o Windows disser que já existem ali arquivos com os mesmos nomes, escolha “Ignorar estes arquivos”. O InstallerClean também tenta devolvê-los sempre que faz uma análise.`,
  'Cli.ScanLeftInHand.Singular': `Esta análise não conseguiu devolver este arquivo de instalação para {InstallerFolder}: {0}. Antes de mover ou excluir um arquivo, o InstallerClean o separa na pasta temporária dele ali para uma última verificação; uma operação anterior de Mover ou Excluir deixou este arquivo ali, e o Windows Installer ainda pode precisar dele. Você mesmo pode movê-lo de volta para {InstallerFolder}; se o Windows disser que já existe ali um arquivo com o mesmo nome, escolha “Ignorar este arquivo”. O InstallerClean também tenta de novo sempre que faz uma análise.`,
  'Cli.ScanLeftInHand.Plural': `Esta análise não conseguiu devolver estes arquivos de instalação para {InstallerFolder}: {0}. Antes de mover ou excluir um arquivo, o InstallerClean o separa na pasta temporária dele ali para uma última verificação; uma operação anterior de Mover ou Excluir deixou estes arquivos ali, e o Windows Installer ainda pode precisar deles. Você mesmo pode movê-los de volta para {InstallerFolder}; se o Windows disser que já existem ali arquivos com os mesmos nomes, escolha “Ignorar estes arquivos”. O InstallerClean também tenta de novo sempre que faz uma análise.`,
  'Cli.PutBackLeftInHand.Singular': `O InstallerClean não conseguiu devolver este arquivo de instalação para {InstallerFolder}: {0}. Antes de mover ou excluir um arquivo, o InstallerClean o separa na pasta temporária dele ali para uma última verificação; uma operação anterior de Mover ou Excluir deixou este arquivo ali, e o Windows Installer ainda pode precisar dele. Você mesmo pode movê-lo de volta para {InstallerFolder}; se o Windows disser que já existe ali um arquivo com o mesmo nome, escolha “Ignorar este arquivo”. O InstallerClean também tenta de novo sempre que faz uma análise.`,
  'Cli.PutBackLeftInHand.Plural': `O InstallerClean não conseguiu devolver estes arquivos de instalação para {InstallerFolder}: {0}. Antes de mover ou excluir um arquivo, o InstallerClean o separa na pasta temporária dele ali para uma última verificação; uma operação anterior de Mover ou Excluir deixou estes arquivos ali, e o Windows Installer ainda pode precisar deles. Você mesmo pode movê-los de volta para {InstallerFolder}; se o Windows disser que já existem ali arquivos com os mesmos nomes, escolha “Ignorar estes arquivos”. O InstallerClean também tenta de novo sempre que faz uma análise.`,
  'Cli.PutBackNoTurn': `Esta execução não devolveu nada: outra execução do InstallerClean ainda estava devolvendo arquivos para {InstallerFolder} quando esta parou de esperar por ela.`,
  'Status.WaitingForAPutBack': `Aguardando o InstallerClean terminar de devolver arquivos de uma operação anterior de Mover ou Excluir...`,
  'Cli.WaitingForAPutBack': `Aguardando outra execução do InstallerClean terminar de devolver arquivos para {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Outra execução do InstallerClean ainda estava devolvendo arquivos para {InstallerFolder}, então esta análise continuou sem esperar que ela terminasse.`,
  'Error.FileKeptChanging.Singular': `Este arquivo não parava de mudar enquanto o InstallerClean trabalhava com ele, então foi deixado onde estava. Tente mais tarde.`,
  'Error.FileKeptChanging.Plural': `Estes arquivos não paravam de mudar enquanto o InstallerClean trabalhava com eles, então foram deixados onde estavam. Tente mais tarde.`,
  'Error.SourceIsReparsePoint.Plural': `Estes arquivos estão armazenados de um jeito especial em que o InstallerClean não mexe, então foram deixados de lado.`,
  'Error.CandidateOutsideCache.Plural': `Estes arquivos não estão diretamente dentro da pasta do Windows Installer, então foram deixados de lado.`,
  'Completion.SpareCopy.Singular': `Você pode excluir a cópia extra de um arquivo de instalação que o InstallerClean deixou na sua pasta de backup: {0}\nO arquivo em si não foi movido e continua em {InstallerFolder}. O Windows não deixou o InstallerClean excluir a cópia.`,
  'Completion.SpareCopy.Plural': `Você pode excluir as cópias extras de arquivos de instalação que o InstallerClean deixou na sua pasta de backup: {0}\nOs arquivos em si não foram movidos e continuam em {InstallerFolder}. O Windows não deixou o InstallerClean excluir as cópias.`,
  'Cli.SpareCopy.Singular': `Você pode excluir a cópia extra de um arquivo de instalação que o InstallerClean deixou na sua pasta de backup: {0}. O arquivo em si não foi movido e continua em {InstallerFolder}. O Windows não deixou o InstallerClean excluir a cópia.`,
  'Cli.SpareCopy.Plural': `Você pode excluir as cópias extras de arquivos de instalação que o InstallerClean deixou na sua pasta de backup: {0}. Os arquivos em si não foram movidos e continuam em {InstallerFolder}. O Windows não deixou o InstallerClean excluir as cópias.`,
  'Error.SpareCopyStayed.Singular': `O InstallerClean não conseguiu mover este arquivo, porque o Windows não o deixou remover a própria cópia anterior da pasta de backup.`,
  'Error.SpareCopyStayed.Plural': `O InstallerClean não conseguiu mover estes arquivos, porque o Windows não o deixou remover as próprias cópias anteriores da pasta de backup.`,
  'Completion.FollowUpNote': `Este é um relatório complementar ao primeiro relatório deste PC. Naquela primeira execução, alguns arquivos precisaram ser deixados de lado porque o Windows Installer talvez estivesse ocupado ou tivesse tarefas esperando uma reinicialização. Este relatório mostra como foi a execução de hoje, para que eu possa ver se desta vez deu para limpar esses arquivos.`,
  'Completion.ReportPanel.FollowUp': `Quantos arquivos a sua primeira execução deixou de lado e por quê (só em um raro relatório complementar)`,
  'Cli.FollowUpReportPrompt': `Enviar um relatório anônimo complementar ao primeiro relatório deste PC? Naquela primeira execução, alguns arquivos precisaram ser deixados de lado porque o Windows Installer talvez estivesse ocupado ou tivesse tarefas esperando uma reinicialização. Este relatório mostra como foi a execução de hoje. Ele está salvo em {0}. Digite ? para ver o que ele contém. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `O InstallerClean não conseguiu terminar de devolver os arquivos de instalação que uma operação anterior de Mover ou Excluir tinha separado na pasta temporária dele em {InstallerFolder}. Ele tenta de novo sempre que faz uma análise.`,
  'Status.WaitingForInstallerService': `Aguardando o Windows Installer parar...`,
  'Status.InstallerService.StillRunning': `O Windows Installer ainda está em execução neste PC. Normalmente ele para sozinho em poucos minutos, e então o InstallerClean continua.`,
  'Status.InstallerService.SetupWindow': `Se o Windows Update estiver instalando atualizações, deixe-o terminar. Se a janela de instalação de algum programa estiver aberta, conclua a instalação ou feche a janela.`,
  'Status.InstallerService.OrCancel': `Ou cancele e tente mais tarde.`,
  'Status.WaitingSoFar': `Tempo de espera até agora: {0}`,
  'Cli.WaitingForInstallerService': `Aguardando o Windows Installer parar. Normalmente ele para sozinho em poucos minutos, e então o InstallerClean continua. Se o Windows Update estiver instalando atualizações, deixe-o terminar. Se a janela de instalação de algum programa estiver aberta, conclua a instalação ou feche a janela. Ou pressione Ctrl+C para cancelar e tente mais tarde.`,
  'Cli.WaitingForUnfinishedInstall': `Aguardando uma instalação que não terminou. Se nada estiver sendo instalado, pressione Ctrl+C e reinicie o Windows.`,
  'UpdateNotice.UpdateNowNote': `O InstallerClean será fechado, atualizado, aberto novamente e fará uma nova análise.`,
  'Error.DestinationLinkRefused': `{0} leva a {1} por meio de um link, e o Windows não permite que o InstallerClean use links como este no momento. Escolha {1} como pasta de backup.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} passa por um link, e o Windows não permite que o InstallerClean use links como este no momento. Feche o InstallerClean, abra-o de novo e escolha a pasta outra vez, ou escolha uma pasta que não esteja atrás de um link.`,
  'Cli.DestinationLinkRefused': `Não é possível usar {0} como pasta de backup: ela leva a {1} por meio de um link que o Windows não permite que o InstallerClean use no momento. Use {1} no lugar.`,
  'Cli.DestinationLinkRefusedNoFolder': `Não é possível usar {0} como pasta de backup: ela passa por um link que o Windows não permite que o InstallerClean use no momento. Execute o InstallerClean de novo ou use uma pasta que não esteja atrás de um link.`,
  'Status.SettingsNotRead': `Desta vez o InstallerClean não conseguiu ler as configurações salvas, então sua pasta de backup e suas outras escolhas não aparecem. Feche o InstallerClean e abra-o de novo para recuperá-las.`,
  'Cli.CoverLostFailedDelete.Singular': `Interrompido sem excluir nenhum arquivo: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. O arquivo listado acima não pôde ser excluído. Execute o mesmo comando novamente. Código de saída 1 (falha).`,
  'Cli.CoverLostFailedDelete.Plural': `Interrompido sem excluir nenhum arquivo: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. Os {0} arquivos listados acima não puderam ser excluídos. Execute o mesmo comando novamente. Código de saída 1 (falha).`,
  'Cli.CoverLostFailedMove.Singular': `Interrompido sem mover nenhum arquivo: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. O arquivo listado acima não pôde ser movido. Execute o mesmo comando novamente. Código de saída 1 (falha).`,
  'Cli.CoverLostFailedMove.Plural': `Interrompido sem mover nenhum arquivo: o InstallerClean não podia mais ter certeza de que nenhum outro InstallerClean estava agindo. Os {0} arquivos listados acima não puderam ser movidos. Execute o mesmo comando novamente. Código de saída 1 (falha).`,
};

// Satellite-only .One override(s). NOT in the neutral; appended before </root>.
// check-resx-parity.mjs allows each because its base (the .Plural sibling, or the
// flat key itself) is in the neutral, and the value's {N} set matches the base's.
// pt counts 0 and 1 as "one" (CategoryFor's fr/pt branch), so .One fires at 0 and 1.
// The found, deleted and moved lines inflect the past participle at one, and every
// Cli line here inflects the post-nominal adjective desnecessário, the progress lines
// (Deleting/Moving) included. The *CancelledSummary keys do NOT get an override:
// their form is selected on the total ({1}) but any participle would have to agree
// with the acted-on count ({0}), a different number, so they use a count-invariant
// "X cancelada após <infinitive> {0} de {1} {2}" that reads correctly at every count.
const OVERRIDES = {
  'Cli.FoundOrphans.One': `Foi encontrado {0} {1} desnecessário para limpar ({2}).`,
  'Cli.DeletingFiles.One': `Excluindo {0} {1} desnecessário...`,
  'Cli.DeletedFiles.One': `Foi excluído permanentemente {0} {1} desnecessário.`,
  'Cli.MovingFiles.One': `Movendo {0} {1} desnecessário para {2}...`,
  'Cli.MovedFiles.One': `Foi movido {0} {1} desnecessário.`,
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
