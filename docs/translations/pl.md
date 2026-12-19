# InstallerClean in Polski (Polish)

The text of InstallerClean's interface and command-line tool in English on the left, with the Polish translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Polish can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.pl.resx`](../../src/InstallerClean.Core/Resources/Strings.pl.resx), so do not edit it by hand. The Polish translation itself lives in [`gen-strings-pl.mjs`](../../scripts/translations/gen-strings-pl.mjs).

Where Polish needs a different form of a line for some counts, the form is in a row of its own directly under the line, marked _(one form)_, _(few form)_ or _(many form)_. The app shows it in place of that line at the counts it is written for.

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Polski |
| --- | --- |
| InstallerClean | InstallerClean |
| About | O programie |
| Files left alone | Pliki pozostawione bez zmian |
| Unneeded files that are safe to delete | Niepotrzebne pliki, które można bezpiecznie usunąć |
| The anonymous report | Anonimowy raport |
| InstallerClean couldn't read the report. | InstallerClean nie zdołał odczytać raportu. |
| Third-party notices | Uwagi dotyczące innych firm |

## Section headings

| English | Polski |
| --- | --- |
| PATCHES | POPRAWKI |
| PRODUCT DETAILS | SZCZEGÓŁY PRODUKTU |
| BACKUP FOLDER | FOLDER KOPII ZAPASOWEJ |
| SAY THANKS | PODZIĘKUJ |

## Buttons and actions

| English | Polski |
| --- | --- |
| _About | _O programie |
| Copy | Kopiuj |
| Cut | Wytnij |
| Paste | Wklej |
| Select all | Zaznacz wszystko |
| _Browse... | Prze_glądaj... |
| _Cancel | _Anuluj |
| Carry on _without it | Kontynuuj _bez czekania |
| Check for _updates | Sprawdź _aktualizacje |
| _Close | _Zamknij |
| _Close without tipping | _Zamknij bez napiwku |
| _Delete permanently | Usuń _trwale |
| _Done | _Gotowe |
| Details | Szczegóły |
| _Leave a tip | Zostaw _napiwek |
| Leave a tip | Zostaw napiwek |
| _Leave a tip | Zostaw _napiwek |
| Leave a _star on GitHub | Zostaw _gwiazdkę na GitHubie |
| Apache 2.0 licence | Licencja Apache 2.0 |
| _Move | _Przenieś |
| Path to folder if you move rather than delete. | Ścieżka do folderu, jeśli przenosisz zamiast usuwać. |
| _Re-scan | _Skanuj ponownie |

## About window

| English | Polski |
| --- | --- |
| Guide and FAQ | Przewodnik i FAQ |
| What's new in this version | Co nowego w tej wersji |
| Report a problem | Zgłoś problem |
| Third-party notices | Uwagi dotyczące innych firm |
| Check for updates automatically | Automatycznie sprawdzaj aktualizacje |

## Field labels

| English | Polski |
| --- | --- |
| Reason | Powód |
| Author | Autor |
| Application | Aplikacja |
| Title | Tytuł |
| Subject | Temat |
| Keywords | Słowa kluczowe |
| Signing certificate | Certyfikat podpisujący |
| File size | Rozmiar pliku |
| Comment | Komentarz |
| Product name | Nazwa produktu |
| File | Plik |
| Size | Rozmiar |
| Patches | Poprawki |
| (unknown) | (nieznana) |
| (no program) | (brak programu) |
| (patches only) | (tylko poprawki) |
| missing | brak |

## Status and progress

| English | Polski |
| --- | --- |
| Scanning... | Skanowanie... |
| Cancelling... | Anulowanie... |
| Starting scan... | Rozpoczynanie skanowania... |
| Asking Windows about installed software... | Pytanie Windows o zainstalowane oprogramowanie... |
| Scanning installer cache folder... | Skanowanie folderu pamięci podręcznej instalatora... |
| Checking registry for additional packages... | Sprawdzanie rejestru w poszukiwaniu dodatkowych pakietów... |
| Matching files against installed programs... | Porównywanie plików z zainstalowanymi programami... |
| {0} of {1} | {0}/{1} |
| Checking remaining files... | Sprawdzanie pozostałych plików... |
| Waiting for drive {0} to respond... | Oczekiwanie na odpowiedź dysku {0}... |
| Waiting for {0} to respond... | Oczekiwanie na odpowiedź od {0}... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | Oczekiwanie, aż InstallerClean skończy umieszczać z powrotem pliki z wcześniejszej operacji Przenieś lub Usuń... |
| Any file InstallerClean can't check without it will be left alone. | Każdy plik, którego InstallerClean nie może sprawdzić bez tej lokalizacji, zostanie pozostawiony bez zmian. |
| Scan complete ({0}) | Skanowanie zakończone ({0}) |
| Found {0} {1} you can safely delete. | Znaleziono {0} {1} do bezpiecznego usunięcia. |
| Preparing destination folder... | Przygotowywanie folderu docelowego... |
| Moving unneeded files... | Przenoszenie niepotrzebnych plików... |
| Deleting unneeded files... | Usuwanie niepotrzebnych plików... |
| Waiting for Windows Installer to finish... | Oczekiwanie na zakończenie pracy Instalatora Windows... |
| Waiting for Windows Installer to stop... | Oczekiwanie na zatrzymanie Instalatora Windows... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Instalator Windows nadal działa na tym komputerze. Zwykle sam zatrzymuje się w ciągu kilku minut i wtedy InstallerClean kontynuuje. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Jeśli Windows Update instaluje aktualizacje, poczekaj, aż skończy. Jeśli otwarte jest okno instalacji jakiegoś programu, dokończ instalację albo zamknij okno. |
| Or cancel, and try again later. | Albo anuluj i spróbuj później. |
| Waiting so far: {0} | Czas oczekiwania do tej pory: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | Oczekiwanie na instalację, która nie została dokończona. Jeśli nic nie jest instalowane, anuluj i uruchom Windows ponownie. |
| Checking the remaining files again... | Ponowne sprawdzanie pozostałych plików... |
| Move cancelled. {0} of {1} {2} processed. | Przenoszenie anulowane. Przetworzono {0}/{1} {2}. |
| Delete cancelled. {0} of {1} {2} processed. | Usuwanie anulowane. Przetworzono {0}/{1} {2}. |
| {0}. Details are in {1}. | {0}. Szczegóły w {1}. |
| {0}. The crash log could not be written. | {0}. Nie udało się zapisać dziennika awarii. |
| {0}. Details are in {1}. | {0}. Szczegóły w {1}. |
| {0}. The crash log could not be written. | {0}. Nie udało się zapisać dziennika awarii. |
| Access denied. Windows refused the scan. | Odmowa dostępu. Windows odmówił skanowania. |
| Scan stopped. | Skanowanie zatrzymane. |
| Scan cancelled. | Skanowanie anulowane. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | InstallerClean nie mógł tym razem odczytać zapisanych ustawień, więc Twój folder kopii zapasowej i inne wybory nie są pokazane. Zamknij InstallerClean i otwórz go ponownie, aby je odzyskać. |
| Ready | Gotowe |
| Scan failed ({0}). Details in {1}. | Skanowanie nie powiodło się ({0}). Szczegóły w {1}. |
| Scan failed ({0}). The crash log could not be written. | Skanowanie nie powiodło się ({0}). Nie udało się zapisać dziennika awarii. |

## Main screen text

