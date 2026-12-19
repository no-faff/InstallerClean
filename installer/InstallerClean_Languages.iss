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
; Shown by the uninstaller where files InstallerClean had set aside are still in its
; temporary folder inside the Installer folder once it has tried to put them back. Each takes the same three values: %1
; how many files, %2 where they are (a batch's folder, or the folder that holds every
; batch's where they are in more than one or the folder would not list), and %3 the
; Installer folder. Folders where the files are in more than one batch's folder; Uncounted
; where the folder would not list, so no count is given.
english.UninstallFileLeftNoTask=InstallerClean couldn't put 1 installer file back into %3. It is in %2.%n%nAn earlier Move or Delete didn't finish with this file and left it there, and Windows Installer may still need it to repair, change or remove a program.%n%nYou can move it back into %3 yourself. If Windows says a file with the same name is already there, choose Skip this file.
indonesian.UninstallFileLeftNoTask=InstallerClean tidak bisa mengembalikan 1 file penginstal ke %3. File itu ada di %2.%n%nSebelum memindahkan atau menghapus file, InstallerClean menyisihkannya di sana untuk satu pemeriksaan terakhir. Proses Pindahkan atau Hapus sebelumnya meninggalkan file ini di sana, dan Windows Installer mungkin masih memerlukannya untuk memperbaiki, mengubah, atau menghapus program.%n%nAnda bisa memindahkannya sendiri kembali ke %3. Kalau Windows menyatakan file dengan nama yang sama sudah ada di sana, pilih "Lewati file ini".
german.UninstallFileLeftNoTask=InstallerClean konnte 1 Installer-Datei nicht in %3 zurücklegen. Sie befindet sich in %2.%n%nBevor InstallerClean eine Datei verschiebt oder löscht, legt es sie dort für eine letzte Prüfung beiseite. Ein früheres Verschieben oder Löschen hat diese Datei dort zurückgelassen, und Windows Installer benötigt sie möglicherweise noch, um ein Programm zu reparieren, zu ändern oder zu entfernen.%n%nSie können sie selbst wieder in %3 verschieben. Wenn Windows meldet, dass dort bereits eine Datei mit demselben Namen vorhanden ist, wählen Sie „Diese Datei überspringen“.
spanish.UninstallFileLeftNoTask=InstallerClean no pudo devolver 1 archivo de instalación a %3. Está en %2.%n%nAntes de mover o eliminar un archivo, InstallerClean lo aparta allí para una última comprobación. Una operación anterior de Mover o Eliminar dejó este archivo allí, y puede que Windows Installer todavía lo necesite para reparar, cambiar o desinstalar un programa.%n%nPuedes moverlo tú mismo de vuelta a %3. Si Windows indica que ya hay allí un archivo con el mismo nombre, elige “Omitir este archivo”.
french.UninstallFileLeftNoTask=InstallerClean n'a pas pu remettre 1 fichier d'installation dans %3. Il se trouve dans %2.%n%nAvant de déplacer ou de supprimer un fichier, InstallerClean le met à part à cet endroit pour une dernière vérification. Une précédente opération Déplacer ou Supprimer y a laissé celui-ci, et Windows Installer peut encore en avoir besoin pour réparer, modifier ou désinstaller un programme.%n%nVous pouvez le replacer vous-même dans %3. Si Windows indique qu'un fichier du même nom s'y trouve déjà, choisissez « Ignorer ce fichier ».
italian.UninstallFileLeftNoTask=InstallerClean non è riuscito a rimettere 1 file di installazione in %3. Si trova in %2.%n%nPrima di spostare o eliminare un file, InstallerClean lo mette da parte lì per un ultimo controllo. Un precedente Sposta o Elimina ve l'ha lasciato, e Windows Installer potrebbe averne ancora bisogno per riparare, modificare o rimuovere un programma.%n%nPuoi rimetterlo tu stesso in %3. Se Windows segnala che esiste già un file con lo stesso nome, scegli "Ignora questo file".
dutch.UninstallFileLeftNoTask=InstallerClean kon 1 installatiebestand niet terugzetten in %3. Het staat in %2.%n%nVoordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand daar voor een laatste controle opzij. Een eerder Verplaatsen of Verwijderen heeft dit bestand daar laten staan, en Windows Installer heeft het mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.%n%nJe kunt het zelf terugzetten in %3. Als Windows meldt dat daar al een bestand met dezelfde naam staat, kies dan "Dit bestand overslaan".
polish.UninstallFileLeftNoTask=InstallerClean nie zdołał umieścić 1 pliku instalatora z powrotem w %3. Plik znajduje się w %2.%n%nZanim przeniesie lub usunie plik, InstallerClean odkłada go tam, aby sprawdzić go po raz ostatni. Wcześniejsza operacja Przenieś lub Usuń zostawiła tam ten plik, a Instalator Windows może go nadal potrzebować do naprawy, zmiany lub usunięcia programu.%n%nMożesz samodzielnie przenieść go z powrotem do %3. Jeśli Windows poinformuje, że plik o tej samej nazwie już tam jest, wybierz „Pomiń ten plik”.
brazilianportuguese.UninstallFileLeftNoTask=O InstallerClean não conseguiu devolver 1 arquivo de instalação para %3. Ele está em %2.%n%nAntes de mover ou excluir um arquivo, o InstallerClean o separa ali para uma última verificação. Uma operação anterior de Mover ou Excluir deixou este arquivo ali, e o Windows Installer ainda pode precisar dele para reparar, alterar ou remover um programa.%n%nVocê mesmo pode movê-lo de volta para %3. Se o Windows disser que já existe ali um arquivo com o mesmo nome, escolha “Ignorar este arquivo”.
vietnamese.UninstallFileLeftNoTask=InstallerClean không thể đưa 1 tệp cài đặt trở lại %3. Tệp đó nằm trong %2.%n%nTrước khi chuyển hoặc xóa một tệp, InstallerClean đặt tệp đó sang một bên ở đó để kiểm tra lần cuối. Một lần Chuyển hoặc Xóa trước đó đã để lại tệp này ở đó, và Windows Installer có thể vẫn cần nó để sửa chữa, thay đổi hoặc gỡ bỏ một chương trình.%n%nBạn có thể tự chuyển nó trở lại %3. Nếu Windows báo rằng một tệp cùng tên đã có ở đó, hãy chọn "Bỏ qua tệp này".
turkish.UninstallFileLeftNoTask=InstallerClean 1 yükleyici dosyasını %3 klasörüne geri koyamadı. Dosya %2 içinde.%n%nInstallerClean, bir dosyayı taşımadan ya da silmeden önce son bir denetim için onu orada kenara ayırır. Önceki bir Taşı veya Sil işlemi bu dosyayı orada bıraktı ve Windows Installer'ın bir programı onarmak, değiştirmek ya da kaldırmak için ona hâlâ ihtiyacı olabilir.%n%nDosyayı %3 klasörüne kendiniz geri taşıyabilirsiniz. Windows aynı adda bir dosyanın zaten orada olduğunu söylerse “Bu dosyayı atla” seçeneğini belirleyin.
russian.UninstallFileLeftNoTask=InstallerClean не смог вернуть 1 файл установщика в %3. Файл находится в %2.%n%nПрежде чем переместить или удалить файл, InstallerClean откладывает его туда для последней проверки. Предыдущая операция «Переместить» или «Удалить» оставила этот файл там, и он всё ещё может понадобиться Windows Installer, чтобы восстановить, изменить или удалить программу.%n%nВы можете сами переместить его обратно в %3. Если Windows сообщит, что файл с таким же именем там уже есть, выберите «Пропустить этот файл».
ukrainian.UninstallFileLeftNoTask=InstallerClean не зміг повернути 1 файл інсталятора до %3. Файл міститься в %2.%n%nПерш ніж перемістити або видалити файл, InstallerClean відкладає його туди для останньої перевірки. Попередня операція «Перемістити» або «Видалити» залишила цей файл там, і він досі може знадобитися Windows Installer, щоб відновити, змінити або видалити програму.%n%nВи можете самі перемістити його назад до %3. Якщо Windows повідомить, що файл із таким самим іменем там уже є, виберіть «Пропустити цей файл».
japanese.UninstallFileLeftNoTask=InstallerClean は 1 個のインストーラーファイルを %3 に戻せませんでした。ファイルは %2 にあります。%n%nInstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをそこに移しておきます。以前の移動または削除でこのファイルがそこに残されました。Windows Installer がプログラムの修復、変更、アンインストールのために、まだこのファイルを必要とする可能性があります。%n%nこのファイルは自分で %3 に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。
chinesetraditional.UninstallFileLeftNoTask=InstallerClean 無法把 1 個安裝程式檔案放回 %3。它位於 %2。%n%n在移動或刪除檔案之前，InstallerClean 會先把它移到一旁，放在那裡做最後一次檢查。先前的一次移動或刪除把這個檔案留在了那裡，而 Windows Installer 可能仍需要它來修復、變更或解除安裝程式。%n%n您可以自行把它移回 %3。如果 Windows 表示那裡已有同名的檔案，請選擇「跳過這個檔案」。
chinesesimplified.UninstallFileLeftNoTask=InstallerClean 无法把 1 个安装程序文件放回 %3。它位于 %2。%n%n在移动或删除文件之前，InstallerClean 会先把它移到一旁，放在那里做最后一次检查。先前的一次移动或删除把这个文件留在了那里，而 Windows Installer 可能仍需要它来修复、更改或卸载程序。%n%n您可以自己把它移回 %3。如果 Windows 提示那里已有同名文件，请选择“跳过该文件”。
korean.UninstallFileLeftNoTask=InstallerClean이 설치 관리자 파일 1개를 %3에 되돌려 놓지 못했습니다. 파일은 %2에 있습니다.%n%nInstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그곳에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일을 그곳에 남겨 두었으며, Windows Installer가 프로그램을 복구, 변경 또는 제거하는 데 아직 이 파일이 필요할 수 있습니다.%n%n이 파일을 직접 %3에 되돌려 놓을 수 있습니다. 같은 이름의 파일이 이미 있다고 Windows에 표시되면 [이 파일 건너뛰기]를 선택하세요.
english.UninstallFilesLeftNoTask=InstallerClean couldn't put %1 installer files back into %3. They are in %2.%n%nAn earlier Move or Delete didn't finish with these files and left them there, and Windows Installer may still need them to repair, change or remove a program.%n%nYou can move them back into %3 yourself. If Windows says files with the same names are already there, choose Skip these files.
indonesian.UninstallFilesLeftNoTask=InstallerClean tidak bisa mengembalikan %1 file penginstal ke %3. File-file itu ada di %2.%n%nSebelum memindahkan atau menghapus file, InstallerClean menyisihkannya di sana untuk satu pemeriksaan terakhir. Proses Pindahkan atau Hapus sebelumnya meninggalkan file-file ini di sana, dan Windows Installer mungkin masih memerlukannya untuk memperbaiki, mengubah, atau menghapus program.%n%nAnda bisa memindahkannya sendiri kembali ke %3. Kalau Windows menyatakan file dengan nama yang sama sudah ada di sana, pilih "Lewati file-file ini".
german.UninstallFilesLeftNoTask=InstallerClean konnte %1 Installer-Dateien nicht in %3 zurücklegen. Sie befinden sich in %2.%n%nBevor InstallerClean eine Datei verschiebt oder löscht, legt es sie dort für eine letzte Prüfung beiseite. Ein früheres Verschieben oder Löschen hat sie dort zurückgelassen, und Windows Installer benötigt sie möglicherweise noch, um ein Programm zu reparieren, zu ändern oder zu entfernen.%n%nSie können sie selbst wieder in %3 verschieben. Wenn Windows meldet, dass dort bereits Dateien mit denselben Namen vorhanden sind, wählen Sie „Diese Dateien überspringen“.
spanish.UninstallFilesLeftNoTask=InstallerClean no pudo devolver %1 archivos de instalación a %3. Están en %2.%n%nAntes de mover o eliminar un archivo, InstallerClean lo aparta allí para una última comprobación. Una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite para reparar, cambiar o desinstalar un programa.%n%nPuedes moverlos tú mismo de vuelta a %3. Si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”.
french.UninstallFilesLeftNoTask=InstallerClean n'a pas pu remettre %1 fichiers d'installation dans %3. Ils se trouvent dans %2.%n%nAvant de déplacer ou de supprimer un fichier, InstallerClean le met à part à cet endroit pour une dernière vérification. Une précédente opération Déplacer ou Supprimer y a laissé ceux-ci, et Windows Installer peut encore en avoir besoin pour réparer, modifier ou désinstaller un programme.%n%nVous pouvez les replacer vous-même dans %3. Si Windows indique que des fichiers portant les mêmes noms s'y trouvent déjà, choisissez « Ignorer ces fichiers ».
italian.UninstallFilesLeftNoTask=InstallerClean non è riuscito a rimettere %1 file di installazione in %3. Si trovano in %2.%n%nPrima di spostare o eliminare un file, InstallerClean lo mette da parte lì per un ultimo controllo. Un precedente Sposta o Elimina ve li ha lasciati, e Windows Installer potrebbe averne ancora bisogno per riparare, modificare o rimuovere un programma.%n%nPuoi rimetterli tu stesso in %3. Se Windows segnala che esistono già file con gli stessi nomi, scegli "Ignora questi file".
dutch.UninstallFilesLeftNoTask=InstallerClean kon %1 installatiebestanden niet terugzetten in %3. Ze staan in %2.%n%nVoordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand daar voor een laatste controle opzij. Een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.%n%nJe kunt ze zelf terugzetten in %3. Als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan "Deze bestanden overslaan".
polish.UninstallFilesLeftNoTask=Liczba plików instalatora, których InstallerClean nie zdołał umieścić z powrotem w %3: %1. Pliki znajdują się w %2.%n%nZanim przeniesie lub usunie plik, InstallerClean odkłada go tam, aby sprawdzić go po raz ostatni. Wcześniejsza operacja Przenieś lub Usuń zostawiła tam te pliki, a Instalator Windows może ich nadal potrzebować do naprawy, zmiany lub usunięcia programu.%n%nMożesz samodzielnie przenieść je z powrotem do %3. Jeśli Windows poinformuje, że pliki o tych samych nazwach już tam są, wybierz „Pomiń te pliki”.
brazilianportuguese.UninstallFilesLeftNoTask=O InstallerClean não conseguiu devolver %1 arquivos de instalação para %3. Eles estão em %2.%n%nAntes de mover ou excluir um arquivo, o InstallerClean o separa ali para uma última verificação. Uma operação anterior de Mover ou Excluir deixou estes arquivos ali, e o Windows Installer ainda pode precisar deles para reparar, alterar ou remover um programa.%n%nVocê mesmo pode movê-los de volta para %3. Se o Windows disser que já existem ali arquivos com os mesmos nomes, escolha “Ignorar estes arquivos”.
vietnamese.UninstallFilesLeftNoTask=InstallerClean không thể đưa %1 tệp cài đặt trở lại %3. Các tệp đó nằm trong %2.%n%nTrước khi chuyển hoặc xóa một tệp, InstallerClean đặt tệp đó sang một bên ở đó để kiểm tra lần cuối. Một lần Chuyển hoặc Xóa trước đó đã để lại các tệp này ở đó, và Windows Installer có thể vẫn cần chúng để sửa chữa, thay đổi hoặc gỡ bỏ một chương trình.%n%nBạn có thể tự chuyển chúng trở lại %3. Nếu Windows báo rằng các tệp cùng tên đã có ở đó, hãy chọn "Bỏ qua các tệp này".
turkish.UninstallFilesLeftNoTask=InstallerClean %1 yükleyici dosyasını %3 klasörüne geri koyamadı. Dosyalar %2 içinde.%n%nInstallerClean, bir dosyayı taşımadan ya da silmeden önce son bir denetim için onu orada kenara ayırır. Önceki bir Taşı veya Sil işlemi bu dosyaları orada bıraktı ve Windows Installer'ın bir programı onarmak, değiştirmek ya da kaldırmak için onlara hâlâ ihtiyacı olabilir.%n%nBu dosyaları %3 klasörüne kendiniz geri taşıyabilirsiniz. Windows aynı adlara sahip dosyaların zaten orada olduğunu söylerse “Bu dosyaları atla” seçeneğini belirleyin.
russian.UninstallFilesLeftNoTask=Количество файлов установщика, которые InstallerClean не смог вернуть в %3: %1. Они находятся в %2.%n%nПрежде чем переместить или удалить файл, InstallerClean откладывает его туда для последней проверки. Предыдущая операция «Переместить» или «Удалить» оставила их там, и они всё ещё могут понадобиться Windows Installer, чтобы восстановить, изменить или удалить программу.%n%nВы можете сами переместить их обратно в %3. Если Windows сообщит, что файлы с такими же именами там уже есть, выберите «Пропустить эти файлы».
ukrainian.UninstallFilesLeftNoTask=Кількість файлів інсталятора, які InstallerClean не зміг повернути до %3: %1. Вони містяться в %2.%n%nПерш ніж перемістити або видалити файл, InstallerClean відкладає його туди для останньої перевірки. Попередня операція «Перемістити» або «Видалити» залишила їх там, і вони досі можуть знадобитися Windows Installer, щоб відновити, змінити або видалити програму.%n%nВи можете самі перемістити їх назад до %3. Якщо Windows повідомить, що файли з такими самими іменами там уже є, виберіть «Пропустити ці файли».
japanese.UninstallFilesLeftNoTask=InstallerClean は %1 個のインストーラーファイルを %3 に戻せませんでした。ファイルは %2 にあります。%n%nInstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをそこに移しておきます。以前の移動または削除でこれらのファイルがそこに残されました。Windows Installer がプログラムの修復、変更、アンインストールのために、まだこれらのファイルを必要とする可能性があります。%n%nこれらのファイルは自分で %3 に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。
chinesetraditional.UninstallFilesLeftNoTask=InstallerClean 無法把 %1 個安裝程式檔案放回 %3。它們位於 %2。%n%n在移動或刪除檔案之前，InstallerClean 會先把它移到一旁，放在那裡做最後一次檢查。先前的一次移動或刪除把這些檔案留在了那裡，而 Windows Installer 可能仍需要它們來修復、變更或解除安裝程式。%n%n您可以自行把它們移回 %3。如果 Windows 表示那裡已有同名的檔案，請選擇「略過這些檔案」。
chinesesimplified.UninstallFilesLeftNoTask=InstallerClean 无法把 %1 个安装程序文件放回 %3。它们位于 %2。%n%n在移动或删除文件之前，InstallerClean 会先把它移到一旁，放在那里做最后一次检查。先前的一次移动或删除把这些文件留在了那里，而 Windows Installer 可能仍需要它们来修复、更改或卸载程序。%n%n您可以自己把它们移回 %3。如果 Windows 提示那里已有同名文件，请选择“跳过这些文件”。
korean.UninstallFilesLeftNoTask=InstallerClean이 설치 관리자 파일 %1개를 %3에 되돌려 놓지 못했습니다. 파일들은 %2에 있습니다.%n%nInstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그곳에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일들을 그곳에 남겨 두었으며, Windows Installer가 프로그램을 복구, 변경 또는 제거하는 데 아직 이 파일들이 필요할 수 있습니다.%n%n이 파일들을 직접 %3에 되돌려 놓을 수 있습니다. 같은 이름의 파일들이 이미 있다고 Windows에 표시되면 [이 파일 건너뛰기]를 선택하세요.
english.UninstallFilesLeftNoTaskFolders=InstallerClean couldn't put %1 installer files back into %3. They are in folders inside %2.%n%nAn earlier Move or Delete didn't finish with these files and left them there, and Windows Installer may still need them to repair, change or remove a program.%n%nYou can move them back into %3 yourself. If Windows says files with the same names are already there, choose Skip these files.
indonesian.UninstallFilesLeftNoTaskFolders=InstallerClean tidak bisa mengembalikan %1 file penginstal ke %3. File-file itu ada di folder-folder di dalam %2.%n%nSebelum memindahkan atau menghapus file, InstallerClean menyisihkannya di sana untuk satu pemeriksaan terakhir. Proses Pindahkan atau Hapus sebelumnya meninggalkan file-file ini di sana, dan Windows Installer mungkin masih memerlukannya untuk memperbaiki, mengubah, atau menghapus program.%n%nAnda bisa memindahkannya sendiri kembali ke %3. Kalau Windows menyatakan file dengan nama yang sama sudah ada di sana, pilih "Lewati file-file ini".
german.UninstallFilesLeftNoTaskFolders=InstallerClean konnte %1 Installer-Dateien nicht in %3 zurücklegen. Sie befinden sich in Ordnern innerhalb von %2.%n%nBevor InstallerClean eine Datei verschiebt oder löscht, legt es sie dort für eine letzte Prüfung beiseite. Ein früheres Verschieben oder Löschen hat sie dort zurückgelassen, und Windows Installer benötigt sie möglicherweise noch, um ein Programm zu reparieren, zu ändern oder zu entfernen.%n%nSie können sie selbst wieder in %3 verschieben. Wenn Windows meldet, dass dort bereits Dateien mit denselben Namen vorhanden sind, wählen Sie „Diese Dateien überspringen“.
spanish.UninstallFilesLeftNoTaskFolders=InstallerClean no pudo devolver %1 archivos de instalación a %3. Están en carpetas dentro de %2.%n%nAntes de mover o eliminar un archivo, InstallerClean lo aparta allí para una última comprobación. Una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite para reparar, cambiar o desinstalar un programa.%n%nPuedes moverlos tú mismo de vuelta a %3. Si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”.
french.UninstallFilesLeftNoTaskFolders=InstallerClean n'a pas pu remettre %1 fichiers d'installation dans %3. Ils se trouvent dans des dossiers à l'intérieur de %2.%n%nAvant de déplacer ou de supprimer un fichier, InstallerClean le met à part à cet endroit pour une dernière vérification. Une précédente opération Déplacer ou Supprimer y a laissé ceux-ci, et Windows Installer peut encore en avoir besoin pour réparer, modifier ou désinstaller un programme.%n%nVous pouvez les replacer vous-même dans %3. Si Windows indique que des fichiers portant les mêmes noms s'y trouvent déjà, choisissez « Ignorer ces fichiers ».
italian.UninstallFilesLeftNoTaskFolders=InstallerClean non è riuscito a rimettere %1 file di installazione in %3. Si trovano in cartelle all'interno di %2.%n%nPrima di spostare o eliminare un file, InstallerClean lo mette da parte lì per un ultimo controllo. Un precedente Sposta o Elimina ve li ha lasciati, e Windows Installer potrebbe averne ancora bisogno per riparare, modificare o rimuovere un programma.%n%nPuoi rimetterli tu stesso in %3. Se Windows segnala che esistono già file con gli stessi nomi, scegli "Ignora questi file".
dutch.UninstallFilesLeftNoTaskFolders=InstallerClean kon %1 installatiebestanden niet terugzetten in %3. Ze staan in mappen binnen %2.%n%nVoordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand daar voor een laatste controle opzij. Een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.%n%nJe kunt ze zelf terugzetten in %3. Als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan "Deze bestanden overslaan".
polish.UninstallFilesLeftNoTaskFolders=Liczba plików instalatora, których InstallerClean nie zdołał umieścić z powrotem w %3: %1. Pliki znajdują się w folderach wewnątrz %2.%n%nZanim przeniesie lub usunie plik, InstallerClean odkłada go tam, aby sprawdzić go po raz ostatni. Wcześniejsza operacja Przenieś lub Usuń zostawiła tam te pliki, a Instalator Windows może ich nadal potrzebować do naprawy, zmiany lub usunięcia programu.%n%nMożesz samodzielnie przenieść je z powrotem do %3. Jeśli Windows poinformuje, że pliki o tych samych nazwach już tam są, wybierz „Pomiń te pliki”.
brazilianportuguese.UninstallFilesLeftNoTaskFolders=O InstallerClean não conseguiu devolver %1 arquivos de instalação para %3. Eles estão em pastas dentro de %2.%n%nAntes de mover ou excluir um arquivo, o InstallerClean o separa ali para uma última verificação. Uma operação anterior de Mover ou Excluir deixou estes arquivos ali, e o Windows Installer ainda pode precisar deles para reparar, alterar ou remover um programa.%n%nVocê mesmo pode movê-los de volta para %3. Se o Windows disser que já existem ali arquivos com os mesmos nomes, escolha “Ignorar estes arquivos”.
vietnamese.UninstallFilesLeftNoTaskFolders=InstallerClean không thể đưa %1 tệp cài đặt trở lại %3. Các tệp đó nằm trong các thư mục bên trong %2.%n%nTrước khi chuyển hoặc xóa một tệp, InstallerClean đặt tệp đó sang một bên ở đó để kiểm tra lần cuối. Một lần Chuyển hoặc Xóa trước đó đã để lại các tệp này ở đó, và Windows Installer có thể vẫn cần chúng để sửa chữa, thay đổi hoặc gỡ bỏ một chương trình.%n%nBạn có thể tự chuyển chúng trở lại %3. Nếu Windows báo rằng các tệp cùng tên đã có ở đó, hãy chọn "Bỏ qua các tệp này".
turkish.UninstallFilesLeftNoTaskFolders=InstallerClean %1 yükleyici dosyasını %3 klasörüne geri koyamadı. Dosyalar %2 içindeki klasörlerde.%n%nInstallerClean, bir dosyayı taşımadan ya da silmeden önce son bir denetim için onu orada kenara ayırır. Önceki bir Taşı veya Sil işlemi bu dosyaları orada bıraktı ve Windows Installer'ın bir programı onarmak, değiştirmek ya da kaldırmak için onlara hâlâ ihtiyacı olabilir.%n%nBu dosyaları %3 klasörüne kendiniz geri taşıyabilirsiniz. Windows aynı adlara sahip dosyaların zaten orada olduğunu söylerse “Bu dosyaları atla” seçeneğini belirleyin.
russian.UninstallFilesLeftNoTaskFolders=Количество файлов установщика, которые InstallerClean не смог вернуть в %3: %1. Они находятся в папках внутри %2.%n%nПрежде чем переместить или удалить файл, InstallerClean откладывает его туда для последней проверки. Предыдущая операция «Переместить» или «Удалить» оставила их там, и они всё ещё могут понадобиться Windows Installer, чтобы восстановить, изменить или удалить программу.%n%nВы можете сами переместить их обратно в %3. Если Windows сообщит, что файлы с такими же именами там уже есть, выберите «Пропустить эти файлы».
ukrainian.UninstallFilesLeftNoTaskFolders=Кількість файлів інсталятора, які InstallerClean не зміг повернути до %3: %1. Вони містяться в папках усередині %2.%n%nПерш ніж перемістити або видалити файл, InstallerClean відкладає його туди для останньої перевірки. Попередня операція «Перемістити» або «Видалити» залишила їх там, і вони досі можуть знадобитися Windows Installer, щоб відновити, змінити або видалити програму.%n%nВи можете самі перемістити їх назад до %3. Якщо Windows повідомить, що файли з такими самими іменами там уже є, виберіть «Пропустити ці файли».
japanese.UninstallFilesLeftNoTaskFolders=InstallerClean は %1 個のインストーラーファイルを %3 に戻せませんでした。ファイルは %2 内のフォルダーにあります。%n%nInstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをそこに移しておきます。以前の移動または削除でこれらのファイルがそこに残されました。Windows Installer がプログラムの修復、変更、アンインストールのために、まだこれらのファイルを必要とする可能性があります。%n%nこれらのファイルは自分で %3 に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。
chinesetraditional.UninstallFilesLeftNoTaskFolders=InstallerClean 無法把 %1 個安裝程式檔案放回 %3。它們位於 %2 內的資料夾中。%n%n在移動或刪除檔案之前，InstallerClean 會先把它移到一旁，放在那裡做最後一次檢查。先前的一次移動或刪除把這些檔案留在了那裡，而 Windows Installer 可能仍需要它們來修復、變更或解除安裝程式。%n%n您可以自行把它們移回 %3。如果 Windows 表示那裡已有同名的檔案，請選擇「略過這些檔案」。
chinesesimplified.UninstallFilesLeftNoTaskFolders=InstallerClean 无法把 %1 个安装程序文件放回 %3。它们位于 %2 内的文件夹中。%n%n在移动或删除文件之前，InstallerClean 会先把它移到一旁，放在那里做最后一次检查。先前的一次移动或删除把这些文件留在了那里，而 Windows Installer 可能仍需要它们来修复、更改或卸载程序。%n%n您可以自己把它们移回 %3。如果 Windows 提示那里已有同名文件，请选择“跳过这些文件”。
korean.UninstallFilesLeftNoTaskFolders=InstallerClean이 설치 관리자 파일 %1개를 %3에 되돌려 놓지 못했습니다. 파일들은 %2 안의 폴더들에 있습니다.%n%nInstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그곳에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일들을 그곳에 남겨 두었으며, Windows Installer가 프로그램을 복구, 변경 또는 제거하는 데 아직 이 파일들이 필요할 수 있습니다.%n%n이 파일들을 직접 %3에 되돌려 놓을 수 있습니다. 같은 이름의 파일들이 이미 있다고 Windows에 표시되면 [이 파일 건너뛰기]를 선택하세요.
english.UninstallFilesUncountedNoTask=InstallerClean couldn't put back into %3 every installer file left in its temporary folder. They are inside %2.%n%nAn earlier Move or Delete didn't finish with these files and left them there, and Windows Installer may still need them to repair, change or remove a program.%n%nYou can move them back into %3 yourself. If Windows says files with the same names are already there, choose Skip these files.
indonesian.UninstallFilesUncountedNoTask=InstallerClean tidak bisa mengembalikan ke %3 semua file penginstal yang telah disisihkannya. File-file itu ada di dalam %2.%n%nSebelum memindahkan atau menghapus file, InstallerClean menyisihkannya di sana untuk satu pemeriksaan terakhir. Proses Pindahkan atau Hapus sebelumnya meninggalkan file-file ini di sana, dan Windows Installer mungkin masih memerlukannya untuk memperbaiki, mengubah, atau menghapus program.%n%nAnda bisa memindahkannya sendiri kembali ke %3. Kalau Windows menyatakan file dengan nama yang sama sudah ada di sana, pilih "Lewati file-file ini".
german.UninstallFilesUncountedNoTask=InstallerClean konnte nicht alle Installer-Dateien, die es beiseitegelegt hatte, in %3 zurücklegen. Sie befinden sich innerhalb von %2.%n%nBevor InstallerClean eine Datei verschiebt oder löscht, legt es sie dort für eine letzte Prüfung beiseite. Ein früheres Verschieben oder Löschen hat sie dort zurückgelassen, und Windows Installer benötigt sie möglicherweise noch, um ein Programm zu reparieren, zu ändern oder zu entfernen.%n%nSie können sie selbst wieder in %3 verschieben. Wenn Windows meldet, dass dort bereits Dateien mit denselben Namen vorhanden sind, wählen Sie „Diese Dateien überspringen“.
spanish.UninstallFilesUncountedNoTask=InstallerClean no pudo devolver a %3 todos los archivos de instalación que había apartado. Están dentro de %2.%n%nAntes de mover o eliminar un archivo, InstallerClean lo aparta allí para una última comprobación. Una operación anterior de Mover o Eliminar los dejó allí, y puede que Windows Installer todavía los necesite para reparar, cambiar o desinstalar un programa.%n%nPuedes moverlos tú mismo de vuelta a %3. Si Windows indica que ya hay allí archivos con los mismos nombres, elige “Omitir estos archivos”.
french.UninstallFilesUncountedNoTask=InstallerClean n'a pas pu remettre dans %3 tous les fichiers d'installation qu'il avait mis à part. Ils se trouvent à l'intérieur de %2.%n%nAvant de déplacer ou de supprimer un fichier, InstallerClean le met à part à cet endroit pour une dernière vérification. Une précédente opération Déplacer ou Supprimer y a laissé ceux-ci, et Windows Installer peut encore en avoir besoin pour réparer, modifier ou désinstaller un programme.%n%nVous pouvez les replacer vous-même dans %3. Si Windows indique que des fichiers portant les mêmes noms s'y trouvent déjà, choisissez « Ignorer ces fichiers ».
italian.UninstallFilesUncountedNoTask=InstallerClean non è riuscito a rimettere in %3 tutti i file di installazione che aveva messo da parte. Si trovano all'interno di %2.%n%nPrima di spostare o eliminare un file, InstallerClean lo mette da parte lì per un ultimo controllo. Un precedente Sposta o Elimina ve li ha lasciati, e Windows Installer potrebbe averne ancora bisogno per riparare, modificare o rimuovere un programma.%n%nPuoi rimetterli tu stesso in %3. Se Windows segnala che esistono già file con gli stessi nomi, scegli "Ignora questi file".
dutch.UninstallFilesUncountedNoTask=InstallerClean kon niet alle installatiebestanden die het had opzijgezet terugzetten in %3. Ze staan binnen %2.%n%nVoordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand daar voor een laatste controle opzij. Een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.%n%nJe kunt ze zelf terugzetten in %3. Als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan "Deze bestanden overslaan".
polish.UninstallFilesUncountedNoTask=InstallerClean nie zdołał umieścić z powrotem w %3 wszystkich plików instalatora, które odłożył. Pliki znajdują się wewnątrz %2.%n%nZanim przeniesie lub usunie plik, InstallerClean odkłada go tam, aby sprawdzić go po raz ostatni. Wcześniejsza operacja Przenieś lub Usuń zostawiła tam te pliki, a Instalator Windows może ich nadal potrzebować do naprawy, zmiany lub usunięcia programu.%n%nMożesz samodzielnie przenieść je z powrotem do %3. Jeśli Windows poinformuje, że pliki o tych samych nazwach już tam są, wybierz „Pomiń te pliki”.
brazilianportuguese.UninstallFilesUncountedNoTask=O InstallerClean não conseguiu devolver para %3 todos os arquivos de instalação que tinha separado. Eles estão dentro de %2.%n%nAntes de mover ou excluir um arquivo, o InstallerClean o separa ali para uma última verificação. Uma operação anterior de Mover ou Excluir deixou estes arquivos ali, e o Windows Installer ainda pode precisar deles para reparar, alterar ou remover um programa.%n%nVocê mesmo pode movê-los de volta para %3. Se o Windows disser que já existem ali arquivos com os mesmos nomes, escolha “Ignorar estes arquivos”.
vietnamese.UninstallFilesUncountedNoTask=InstallerClean không thể đưa trở lại %3 mọi tệp cài đặt mà nó đã đặt sang một bên. Các tệp đó nằm bên trong %2.%n%nTrước khi chuyển hoặc xóa một tệp, InstallerClean đặt tệp đó sang một bên ở đó để kiểm tra lần cuối. Một lần Chuyển hoặc Xóa trước đó đã để lại các tệp này ở đó, và Windows Installer có thể vẫn cần chúng để sửa chữa, thay đổi hoặc gỡ bỏ một chương trình.%n%nBạn có thể tự chuyển chúng trở lại %3. Nếu Windows báo rằng các tệp cùng tên đã có ở đó, hãy chọn "Bỏ qua các tệp này".
turkish.UninstallFilesUncountedNoTask=InstallerClean, kenara ayırdığı yükleyici dosyalarının hepsini %3 klasörüne geri koyamadı. Dosyalar %2 içinde.%n%nInstallerClean, bir dosyayı taşımadan ya da silmeden önce son bir denetim için onu orada kenara ayırır. Önceki bir Taşı veya Sil işlemi bu dosyaları orada bıraktı ve Windows Installer'ın bir programı onarmak, değiştirmek ya da kaldırmak için onlara hâlâ ihtiyacı olabilir.%n%nBu dosyaları %3 klasörüne kendiniz geri taşıyabilirsiniz. Windows aynı adlara sahip dosyaların zaten orada olduğunu söylerse “Bu dosyaları atla” seçeneğini belirleyin.
russian.UninstallFilesUncountedNoTask=InstallerClean не смог вернуть в %3 все отложенные им файлы установщика. Они находятся внутри %2.%n%nПрежде чем переместить или удалить файл, InstallerClean откладывает его туда для последней проверки. Предыдущая операция «Переместить» или «Удалить» оставила их там, и они всё ещё могут понадобиться Windows Installer, чтобы восстановить, изменить или удалить программу.%n%nВы можете сами переместить их обратно в %3. Если Windows сообщит, что файлы с такими же именами там уже есть, выберите «Пропустить эти файлы».
ukrainian.UninstallFilesUncountedNoTask=InstallerClean не зміг повернути до %3 усі відкладені ним файли інсталятора. Вони містяться всередині %2.%n%nПерш ніж перемістити або видалити файл, InstallerClean відкладає його туди для останньої перевірки. Попередня операція «Перемістити» або «Видалити» залишила їх там, і вони досі можуть знадобитися Windows Installer, щоб відновити, змінити або видалити програму.%n%nВи можете самі перемістити їх назад до %3. Якщо Windows повідомить, що файли з такими самими іменами там уже є, виберіть «Пропустити ці файли».
japanese.UninstallFilesUncountedNoTask=InstallerClean は、移しておいたインストーラーファイルを %3 にすべて戻すことはできませんでした。ファイルは %2 内にあります。%n%nInstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをそこに移しておきます。以前の移動または削除でこれらのファイルがそこに残されました。Windows Installer がプログラムの修復、変更、アンインストールのために、まだこれらのファイルを必要とする可能性があります。%n%nこれらのファイルは自分で %3 に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。
chinesetraditional.UninstallFilesUncountedNoTask=InstallerClean 未能把它移到一旁的安裝程式檔案全部放回 %3。它們位於 %2 內。%n%n在移動或刪除檔案之前，InstallerClean 會先把它移到一旁，放在那裡做最後一次檢查。先前的一次移動或刪除把這些檔案留在了那裡，而 Windows Installer 可能仍需要它們來修復、變更或解除安裝程式。%n%n您可以自行把它們移回 %3。如果 Windows 表示那裡已有同名的檔案，請選擇「略過這些檔案」。
chinesesimplified.UninstallFilesUncountedNoTask=InstallerClean 未能把它移到一旁的安装程序文件全部放回 %3。它们位于 %2 内。%n%n在移动或删除文件之前，InstallerClean 会先把它移到一旁，放在那里做最后一次检查。先前的一次移动或删除把这些文件留在了那里，而 Windows Installer 可能仍需要它们来修复、更改或卸载程序。%n%n您可以自己把它们移回 %3。如果 Windows 提示那里已有同名文件，请选择“跳过这些文件”。
korean.UninstallFilesUncountedNoTask=InstallerClean이 따로 옮겨 두었던 설치 관리자 파일을 %3에 모두 되돌려 놓지는 못했습니다. 파일들은 %2 안에 있습니다.%n%nInstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그곳에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일들을 그곳에 남겨 두었으며, Windows Installer가 프로그램을 복구, 변경 또는 제거하는 데 아직 이 파일들이 필요할 수 있습니다.%n%n이 파일들을 직접 %3에 되돌려 놓을 수 있습니다. 같은 이름의 파일들이 이미 있다고 Windows에 표시되면 [이 파일 건너뛰기]를 선택하세요.
; The uninstall window's status line while the command line puts back what InstallerClean
; set aside, shown only where its temporary folder is in the Installer folder.
english.UninstallPuttingBack=Putting back any installer files left in InstallerClean's temporary folder...
indonesian.UninstallPuttingBack=Mengembalikan file penginstal apa pun yang disisihkan InstallerClean...
german.UninstallPuttingBack=Eventuell von InstallerClean beiseitegelegte Installer-Dateien werden zurückgelegt...
spanish.UninstallPuttingBack=Devolviendo los archivos de instalación que InstallerClean haya apartado...
french.UninstallPuttingBack=Remise en place des fichiers d'installation qu'InstallerClean aurait mis à part...
italian.UninstallPuttingBack=Rimessa a posto degli eventuali file di installazione messi da parte da InstallerClean...
dutch.UninstallPuttingBack=Eventuele installatiebestanden die InstallerClean had opzijgezet terugzetten...
polish.UninstallPuttingBack=Umieszczanie z powrotem ewentualnych plików instalatora odłożonych przez InstallerClean...
brazilianportuguese.UninstallPuttingBack=Devolvendo os arquivos de instalação que o InstallerClean tenha separado...
vietnamese.UninstallPuttingBack=Đang đưa trở lại các tệp cài đặt mà InstallerClean đã đặt sang một bên (nếu có)...
turkish.UninstallPuttingBack=InstallerClean'in kenara ayırdığı yükleyici dosyaları geri konuyor...
russian.UninstallPuttingBack=Возврат отложенных InstallerClean файлов установщика...
ukrainian.UninstallPuttingBack=Повернення файлів інсталятора, відкладених InstallerClean...
japanese.UninstallPuttingBack=InstallerClean が移しておいたインストーラーファイルがあれば戻しています...
chinesetraditional.UninstallPuttingBack=正在放回 InstallerClean 移到一旁的安裝程式檔案（如有）...
chinesesimplified.UninstallPuttingBack=正在放回 InstallerClean 移到一旁的安装程序文件（如有）…
korean.UninstallPuttingBack=InstallerClean이 따로 옮겨 둔 설치 관리자 파일이 있으면 되돌려 놓는 중...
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
