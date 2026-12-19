; InstallerClean installer language and message definitions, factored out of
; InstallerClean.iss so the main script stays on install logic and each added
; language touches only this file. Pulled in with #include.
;
; Save it as UTF-8. It carries non-ASCII overrides for many languages (CJK,
; Cyrillic, accented Latin), and a Unicode file pulled in with #include must be
; UTF-8, with or without a BOM.
[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "indonesian"; MessagesFile: "Languages\Indonesian.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "italian"; MessagesFile: "Languages\Italian.isl"
Name: "dutch"; MessagesFile: "compiler:Languages\Dutch.isl"
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "vietnamese"; MessagesFile: "Languages\Vietnamese.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "ukrainian"; MessagesFile: "compiler:Languages\Ukrainian.isl"
Name: "japanese"; MessagesFile: "Languages\Japanese.isl"
; Where no entry carries the exact language Windows displays, Inno takes the
; first entry with the same primary language, and for Chinese only one whose
; default ANSI code page also matches: 936 for Simplified (China, Singapore),
; 950 for Traditional (Taiwan, Hong Kong, Macau). So Chinese (Singapore) gets
; Simplified, and Hong Kong and Macau get Traditional, in either order of these
; two lines.
Name: "chinesetraditional"; MessagesFile: "Languages\ChineseTraditional.isl"
Name: "chinesesimplified"; MessagesFile: "Languages\ChineseSimplified.isl"
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"

; The Finished lines are standard Inno [Messages], overridden per language with
; the language-name prefix. They must live here, NOT in [CustomMessages]:
; [CustomMessages] entries are only reachable via {cm:Name} and would not
; override the wizard's own text. Each language's .isl supplies the rest of
; the wizard.
[Messages]
english.FinishedHeadingLabel=Setup complete
english.FinishedLabel=InstallerClean has been installed on your computer.
english.ClickFinish=Click Finish to close setup.

indonesian.FinishedHeadingLabel=Pemasangan selesai
indonesian.FinishedLabel=InstallerClean telah dipasang di komputer Anda.
indonesian.ClickFinish=Klik Selesai untuk menutup pemasangan.

german.FinishedHeadingLabel=Installation abgeschlossen
german.FinishedLabel=InstallerClean wurde auf Ihrem Computer installiert.
german.ClickFinish=Klicken Sie auf 'Fertigstellen', um die Installation zu beenden.

spanish.FinishedHeadingLabel=Instalación completada
spanish.FinishedLabel=InstallerClean se ha instalado en tu equipo.
spanish.ClickFinish=Haz clic en Finalizar para cerrar la instalación.

french.FinishedHeadingLabel=Installation terminée
french.FinishedLabel=InstallerClean a été installé sur votre ordinateur.
french.ClickFinish=Cliquez sur Terminer pour fermer l'installation.

italian.FinishedHeadingLabel=Installazione completata
italian.FinishedLabel=InstallerClean è stato installato nel computer.
italian.ClickFinish=Per chiudere l'installazione seleziona 'Fine'.

dutch.FinishedHeadingLabel=Installatie voltooid
dutch.FinishedLabel=InstallerClean is op uw computer geïnstalleerd.
dutch.ClickFinish=Klik op Voltooien om de installatie af te sluiten.

polish.FinishedHeadingLabel=Instalacja zakończona
polish.FinishedLabel=InstallerClean został zainstalowany na tym komputerze.
polish.ClickFinish=Kliknij Zakończ, aby zamknąć instalator.

brazilianportuguese.FinishedHeadingLabel=Instalação concluída
brazilianportuguese.FinishedLabel=O InstallerClean foi instalado no seu computador.
brazilianportuguese.ClickFinish=Clique em Concluir para fechar a instalação.

vietnamese.FinishedHeadingLabel=Cài đặt hoàn tất
vietnamese.FinishedLabel=InstallerClean đã được cài đặt lên máy tính của bạn.
vietnamese.ClickFinish=Bấm Hoàn tất để đóng trình cài đặt.

turkish.FinishedHeadingLabel=Kurulum tamamlandı
turkish.FinishedLabel=InstallerClean bilgisayarınıza kuruldu.
turkish.ClickFinish=Kurulumu kapatmak için Bitti'ye tıklayın.

russian.FinishedHeadingLabel=Установка завершена
russian.FinishedLabel=InstallerClean установлен на ваш компьютер.
russian.ClickFinish=Нажмите «Завершить», чтобы закрыть программу установки.

ukrainian.FinishedHeadingLabel=Встановлення завершено
ukrainian.FinishedLabel=InstallerClean встановлено на ваш комп'ютер.
ukrainian.ClickFinish=Натисніть «Готово», щоб закрити майстер встановлення.

japanese.FinishedHeadingLabel=セットアップ完了
japanese.FinishedLabel=InstallerClean がお使いのコンピューターにインストールされました。
japanese.ClickFinish=セットアップを終了するには「完了」を選択してください。

chinesetraditional.FinishedHeadingLabel=安裝完成
chinesetraditional.FinishedLabel=InstallerClean 已安裝在您的電腦上。
chinesetraditional.ClickFinish=按「完成」以結束安裝程式。

chinesesimplified.FinishedHeadingLabel=安装完成
chinesesimplified.FinishedLabel=InstallerClean 已安装在您的计算机上。
chinesesimplified.ClickFinish=单击“完成”以关闭安装程序。

korean.FinishedHeadingLabel=설치 완료
korean.FinishedLabel=InstallerClean이 컴퓨터에 설치되었습니다.
korean.ClickFinish=설치를 마치려면 '마침'을 클릭하세요.

; The single-instance mutex (Global\InstallerClean_SingleInstance) is shared by
; the GUI and the CLI, so Setup and Uninstall can legitimately find InstallerClean
; "running" with nothing visible on screen: a command-line or scheduled-task run
; holds the same mutex. Inno's default text only says "close all instances", which
; strands the user in that case, so these overrides name both processes and point
; at Task Manager. Kept here rather than in each .isl so every language stays in one place.
english.SetupAppRunningError=InstallerClean is still running, so Setup cannot continue.%n%nThis may be the app window, or a command-line or scheduled-task run working in the background. Close the window, or end InstallerClean.exe and installerclean-cli.exe in Task Manager, then click OK to continue, or Cancel to exit.
english.UninstallAppRunningError=InstallerClean is still running, so it cannot be removed.%n%nThis may be the app window, or a command-line or scheduled-task run working in the background. Close the window, or end InstallerClean.exe and installerclean-cli.exe in Task Manager, then click OK to continue, or Cancel to exit.

indonesian.SetupAppRunningError=InstallerClean masih berjalan, sehingga pemasangan tidak dapat diteruskan.%n%nIni bisa berupa jendela aplikasi, atau proses baris perintah atau tugas terjadwal yang berjalan di latar belakang. Tutup jendela tersebut, atau akhiri InstallerClean.exe dan installerclean-cli.exe di Task Manager, lalu klik Oke untuk meneruskan, atau Batal untuk keluar.
indonesian.UninstallAppRunningError=InstallerClean masih berjalan, sehingga tidak dapat dihapus.%n%nIni bisa berupa jendela aplikasi, atau proses baris perintah atau tugas terjadwal yang berjalan di latar belakang. Tutup jendela tersebut, atau akhiri InstallerClean.exe dan installerclean-cli.exe di Task Manager, lalu klik Oke untuk meneruskan, atau Batal untuk keluar.

german.SetupAppRunningError=InstallerClean wird noch ausgeführt, daher kann das Setup nicht fortgesetzt werden.%n%nDies kann das App-Fenster sein oder ein im Hintergrund laufender Vorgang über die Befehlszeile oder eine geplante Aufgabe. Schließen Sie das Fenster oder beenden Sie InstallerClean.exe und installerclean-cli.exe im Task-Manager, und klicken Sie dann auf OK, um fortzufahren, oder auf Abbrechen, um zu beenden.
german.UninstallAppRunningError=InstallerClean wird noch ausgeführt, daher kann es nicht deinstalliert werden.%n%nDies kann das App-Fenster sein oder ein im Hintergrund laufender Vorgang über die Befehlszeile oder eine geplante Aufgabe. Schließen Sie das Fenster oder beenden Sie InstallerClean.exe und installerclean-cli.exe im Task-Manager, und klicken Sie dann auf OK, um fortzufahren, oder auf Abbrechen, um zu beenden.

spanish.SetupAppRunningError=InstallerClean se está ejecutando, por lo que la instalación no puede continuar.%n%nPuede ser la ventana de la aplicación, o una ejecución en segundo plano desde la línea de comandos o una tarea programada. Cierra la ventana, o finaliza InstallerClean.exe e installerclean-cli.exe en el Administrador de tareas, y luego haz clic en Aceptar para continuar, o en Cancelar para salir.
spanish.UninstallAppRunningError=InstallerClean se está ejecutando, por lo que no se puede desinstalar.%n%nPuede ser la ventana de la aplicación, o una ejecución en segundo plano desde la línea de comandos o una tarea programada. Cierra la ventana, o finaliza InstallerClean.exe e installerclean-cli.exe en el Administrador de tareas, y luego haz clic en Aceptar para continuar, o en Cancelar para salir.

french.SetupAppRunningError=InstallerClean est toujours en cours d'exécution, l'installation ne peut donc pas continuer.%n%nIl peut s'agir de la fenêtre de l'application, ou d'une exécution en arrière-plan via la ligne de commande ou une tâche planifiée. Fermez la fenêtre, ou arrêtez InstallerClean.exe et installerclean-cli.exe dans le Gestionnaire des tâches, puis cliquez sur OK pour continuer ou sur Annuler pour quitter.
french.UninstallAppRunningError=InstallerClean est toujours en cours d'exécution, il ne peut donc pas être désinstallé.%n%nIl peut s'agir de la fenêtre de l'application, ou d'une exécution en arrière-plan via la ligne de commande ou une tâche planifiée. Fermez la fenêtre, ou arrêtez InstallerClean.exe et installerclean-cli.exe dans le Gestionnaire des tâches, puis cliquez sur OK pour continuer ou sur Annuler pour quitter.

italian.SetupAppRunningError=InstallerClean è ancora in esecuzione, quindi l'installazione non può continuare.%n%nPotrebbe essere la finestra dell'applicazione, oppure un'esecuzione in background dalla riga di comando o da un'attività pianificata. Chiudi la finestra, oppure termina InstallerClean.exe e installerclean-cli.exe in Gestione attività, quindi fai clic su OK per continuare o su Annulla per uscire.
italian.UninstallAppRunningError=InstallerClean è ancora in esecuzione, quindi non può essere disinstallato.%n%nPotrebbe essere la finestra dell'applicazione, oppure un'esecuzione in background dalla riga di comando o da un'attività pianificata. Chiudi la finestra, oppure termina InstallerClean.exe e installerclean-cli.exe in Gestione attività, quindi fai clic su OK per continuare o su Annulla per uscire.

dutch.SetupAppRunningError=InstallerClean wordt nog uitgevoerd, dus de installatie kan niet doorgaan.%n%nDit kan het venster van de app zijn, of een run via de opdrachtregel of een geplande taak die op de achtergrond werkt. Sluit het venster, of beëindig InstallerClean.exe en installerclean-cli.exe in Taakbeheer, en klik daarna op OK om door te gaan of op Annuleren om af te sluiten.
dutch.UninstallAppRunningError=InstallerClean wordt nog uitgevoerd, dus het kan niet worden verwijderd.%n%nDit kan het venster van de app zijn, of een run via de opdrachtregel of een geplande taak die op de achtergrond werkt. Sluit het venster, of beëindig InstallerClean.exe en installerclean-cli.exe in Taakbeheer, en klik daarna op OK om door te gaan of op Annuleren om af te sluiten.

polish.SetupAppRunningError=InstallerClean jest nadal uruchomiony, więc instalacja nie może być kontynuowana.%n%nMoże to być okno aplikacji albo proces działający w tle z wiersza polecenia lub zaplanowanego zadania. Zamknij okno lub zakończ InstallerClean.exe i installerclean-cli.exe w Menedżerze zadań, a następnie kliknij OK, aby kontynuować, lub Anuluj, aby zakończyć.
polish.UninstallAppRunningError=InstallerClean jest nadal uruchomiony, więc nie można go odinstalować.%n%nMoże to być okno aplikacji albo proces działający w tle z wiersza polecenia lub zaplanowanego zadania. Zamknij okno lub zakończ InstallerClean.exe i installerclean-cli.exe w Menedżerze zadań, a następnie kliknij OK, aby kontynuować, lub Anuluj, aby zakończyć.

brazilianportuguese.SetupAppRunningError=O InstallerClean ainda está em execução, portanto a instalação não pode continuar.%n%nPode ser a janela do aplicativo, ou uma execução em segundo plano pela linha de comando ou por uma tarefa agendada. Feche a janela, ou finalize o InstallerClean.exe e o installerclean-cli.exe no Gerenciador de Tarefas e clique em OK para continuar, ou em Cancelar para sair.
brazilianportuguese.UninstallAppRunningError=O InstallerClean ainda está em execução, portanto não pode ser desinstalado.%n%nPode ser a janela do aplicativo, ou uma execução em segundo plano pela linha de comando ou por uma tarefa agendada. Feche a janela, ou finalize o InstallerClean.exe e o installerclean-cli.exe no Gerenciador de Tarefas e clique em OK para continuar, ou em Cancelar para sair.

vietnamese.SetupAppRunningError=InstallerClean vẫn đang chạy nên không thể tiếp tục cài đặt.%n%nĐó có thể là cửa sổ ứng dụng, hoặc một tiến trình dòng lệnh hay tác vụ đã lên lịch đang chạy ẩn. Hãy đóng cửa sổ, hoặc kết thúc InstallerClean.exe và installerclean-cli.exe trong Trình quản lý Tác vụ, rồi nhấn OK để tiếp tục, hoặc nhấn Hủy để thoát.
vietnamese.UninstallAppRunningError=InstallerClean vẫn đang chạy nên không thể gỡ cài đặt.%n%nĐó có thể là cửa sổ ứng dụng, hoặc một tiến trình dòng lệnh hay tác vụ đã lên lịch đang chạy ẩn. Hãy đóng cửa sổ, hoặc kết thúc InstallerClean.exe và installerclean-cli.exe trong Trình quản lý Tác vụ, rồi nhấn OK để tiếp tục, hoặc nhấn Hủy để thoát.

turkish.SetupAppRunningError=InstallerClean hâlâ çalışıyor, bu nedenle kurulum devam edemiyor.%n%nBu, uygulama penceresi ya da arka planda çalışan bir komut satırı veya zamanlanmış görev işlemi olabilir. Pencereyi kapatın ya da Görev Yöneticisi'nde InstallerClean.exe ve installerclean-cli.exe işlemlerini sonlandırın, ardından devam etmek için Tamam'a, çıkmak için İptal'e tıklayın.
turkish.UninstallAppRunningError=InstallerClean hâlâ çalışıyor, bu nedenle kaldırılamıyor.%n%nBu, uygulama penceresi ya da arka planda çalışan bir komut satırı veya zamanlanmış görev işlemi olabilir. Pencereyi kapatın ya da Görev Yöneticisi'nde InstallerClean.exe ve installerclean-cli.exe işlemlerini sonlandırın, ardından devam etmek için Tamam'a, çıkmak için İptal'e tıklayın.

russian.SetupAppRunningError=InstallerClean по-прежнему запущен, поэтому установка не может быть продолжена.%n%nЭто может быть окно приложения или фоновый процесс, запущенный из командной строки либо запланированной задачей. Закройте окно или завершите процессы InstallerClean.exe и installerclean-cli.exe в Диспетчере задач, затем нажмите «OK», чтобы продолжить, или «Отмена», чтобы выйти.
russian.UninstallAppRunningError=InstallerClean по-прежнему запущен, поэтому его нельзя удалить.%n%nЭто может быть окно приложения или фоновый процесс, запущенный из командной строки либо запланированной задачей. Закройте окно или завершите процессы InstallerClean.exe и installerclean-cli.exe в Диспетчере задач, затем нажмите «OK», чтобы продолжить, или «Отмена», чтобы выйти.

ukrainian.SetupAppRunningError=InstallerClean все ще працює, тому встановлення не може бути продовжено.%n%nЦе може бути вікно програми або фоновий процес, запущений із командного рядка чи запланованим завданням. Закрийте вікно або завершіть процеси InstallerClean.exe та installerclean-cli.exe у Диспетчері завдань, потім натисніть «OK», щоб продовжити, або «Скасувати», щоб вийти.
ukrainian.UninstallAppRunningError=InstallerClean все ще працює, тому його не можна видалити.%n%nЦе може бути вікно програми або фоновий процес, запущений із командного рядка чи запланованим завданням. Закрийте вікно або завершіть процеси InstallerClean.exe та installerclean-cli.exe у Диспетчері завдань, потім натисніть «OK», щоб продовжити, або «Скасувати», щоб вийти.

japanese.SetupAppRunningError=InstallerClean がまだ実行中のため、セットアップを続行できません。%n%nアプリのウィンドウのほか、コマンドラインやスケジュールされたタスクによるバックグラウンド処理の可能性もあります。ウィンドウを閉じるか、タスク マネージャーで InstallerClean.exe と installerclean-cli.exe を終了してから、「OK」を選択して続行するか、「キャンセル」を選択して終了してください。
japanese.UninstallAppRunningError=InstallerClean がまだ実行中のため、アンインストールできません。%n%nアプリのウィンドウのほか、コマンドラインやスケジュールされたタスクによるバックグラウンド処理の可能性もあります。ウィンドウを閉じるか、タスク マネージャーで InstallerClean.exe と installerclean-cli.exe を終了してから、「OK」を選択して続行するか、「キャンセル」を選択して終了してください。

chinesetraditional.SetupAppRunningError=InstallerClean 仍在執行，因此安裝無法繼續。%n%n這可能是應用程式視窗，也可能是在背景執行的命令列或排定的工作。請關閉該視窗，或在工作管理員中結束 InstallerClean.exe 和 installerclean-cli.exe，然後按「確定」繼續，或按「取消」離開。
chinesetraditional.UninstallAppRunningError=InstallerClean 仍在執行，因此無法解除安裝。%n%n這可能是應用程式視窗，也可能是在背景執行的命令列或排定的工作。請關閉該視窗，或在工作管理員中結束 InstallerClean.exe 和 installerclean-cli.exe，然後按「確定」繼續，或按「取消」離開。

chinesesimplified.SetupAppRunningError=InstallerClean 仍在运行，因此安装无法继续。%n%n这可能是应用程序窗口，也可能是在后台运行的命令行或计划任务进程。请关闭该窗口，或在任务管理器中结束 InstallerClean.exe 和 installerclean-cli.exe，然后点击“确定”继续，或点击“取消”退出。
chinesesimplified.UninstallAppRunningError=InstallerClean 仍在运行，因此无法卸载。%n%n这可能是应用程序窗口，也可能是在后台运行的命令行或计划任务进程。请关闭该窗口，或在任务管理器中结束 InstallerClean.exe 和 installerclean-cli.exe，然后点击“确定”继续，或点击“取消”退出。

korean.SetupAppRunningError=InstallerClean이 아직 실행 중이므로 설치를 계속할 수 없습니다.%n%n앱 창일 수도 있고, 백그라운드에서 실행 중인 명령줄 또는 예약 작업 프로세스일 수도 있습니다. 창을 닫거나 작업 관리자에서 InstallerClean.exe 및 installerclean-cli.exe를 종료한 다음 [확인]을 클릭하여 계속하거나 [취소]를 클릭하여 종료하세요.
korean.UninstallAppRunningError=InstallerClean이 아직 실행 중이므로 제거할 수 없습니다.%n%n앱 창일 수도 있고, 백그라운드에서 실행 중인 명령줄 또는 예약 작업 프로세스일 수도 있습니다. 창을 닫거나 작업 관리자에서 InstallerClean.exe 및 installerclean-cli.exe를 종료한 다음 [확인]을 클릭하여 계속하거나 [취소]를 클릭하여 종료하세요.

[CustomMessages]
; Shown by the uninstaller where files an earlier Move or Delete left in InstallerClean's
; temporary folder inside the Installer folder are still there once it has tried to put them
; back. Each takes the same four values: %1 how many files, %2 the temporary folder itself
; (C:\Windows\Installer\InstallerClean-temp), %3 the Installer folder, and %4 the files' names
; as a list (UninstallListSeparator and UninstallListLastSeparator). Uncounted where a folder
; would not list, so no count and no name is given.
english.UninstallFileLeftNoTask=One file - %4 - is in the wrong folder. An earlier Move or Delete was cut short while it was working on that file, and InstallerClean couldn't move it back while it was being uninstalled.%n%nIt belongs in %3, with the other files left alone, but is now inside %2. You'll need to move it back yourself.
indonesian.UninstallFileLeftNoTask=Satu file (%4) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya terhenti saat sedang mengerjakan file itu, dan InstallerClean tidak bisa memindahkannya kembali selama penghapusan instalasi berlangsung.%n%nFile itu seharusnya berada di %3, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam %2. Anda perlu memindahkannya kembali sendiri.
german.UninstallFileLeftNoTask=Eine Datei (%4) liegt im falschen Ordner. Ein früheres Verschieben oder Löschen wurde abgebrochen, während es mit dieser Datei beschäftigt war, und InstallerClean konnte sie während der Deinstallation nicht zurücklegen.%n%nSie gehört nach %3, zu den übrigen unangetasteten Dateien, liegt aber jetzt in %2. Sie müssen sie selbst zurückverschieben.
spanish.UninstallFileLeftNoTask=Un archivo (%4) está en la carpeta equivocada. Una operación anterior de Mover o Eliminar se interrumpió mientras trabajaba con ese archivo, y InstallerClean no pudo devolverlo mientras se desinstalaba.%n%nDebe estar en %3, con los demás archivos dejados en paz, pero ahora está dentro de %2. Tendrás que devolverlo tú mismo.
french.UninstallFileLeftNoTask=Un fichier (%4) se trouve dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer a été interrompue pendant qu'elle traitait ce fichier, et InstallerClean n'a pas pu le remettre en place pendant sa désinstallation.%n%nIl doit se trouver dans %3, avec les autres fichiers laissés de côté, mais il est maintenant dans %2. Vous devrez le remettre en place vous-même.
italian.UninstallFileLeftNoTask=Un file (%4) si trova nella cartella sbagliata. Un precedente Sposta o Elimina è stato interrotto mentre lavorava su quel file, e InstallerClean non è riuscito a rimetterlo al suo posto durante la disinstallazione.%n%nAppartiene a %3, insieme agli altri file non toccati, ma ora si trova dentro %2. Dovrai rimetterlo al suo posto tu stesso.
dutch.UninstallFileLeftNoTask=Eén bestand (%4) staat in de verkeerde map. Een eerder Verplaatsen of Verwijderen is afgebroken terwijl het met dat bestand bezig was, en InstallerClean kon het niet terugzetten tijdens het verwijderen van InstallerClean zelf.%n%nHet hoort in %3, bij de andere ongemoeid gelaten bestanden, maar staat nu in %2. Je moet het zelf terugzetten.
polish.UninstallFileLeftNoTask=Jeden plik (%4) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń została przerwana podczas pracy z tym plikiem, a InstallerClean nie zdołał go przenieść z powrotem podczas odinstalowywania.%n%nPowinien być w %3, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w %2. Musisz przenieść go z powrotem samodzielnie.
brazilianportuguese.UninstallFileLeftNoTask=Um arquivo (%4) está na pasta errada. Uma operação anterior de Mover ou Excluir foi interrompida enquanto trabalhava com esse arquivo, e o InstallerClean não conseguiu devolvê-lo durante a desinstalação.%n%nEle pertence a %3, junto com os outros arquivos deixados de lado, mas agora está dentro de %2. Você precisará devolvê-lo por conta própria.
vietnamese.UninstallFileLeftNoTask=Một tệp (%4) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã bị dừng giữa chừng khi đang xử lý tệp đó, và InstallerClean không thể chuyển nó trở lại trong lúc đang được gỡ cài đặt.%n%nTệp này thuộc về %3, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong %2. Bạn sẽ cần tự chuyển nó trở lại.
turkish.UninstallFileLeftNoTask=Bir dosya (%4) yanlış klasörde. Önceki bir Taşı veya Sil işlemi bu dosyayla uğraşırken yarıda kesildi ve InstallerClean kaldırılırken dosyayı geri koyamadı.%n%nBu dosya, olduğu gibi bırakılan diğer dosyalarla birlikte %3 klasöründe olmalı, ancak şu anda %2 içinde. Dosyayı kendiniz geri koymanız gerekecek.
russian.UninstallFileLeftNoTask=Один файл (%4) находится не в той папке. Предыдущая операция «Переместить» или «Удалить» была прервана во время работы с этим файлом, и InstallerClean не смог вернуть его во время своего удаления.%n%nОн должен находиться в %3, вместе с остальными файлами, оставленными без изменений, но сейчас лежит в %2. Вам придётся вернуть его самостоятельно.
ukrainian.UninstallFileLeftNoTask=Один файл (%4) перебуває не в тій папці. Попередня операція «Перемістити» або «Видалити» була перервана під час роботи з цим файлом, і InstallerClean не зміг повернути його під час власного видалення.%n%nВін має бути в %3, разом з іншими файлами, залишеними без змін, але зараз лежить у %2. Вам доведеться повернути його самостійно.
japanese.UninstallFileLeftNoTask=1 個のファイル（%4）が誤ったフォルダーにあります。以前の移動または削除が、そのファイルを処理している途中で中断され、アンインストール中は InstallerClean が元に戻せませんでした。%n%nこのファイルは、そのままにしたほかのファイルと一緒に %3 にあるべきですが、現在は %2 の中にあります。ご自身で戻していただく必要があります。
chinesetraditional.UninstallFileLeftNoTask=有 1 個檔案（%4）位於錯誤的資料夾中。先前的一次移動或刪除在處理該檔案時被中斷，解除安裝期間 InstallerClean 未能把它移回。%n%n它應當與其他原樣保留的檔案一起位於 %3，但現在在 %2 中。您需要自行把它移回。
chinesesimplified.UninstallFileLeftNoTask=有 1 个文件（%4）位于错误的文件夹中。先前的一次移动或删除在处理该文件时被中断，卸载期间 InstallerClean 未能把它移回。%n%n它应当与其他原样保留的文件一起位于 %3，但现在在 %2 中。您需要自己把它移回。
korean.UninstallFileLeftNoTask=파일 1개(%4)가 잘못된 폴더에 있습니다. 이전의 이동 또는 삭제가 그 파일을 처리하던 도중에 중단되었으며, 제거하는 동안에는 InstallerClean이 파일을 되돌려 놓지 못했습니다.%n%n이 파일은 그대로 둔 다른 파일들과 함께 %3에 있어야 하지만, 지금은 %2 안에 있습니다. 직접 되돌려 놓으셔야 합니다.
english.UninstallFilesLeftNoTask=%1 files - %4 - are in the wrong folder. An earlier Move or Delete was cut short while it was working on those files, and InstallerClean couldn't move them back while it was being uninstalled.%n%nThey belong in %3, with the other files left alone, but are now inside %2. You'll need to move them back yourself.
indonesian.UninstallFilesLeftNoTask=%1 file (%4) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya terhenti saat sedang mengerjakan file-file itu, dan InstallerClean tidak bisa memindahkannya kembali selama penghapusan instalasi berlangsung.%n%nFile-file itu seharusnya berada di %3, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam %2. Anda perlu memindahkannya kembali sendiri.
german.UninstallFilesLeftNoTask=%1 Dateien (%4) liegen im falschen Ordner. Ein früheres Verschieben oder Löschen wurde abgebrochen, während es mit diesen Dateien beschäftigt war, und InstallerClean konnte sie während der Deinstallation nicht zurücklegen.%n%nSie gehören nach %3, zu den übrigen unangetasteten Dateien, liegen aber jetzt in %2. Sie müssen sie selbst zurückverschieben.
spanish.UninstallFilesLeftNoTask=%1 archivos (%4) están en la carpeta equivocada. Una operación anterior de Mover o Eliminar se interrumpió mientras trabajaba con esos archivos, y InstallerClean no pudo devolverlos mientras se desinstalaba.%n%nDeben estar en %3, con los demás archivos dejados en paz, pero ahora están dentro de %2. Tendrás que devolverlos tú mismo.
french.UninstallFilesLeftNoTask=%1 fichiers (%4) se trouvent dans le mauvais dossier. Une précédente opération Déplacer ou Supprimer a été interrompue pendant qu'elle traitait ces fichiers, et InstallerClean n'a pas pu les remettre en place pendant sa désinstallation.%n%nIls doivent se trouver dans %3, avec les autres fichiers laissés de côté, mais ils sont maintenant dans %2. Vous devrez les remettre en place vous-même.
italian.UninstallFilesLeftNoTask=%1 file (%4) si trovano nella cartella sbagliata. Un precedente Sposta o Elimina è stato interrotto mentre lavorava su quei file, e InstallerClean non è riuscito a rimetterli al loro posto durante la disinstallazione.%n%nAppartengono a %3, insieme agli altri file non toccati, ma ora si trovano dentro %2. Dovrai rimetterli al loro posto tu stesso.
dutch.UninstallFilesLeftNoTask=%1 bestanden (%4) staan in de verkeerde map. Een eerder Verplaatsen of Verwijderen is afgebroken terwijl het met die bestanden bezig was, en InstallerClean kon ze niet terugzetten tijdens het verwijderen van InstallerClean zelf.%n%nZe horen in %3, bij de andere ongemoeid gelaten bestanden, maar staan nu in %2. Je moet ze zelf terugzetten.
polish.UninstallFilesLeftNoTask=Liczba plików w niewłaściwym folderze: %1 (%4). Wcześniejsza operacja Przenieś lub Usuń została przerwana podczas pracy z tymi plikami, a InstallerClean nie zdołał ich przenieść z powrotem podczas odinstalowywania.%n%nPowinny być w %3, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w %2. Musisz przenieść je z powrotem samodzielnie.
brazilianportuguese.UninstallFilesLeftNoTask=%1 arquivos (%4) estão na pasta errada. Uma operação anterior de Mover ou Excluir foi interrompida enquanto trabalhava com esses arquivos, e o InstallerClean não conseguiu devolvê-los durante a desinstalação.%n%nEles pertencem a %3, junto com os outros arquivos deixados de lado, mas agora estão dentro de %2. Você precisará devolvê-los por conta própria.
vietnamese.UninstallFilesLeftNoTask=%1 tệp (%4) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã bị dừng giữa chừng khi đang xử lý các tệp đó, và InstallerClean không thể chuyển chúng trở lại trong lúc đang được gỡ cài đặt.%n%nCác tệp này thuộc về %3, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong %2. Bạn sẽ cần tự chuyển chúng trở lại.
turkish.UninstallFilesLeftNoTask=%1 dosya (%4) yanlış klasörde. Önceki bir Taşı veya Sil işlemi bu dosyalarla uğraşırken yarıda kesildi ve InstallerClean kaldırılırken dosyaları geri koyamadı.%n%nBu dosyalar, olduğu gibi bırakılan diğer dosyalarla birlikte %3 klasöründe olmalı, ancak şu anda %2 içinde. Dosyaları kendiniz geri koymanız gerekecek.
russian.UninstallFilesLeftNoTask=Файлов не в той папке: %1 (%4). Предыдущая операция «Переместить» или «Удалить» была прервана во время работы с этими файлами, и InstallerClean не смог вернуть их во время своего удаления.%n%nОни должны находиться в %3, вместе с остальными файлами, оставленными без изменений, но сейчас лежат в %2. Вам придётся вернуть их самостоятельно.
ukrainian.UninstallFilesLeftNoTask=Кількість файлів не в тій папці: %1 (%4). Попередня операція «Перемістити» або «Видалити» була перервана під час роботи з цими файлами, і InstallerClean не зміг повернути їх під час власного видалення.%n%nВони мають бути в %3, разом з іншими файлами, залишеними без змін, але зараз лежать у %2. Вам доведеться повернути їх самостійно.
japanese.UninstallFilesLeftNoTask=%1 個のファイル（%4）が誤ったフォルダーにあります。以前の移動または削除が、それらのファイルを処理している途中で中断され、アンインストール中は InstallerClean が元に戻せませんでした。%n%nこれらのファイルは、そのままにしたほかのファイルと一緒に %3 にあるべきですが、現在は %2 の中にあります。ご自身で戻していただく必要があります。
chinesetraditional.UninstallFilesLeftNoTask=有 %1 個檔案（%4）位於錯誤的資料夾中。先前的一次移動或刪除在處理這些檔案時被中斷，解除安裝期間 InstallerClean 未能把它們移回。%n%n它們應當與其他原樣保留的檔案一起位於 %3，但現在在 %2 中。您需要自行把它們移回。
chinesesimplified.UninstallFilesLeftNoTask=有 %1 个文件（%4）位于错误的文件夹中。先前的一次移动或删除在处理这些文件时被中断，卸载期间 InstallerClean 未能把它们移回。%n%n它们应当与其他原样保留的文件一起位于 %3，但现在在 %2 中。您需要自己把它们移回。
korean.UninstallFilesLeftNoTask=파일 %1개(%4)가 잘못된 폴더에 있습니다. 이전의 이동 또는 삭제가 그 파일들을 처리하던 도중에 중단되었으며, 제거하는 동안에는 InstallerClean이 파일들을 되돌려 놓지 못했습니다.%n%n이 파일들은 그대로 둔 다른 파일들과 함께 %3에 있어야 하지만, 지금은 %2 안에 있습니다. 직접 되돌려 놓으셔야 합니다.
english.UninstallFilesUncountedNoTask=InstallerClean couldn't look through its own folder, %2, for files an earlier Move or Delete left there, so some may still be in the wrong folder.%n%nAny .msi or .msp files in there belong in %3, with the other files left alone. You'll need to move them back yourself.
indonesian.UninstallFilesUncountedNoTask=InstallerClean tidak bisa memeriksa folder miliknya sendiri, %2, untuk mencari file yang ditinggalkan proses Pindahkan atau Hapus sebelumnya, jadi mungkin masih ada yang berada di folder yang salah.%n%nFile .msi atau .msp apa pun di sana seharusnya berada di %3, bersama file lain yang dibiarkan apa adanya. Anda perlu memindahkannya kembali sendiri.
german.UninstallFilesUncountedNoTask=InstallerClean konnte seinen eigenen Ordner %2 nicht nach Dateien durchsuchen, die ein früheres Verschieben oder Löschen dort zurückgelassen hat, daher liegen möglicherweise noch Dateien im falschen Ordner.%n%nAlle .msi- oder .msp-Dateien dort gehören nach %3, zu den übrigen unangetasteten Dateien. Sie müssen sie selbst zurückverschieben.
spanish.UninstallFilesUncountedNoTask=InstallerClean no pudo examinar su propia carpeta, %2, en busca de archivos que una operación anterior de Mover o Eliminar dejó allí, así que puede que algunos sigan en la carpeta equivocada.%n%nLos archivos .msi o .msp que haya allí deben estar en %3, con los demás archivos dejados en paz. Tendrás que devolverlos tú mismo.
french.UninstallFilesUncountedNoTask=InstallerClean n'a pas pu parcourir son propre dossier, %2, à la recherche de fichiers qu'une précédente opération Déplacer ou Supprimer y a laissés, donc certains sont peut-être encore dans le mauvais dossier.%n%nLes fichiers .msi ou .msp qui s'y trouvent doivent être dans %3, avec les autres fichiers laissés de côté. Vous devrez les remettre en place vous-même.
italian.UninstallFilesUncountedNoTask=InstallerClean non è riuscito a esaminare la propria cartella, %2, alla ricerca di file lasciati lì da un precedente Sposta o Elimina, quindi alcuni potrebbero trovarsi ancora nella cartella sbagliata.%n%nGli eventuali file .msi o .msp presenti appartengono a %3, insieme agli altri file non toccati. Dovrai rimetterli al loro posto tu stesso.
dutch.UninstallFilesUncountedNoTask=InstallerClean kon zijn eigen map, %2, niet doorzoeken op bestanden die een eerder Verplaatsen of Verwijderen daar heeft achtergelaten, dus sommige staan mogelijk nog in de verkeerde map.%n%nAlle .msi- of .msp-bestanden daar horen in %3, bij de andere ongemoeid gelaten bestanden. Je moet ze zelf terugzetten.
polish.UninstallFilesUncountedNoTask=InstallerClean nie zdołał przeszukać własnego folderu %2 pod kątem plików, które wcześniejsza operacja Przenieś lub Usuń tam zostawiła, więc niektóre mogą nadal być w niewłaściwym folderze.%n%nWszystkie pliki .msi lub .msp w tym folderze powinny być w %3, razem z pozostałymi plikami pozostawionymi bez zmian. Musisz przenieść je z powrotem samodzielnie.
brazilianportuguese.UninstallFilesUncountedNoTask=O InstallerClean não conseguiu examinar a própria pasta, %2, em busca de arquivos que uma operação anterior de Mover ou Excluir deixou ali, então alguns podem ainda estar na pasta errada.%n%nOs arquivos .msi ou .msp que houver ali pertencem a %3, junto com os outros arquivos deixados de lado. Você precisará devolvê-los por conta própria.
vietnamese.UninstallFilesUncountedNoTask=InstallerClean không thể xem thư mục riêng của nó, %2, để tìm các tệp mà một lần Chuyển hoặc Xóa trước đó đã để lại ở đó, nên có thể một số tệp vẫn đang nằm sai thư mục.%n%nMọi tệp .msi hoặc .msp ở đó đều thuộc về %3, cùng với các tệp khác được để nguyên. Bạn sẽ cần tự chuyển chúng trở lại.
turkish.UninstallFilesUncountedNoTask=InstallerClean, kendi klasörü olan %2 içinde önceki bir Taşı veya Sil işleminin bıraktığı dosyaları arayamadı, bu yüzden bazı dosyalar hâlâ yanlış klasörde olabilir.%n%nOrada bulunan .msi veya .msp dosyaları, olduğu gibi bırakılan diğer dosyalarla birlikte %3 klasöründe olmalıdır. Dosyaları kendiniz geri koymanız gerekecek.
russian.UninstallFilesUncountedNoTask=InstallerClean не смог просмотреть собственную папку %2 в поисках файлов, оставленных там предыдущей операцией «Переместить» или «Удалить», поэтому некоторые файлы могут по-прежнему находиться не в той папке.%n%nВсе файлы .msi и .msp в ней должны находиться в %3, вместе с остальными файлами, оставленными без изменений. Вам придётся вернуть их самостоятельно.
ukrainian.UninstallFilesUncountedNoTask=InstallerClean не зміг переглянути власну папку %2 у пошуках файлів, залишених там попередньою операцією «Перемістити» або «Видалити», тож деякі файли можуть і досі перебувати не в тій папці.%n%nУсі файли .msi та .msp у ній мають бути в %3, разом з іншими файлами, залишеними без змін. Вам доведеться повернути їх самостійно.
japanese.UninstallFilesUncountedNoTask=InstallerClean は、以前の移動または削除が残したファイルを探すため自身のフォルダー %2 を調べることができませんでした。そのため、誤ったフォルダーにまだファイルが残っている可能性があります。%n%nそのフォルダー内の .msi ファイルや .msp ファイルは、そのままにしたほかのファイルと一緒に %3 にあるべきものです。ご自身で戻していただく必要があります。
chinesetraditional.UninstallFilesUncountedNoTask=InstallerClean 未能查看它自己的資料夾 %2，該資料夾中可能有先前的一次移動或刪除留下的檔案，因此有些檔案可能仍在錯誤的資料夾中。%n%n其中的 .msi 或 .msp 檔案都應當與其他原樣保留的檔案一起位於 %3。您需要自行把它們移回。
chinesesimplified.UninstallFilesUncountedNoTask=InstallerClean 未能查看它自己的文件夹 %2，该文件夹中可能有先前的一次移动或删除留下的文件，因此有些文件可能仍在错误的文件夹中。%n%n其中的 .msi 或 .msp 文件都应当与其他原样保留的文件一起位于 %3。您需要自己把它们移回。
korean.UninstallFilesUncountedNoTask=InstallerClean이 이전의 이동 또는 삭제가 남겨 둔 파일을 찾기 위해 자체 폴더 %2을(를) 살펴보지 못했으므로, 일부 파일이 아직 잘못된 폴더에 있을 수 있습니다.%n%n그 안의 .msi 또는 .msp 파일은 그대로 둔 다른 파일들과 함께 %3에 있어야 합니다. 직접 되돌려 놓으셔야 합니다.
; The uninstall window's status line while the command line moves back what an earlier Move or
; Delete left in InstallerClean's temporary folder, shown only where that folder is in the
; Installer folder.
english.UninstallPuttingBack=Moving back any files an earlier Move or Delete left in the wrong folder...
indonesian.UninstallPuttingBack=Memindahkan kembali file yang ditinggalkan proses Pindahkan atau Hapus sebelumnya di folder yang salah...
german.UninstallPuttingBack=Dateien, die ein früheres Verschieben oder Löschen im falschen Ordner zurückgelassen hat, werden zurückgelegt...
spanish.UninstallPuttingBack=Devolviendo los archivos que una operación anterior de Mover o Eliminar dejó en la carpeta equivocada...
french.UninstallPuttingBack=Remise en place des fichiers qu'une précédente opération Déplacer ou Supprimer a laissés dans le mauvais dossier...
italian.UninstallPuttingBack=Rimessa a posto dei file lasciati nella cartella sbagliata da un precedente Sposta o Elimina...
dutch.UninstallPuttingBack=Bestanden terugzetten die een eerder Verplaatsen of Verwijderen in de verkeerde map heeft achtergelaten...
polish.UninstallPuttingBack=Przenoszenie z powrotem plików, które wcześniejsza operacja Przenieś lub Usuń zostawiła w niewłaściwym folderze...
brazilianportuguese.UninstallPuttingBack=Devolvendo os arquivos que uma operação anterior de Mover ou Excluir deixou na pasta errada...
vietnamese.UninstallPuttingBack=Đang chuyển trở lại các tệp mà một lần Chuyển hoặc Xóa trước đó đã để ở sai thư mục...
turkish.UninstallPuttingBack=Önceki bir Taşı veya Sil işleminin yanlış klasörde bıraktığı dosyalar geri taşınıyor...
russian.UninstallPuttingBack=Возврат файлов, которые предыдущая операция «Переместить» или «Удалить» оставила не в той папке...
ukrainian.UninstallPuttingBack=Повернення файлів, які попередня операція «Перемістити» або «Видалити» залишила не в тій папці...
japanese.UninstallPuttingBack=以前の移動または削除が誤ったフォルダーに残したファイルを戻しています...
chinesetraditional.UninstallPuttingBack=正在移回先前的一次移動或刪除留在錯誤資料夾中的檔案...
chinesesimplified.UninstallPuttingBack=正在移回先前的一次移动或删除留在错误文件夹中的文件…
korean.UninstallPuttingBack=이전의 이동 또는 삭제가 잘못된 폴더에 남겨 둔 파일을 되돌려 놓는 중...
; How the uninstaller joins the files' names: UninstallListSeparator joins each name to those
; before it, and UninstallListLastSeparator joins the last; %1 is the list so far and %2 the
; next name. English reads "a.msi, b.msp and c.msi".
english.UninstallListSeparator=%1, %2
indonesian.UninstallListSeparator=%1, %2
german.UninstallListSeparator=%1, %2
spanish.UninstallListSeparator=%1, %2
french.UninstallListSeparator=%1, %2
italian.UninstallListSeparator=%1, %2
dutch.UninstallListSeparator=%1, %2
polish.UninstallListSeparator=%1, %2
brazilianportuguese.UninstallListSeparator=%1, %2
vietnamese.UninstallListSeparator=%1, %2
turkish.UninstallListSeparator=%1, %2
russian.UninstallListSeparator=%1, %2
ukrainian.UninstallListSeparator=%1, %2
japanese.UninstallListSeparator=%1、%2
chinesetraditional.UninstallListSeparator=%1、%2
chinesesimplified.UninstallListSeparator=%1、%2
korean.UninstallListSeparator=%1, %2
english.UninstallListLastSeparator=%1 and %2
indonesian.UninstallListLastSeparator=%1 dan %2
german.UninstallListLastSeparator=%1 und %2
spanish.UninstallListLastSeparator=%1 y %2
french.UninstallListLastSeparator=%1 et %2
italian.UninstallListLastSeparator=%1 e %2
dutch.UninstallListLastSeparator=%1 en %2
polish.UninstallListLastSeparator=%1 i %2
brazilianportuguese.UninstallListLastSeparator=%1 e %2
vietnamese.UninstallListLastSeparator=%1 và %2
turkish.UninstallListLastSeparator=%1 ve %2
russian.UninstallListLastSeparator=%1 и %2
ukrainian.UninstallListLastSeparator=%1 і %2
japanese.UninstallListLastSeparator=%1、%2
chinesetraditional.UninstallListLastSeparator=%1和%2
chinesesimplified.UninstallListLastSeparator=%1和%2
korean.UninstallListLastSeparator=%1 및 %2
; Shown where the PC does not have .NET Framework 4.8, and Setup stops: the sentence,
; then the link to Microsoft's installer on a line of its own.
english.NeedsNetFramework48=InstallerClean needs .NET Framework 4.8, and this PC doesn't have it. Install it from Microsoft, restart the PC, then run this setup again.%n%nDownload .NET Framework 4.8 from Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
indonesian.NeedsNetFramework48=InstallerClean memerlukan .NET Framework 4.8, dan PC ini belum memilikinya. Pasang dari Microsoft, mulai ulang PC, lalu jalankan program pemasangan ini lagi.%n%nUnduh .NET Framework 4.8 dari Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
german.NeedsNetFramework48=InstallerClean benötigt .NET Framework 4.8, das auf diesem PC nicht installiert ist. Installieren Sie es von Microsoft, starten Sie den PC neu und führen Sie dieses Setup dann erneut aus.%n%n.NET Framework 4.8 von Microsoft herunterladen:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
spanish.NeedsNetFramework48=InstallerClean necesita .NET Framework 4.8, y este PC no lo tiene. Instálalo desde Microsoft, reinicia el PC y luego vuelve a ejecutar este programa de instalación.%n%nDescarga .NET Framework 4.8 de Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
french.NeedsNetFramework48=InstallerClean nécessite .NET Framework 4.8, qui n'est pas installé sur ce PC. Installez-le depuis le site de Microsoft, redémarrez le PC, puis relancez ce programme d'installation.%n%nTélécharger .NET Framework 4.8 sur le site de Microsoft :%nhttps://go.microsoft.com/fwlink/?linkid=2088631
italian.NeedsNetFramework48=InstallerClean richiede .NET Framework 4.8, che non è presente in questo PC. Installalo dal sito di Microsoft, riavvia il PC, poi esegui di nuovo questo programma di installazione.%n%nScarica .NET Framework 4.8 da Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
dutch.NeedsNetFramework48=InstallerClean heeft .NET Framework 4.8 nodig, maar dat staat niet op deze pc. Installeer het van Microsoft, herstart de pc en voer deze installatie daarna opnieuw uit.%n%nDownload .NET Framework 4.8 van Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
polish.NeedsNetFramework48=InstallerClean wymaga .NET Framework 4.8, którego nie ma na tym komputerze. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem znów uruchom ten instalator.%n%nPobierz .NET Framework 4.8 ze strony Microsoftu:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
brazilianportuguese.NeedsNetFramework48=O InstallerClean precisa do .NET Framework 4.8, que não está instalado neste PC. Instale-o pelo site da Microsoft, reinicie o PC e depois execute este instalador de novo.%n%nBaixe o .NET Framework 4.8 no site da Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
vietnamese.NeedsNetFramework48=InstallerClean cần .NET Framework 4.8, nhưng PC này chưa có. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi chạy lại trình cài đặt này.%n%nTải .NET Framework 4.8 về từ Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
turkish.NeedsNetFramework48=InstallerClean için .NET Framework 4.8 gerekiyor ve bu bilgisayarda yüklü değil. Microsoft'tan yükleyin, bilgisayarı yeniden başlatın, ardından bu kurulumu yeniden çalıştırın.%n%n.NET Framework 4.8'i Microsoft'tan indirin:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
russian.NeedsNetFramework48=Для InstallerClean нужен .NET Framework 4.8, а на этом компьютере его нет. Установите его с сайта Microsoft, перезагрузите компьютер, а затем снова запустите эту программу установки.%n%nСкачать .NET Framework 4.8 с сайта Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
ukrainian.NeedsNetFramework48=Для InstallerClean потрібен .NET Framework 4.8, а на цьому комп'ютері його немає. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім знову запустіть цю програму встановлення.%n%nЗавантажити .NET Framework 4.8 з сайту Microsoft:%nhttps://go.microsoft.com/fwlink/?linkid=2088631
japanese.NeedsNetFramework48=InstallerClean には .NET Framework 4.8 が必要ですが、この PC にはインストールされていません。Microsoft からインストールして PC を再起動し、このセットアップをもう一度実行してください。%n%nMicrosoft から .NET Framework 4.8 をダウンロード：%nhttps://go.microsoft.com/fwlink/?linkid=2088631
chinesetraditional.NeedsNetFramework48=InstallerClean 需要 .NET Framework 4.8，但這台電腦尚未安裝。請從 Microsoft 安裝，重新啟動電腦，然後再次執行此安裝程式。%n%n從 Microsoft 下載 .NET Framework 4.8：%nhttps://go.microsoft.com/fwlink/?linkid=2088631
chinesesimplified.NeedsNetFramework48=InstallerClean 需要 .NET Framework 4.8，但这台电脑尚未安装。请从 Microsoft 安装它，重启电脑，然后再次运行此安装程序。%n%n从 Microsoft 下载 .NET Framework 4.8：%nhttps://go.microsoft.com/fwlink/?linkid=2088631
korean.NeedsNetFramework48=InstallerClean에는 .NET Framework 4.8이 필요하지만 이 PC에는 설치되어 있지 않습니다. Microsoft에서 설치하고 PC를 다시 시작한 다음 이 설치 프로그램을 다시 실행하세요.%n%nMicrosoft에서 .NET Framework 4.8 내려받기:%nhttps://go.microsoft.com/fwlink/?linkid=2088631

english.UninstallApp=Uninstall InstallerClean
english.LaunchApp=Launch InstallerClean

indonesian.UninstallApp=Hapus instalasi InstallerClean
indonesian.LaunchApp=Jalankan InstallerClean

german.UninstallApp=InstallerClean deinstallieren
german.LaunchApp=InstallerClean starten

spanish.UninstallApp=Desinstalar InstallerClean
spanish.LaunchApp=Ejecutar InstallerClean

french.UninstallApp=Désinstaller InstallerClean
french.LaunchApp=Lancer InstallerClean

italian.UninstallApp=Disinstalla InstallerClean
italian.LaunchApp=Esegui InstallerClean

dutch.UninstallApp=InstallerClean verwijderen
dutch.LaunchApp=InstallerClean starten

polish.UninstallApp=Odinstaluj InstallerClean
polish.LaunchApp=Uruchom InstallerClean

brazilianportuguese.UninstallApp=Desinstalar o InstallerClean
brazilianportuguese.LaunchApp=Executar o InstallerClean

vietnamese.UninstallApp=Gỡ cài đặt InstallerClean
vietnamese.LaunchApp=Khởi chạy InstallerClean

turkish.UninstallApp=InstallerClean'i kaldır
turkish.LaunchApp=InstallerClean'i çalıştır

russian.UninstallApp=Удалить InstallerClean
russian.LaunchApp=Запустить InstallerClean

ukrainian.UninstallApp=Видалити InstallerClean
ukrainian.LaunchApp=Запустити InstallerClean

japanese.UninstallApp=InstallerClean をアンインストール
japanese.LaunchApp=InstallerClean を起動

chinesetraditional.UninstallApp=解除安裝 InstallerClean
chinesetraditional.LaunchApp=啟動 InstallerClean

chinesesimplified.UninstallApp=卸载 InstallerClean
chinesesimplified.LaunchApp=启动 InstallerClean

korean.UninstallApp=InstallerClean 제거
korean.LaunchApp=InstallerClean 실행