| English | Polski |
| --- | --- |
| Any unneeded files below are safe to delete. | Wszystkie niepotrzebne pliki poniżej można bezpiecznie usunąć. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Leżą w {InstallerFolder}. InstallerClean pyta system Windows o każdy zainstalowany program: plik trafia na listę plików, które można bezpiecznie usunąć, gdy żaden program się do niego nie przyznaje ({0}) albo gdy nowsza poprawka go zastąpiła i żaden program nie mógłby do niego wrócić ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Przenieś je do wybranego przez siebie folderu kopii zapasowej, a potem skasuj ten folder, gdy nabierzesz pewności, że twoje programy nadal normalnie się aktualizują i odinstalowują. Przełożenie ich z powrotem do {InstallerFolder} przywraca wszystko. Albo usuń je trwale już teraz. |
| Nothing scanned yet. | Jeszcze nic nie przeskanowano. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Naciśnij przycisk Skanuj ponownie, aby przejrzeć {InstallerFolder} w poszukiwaniu plików instalatora, których żaden program już nie potrzebuje. |
| Nothing to show until the next scan. | Nic do pokazania do następnego skanowania. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | Skanowanie uruchamiane po operacji Przenieś lub Usuń nie zakończyło się, więc nie ma listy do pokazania. Naciśnij przycisk Skanuj ponownie, aby jeszcze raz przeskanować {InstallerFolder}. |
| What stopped it is recorded in {0}. | Przyczyna zatrzymania jest zapisana w {0}. |
| These files can't be cleaned up right now. | Tych plików nie można teraz wyczyścić. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Coś właśnie korzysta z Instalatora Windows, na przykład Windows Update lub program, który jest instalowany albo usuwany. Przenieś i Usuń są wstrzymane, dopóki to trwa, więc InstallerClean nie ruszy {InstallerFolder} do czasu zakończenia. Potem skanuj ponownie, a wrócą. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli Windows nadal odmawia, to nie jest maszyna, którą InstallerClean może wyczyścić. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli nadal nie może tego sprawdzić, to nie jest maszyna, którą InstallerClean może wyczyścić. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, ponieważ Windows zgłosił błąd: {0} (błąd {1}). Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli nadal nie może tego sprawdzić, to nie jest maszyna, którą InstallerClean może wyczyścić. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Instalator Windows nadal działa, co dzieje się przez kilka minut po zainstalowaniu, zaktualizowaniu lub usunięciu programu, a także przez cały czas, gdy okno instalatora pozostaje otwarte. Dopóki się nie zatrzyma, InstallerClean niczego nie przeniesie ani nie usunie. Zamknij wszystkie otwarte instalatory, odczekaj kilka minut, a potem naciśnij przycisk Skanuj ponownie. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Instalator Windows nie dokończył wcześniejszej instalacji, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana, a InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows ma zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder}, więc Przenieś i Usuń są wstrzymane. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows ma zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafi ustalić, których plików ona dotyczy, więc nie może wykluczyć, że są w {InstallerFolder}. Przenieś i Usuń są wstrzymane. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean nie zdołał odczytać jednego z ustawień Windows, które sprawdza przed dotknięciem {InstallerFolder}, więc nie potrafi ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. Przenieś i Usuń są wstrzymane. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli ustawienie nadal się nie odczytuje, to nie jest maszyna, którą InstallerClean może wyczyścić. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Instalator Windows ma coś niedokończonego, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Gdy to się wyjaśni, skanuj ponownie, a wrócą. |
| Select a file to view details. | Wybierz plik, aby zobaczyć szczegóły. |
| Select a product to view details. | Wybierz produkt, aby zobaczyć szczegóły. |
| No metadata available. | Brak dostępnych metadanych. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it either. The README has the steps that will. They should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Brakuje tego pliku instalacyjnego. Teraz nie sprawia to kłopotu i nie będzie go sprawiać aż do dnia, w którym spróbujesz zaktualizować lub odinstalować program, do którego należy. Ten krok może się wtedy nie udać, bo Windows szuka tego pliku, a jego nie ma.<br><br>Aby go przywrócić, potrzebujesz instalatora tej wersji, którą już masz, od producenta programu. Nowsza wersja nie wystarczy: musiałaby najpierw usunąć tę, którą masz, a to właśnie ten krok potrzebuje tego pliku. Odinstalowanie najpierw też nie zadziała, z tego samego powodu. Otwarcie instalatora w zwykły sposób też tego nie załatwi. Kroki, które to zrobią, są w README. Powinny przywrócić plik i zostawić twoje ustawienia nietknięte, ale Microsoft tego nie gwarantuje. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README [wyjaśnia ten folder] i sposób odzyskania pliku, słowami samego Microsoftu. |
| (none) | (brak) |

## Reasons a file is unneeded

| English | Polski |
| --- | --- |
| Orphaned | Osierocony |
| Superseded | Zastąpiony |
| Obsoleted | Przestarzały |

## Completion screen

| English | Polski |
| --- | --- |
| All clean | Wszystko czyste |
| Nothing to clean up in {InstallerFolder} | Nie ma czego czyścić w {InstallerFolder} |
| Scanned {0} {1} in {2} | Przeskanowano {0} {1} w {2} |
| No files can be deleted | Nie można usunąć żadnych plików |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Pozostawiono bez zmian jeden plik ({2}), ponieważ Windows pokazuje, że zmienił się po rozpoczęciu skanowania. Jeśli coś się instalowało lub aktualizowało, przeskanuj ponownie, gdy to się skończy. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | Pozostawiono bez zmian {0} {1} ({2}), ponieważ Windows pokazuje, że zmieniły się po rozpoczęciu skanowania. Jeśli coś się instalowało lub aktualizowało, przeskanuj ponownie, gdy to się skończy. |
| Delete that folder when you're satisfied all is well. | Skasuj ten folder, gdy nabierzesz pewności, że wszystko jest w porządku. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Skasuj ten folder, gdy nabierzesz pewności, że wszystko jest w porządku. Dopiero wtedy naprawdę odzyskasz miejsce. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Możesz usunąć zbędną kopię pliku instalatora, którą InstallerClean zostawił w twoim folderze kopii zapasowej: {0}<br>Sam plik nie został przeniesiony i nadal jest w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Możesz usunąć zbędne kopie plików instalatora, które InstallerClean zostawił w twoim folderze kopii zapasowej: {0}<br>Same pliki nie zostały przeniesione i nadal są w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii. |
| {0} freed | Zwolniono {0} |
| {0} moved | Przeniesiono {0} |
| Nothing was moved | Niczego nie przeniesiono |
| Nothing was deleted | Niczego nie usunięto |
| {0} file could not be moved. | Nie udało się przenieść {0} pliku. |
| {0} files could not be moved. | Nie udało się przenieść {0} plików. |
| {0} file could not be deleted. | Nie udało się usunąć {0} pliku. |
| {0} files could not be deleted. | Nie udało się usunąć {0} plików. |
| {0} {1} moved to: {2} | Przeniesiono {0} {1} do: {2} |
| {0} {1} moved to: {2} | Przeniesiono {0} {1} do: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | Pozostawiono bez zmian {0} plik. Skanowanie umieściło go na liście plików, które można bezpiecznie usunąć, ale końcowa kontrola przed przeniesieniem lub usunięciem nie mogła tego potwierdzić. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | Pozostawiono bez zmian {0} plików. Skanowanie umieściło je na liście plików, które można bezpiecznie usunąć, ale końcowa kontrola przed przeniesieniem lub usunięciem nie mogła tego potwierdzić. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it.<br>_(few form)_ | Pozostawiono bez zmian {0} pliki. Skanowanie umieściło je na liście plików, które można bezpiecznie usunąć, ale końcowa kontrola przed przeniesieniem lub usunięciem nie mogła tego potwierdzić. |
| Moved {0} of {1} {2} to {3} before you cancelled. | Przed anulowaniem przeniesiono {0}/{1} {2} do {3}. |
| Permanently deleted {0} of {1} {2} before you cancelled. | Przed anulowaniem usunięto trwale {0}/{1} {2}. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Łatwo to cofnąć. Przenieś je z powrotem do {InstallerFolder}, a wszystko wróci do stanu sprzed. |
| {0} {1} permanently deleted | Trwale usunięto {0} {1} |
| {0} {1} permanently deleted | Trwale usunięto {0} {1} |
| Any tip is much appreciated | Każdy napiwek jest bardzo mile widziany |
| Send _anonymous report | Wyślij _anonimowy raport |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | To raport uzupełniający do pierwszego raportu z tego komputera. Podczas tamtego pierwszego uruchomienia część plików trzeba było pozostawić bez zmian, ponieważ Instalator Windows mógł być zajęty albo mieć zadania czekające na ponowne uruchomienie komputera. Ten raport pokazuje, jak poszło dzisiejsze uruchomienie, żebym mógł zobaczyć, czy tym razem udało się te pliki posprzątać. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Raport dodaje twój wynik do [tego wykresu] na GitHubie, który pokazuje, ile miejsca ludzie odzyskują dzięki InstallerClean. Zawiera też te dane techniczne, które pomagają mi wyłapywać błędy: |
| How much space was freed, and how many files were moved or deleted | Ile miejsca zwolniono i ile plików przeniesiono lub usunięto |
| How long the scan took, and how long a Move or Delete took and whether it finished | Jak długo trwało skanowanie oraz jak długo trwała operacja Przenieś lub Usuń i czy się zakończyła |
| How many files were left alone, and why | Ile plików pozostawiono bez zmian i dlaczego |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Jaki masz system Windows i jaki ma ustawiony język oraz którą wersję InstallerClean uruchomiono |
| Anything that went wrong | Wszystko, co poszło nie tak |
| How many files your first run left alone, and why (only in a rare follow-up report) | Ile plików twoje pierwsze uruchomienie pozostawiło bez zmian i dlaczego (tylko w rzadkim raporcie uzupełniającym) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Losowy kod utworzony dla tego raportu, żeby był liczony tylko raz, jeśli zostanie wysłany więcej niż raz |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | Poza tym kodem każda z tych rzeczy jest liczbą albo etykietą. Nic w raporcie nie wskazuje ciebie, twojego komputera, twoich plików ani programów, a twojego adresu IP nigdy nie widzę. |
| See exactly what's sent | Zobacz dokładnie, co jest wysyłane |

## Summaries and counts

| English | Polski |
| --- | --- |
| {0} file left alone | {0} plik pozostawiony bez zmian |
| {0} files left alone | {0} plików pozostawionych bez zmian |
| {0} files left alone<br>_(few form)_ | {0} pliki pozostawione bez zmian |
| {0} unneeded file to clean up | {0} niepotrzebny plik do wyczyszczenia |
| {0} unneeded files to clean up | {0} niepotrzebnych plików do wyczyszczenia |
| {0} unneeded files to clean up<br>_(few form)_ | {0} niepotrzebne pliki do wyczyszczenia |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows ma rekord dla {0} pliku, którego nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tego programu może się nie udać. Otwórz Szczegóły, aby dowiedzieć się, co zrobić. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows ma rekordy dla {0} plików, których nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tych programów może się nie udać. Otwórz Szczegóły, aby dowiedzieć się, co zrobić. |
| {0} other program | jeszcze {0} program |
| {0} other programs | jeszcze {0} programów |
| {0} other programs<br>_(few form)_ | jeszcze {0} programy |
| {0} file with no program named in the records | {0} plik, dla którego rekordy nie wskazują programu |
| {0} files with no program named in the records | {0} plików, dla których rekordy nie wskazują programu |
| {0} files with no program named in the records<br>_(few form)_ | {0} pliki, dla których rekordy nie wskazują programu |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean przestał czekać na dysk {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tego dysku. Gdy dysk znów zacznie normalnie odpowiadać, naciśnij przycisk Skanuj ponownie. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean przestał czekać na {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tej lokalizacji. Gdy dostęp znów zacznie działać normalnie, naciśnij przycisk Skanuj ponownie. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean przestał czekać na kilka dysków lub udziałów ({0}), więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez nich. Gdy znów zaczną normalnie odpowiadać, naciśnij przycisk Skanuj ponownie. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Gdy rozpoczęło się skanowanie, Instalator Windows był zajęty, na przykład przez Windows Update lub program, który był instalowany albo usuwany, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Gdy to się skończy, naciśnij przycisk Skanuj ponownie. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Gdy rozpoczęło się skanowanie, Instalator Windows nie dokończył jeszcze wcześniejszej instalacji, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta instalacja się nie zakończy. Uruchom Windows ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana, a InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder}, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafił ustalić, których plików ona dotyczy, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Gdy rozpoczęło się skanowanie, Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał odczytać ustawienia Windows, które sprawdza, więc nie mógł ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty. Windows zgłosił błąd: {0} (błąd {1}). InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Gdy rozpoczęło się skanowanie, Instalator Windows miał coś niedokończonego, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki to się nie zakończy. Gdy to się skończy, naciśnij przycisk Skanuj ponownie. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | Zegar tego komputera cofnął się lub spóźnił się w trakcie skanowania, więc InstallerClean pozostawił bez zmian pliki, w przypadku których nie potrafił ustalić, czy zostały właśnie dodane lub zmodyfikowane. Naciśnij przycisk Skanuj ponownie. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Jeden plik ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła go tam.<br><br>Powinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean nie zdołał go tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there.<br><br>They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} plików ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam.<br><br>Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there.<br><br>They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.<br>_(few form)_ | {2} pliki ({0}) znajdują się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam.<br><br>Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean nie zdołał dokończyć przeszukiwania własnego folderu {0} pod kątem plików, które wcześniejsza operacja Przenieś lub Usuń tam zostawiła, więc niektóre mogą nadal być w niewłaściwym folderze. Wszystkie pliki .msi lub .msp w tym folderze powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian. InstallerClean spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| {0} of {1} {2} | {0}/{1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} do wyczyszczenia ({2}) |
| {0} file left alone ({1}) | {0} plik pozostawiony bez zmian ({1}) |
| {0} files left alone ({1}) | {0} plików pozostawionych bez zmian ({1}) |
| {0} files left alone ({1})<br>_(few form)_ | {0} pliki pozostawione bez zmian ({1}) |
| {0} missing | {0} brakujący |
| {0} missing | {0} brakujących |
| {0} missing<br>_(few form)_ | {0} brakujące |

## Confirmation dialogs

| English | Polski |
| --- | --- |
| Move {0} {1} ({2})? | Przenieść {0} {1} ({2})? |
| This file will be moved to: | Ten plik zostanie przeniesiony do: |
| These files will be moved to: | Te pliki zostaną przeniesione do: |
| Delete {0} {1} ({2})? | Usunąć {0} {1} ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Ten plik zostanie trwale usunięty. Można to zrobić bezpiecznie, ale jeśli chcesz kopię zapasową, użyj zamiast tego Przenieś. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Te pliki zostaną trwale usunięte. Można to zrobić bezpiecznie, ale jeśli chcesz kopię zapasową, użyj zamiast tego Przenieś. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Ten folder jest na tym samym dysku, więc miejsce nie wróci, dopóki go nie skasujesz. Wybierz folder na innym dysku, jeśli chcesz mieć miejsce od razu. |

## Error messages

| English | Polski |
| --- | --- |
| This is also recorded in {0}. | Jest to zapisywane także w {0}. |
| Access denied | Odmowa dostępu |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows odmówił InstallerClean dostępu, więc program się zatrzymał. Nic nie zostało usunięte.<br><br>InstallerClean działał już jako administrator, więc ponowne uruchomienie go w ten sposób nic nie da. Windows nie mówi nic więcej o tym, co odmówiło dostępu, więc nie ma nic konkretnego do spróbowania. |
| InstallerClean stopped | InstallerClean się zatrzymał |
| Scan failed | Skanowanie nie powiodło się |
| Nothing has been removed. | Nic nie zostało usunięte. |
| No file has been listed as safe to delete and nothing has been removed. | Żadnego pliku nie umieszczono na liście plików, które można bezpiecznie usunąć, i niczego nie usunięto. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Niektórych rekordów Instalatora Windows na tym komputerze nie udało się odczytać, więc InstallerClean nie może stwierdzić, które pliki w {InstallerFolder} są nadal potrzebne, i się zatrzymał. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Instalator Windows nie pozwolił InstallerClean wypisać tego, co jest zainstalowane. InstallerClean działał już jako administrator, więc uruchomienie go ponownie jako administrator niczego nie zmieni. Bez tej listy nie da się bezpiecznie stwierdzić, które pliki w pamięci podręcznej są nadal potrzebne, więc InstallerClean się zatrzymał. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Instalator Windows nie zdołał przekazać InstallerClean czytelnej listy zainstalowanych programów: odczytał {1} {2}, a potem jeden wpis wrócił nieczytelny (kod błędu {0}). Zamiast pracować na liście odczytanej tylko częściowo, InstallerClean się zatrzymał. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Instalator Windows nigdy nie zasygnalizował końca listy zainstalowanych programów: InstallerClean odczytał {2} {3}, a potem poddał się po {0} wpisach (ostatni kod błędu {1}). Liście bez końca nie można ufać, więc InstallerClean się zatrzymał. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Instalator Windows nigdy nie zasygnalizował końca listy poprawek jednego programu: InstallerClean odczytał {2} {3}, a potem poddał się po {0} wpisach (ostatni kod błędu {1}). Liście bez końca nie można ufać, więc InstallerClean się zatrzymał. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean nie zdołał dopasować rekordów Instalatora Windows do zawartości {InstallerFolder}. Prawie nic z tego, na co wskazują rekordy, tam nie ma, i prawie nic z tego, co tam jest, nie jest wskazane przez żaden rekord, więc o żadnym pliku nie dało się wykazać, że jest niepotrzebny. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean nie zdołał dopasować rekordów Instalatora Windows do zawartości {InstallerFolder}. W folderze są pliki, ale ani jeden rekord nie wskazuje niczego w środku, więc o żadnym pliku nie dało się wykazać, że jest niepotrzebny. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean nie może przeskanować {InstallerFolder} na tym komputerze. Windows podaje ten folder jako {0}, a InstallerClean skanuje tylko folder Installer, który Windows podaje pod jego własną ścieżką. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows zgłasza, że {InstallerFolder} nie istnieje na tym komputerze, więc InstallerClean się zatrzymał. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows zgłosił błąd, gdy InstallerClean próbował pobrać listę plików w {InstallerFolder}, więc nie udało mu się uzyskać pełnej listy i się zatrzymał. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean nie zdołał odczytać dość rekordów Instalatora Windows, by mieć pewność, co jest jeszcze potrzebne: lista zainstalowanych programów wróciła niepełna, a odczyt tych samych rekordów prosto z rejestru również napotkał błędy. Plik mógłby wyglądać na osierocony tylko dlatego, że rekord, który go wymienia, był jednym z nieczytelnych, więc InstallerClean się zatrzymał. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean nie zdołał skłonić systemu Windows do rozwinięcia prawdziwej ścieżki {InstallerFolder}, więc o żadnym pliku nie dało się wykazać, że jest w środku, i żadnego nie umieszczono na liście plików, które można bezpiecznie usunąć. To skanowanie niczego nie znalazło dlatego, że ta kontrola się nie powiodła, a nie dlatego, że folder jest czysty. |
| Invalid destination | Nieprawidłowy folder docelowy |
| Move stopped | Przenoszenie zatrzymane |
| Delete stopped | Usuwanie zatrzymane |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean zatrzymał się, ponieważ rekordy Instalatora Windows wciąż się zmieniały, gdy sprawdzał pliki, co się zdarza, gdy programy są instalowane lub aktualizowane. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean zatrzymał się, ponieważ Windows nie pozwolił mu obserwować kluczy rejestru, w których Instalator Windows przechowuje swoje rekordy, więc nie może stwierdzić, czy zmieniają się one podczas jego pracy. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean nie zdołał utworzyć w {InstallerFolder} folderu, którego potrzebuje (błąd Windows {0}), więc niczego nie przeniósł ani nie usunął. Spróbuj ponownie. Jeśli to się powtarza, proszę, daj mi znać przez odnośnik „Zgłoś problem” w oknie „O programie” i podaj numer błędu. |
| Couldn't use that backup folder | Nie udało się użyć tego folderu kopii zapasowej |
| Move failed | Przenoszenie nie powiodło się |
| Delete failed | Usuwanie nie powiodło się |
| Setting not saved | Ustawienie nie zostało zapisane |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | Nie udało się zapisać zmiany. Przy następnym uruchomieniu InstallerClean wróci do poprzedniego ustawienia. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | Język nie został zmieniony, ponieważ InstallerClean nie mógł zapisać ustawienia. |
| The destination cannot be inside the Windows Installer folder. | Folder docelowy nie może znajdować się wewnątrz folderu Instalatora Windows. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Miejsce docelowe {0} rozwija się wewnątrz folderu systemowego Windows. Wybierz ścieżkę poza %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% i %ProgramData%. |
| Not enough space | Za mało miejsca |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | W {0} brakuje miejsca<br><br>Wymagane: {1}<br>Dostępne: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | Nie masz uprawnień do zapisu w {0}.<br>Wypróbuj folder w swoim profilu użytkownika lub na własnym dysku. |
| The path {0} is too long for Windows. Pick a shorter path. | Ścieżka {0} jest za długa dla Windows. Wybierz krótszą ścieżkę. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | Folder {0} nie istnieje i nie udało się go utworzyć. Sprawdź literę dysku lub ścieżkę sieciową. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows nie może zapisać w {0}.<br>Szczegóły w {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows nie może zapisać w {0}. Nie udało się zapisać dziennika awarii. |
| Cannot write to {0}.<br>Details in {1}. | Nie można zapisać w {0}.<br>Szczegóły w {1}. |
| Cannot write to {0}. The crash log could not be written. | Nie można zapisać w {0}. Nie udało się zapisać dziennika awarii. |
| File no longer exists. | Plik już nie istnieje. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean nie mógł przenieść tego pliku, ponieważ Windows nie pozwolił mu usunąć jego własnej wcześniejszej kopii z folderu kopii zapasowej. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean nie mógł przenieść tych plików, ponieważ Windows nie pozwolił mu usunąć jego własnych wcześniejszych kopii z folderu kopii zapasowej. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Ten plik jest przechowywany w szczególny sposób, a takich InstallerClean nie rusza, więc pozostawiono go bez zmian. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Te pliki są przechowywane w szczególny sposób, a takich InstallerClean nie rusza, więc pozostawiono je bez zmian. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Ten plik nie znajduje się bezpośrednio w folderze Instalatora Windows, więc pozostawiono go bez zmian. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Te pliki nie znajdują się bezpośrednio w folderze Instalatora Windows, więc pozostawiono je bez zmian. |
| Windows refused InstallerClean access, so this file was left in place. | Windows odmówił InstallerClean dostępu, więc ten plik został pozostawiony na miejscu. |
| Windows refused InstallerClean access, so these files were left in place. | Windows odmówił InstallerClean dostępu, więc te pliki zostały pozostawione na miejscu. |
| Another program is using this file, so it was left in place. Try again later. | Inny program używa tego pliku, więc został pozostawiony na miejscu. Spróbuj później. |
| Another program is using these files, so they were left in place. Try again later. | Inny program używa tych plików, więc zostały pozostawione na miejscu. Spróbuj później. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Ten plik ciągle się zmieniał, gdy InstallerClean na nim pracował, więc został pozostawiony na miejscu. Spróbuj później. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Te pliki ciągle się zmieniały, gdy InstallerClean na nich pracował, więc zostały pozostawione na miejscu. Spróbuj później. |
| Reading or writing this file failed, so it was left in place. | Odczyt lub zapis tego pliku się nie powiódł, więc został pozostawiony na miejscu. |
| Reading or writing these files failed, so they were left in place. | Odczyt lub zapis tych plików się nie powiódł, więc zostały pozostawione na miejscu. |
| Something unexpected went wrong with this file, so it was left in place. | Z tym plikiem stało się coś nieoczekiwanego, więc został pozostawiony na miejscu. |
| Something unexpected went wrong with these files, so they were left in place. | Z tymi plikami stało się coś nieoczekiwanego, więc zostały pozostawione na miejscu. |
| One file - {0} - has ended up in the wrong folder. At the last moment InstallerClean saw it had to leave it alone, but Windows wouldn't let it put the file back.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean will try to move it back the next time it scans, or you can move it back yourself. | Jeden plik ({0}) trafił do niewłaściwego folderu. W ostatniej chwili InstallerClean zauważył, że musi go pozostawić bez zmian, ale Windows nie pozwolił umieścić pliku z powrotem.<br><br>Powinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean spróbuje przenieść go z powrotem przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Odmowa przeniesienia plików do folderu Instalatora Windows (cel: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | Folder kopii zapasowej musi być pełną ścieżką do folderu, zaczynającą się od litery dysku albo udziału sieciowego (na przykład D:\Backup albo \\serwer\backup). InstallerClean nie może użyć tej: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean nie mógł już potwierdzić folderu kopii zapasowej, więc zatrzymał się. Sprawdź {0}, potem Skanuj ponownie i spróbuj jeszcze raz. |
| Cannot write to {0}. | Nie można zapisać w {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Możesz zapisywać pliki w {0}, ale nie możesz ich ponownie otworzyć, więc InstallerClean nie przeniesie tam plików. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} prowadzi do {1} przez łącze, a Windows na razie nie pozwala programowi InstallerClean używać takich łączy. Wybierz zamiast tego {1} jako folder kopii zapasowej. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} przechodzi przez łącze, a Windows na razie nie pozwala programowi InstallerClean używać takich łączy. Zamknij InstallerClean, otwórz go ponownie i wybierz folder jeszcze raz albo wybierz folder, który nie jest za łączem. |
| A file called '{0}' is already in the backup folder. | Plik o nazwie „{0}” już jest w folderze kopii zapasowej. |

## Update check

| English | Polski |
| --- | --- |
| Check for updates | Sprawdź aktualizacje |
| Checking... | Sprawdzanie... |
| Up to date. | Wszystko aktualne. |
| InstallerClean {0} is available. You have {1}. | Dostępna jest wersja InstallerClean {0}. Masz wersję {1}. |
| It's strongly recommended to use the latest version. | Zdecydowanie zaleca się korzystanie z najnowszej wersji. |
| Download it from GitHub | Pobierz z GitHuba |
| Download .NET Framework 4.8 from Microsoft | Pobierz .NET Framework 4.8 ze strony Microsoftu |
| Update now | Aktualizuj teraz |
| InstallerClean will close, update, then open and scan again. | InstallerClean zamknie się, zaktualizuje się, otworzy ponownie i znowu zeskanuje. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Ta kopia została zainstalowana przez Scoop. Aby ją zaktualizować, zamknij InstallerClean i uruchom: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Ta kopia została zainstalowana przez Scoop dla wszystkich użytkowników. Aby ją zaktualizować, zamknij InstallerClean, otwórz terminal jako administrator i uruchom: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Ta wersja wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem otwórz InstallerClean, aby zaktualizować. |
| InstallerClean {0} can't be installed automatically. | Nie można automatycznie zainstalować InstallerClean {0}. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean nie może ustalić, czy został zainstalowany przez swój instalator, więc nie może się zaktualizować. |
| Copied | Skopiowano |
| Couldn't copy it. Select the command and copy it yourself. | Nie udało się skopiować. Zaznacz polecenie i skopiuj je samodzielnie. |
| _Continue without updating | _Kontynuuj bez aktualizacji |
| Downloading InstallerClean {0}... | Pobieranie InstallerClean {0}... |
| Checking the download... | Sprawdzanie pobranego pliku... |
| The update couldn't be downloaded. | Nie udało się pobrać aktualizacji. |
| The update couldn't be installed. | Nie udało się zainstalować aktualizacji. |
| What's new | Co nowego |
| Couldn't reach GitHub. Check your internet connection and try again. | Nie udało się połączyć z GitHub. Sprawdź połączenie internetowe i spróbuj ponownie. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | Sprawdzanie aktualizacji otrzymało błąd zamiast strony wydań GitHub. Spróbuj ponownie później lub otwórz [stronę wydań] w przeglądarce. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | Sprawdzanie aktualizacji nie mogło ustalić na podstawie odpowiedzi GitHub, która wersja jest najnowsza. Spróbuj ponownie później lub otwórz [stronę wydań] w przeglądarce. |
| The check timed out. Your connection to GitHub may be slow; try again. | Upłynął limit czasu sprawdzania. Połączenie z GitHub może być wolne; spróbuj ponownie. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | Sprawdzanie nie powiodło się z nieznanej przyczyny. Szczegóły są w {0}, jeśli chcesz to zgłosić. |
| The check failed for an unknown reason. The crash log could not be written. | Sprawdzanie nie powiodło się z nieznanej przyczyny. Nie udało się zapisać dziennika awarii. |

## Opening links in your browser

| English | Polski |
| --- | --- |
| Couldn't open your browser | Nie udało się otworzyć przeglądarki |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | Link jest w schowku, więc możesz go wkleić samodzielnie:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean nie zdołał też skopiować linku do schowka, więc oto on:<br><br>{0} |

## Startup and crashes

| English | Polski |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Jest już uruchomiony. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Wystąpił nieoczekiwany błąd i InstallerClean musi się zamknąć.<br><br>{0}<br><br>Szczegóły zapisano w:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Wystąpił nieoczekiwany błąd i InstallerClean musi się zamknąć.<br><br>{0}<br><br>Nie udało się zapisać dziennika awarii. |
| Startup error | Błąd uruchamiania |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean nie uruchomi się, ponieważ obok niego znajduje się plik o nazwie {0}, a InstallerClean nie jest dostarczany z takim plikiem. Usuń ten plik, a następnie uruchom InstallerClean ponownie.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean wymaga systemu Windows 10 w wersji 1607 lub nowszej albo systemu Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem znów otwórz InstallerClean. |
| Failed to start ({0}). Details written to:<br>{1} | Nie udało się uruchomić ({0}). Szczegóły zapisano w:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Nie udało się uruchomić ({0}). Nie udało się zapisać dziennika awarii. |
| Administrator rights needed | Wymagane uprawnienia administratora |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean potrzebuje uprawnień administratora, żeby widzieć każdy program zainstalowany na tym komputerze, a nie działa jako administrator, więc nie przeprowadzi skanowania. Nic nie zostało zmienione.<br><br>Uruchom InstallerClean ponownie jako administrator. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log zbiera nieobsłużone wyjątki InstallerClean.<br># Przy podwyższonych uprawnieniach komunikaty wyjątków platformy mogą<br># zawierać ścieżki plików z bieżącej sesji (w tym profile innych<br># użytkowników wyliczone przez zapytania Instalatora Windows).<br># Komunikaty o błędach sieci przy sprawdzaniu aktualizacji lub wysyłce<br># dziennika wyników mogą zawierać docelowy adres URL oraz rozwiązany<br># adres IP albo adres serwera proxy. Wpisy o nieczytelnych rekordach<br># Instalatora Windows mogą zawierać identyfikator SID konta Windows<br># (S-1-5-21-...) i kody produktów zainstalowanego oprogramowania.<br># Usuń wszystkie trzy rodzaje danych, zanim dołączysz ten plik do<br># publicznego zgłoszenia błędu.<br> |

## Tooltips (hover text)

| English | Polski |
| --- | --- |
| Any tip is much appreciated | Każdy napiwek jest bardzo mile widziany |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Zażądano anulowania. InstallerClean czeka, aż bieżący krok dojdzie do punktu, w którym może się zatrzymać. Przy intensywnych operacjach wejścia/wyjścia lub zapytaniu do bazy danych MSI może to potrwać kilka sekund. |
| Close | Zamknij |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Naprawdę powinienem pobierać opłatę za InstallerClean, bo kosztował mnie ogrom pracy, ale chcę, żeby pozostał darmowy i pomagał jak największej liczbie osób. Twoje wsparcie sprawia, że było warto, i jest bardzo doceniane. |
| A star helps other people find it | Gwiazdka pomaga innym znaleźć InstallerClean |
| Minimise | Minimalizuj |
| Move the unneeded files to the backup folder | Przenosi niepotrzebne pliki do folderu kopii zapasowej |
| Move the unneeded files to a backup folder. You'll choose it next. | Przenosi niepotrzebne pliki do folderu kopii zapasowej. Wybierzesz go za chwilę. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Przenosi niepotrzebne pliki do folderu kopii zapasowej. Jest on na tym samym dysku, więc miejsce odzyskasz dopiero po skasowaniu tego folderu. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Trwale usuwa niepotrzebne pliki. Użyj zamiast tego Przenieś, jeśli chcesz mieć okazję upewnić się, że wszystko jest w porządku. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Nazwa podmiotu z osadzonego certyfikatu Authenticode. Łańcuch nie został zweryfikowany. |
| Change language. The program will restart. | Zmień język. Program zostanie ponownie uruchomiony. |

## Screen reader labels

| English | Polski |
| --- | --- |
| Leave a tip | Zostaw napiwek |
| Leave a tip | Zostaw napiwek |
| Leave a tip | Zostaw napiwek |
| Cancel operation | Anuluj operację |
| Cancel scan | Anuluj skanowanie |
| Cancel startup scan | Anuluj skanowanie startowe |
| Carry on without it, drive {0} | Kontynuuj bez czekania, dysk {0} |
| Carry on without it, {0} | Kontynuuj bez czekania, {0} |
| Close | Zamknij |
| Close window | Zamknij okno |
| Close result and return to main window | Zamknij wynik i wróć do okna głównego |
| Leave a star on github | Zostaw gwiazdkę na githubie |
| Minimise | Minimalizuj |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Usuń trwale usuwa niepotrzebne pliki. Anuluj zamyka okno bez usuwania. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | Przenieś umieszcza niepotrzebne pliki w wybranym folderze docelowym. Anuluj zostawia je na miejscu. |
| Say thanks | Podziękuj |
| Check for updates | Sprawdź aktualizacje |
| Checks github's releases page for a newer version. | Sprawdza na stronie wydań githuba, czy jest nowsza wersja. |
| Opens the readme on github in your browser. | Otwiera readme na githubie w twojej przeglądarce. |
| Opens this version's release page on github in your browser. | Otwiera stronę tej wersji na githubie w twojej przeglądarce. |
| Opens the issue tracker on github.com in your browser. | Otwiera listę zgłoszeń (Issues) na github.com w twojej przeglądarce. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Pokazuje licencje czcionek, ikon i kodu, które zawiera InstallerClean. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Jeśli zaznaczone, InstallerClean przy uruchomieniu sprawdza na githubie, czy jest nowsza wersja. |
| Download it from github | Pobierz z githuba |
| Opens InstallerClean's releases on github in your browser, newest first. | Otwiera wydania InstallerClean na githubie w twojej przeglądarce, od najnowszego. |
| Download .NET Framework 4.8 from Microsoft | Pobierz .NET Framework 4.8 ze strony Microsoftu |
| Copy the command | Kopiuj polecenie |
| Scoop's update command | Polecenie aktualizacji Scoop |
| Opens the licence file on github.com in your browser. | Otwiera plik licencji na github.com w twojej przeglądarce. |
| Backup folder | Folder kopii zapasowej |
| Patches | Poprawki |
| Product details | Szczegóły produktu |
| Backup folder | Folder kopii zapasowej |
| Operation progress | Postęp operacji |
| Scan {InstallerFolder} again | Skanuj ponownie {InstallerFolder} |
| Scanning progress | Postęp skanowania |
| Startup scan progress | Postęp skanowania startowego |
| Details, unneeded files | Szczegóły, niepotrzebne pliki |
| Available for cleanup. | Dostępne do wyczyszczenia. |
| Details, files left alone | Szczegóły, pliki pozostawione bez zmian |
| Read-only inventory. | Lista tylko do odczytu. |
| Sorted by {0}, ascending | Posortowano według {0}, rosnąco |
| Sorted by {0}, descending | Posortowano według {0}, malejąco |
| Scan results | Wyniki skanowania |
| Result details | Szczegóły wyniku |
| File details | Szczegóły pliku |
| Product details | Szczegóły produktu |
| Dialog text | Tekst okna dialogowego |
| Waiting for a drive or share | Oczekiwanie na dysk lub udział |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | Pliki, których nie udało się przetworzyć |
| Explains this folder, and how to recover a file, in the README | Wyjaśnia ten folder i sposób odzyskania pliku w README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Naciśnij Alt+{1}, aby kontynuować bez czekania. {2} |
| What the report holds | Co zawiera raport |
| What the report holds | Co zawiera raport |
| Change language | Zmień język |
| The program will restart. | Program zostanie ponownie uruchomiony. |

## File picker

| English | Polski |
| --- | --- |
| Choose destination folder for moved files | Wybierz folder docelowy dla przeniesionych plików |

## Version

| English | Polski |
| --- | --- |
| Version {0} | Wersja {0} |

## Word forms (singular and plural)

| English | Polski |
| --- | --- |
| file | plik |
| files | plików |
| files<br>_(few form)_ | pliki |
| error | błąd |
| errors | błędów |
| errors<br>_(few form)_ | błędy |
| package | pakiet |
| packages | pakietów |
| packages<br>_(few form)_ | pakiety |
| product | produkt |
| products | produktów |
| products<br>_(few form)_ | produkty |
| patch | poprawka |
| patches | poprawek |
| patches<br>_(few form)_ | poprawki |

## Sizes and times

| English | Polski |
| --- | --- |
| ,  | ,  |
|  and  |  i  |
| drive {0} | dysk {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | mniej niż sekunda |
| {0:F1} seconds | {0:F1} sekundy |

## Command-line tool (installerclean-cli)

| English | Polski |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | Nie można użyć {0} jako folderu kopii zapasowej: prowadzi on do {1} przez łącze, którego Windows na razie nie pozwala programowi InstallerClean używać. Użyj zamiast tego {1}. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | Nie można użyć {0} jako folderu kopii zapasowej: przechodzi on przez łącze, którego Windows na razie nie pozwala programowi InstallerClean używać. Uruchom InstallerClean ponownie albo użyj folderu, który nie jest za łączem. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem znów uruchom InstallerClean. |
| Error: unknown argument '{0}' | Błąd: nieznany argument „{0}” |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Błąd: nieoczekiwany dodatkowy argument „{0}”. Jeśli ścieżka folderu docelowego zawiera spację, ujmij całą ścieżkę w cudzysłów: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Błąd: nieoczekiwany dodatkowy argument „{0}”. /s i /d nie przyjmują dalszych argumentów, a w jednym uruchomieniu można użyć tylko jednego przełącznika. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Błąd: nieoczekiwany dodatkowy argument „{0}”. /putback nie przyjmuje dalszych argumentów. |
| Cancelling... | Anulowanie... |
| Cancelled. | Anulowano. |
| Error: unexpected failure ({0}). Details written to {1}. | Błąd: nieoczekiwana awaria ({0}). Szczegóły zapisano w {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Błąd: nieoczekiwana awaria ({0}). Nie udało się zapisać dziennika awarii. |
| Scanning {InstallerFolder}... | Skanowanie {InstallerFolder}... |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Przeniesiono z powrotem do {InstallerFolder}, gdzie powinien być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła go w niewłaściwym folderze. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Przeniesiono z powrotem do {InstallerFolder}, gdzie powinny być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła je w niewłaściwym folderze. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Jeden plik ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła go tam. Powinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean nie zdołał go tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} plików ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.<br>_(few form)_ | {2} pliki ({0}) znajdują się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Przeniesiono z powrotem do {InstallerFolder}, gdzie powinien być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła go w niewłaściwym folderze. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Przeniesiono z powrotem do {InstallerFolder}, gdzie powinny być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła je w niewłaściwym folderze. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Jeden plik ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła go tam. Powinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean nie zdołał go tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} plików ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.<br>_(few form)_ | {2} pliki ({0}) znajdują się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean nie zdołał dokończyć przeszukiwania własnego folderu {0} pod kątem plików, które wcześniejsza operacja Przenieś lub Usuń tam zostawiła, więc niektóre mogą nadal być w niewłaściwym folderze. Wszystkie pliki .msi lub .msp w tym folderze powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian. InstallerClean spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | Oczekiwanie, aż inne uruchomienie InstallerClean skończy umieszczać pliki z powrotem w {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Inne uruchomienie InstallerClean wciąż umieszczało pliki z powrotem w {InstallerFolder}, więc to skanowanie zostało przeprowadzone bez czekania, aż ono skończy. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | To uruchomienie niczego nie umieściło z powrotem: inne uruchomienie InstallerClean wciąż umieszczało pliki z powrotem w {InstallerFolder}, gdy to przestało na nie czekać. |
| Found {0} unneeded {1} to clean up ({2}). | Znaleziono {0} niepotrzebnych {1} do wyczyszczenia ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(one form)_ | Znaleziono {0} niepotrzebny {1} do wyczyszczenia ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(few form)_ | Znaleziono {0} niepotrzebne {1} do wyczyszczenia ({2}). |
| No unneeded files identified. | Nie zidentyfikowano niepotrzebnych plików. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows ma rekord dla {0} pliku, którego nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tego programu może się nie udać. Aby przywrócić plik, potrzebujesz instalatora tej wersji, którą już masz, od producenta programu. Nowsza wersja nie wystarczy: musiałaby najpierw usunąć tę, którą masz, a to właśnie ten krok potrzebuje tego pliku. Odinstalowanie najpierw też nie zadziała, z tego samego powodu. Otwarcie instalatora w zwykły sposób tego nie załatwi. W przypadku instalatora .msi uruchom jako administrator msiexec /fv "&lt;ścieżka do instalatora&gt;"; w przypadku .exe uruchom go i wybierz Napraw, jeśli to oferuje. To powinno przywrócić plik i zostawić twoje ustawienia nietknięte, ale Microsoft tego nie gwarantuje. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows ma rekordy dla {0} plików, których nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tych programów może się nie udać. Aby przywrócić plik, potrzebujesz instalatora tej wersji tego programu, którą już masz, od producenta programu. Nowsza wersja nie wystarczy: musiałaby najpierw usunąć tę, którą masz, a to właśnie ten krok potrzebuje tego pliku. Odinstalowanie najpierw też nie zadziała, z tego samego powodu. Otwarcie instalatora w zwykły sposób tego nie załatwi. W przypadku instalatora .msi uruchom jako administrator msiexec /fv "&lt;ścieżka do instalatora&gt;"; w przypadku .exe uruchom go i wybierz Napraw, jeśli to oferuje. To powinno przywrócić plik i zostawić twoje ustawienia nietknięte, ale Microsoft tego nie gwarantuje. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean przestał czekać na dysk {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tego dysku. Gdy dysk znów zacznie normalnie odpowiadać, uruchom polecenie ponownie. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean przestał czekać na {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tej lokalizacji. Gdy dostęp znów zacznie działać normalnie, uruchom polecenie ponownie. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean przestał czekać na kilka dysków lub udziałów ({0}), więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez nich. Gdy znów zaczną normalnie odpowiadać, uruchom polecenie ponownie. |
| Deleting {0} unneeded {1}... | Trwa usuwanie: {0} niepotrzebnych {1}... |
| Deleting {0} unneeded {1}...<br>_(one form)_ | Trwa usuwanie: {0} niepotrzebny {1}... |
| Deleting {0} unneeded {1}...<br>_(few form)_ | Trwa usuwanie: {0} niepotrzebne {1}... |
| Permanently deleted {0} unneeded {1}. | Trwale usunięto {0} niepotrzebnych {1}. |
| Permanently deleted {0} unneeded {1}.<br>_(one form)_ | Trwale usunięto {0} niepotrzebny {1}. |
| Permanently deleted {0} unneeded {1}.<br>_(few form)_ | Trwale usunięto {0} niepotrzebne {1}. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Błąd: nie podano folderu docelowego przenoszenia. Użyj /m ŚCIEŻKA. (Lokalizacja domyślna ustawiona w GUI jest przypisana do użytkownika i nie dotyczy uruchomień zaplanowanych ani na koncie usługi.) |
| Error: destination cannot be inside the Windows Installer folder. | Błąd: folder docelowy nie może znajdować się wewnątrz folderu Instalatora Windows. |
| Error: destination must be a fully qualified path. Got: {0} | Błąd: folder docelowy musi być pełną ścieżką. Otrzymano: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Błąd: miejsce docelowe {0} rozwija się wewnątrz folderu systemowego Windows. Wybierz ścieżkę poza %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% i %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Błąd: za mało miejsca w {0}. Przeniesienie tych plików wymaga {1}, a wolne jest {2}. Niczego nie przeniesiono. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Błąd: coś właśnie korzysta z Instalatora Windows, na przykład Windows Update lub program, który jest instalowany albo usuwany. /m i /d są zablokowane, dopóki to trwa. Spróbuj ponownie, gdy to się skończy. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Błąd: Instalator Windows nie dokończył wcześniejszej instalacji. /m i /d są zablokowane, więc InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Błąd: Windows ma zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder} ({0}). /m i /d są zablokowane. Uruchom Windows ponownie, a potem spróbuj ponownie. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Błąd: Windows ma zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafi ustalić, których plików ona dotyczy, więc nie może wykluczyć, że są w {InstallerFolder}. /m i /d są zablokowane. Uruchom Windows ponownie, a potem spróbuj ponownie. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Błąd: InstallerClean nie zdołał odczytać jednej z wartości rejestru, które sprawdza przed dotknięciem {InstallerFolder}, więc nie potrafi ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. /m i /d są zablokowane. Uruchom Windows ponownie i spróbuj jeszcze raz. Jeśli odczyt nadal się nie udaje, to nie jest maszyna, którą InstallerClean może wyczyścić. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Błąd: InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc nie może wykluczyć trwającej instalacji. /m i /d są zablokowane. Uruchom Windows ponownie i spróbuj jeszcze raz. Jeśli sprawdzenie nadal się nie udaje, to nie jest maszyna, którą InstallerClean może wyczyścić. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Błąd: InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, ponieważ Windows zgłosił błąd: {0} (błąd {1}), więc nie może wykluczyć trwającej instalacji. /m i /d są zablokowane. Uruchom Windows ponownie i spróbuj jeszcze raz. Jeśli sprawdzenie nadal się nie udaje, to nie jest maszyna, którą InstallerClean może wyczyścić. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Błąd: Instalator Windows nadal działa, co dzieje się przez kilka minut po zainstalowaniu, zaktualizowaniu lub usunięciu programu, a także przez cały czas, gdy okno instalatora pozostaje otwarte. /m i /d są zablokowane, dopóki się nie zatrzyma. Spróbuj ponownie za kilka minut. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Błąd: Instalator Windows ma coś niedokończonego, więc /m i /d są zablokowane, a InstallerClean nie ruszy {InstallerFolder}. Spróbuj ponownie, gdy to się wyjaśni. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Oczekiwanie na zakończenie pracy Instalatora Windows. InstallerClean będzie kontynuował samodzielnie, gdy to nastąpi. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Oczekiwanie na zatrzymanie Instalatora Windows. Zwykle sam zatrzymuje się w ciągu kilku minut i wtedy InstallerClean kontynuuje. Jeśli Windows Update instaluje aktualizacje, poczekaj, aż skończy. Jeśli otwarte jest okno instalacji jakiegoś programu, dokończ instalację albo zamknij okno. Albo naciśnij Ctrl+C, aby anulować, i spróbuj później. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Oczekiwanie na instalację, która nie została dokończona. Jeśli nic nie jest instalowane, naciśnij Ctrl+C i uruchom Windows ponownie. |
| Checking the remaining files again. | Ponowne sprawdzanie pozostałych plików. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Błąd: Instalator Windows był zajęty przez 30 minut, więc InstallerClean się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. Uruchom polecenie ponownie później, aby kontynuować. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Błąd: rekordy Instalatora Windows wciąż się zmieniały, gdy InstallerClean sprawdzał pliki, co się zdarza, gdy programy są instalowane lub aktualizowane, więc InstallerClean się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. Spróbuj ponownie, gdy instalacje się zakończą. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Błąd: Windows nie pozwolił InstallerClean obserwować kluczy rejestru, w których Instalator Windows przechowuje swoje rekordy, więc InstallerClean nie może stwierdzić, czy zmieniają się one podczas jego pracy, i się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Błąd: InstallerClean nie zdołał utworzyć w {InstallerFolder} folderu, którego potrzebuje (błąd Windows {0}), więc niczego nie przeniósł ani nie usunął. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Błąd: Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc InstallerClean się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Gdy rozpoczęło się skanowanie, Instalator Windows był zajęty, na przykład przez Windows Update lub program, który był instalowany albo usuwany, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Gdy to się skończy, uruchom polecenie ponownie. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Gdy rozpoczęło się skanowanie, Instalator Windows nie dokończył jeszcze wcześniejszej instalacji, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta instalacja się nie zakończy. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder}, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafił ustalić, których plików ona dotyczy, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Gdy rozpoczęło się skanowanie, Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał odczytać ustawienia Windows, które sprawdza, więc nie mógł ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty. Windows zgłosił błąd: {0} (błąd {1}). InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Gdy rozpoczęło się skanowanie, Instalator Windows miał coś niedokończonego, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki to się nie zakończy. Gdy to się skończy, uruchom polecenie ponownie. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | Zegar tego komputera cofnął się lub spóźnił się w trakcie skanowania, więc InstallerClean pozostawił bez zmian pliki, w przypadku których nie potrafił ustalić, czy zostały właśnie dodane lub zmodyfikowane. Uruchom polecenie ponownie. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Błąd: Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc nie mógł wykluczyć, że plik stanie się potrzebny w trakcie. Nic nie zostało usunięte. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Błąd: Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc nie mógł wykluczyć, że plik stanie się potrzebny w trakcie. Nic nie zostało przeniesione. |
| Moving {0} unneeded {1} to {2}... | Trwa przenoszenie: {0} niepotrzebnych {1} do {2}... |
| Moving {0} unneeded {1} to {2}...<br>_(one form)_ | Trwa przenoszenie: {0} niepotrzebny {1} do {2}... |
| Moving {0} unneeded {1} to {2}...<br>_(few form)_ | Trwa przenoszenie: {0} niepotrzebne {1} do {2}... |
| Moved {0} unneeded {1}. | Przeniesiono {0} niepotrzebnych {1}. |
| Moved {0} unneeded {1}.<br>_(one form)_ | Przeniesiono {0} niepotrzebny {1}. |
| Moved {0} unneeded {1}.<br>_(few form)_ | Przeniesiono {0} niepotrzebne {1}. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Sprawdź, czy twoje programy nadal normalnie się aktualizują i odinstalowują, a potem skasuj {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Możesz usunąć zbędną kopię pliku instalatora, którą InstallerClean zostawił w twoim folderze kopii zapasowej: {0}. Sam plik nie został przeniesiony i nadal jest w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Możesz usunąć zbędne kopie plików instalatora, które InstallerClean zostawił w twoim folderze kopii zapasowej: {0}. Same pliki nie zostały przeniesione i nadal są w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean jest darmowy. Jeśli ci pomógł, napiwek będzie bardzo mile widziany: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Zaktualizować teraz? Zdecydowanie zaleca się korzystanie z najnowszej wersji. [{0}/{1}] |
| Y | T |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Brak odpowiedzi po minucie, więc InstallerClean aktualizuje się bez pytania, tak jak wtedy, gdy nie ma kto odpowiedzieć. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Wysłać anonimowy raport z tego uruchomienia? Jest zapisany w {0}. Wpisz ?, aby zobaczyć, co zawiera. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Wysłać anonimowy raport uzupełniający do pierwszego raportu z tego komputera? Podczas tamtego pierwszego uruchomienia część plików trzeba było pozostawić bez zmian, ponieważ Instalator Windows mógł być zajęty albo mieć zadania czekające na ponowne uruchomienie komputera. Ten raport pokazuje, jak poszło dzisiejsze uruchomienie. Jest zapisany w {0}. Wpisz ?, aby zobaczyć, co zawiera. [{1}/{2}/?] |
| the chart at {0} | wykresu pod adresem {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Raport dodaje twój wynik do {0}, który pokazuje, ile miejsca ludzie odzyskują dzięki InstallerClean. Zawiera też te dane techniczne, które pomagają mi wyłapywać błędy: |
| The full report is printed below. | Pełny raport wyświetlono poniżej. |
| Report sent. Thank you. | Raport wysłany. Dziękuję. |
| Report not sent. | Raport nie został wysłany. |
| No answer after a minute. | Brak odpowiedzi po minucie. |
| Cancelled while sending the report. It may have arrived anyway. | Anulowano podczas wysyłania raportu. Mógł mimo to dotrzeć. |
| The report could not be sent. It is kept in {0}. | Nie udało się wysłać raportu. Jest przechowywany w {0}. |
| Sending a report left waiting by an earlier run. | Wysyłanie raportu oczekującego od wcześniejszego uruchomienia. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | Nowa wersja przeskanuje i wyświetli listę tego, co znajdzie, niczego nie usuwając. Aby usunąć, uruchom potem ponownie /d. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | Nowa wersja przeskanuje i wyświetli listę tego, co znajdzie, niczego nie przenosząc. Aby przenieść, uruchom potem ponownie /m. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean jest w użyciu, więc nie może się teraz zaktualizować. |
| Running {0} with InstallerClean {1} instead. | Zamiast tego polecenie {0} zostanie uruchomione w wersji InstallerClean {1}. |
| The newer version couldn't be run. | Nie udało się uruchomić nowszej wersji. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | Polecenie {0} zostanie uruchomione w wersji InstallerClean {1}. Po zakończeniu ta wersja zastąpi tę kopię. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Ta wersja wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem znów uruchom InstallerClean, aby zaktualizować. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Łatwo to cofnąć. Przenieś je z {0} z powrotem do {InstallerFolder}, a wszystko wróci do stanu sprzed. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean nie mógł już potwierdzić folderu kopii zapasowej, więc zatrzymał się. Sprawdź {0}, a potem uruchom polecenie ponownie. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Inny proces InstallerClean trzyma blokadę pojedynczej instancji (okno aplikacji, inne uruchomienie z wiersza polecenia lub program odinstalowujący InstallerClean). Kod zakończenia 75 (stan przejściowy); można bezpiecznie spróbować ponownie później. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Zatrzymano po usunięciu {0}/{1} {2}: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 2 (częściowo). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Zatrzymano po przeniesieniu {0}/{1} {2} do {3}: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 2 (częściowo). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Zatrzymano przed usunięciem jakiegokolwiek pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 75 (stan przejściowy). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Zatrzymano przed przeniesieniem jakiegokolwiek pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 75 (stan przejściowy). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Zatrzymano bez usunięcia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionego powyżej pliku nie udało się usunąć. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Zatrzymano bez usunięcia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionych powyżej plików (łącznie {0}) nie udało się usunąć. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Zatrzymano bez przeniesienia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionego powyżej pliku nie udało się przenieść. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Zatrzymano bez przeniesienia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionych powyżej plików (łącznie {0}) nie udało się przenieść. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean potrzebuje uprawnień administratora, żeby widzieć każdy program zainstalowany na tym komputerze, a nie działa jako administrator, więc nie przeprowadzi skanowania. Nic nie zostało zmienione. Uruchom go ponownie z wiersza polecenia administratora. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean potrzebuje uprawnień administratora, aby umieścić pliki z powrotem w {InstallerFolder}, a nie działa jako administrator, więc niczego nie umieścił z powrotem. Nic nie zostało zmienione. Uruchom go ponownie z wiersza polecenia administratora. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Uwaga: zapis do dziennika zdarzeń nie powiódł się. Sprawdź uprawnienia dziennika „Aplikacja” lub zasady grupy. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - oczyszczanie {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | Usuwa .msi i .msp z cache, zbędne każdemu zainstalowanemu programowi. |
| Needs an elevated (administrator) prompt and won't scan without one. | Wymaga wiersza polecenia administratora; inaczej nie skanuje. |
| Usage: | Sposób użycia: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help      Pokaż tę pomoc (akceptuje też /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version   Wypisz wersję (akceptuje też -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices   Wypisz uwagi dotyczące innych firm |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s          Tylko skanuj - lista niepotrzebnych |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d          Trwale usuń niepotrzebne pliki |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m          Przenieś do zapisanego folderu |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m ŚCIEŻKA  Przenieś do wskazanej ścieżki |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli blokuje wiersz polecenia aż do końca, więc skrypt<br>albo zadanie zaplanowane może na niego zaczekać. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Folder dla każdego użytkownika; zaplanowane lub SYSTEM: /m ŚCIEŻKA. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Przed skanowaniem sprawdza, czy jest nowsza wersja InstallerClean, chyba<br>że opcja „Automatycznie sprawdzaj aktualizacje” jest wyłączona dla konta,<br>na którym działa. Gdy jego okno jest widoczne na ekranie, a jego wejście i<br>wyjście nie są przekierowane, pyta przed aktualizacją i aktualizuje się,<br>jeśli nikt nie odpowie w ciągu minuty. W każdym innym przypadku, na<br>przykład w zadaniu zaplanowanym uruchamianym niezależnie od tego, czy ktoś<br>jest zalogowany, aktualizuje się bez pytania. Dodaj /noupdate, aby pominąć<br>sprawdzanie. |
| Exit codes: | Kody zakończenia: |
|   0   success: the run did what it was asked |   0   sukces: zrobił to, o co poproszono |
|   1   nothing processed: the run failed or was refused |   1   nic nie przetworzono: uruchomienie zawiodło albo zostało odrzucone |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   częściowo: część przetworzona, część nie (błąd albo Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  stan przejściowy: coś zablokowało uruchomienie (zob. komunikat) |
|   130 cancelled (Ctrl+C) |   130 anulowano (Ctrl+C) |
