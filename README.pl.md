<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <strong>Polski</strong> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Otwartoźródłowe narzędzie do bezpiecznego oczyszczania <code>C:\Windows\Installer</code>, ukrytego folderu systemu Windows, który po cichu pożera miejsce na dysku.</strong></p>

<p align="center"><em>Uruchamiaj go od wielkiego dzwonu. Może zwolnisz trochę miejsca. Ruszaj dalej, wszystko czyste.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Licencja: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.0-blue" alt="Wydanie GitHub"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-158k-brightgreen" alt="Łączna liczba pobrań"></a>
</p>

- **Co to:** `C:\Windows\Installer` to ukryty folder, w którym Windows trzyma instalatory i aktualizacje programów zainstalowanych z pakietu `.msi`, takich jak Adobe Acrobat Reader, LibreOffice i środowiska uruchomieniowe Visual C++, które instaluje przy okazji inne oprogramowanie. Z czasem zbierają się w nim pliki, których nic na komputerze już nie potrzebuje. Oczyszczanie dysku i Czujnik pamięci, które są częścią Windows, omijają go, podobnie jak zewnętrzne programy czyszczące, takie jak CCleaner i BleachBit. InstallerClean robi tę jedną rzecz: znajduje te pliki i usuwa je albo przenosi do kopii zapasowej.

- **Warto poświęcić kilka minut:** Uruchom go, zwłaszcza jeśli narzędzie do analizy miejsca na dysku, takie jak [WinDirStat](https://github.com/windirstat/windirstat), WizTree czy TreeSize, pokazało ci, że `C:\Windows\Installer` jest duży, albo po prostu potrzebujesz więcej miejsca na dysku C:. Skanuje sam przy otwarciu, zwykle w kilka sekund, i pokazuje, ile może zwolnić. Usunięcie plików to jedno kliknięcie i jedno na potwierdzenie. Spróbuj i zobacz: na większości komputerów jest co zwolnić, a nie musisz wiedzieć, czym są te pliki.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pl-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pl-1-light.svg"><img src="docs/quotes/pl-1-light.svg" width="400" alt="Legally_Alienated, YouTube (przetłumaczono z angielskiego oryginału): Wow, właśnie zwolniłem prawie 200GB miejsca na dysku - spędziłem godziny, próbując ustalić, gdzie znika miejsce na moim prawie 10-letnim sprzęcie - teraz już wiem i mogę to naprawić, wielkie dzięki"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pl-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pl-2-light.svg"><img src="docs/quotes/pl-2-light.svg" width="400" alt="Życzliwy darczyńca (przetłumaczono z angielskiego oryginału): Łatwy w instalacji i obsłudze, a instrukcje są jasne. Dobra robota!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pl-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pl-3-light.svg"><img src="docs/quotes/pl-3-light.svg" width="400" alt="Życzliwy darczyńca (przetłumaczono z angielskiego oryginału): Zaoszczędziło mi 12 GB w minutę. Szacun."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pl-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pl-4-light.svg"><img src="docs/quotes/pl-4-light.svg" width="400" alt="BSRider, r/sysadmin (przetłumaczono z angielskiego oryginału): Polecałbym InstallerClean [...], bo ma opcję tylko z CLI (albo wersję przenośną, jeśli chcesz GUI), którą można po prostu oskryptować przez zaplanowane zadanie [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pl-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pl-5-light.svg"><img src="docs/quotes/pl-5-light.svg" width="400" alt="leehelck4606, YouTube (przetłumaczono z angielskiego oryginału): odzyskałem tym 4 gb. niewiele, ale każdy kawałek się liczy."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pl-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pl-6-light.svg"><img src="docs/quotes/pl-6-light.svg" width="400" alt="Życzliwy darczyńca (przetłumaczono z angielskiego oryginału): Dzięki za aplikację! Teraz mogę dalej używać laptopa!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-pl-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-pl-light.svg" />
    <img alt="Wykres słupkowy pokazujący, ile raportów zwolniło miejsce i ile miejsca zwolniły" src="docs/reports-pl-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Ile miejsca:** Wykres powyżej pokazuje wyniki opcjonalnych raportów wysłanych z aplikacji (dzięki wszystkim). Wśród tych <!-- reports-freedpct-start -->64%<!-- reports-freedpct-end -->, które zwolniły miejsce, mediana zwolnionego miejsca to <!-- reports-median-start -->1,5 GB<!-- reports-median-end -->. To pliki, o których istnieniu pewnie nie masz pojęcia i które po prostu zajmują miejsce. <!-- reports-over5gb-start -->20,6%<!-- reports-over5gb-end --> *wszystkich* maszyn odzyskało 5 GB lub więcej, a niektóre zwolniły setki GB. Im więcej oprogramowania opartego na MSI instalujesz, tym więcej niepotrzebnych plików będziesz mieć.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Kliknij, aby zobaczyć</kbd>, jak wyglądałby wykres, gdyby raporty były dokładnym obrazem wszystkich pobrań (158 144)</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-pl-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-pl-scaled-light.svg" />
      <img alt="Wykres słupkowy pokazujący, ile pobrań zwolniłoby miejsce i ile by go zwolniło, przeliczony na podstawie raportów" src="docs/reports-pl-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Czy to bezpieczne:** Tak. Umieszcza plik na liście tylko wtedy, gdy rekordy Instalatora Windows, odczytane na dwa sposoby, pokazują, że nic zainstalowanego na komputerze go nie potrzebuje, a każdy plik sprawdza jeszcze raz tuż przed przeniesieniem lub usunięciem. Wszystko, czego nie potrafi rozstrzygnąć, pozostawia bez zmian. Szczegóły są w części [Jak to działa](#jak-to-działa). InstallerClean pobrano ponad 150 000 razy, a ponad 6000 komputerów wysłało opcjonalny, szczegółowy raport o tym, jak poszedł ich pierwszy przebieg. Wśród [zgłoszeń](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue), które założyli ludzie, żadne nie dotyczy tego, że aplikacja coś zepsuła; tam, gdzie pomyliła się co do plików, była zbyt ostrożna, i zostało to naprawione. Jeśli zarządzasz komputerami przez WSUS albo ze wspólnego punktu instalacyjnego, [przeczytaj to najpierw](#sysadmins).
- **Nic o tobie:** Otwarty kod źródłowy (Apache 2.0). Bez konta, bez reklam, bez śledzenia i bez niczego działającego w tle, chyba że przenoszenie albo usuwanie zostanie przerwane: wtedy zadanie uruchamiane przy starcie odkłada pliki na miejsce. Przy uruchomieniu sprawdza, czy na GitHubie jest nowsza wersja, co możesz wyłączyć, a przy pierwszym uruchomieniu na danym komputerze wysyła jeden anonimowy raport o jego przebiegu (a w rzadkich przypadkach jeden raport uzupełniający), chyba że na ekranie wyników odznaczysz pole.
- **Pobierz:** [Pobierz najnowszą wersję](../../releases/latest). Uruchom; przeklikaj się przez [ostrzeżenie, jakie pokaże Windows](#unknown-publisher) i [monit administratora](#admin). Przenieś albo usuń to, co znajdzie. Gotowe.

[![Wesprzyj mnie na Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Spis treści

- [Folder, o którym nikt ci nie mówi](#folder-o-którym-nikt-ci-nie-mówi)
- [W poszukiwaniu pomocy](#w-poszukiwaniu-pomocy)
- [Co robi InstallerClean](#co-robi-installerclean)
- [Zrzuty ekranu](#zrzuty-ekranu)
- [Jak to działa](#jak-to-działa)
- [Pobieranie](#pobieranie)
  - [Sprawdzanie samego pobranego pliku](#sprawdzanie-samego-pobranego-pliku)
- [FAQ](#faq)
- [Wiersz poleceń](#wiersz-poleceń)
  - [Jeśli zarządzasz komputerami przez WSUS albo ze wspólnego punktu instalacyjnego](#sysadmins)
- [Dostępność](#dostępność)
- [Polityka podpisywania kodu](#polityka-podpisywania-kodu)
- [Prywatność](#prywatność)
- [Czego nie robi](#czego-nie-robi)
- [Alternatywy](#alternatywy)
- [Jeśli kiedykolwiek zabraknie pliku w C:\Windows\Installer](#recovery)
- [Wymagania](#wymagania)
- [Kompilacja ze źródeł](#kompilacja-ze-źródeł)
- [Współtworzenie](#współtworzenie)
- [Wesprzyj projekt](#wesprzyj-projekt)
- [Historia gwiazdek](#historia-gwiazdek)
- [Licencja](#licencja)

---

## Folder, o którym nikt ci nie mówi

Na każdym komputerze z Windowsem jest ukryty folder o nazwie `C:\Windows\Installer`. Za każdym razem, gdy instalujesz oprogramowanie korzystające z Instalatora Windows albo nakładasz poprawkę na Microsoft Office, Adobe Acrobat, Visual Studio czy dowolną inną aplikację opartą na `.msi`, kopia tego instalatora lub pliku poprawki `.msp` trafia do tego folderu i tam zostaje.

Gdy nowsza poprawka zastępuje starszą, zostają obie. Zostają też instalatory oprogramowania odinstalowanego dawno temu. DISM służy do zupełnie innego folderu. Z czasem folder rośnie: 1 GB, 5 GB, 20 GB, 50 GB. Na maszynach z dużą ilością oprogramowania korzystającego z MSI (częstym winowajcą jest Acrobat) może [przekroczyć 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

To nie są pliki tymczasowe, które same się odnawiają. To prawdziwy balast: stare instalatory oprogramowania, którego już nie ma, i poprawki zastępowane już wielokrotnie. Gdy raz znikną, nie wracają.

InstallerClean znajduje niepotrzebne pliki i bezpiecznie je usuwa.

## W poszukiwaniu pomocy

Jeśli kiedykolwiek szukałeś pomocy w sprawie tego folderu, pewnie wiesz, jak to wygląda. Ktoś ze 180 GB w `C:\Windows\Installer` pyta, jak go wyczyścić. [Radzą mu uruchomić Oczyszczanie dysku](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Próbuje. Zwalnia 600 MB, ale nic z tego folderu (bo Oczyszczanie dysku nie rusza `C:\Windows\Installer`). Wątek cichnie.

> *„Wszystkie wątki, które udało mi się znaleźć, zwykle polecają te same rzeczy, które nie rozwiązują problemu, a potem zamierają.”*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (przetłumaczono z angielskiego oryginału)

Albo radzą im w ogóle go nie ruszać. W jednym z wątków komuś z folderem Installer o rozmiarze 60 GB powiedziano, żeby [„nie ruszał tego.”](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) Gdy zapytał, co w takim razie ma zrobić, odpowiedź brzmiała: *„Przecież dopiero co ci powiedziałem.”*

Standardowa porada myli dwie różne rzeczy. Usuwanie plików na chybił trafił odbiera ci możliwość aktualizowania i odinstalowywania programów, do których te pliki należały. Usuwanie wyłącznie tych plików, do których nic na komputerze się nie przyznaje albo które Windows ma zapisane jako zastąpione, tej możliwości nie odbiera. InstallerClean robi to drugie.

## Co robi InstallerClean

1. **Skanuje** `C:\Windows\Installer` w poszukiwaniu plików `.msi` i `.msp`
2. **Pyta** Instalator Windows, co jest jeszcze potrzebne, i czyta te same rekordy również wprost z rejestru
3. **Pozostawia bez zmian** każdy plik, którego nadal potrzebuje jakiś program, oraz wszystko, czego te dwa odczyty nie rozstrzygają między sobą
4. **Mówi, ile możesz zwolnić** i ile zostawia bez zmian, z opcjonalnymi oknami szczegółów wymieniającymi każdy plik
5. **Usuwa niepotrzebne pliki**: przenosi je do wybranego przez ciebie folderu kopii zapasowej albo usuwa trwale

## Zrzuty ekranu

<p>
  <img src="docs/screenshots/pl/01-initial-scan.webp" alt="Ekran powitalny z logo InstallerClean po zakończeniu skanowania" width="900"><br>
  <em>Pierwsze skanowanie.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pl/02-main-window.webp" alt="Okno główne pokazujące 109 niepotrzebnych plików do wyczyszczenia (5,56 GB) i 34 pliki pozostawione bez zmian (785,8 MB), z polem folderu kopii zapasowej oraz przyciskami Usuń trwale i Przenieś" width="900"><br>
  <em>Wyniki: ile można usunąć, ile zostało bez zmian.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pl/03-details-safe-to-delete.webp" alt="Okno „Niepotrzebne pliki, które można bezpiecznie usunąć” z listą plików do usunięcia posortowanych według rozmiaru, z powodem przy każdym z nich i szczegółami wybranego pliku" width="900"><br>
  <em>Szczegóły plików, które mogą zniknąć: powód, dla którego każdy z nich jest zbędny, i to, co plik mówi sam o sobie.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pl/04-details-left-alone.webp" alt="Okno „Pliki pozostawione bez zmian” z listą zainstalowanych programów i szczegółami, jakie wybrany pakiet podaje o sobie" width="900"><br>
  <em>Szczegóły plików pozostawionych bez zmian: program, do którego według Windows należy każdy z nich, i to, co plik mówi sam o sobie.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pl/05-move-dialog.webp" alt="Potwierdzenie przeniesienia z pytaniem o przeniesienie 109 plików (5,56 GB) do wybranego folderu kopii zapasowej" width="900"><br>
  <em>Potwierdzenie przed każdą z akcji. Przenieś robi kopię zapasową plików w wybranym przez ciebie folderze. Albo usuń je trwale.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pl/06-moving.webp" alt="Nakładka postępu podczas przenoszenia: 76 z 109 plików (62%), plik właśnie przenoszony i przycisk Anuluj" width="900"><br>
  <em>Przenoszenie w toku. Na ten sam dysk jest natychmiastowe. Na inny dysk trwa tym dłużej, im więcej GB.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pl/07-success-done.webp" alt="Nakładka sukcesu pokazująca zwolnione 5,56 GB, 109 plików przeniesionych do folderu kopii zapasowej i uwagę, żeby skasować ten folder, gdy wszystko jest w porządku" width="900"><br>
  <em>Gotowe. Miejsce odzyskane. Pliki w kopii zapasowej, dopóki nie nabierzesz pewności, że wszystko jest w porządku. Potem skasuj folder kopii zapasowej.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pl/08-scanned-again-all-clean.webp" alt="Nakładka „Wszystko czyste” po ponownym skanowaniu: nie ma czego czyścić w C:\Windows\Installer" width="900"><br>
  <em>Po ponownym skanowaniu. Nic już do wyczyszczenia.</em>
  <br><br>
</p>

## Jak to działa

Gdy Instalator Windows instaluje program, zachowuje kopię instalatora (plik `.msi`) w `C:\Windows\Installer`, a gdy nakłada aktualizację (poprawkę `.msp`), zachowuje również jej kopię. Pracuje na tych kopiach, gdy program jest później naprawiany, aktualizowany lub odinstalowywany, i dlatego leżą tam długo po zakończeniu instalacji. Zostają też kopie, których nic już nie potrzebuje, na przykład po programach odinstalowanych od tamtej pory i po starych aktualizacjach, które zastąpiła nowsza.

InstallerClean umieszcza plik na liście plików, które można bezpiecznie usunąć, z jednego z dwóch powodów:

- **Osierocony:** nic na komputerze nie przyznaje się do tego pliku. Nie wskazuje go żaden zainstalowany program ani żadna zarejestrowana aktualizacja.
- **Zastąpiony:** Windows zapisał, że zastąpiła go nowsza aktualizacja, i żaden program na tym komputerze nie mógłby do niego wrócić. Windows zachowuje taki plik, dopóki nie odinstalowano każdego programu, do którego należy, albo aktualizacji nie usunięto ze wszystkich, więc komputer, który ma Adobe Acrobat od dłuższego czasu, może trzymać kilka takich plików.

InstallerClean zna te programy, o których Instalator Windows ma rekord na komputerze w chwili skanowania, i wszystko poniżej dotyczy właśnie ich.

### Ustalanie, których plików nikt nie potrzebuje

**Pyta Instalator Windows i czyta te same rekordy drugim sposobem.** Pyta Instalator Windows, przez jego API w `msi.dll`, o każdy program zainstalowany na komputerze, na każdym koncie, i o każdą aktualizację zarejestrowaną przy każdym z nich, wraz z plikiem w pamięci podręcznej, który każda wskazuje. Windows wydaje je po jednym, aż zasygnalizuje, że nie ma już nic więcej, a lista, która urywa się za wcześnie, wygląda tak samo jak ta, która doszła do końca. Dlatego InstallerClean czyta też te same rekordy wprost z rejestru, dla każdego konta, gdzie klucz wydaje całą swoją listę naraz, i pyta o każdy program, który rejestr podaje, a którego pierwszy odczyt nie znalazł. Drugi odczyt może tylko dołożyć do tego, co nadal jest potrzebne.

**Dopasowuje każdy rekord do samego pliku, a nie do tego, jak zapisano jego nazwę.** Rekord wskazuje swój plik w pamięci podręcznej ścieżką, a do tego samego pliku może prowadzić kilka ścieżek (krótka nazwa, dowiązanie, inna droga do tego samego folderu). InstallerClean pyta Windows, którym plikiem na dysku naprawdę jest każda ścieżka, i porównuje pliki, a nie nazwy. Jeśli Windows nie zidentyfikuje pliku z rekordu albo nie powie, dokąd prowadzi zapisana ścieżka, żaden plik znaleziony przez wypisanie folderu nie trafia wtedy na listę, bo którykolwiek z nich mógł być tym, o który chodziło w rekordzie.

**Pyta też z drugiej strony.** O Osieroconym pliku rozstrzyga brak czegoś, a to, że InstallerClean nie znalazł rekordu, wyglądałoby tak samo. Zanim więc umieści na liście instalator, do którego nic się nie przyznaje, otwiera plik, odczytuje, dla jakiego programu jest przeznaczony, i pyta Windows, czy ten program jest zainstalowany. Jeśli jest, plik zostaje, chyba że można wykazać, że każda instalacja tego programu używa innego pliku. Porównuje też plik z miejscami, z których zainstalowano każdy program, bo program może do nich wrócić. Plik aktualizacji, do którego nic się nie przyznaje, jest pytany, jaką aktualizacją jest, i zostaje, dopóki Windows nadal ma tę aktualizację zarejestrowaną, chyba że własna kopia zarejestrowanej aktualizacji w pamięci podręcznej jest innym plikiem, który istnieje. Plik, którego nie da się otworzyć, zidentyfikować ani porównać, zostaje. Dysk sieciowy lub udział, który nie odpowiada na czas, jest w tym skanowaniu porzucany: każdy plik, który od niego zależał, zostaje, a InstallerClean podaje nazwę dysku lub udziału, żebyś mógł przeskanować ponownie, gdy zacznie odpowiadać.

**Zastąpiona aktualizacja trafia na listę tylko wtedy, gdy żaden program nie mógłby po nią sięgnąć.** Aktualizacja może być zarejestrowana przy kilku programach, a zastąpiona tylko przy jednym. Dlatego plik Zastąpiony trafia na listę tylko wtedy, gdy:

- Windows zapisał, że aktualizacji nie da się odinstalować;
- każdy program na komputerze został zapytany, czy ma tę aktualizację, i żaden nie ma jej nadal zastosowanej;
- programy, które nazywa sam plik aktualizacji, również zostały zapytane;
- żaden z programów, które mają tę aktualizację albo które ona nazywa, nie ma żadnej aktualizacji, którą według Windows da się odinstalować, bo cofnięcie jednej może sięgnąć po starszy plik;
- żaden zainstalowany program, do którego ta aktualizacja mogłaby jeszcze zostać zastosowana, nie jest bez niej.

Jeśli na cokolwiek z tego nie da się odpowiedzieć, plik zostaje, a jeśli skanowanie nie zdołało w ogóle rozstrzygnąć jakiegoś programu lub rekordu, żaden plik Zastąpiony nie trafia wtedy na listę.

**Jeśli nie zdoła odczytać dość, nie wypisuje niczego.** Skanowanie zatrzymuje się, po ponownej próbie, gdy lista programów lub aktualizacji wraca nieczytelna, gdy Windows ją odrzuca albo gdy się nie kończy. Tak samo, gdy folderu nie da się wypisać w całości i gdy rekordy w ogóle nie wskazują plików z folderu. InstallerClean podaje powód i niczego nie wypisuje.

**Zostawia w spokoju wszystko, co może się zmieniać.** Wypisuje folder, zanim przeczyta rekordy, więc plik dodany później nie jest kandydatem. Jeśli Instalator Windows jest zajęty w chwili rozpoczęcia skanowania (z powodu Windows Update albo instalowanego lub usuwanego programu), instalacja się nie skończyła albo zmiana w folderze czeka na ponowne uruchomienie, InstallerClean zostawia wtedy bez zmian każdy plik, do którego nic się nie przyznaje, i mówi, żeby przeskanować ponownie. Plik, do którego nic się nie przyznaje, a który zmienił się po rozpoczęciu skanowania, również zostaje; ocenia się to po jego czasach i po dzienniku zmian NTFS, który wychwytuje też plik skopiowany ze starymi czasami. Jeśli zegar komputera cofnął się w trakcie skanowania, na liście są tylko te pliki, do których nic się nie przyznaje, a które według dziennika zmian nie uległy zmianie.

**Dotyka tylko plików `.msi` i `.msp` leżących bezpośrednio w `C:\Windows\Installer`.** Nie wchodzi do podfolderów i zostawia każdy plik, który jest dowiązaniem albo który Windows rozwiązuje na miejsce poza folderem.

<details>
<summary>Wywołania Instalatora Windows, z których korzysta</summary>

- `MsiEnumProductsEx`, aby wypisać każdy zainstalowany program, i ponownie, z pojedynczym kodem produktu, aby zapytać, czy ten konkretny program jest zainstalowany
- `MsiEnumPatchesEx`, aby wypisać zarejestrowane aktualizacje, zarówno dla pojedynczego programu, jak i w obrębie całego komputera
- `MsiGetProductInfoEx`, aby odczytać nazwę programu, wskazywany przez niego plik w pamięci podręcznej i to, czy jest jedną z kilku instalacji tego samego programu
- `MsiGetPatchInfoEx`, aby odczytać stan aktualizacji, to, czy Windows potrafi ją odinstalować, oraz wskazywany przez nią plik w pamięci podręcznej
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` i `MsiSourceListGetInfo`, aby odczytać, skąd zainstalowano każdy program
- `MsiDeterminePatchSequence`, aby zapytać, czy zastąpiona aktualizacja nadal miałaby zastosowanie do programu, który jej nie ma
- `MsiGetSummaryInformation` i `MsiSummaryInfoGetProperty`, aby odczytać z pliku aktualizacji, do których programów można ją zastosować
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` i `MsiRecordGetString`, aby odczytać z pliku instalatora, dla jakiego programu jest przeznaczony

</details>

### Gdy naciskasz Przenieś albo Usuń trwale

**Najpierw sprawdza jeszcze raz.** Nic się nie dzieje, dopóki nie potwierdzisz. Wtedy InstallerClean czeka, aż Instalator Windows przestanie być zajęty, i przeprowadza całą decyzję od nowa dla każdego pliku z listy, czytając rekordy na nowo, a jednocześnie obserwuje rekordy Instalatora Windows w rejestrze. Jeśli zmienią się w trakcie sprawdzania, sprawdza jeszcze raz. Plik, którego drugie sprawdzenie nie potwierdzi, zostaje, a ekran końcowy mówi, ile ich było. Okno czeka na Instalator Windows tak długo, jak trzeba, z przyciskiem Anuluj; wiersz poleceń czeka do 30 minut ([Zanim wstawisz to do skryptu](#zanim-wstawisz-to-do-skryptu)).

**Potem obsługuje jeden plik naraz.** Dla każdego pliku:

1. otwiera plik tak, żeby nic innego nie mogło go otworzyć, i sprawdza, że to nadal ten plik, który odczytało sprawdzenie;
2. przenosi go z jego miejsca do tymczasowego folderu InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, i jeszcze raz patrzy na rekordy i na Instalator Windows. Instalator Windows zapisuje, że zamierza użyć pliku, zanim go poszuka, więc plik, który jest poza swoim miejscem, podczas gdy rekordy pozostają bez zmian, nie został wzięty do użytku;
3. usuwa go albo przenosi dalej do twojego folderu kopii zapasowej.

Jeśli po drodze cokolwiek się zmieni lub pójdzie źle, plik wraca od razu na swoje miejsce, a InstallerClean sprawdza jeszcze raz, zanim pójdzie dalej. Poza swoim miejscem jest naraz tylko jeden plik, i tylko między krokami 2 i 3. InstallerClean nie zakłada w trakcie pracy blokady samego Instalatora Windows, więc instalacja, która w międzyczasie się rozpocznie, nie jest wstrzymywana: InstallerClean widzi ją przy następnym spojrzeniu, odkłada na miejsce każdy plik, który ma wtedy poza nim, i czeka.

**Nie pozwala komputerowi zasnąć, gdy trwa przenoszenie albo usuwanie.** Prosi Windows, żeby nie pozwalał komputerowi samoczynnie zasnąć, i wycofuje tę prośbę, gdy przebieg się kończy. Ekran nadal może się wyłączyć, a zamknięcie pokrywy albo wybranie Uśpij nadal usypia komputer.

**Przenieś to kopia zapasowa, którą możesz przywrócić ręcznie.** Przed rozpoczęciem InstallerClean sprawdza folder kopii zapasowej: ma to być pełna ścieżka, nie wewnątrz `C:\Windows\Installer` ani folderu systemowego Windows, miejsce, w którym da się zapisać plik i odczytać go z powrotem, z wystarczającą ilością miejsca na pliki, jeśli trafiają na inny dysk. Na tym samym dysku Przenieś to zmiana nazwy, więc miejsce nie wraca, dopóki nie usuniesz kopii zapasowej. Na inny dysk kopiuje każdy plik, sprawdza, że kopia jest kompletna i zapisana na dysku, i dopiero wtedy usuwa oryginał. Jeśli w folderze kopii zapasowej jest już plik o tej samej nazwie, niczego nie zastępuje: zostawia oba tam, gdzie są, i podaje nazwę tego pliku, żeby każdy przeniesiony plik mógł wrócić pod własną nazwą. Gdyby późniejsza instalacja, aktualizacja lub naprawa kiedykolwiek potrzebowała któregoś z nich, odłożysz pliki z powrotem do `C:\Windows\Installer`.

### Jeśli przenoszenie albo usuwanie zostanie przerwane

Jeśli zaniknie prąd, aplikacja zostanie zamknięta albo Windows nie pozwoli odłożyć pliku, plik może zostać w tymczasowym folderze InstallerClean, `C:\Windows\Installer\InstallerClean-temp`. Instalator Windows nie może użyć pliku w tym miejscu i może go nadal potrzebować, więc go nie usuwaj. InstallerClean odkłada go na miejsce:

- przy następnym skanowaniu, zanim cokolwiek wypisze;
- przy następnym uruchomieniu systemu lub zalogowaniu, przez zaplanowane zadanie, które tworzy każde przenoszenie lub usuwanie, o ile to możliwe, niezależnie od tego, czy otworzysz InstallerClean ponownie. Zadanie znika, gdy nie ma już nic do odłożenia, albo po 30 dniach;
- przy odinstalowaniu InstallerClean.

Odłożenie pliku niczego nie zastępuje. Jeśli któryś nie może wrócić, InstallerClean mówi, który to plik, dlaczego tam jest i jak samemu przenieść go z powrotem.

## Pobieranie

Trzy warianty, wybierz jeden:

- **Portable** (`InstallerClean-portable.exe`): jeden plik. Bez instalacji, bez deinstalatora: kliknij dwa razy i działa. Zachowaj plik na następny raz albo usuń go, gdy skończysz.
- **Setup** (`InstallerClean-3.8.0-setup.exe`): zwykły instalator Windows. Dodaje wpis w menu Start i deinstalator. Schowany wśród programów, więc łatwo go znaleźć za pół roku albo uruchamiać częściej, jeśli dużo instalujesz i odinstalowujesz.
- **CLI** (`installerclean-cli.exe`): sama wersja wiersza poleceń, jeden plik. Bez instalacji, bez deinstalatora. Wrzuć go na komputer kliencki, uruchom skanowanie albo czyszczenie, usuń. Stworzony do skryptowania, zaplanowanych zadań i masowego wdrażania, gdy chcesz wykonać operacje bez aplikacji desktopowej na komputerze klienta. Zob. [Wiersz poleceń](#wiersz-poleceń), aby poznać argumenty i kody wyjścia.

Nazwa pliku instalatora zawiera numer wersji, więc pobrana kopia mówi, czym jest. Wersja wiersza poleceń zachowuje zwykłą nazwę `installerclean-cli.exe`, żeby zaplanowane zadania i skrypty, które na nią wskazują, działały dalej mimo aktualizacji.

Pobierz ze [strony wydań](../../releases/latest), a następnie uruchom. Jest niepodpisany, więc Windows pokazuje ostrzeżenie o „nieznanym wydawcy”; [FAQ](#unknown-publisher) wyjaśnia, co zobaczysz i dlaczego jest to bezpieczne.

Aplikacja skanuje automatycznie przy starcie. Przejrzyj wyniki, a następnie kliknij **Przenieś** lub **Usuń trwale**.

Albo zainstaluj przez [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Albo zainstaluj przez [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Albo zainstaluj przez [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Sprawdzanie samego pobranego pliku

InstallerClean jest niepodpisany. Oto, co możesz sprawdzić, zanim go uruchomisz:

- Skrót SHA-256 każdego pliku do pobrania jest na stronie jego wydania.
- VirusTotal: każdy build jest skanowany przed publikacją, a strona wydania zawiera pełny wynik dla każdego silnika i każdego pliku.
- Kod źródłowy jest tutaj: [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). Usługi skanowania, odpytywania, przenoszenia, usuwania, ustawień i oczekującego ponownego uruchomienia są objęte automatycznym zestawem testów, który uruchamia się w Windows przy każdym pushu do `main` i przy każdym pull requeście, a plakietka CI u góry tej strony pokazuje wynik.
- Buildy wydań są deterministyczne: ten sam kod źródłowy, ten sam SDK i te same flagi publikowania dają te same bajty, a wydania nie da się otagować, jeśli którykolwiek składnik buildu nie zgadza się ze źródłem na tym tagu. Możesz więc przełączyć się na ten tag, zbudować go samodzielnie i porównać skróty z opublikowanymi. Opis każdego wydania zawiera to, co jest do tego potrzebne: wersję SDK, którą je zbudowano, oraz flagi publikowania dla każdego pliku, którego nie zbudowano z ustawieniami domyślnymi. Instalator kompiluje Inno Setup, a nie SDK, więc odtworzenie jego skrótu wymaga także tej samej wersji Inno Setup i kompilacji przez `scripts/compile-setup.ps1`, który każdemu plikowi pakowanemu do instalatora nadaje datę i godzinę commita.
- <!-- downloads-start -->158 000+<!-- downloads-end --> pobrań w serwisach GitHub, MajorGeeks i Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) testuje każde zgłoszenie w maszynie wirtualnej i umieszcza je na liście tylko wtedy, gdy przejdzie ich kontrolę.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="MajorGeeks: certyfikat 100% czystości" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) sprawdziła aplikację i wystawiła certyfikat potwierdzający brak programów szpiegujących, adware i wirusów.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Nagroda Softpedia 100% FREE, certyfikat: brak programów szpiegujących, adware i wirusów" width="190"></a>

## FAQ

<a id="admin"></a>

**Dlaczego wymaga uprawnień administratora?** Z dwóch powodów. Każdy może czytać `C:\Windows\Installer`, ale zmieniać go może tylko administrator: przenoszenie i usuwanie tam plików oraz utworzenie w nim tymczasowego folderu InstallerClean wymagają uprawnień administratora. Poza tym administrator może zapytać Windows o programy zainstalowane na dowolnym koncie na tym komputerze, a zwykły użytkownik nie: bez tych uprawnień Windows odpowiedziałby, że program nie jest zainstalowany, choć jest, i to w kontroli, która rozstrzyga, czy plik jest jeszcze potrzebny.

<a id="unknown-publisher"></a>

**Dlaczego Windows pisze „Nieznany wydawca”?** InstallerClean nie jest podpisany cyfrowo, a Windows oznacza pliki pobrane z internetu, więc przy pierwszym uruchomieniu SmartScreen zwykle pokazuje „System Windows ochronił ten komputer”, a wydawca figuruje jako nieznany. Płatny certyfikat do podpisywania kosztuje co roku, a wolę, żeby aplikacja pozostała darmowa, niż za niego płacić, więc złożyłem wniosek do SignPath Foundation, która podpisuje oprogramowanie open source za darmo, i InstallerClean został przyjęty (zob. [Polityka podpisywania kodu](#polityka-podpisywania-kodu)). Certyfikat nie został jeszcze wystawiony, więc na razie kliknij **Więcej informacji**, a potem **Uruchom mimo to**. Można to zrobić bez obaw: kod źródłowy jest publiczny, a każde wydanie ma linki do VirusTotal i skróty SHA-256, które możesz wcześniej sprawdzić.

**Czy działa na Windows 7 lub 8?** Nie. Wymaga Windows 10 w wersji 1607 lub nowszej albo Windows 11. Instalator odmawia instalacji na czymkolwiek starszym, a wersja przenośna i wiersz poleceń mówią o tym i kończą działanie.

## Wiersz poleceń

`installerclean-cli.exe` to wersja wiersza poleceń: to samo skanowanie, Przenieś i Usuń trwale, bez okna. Czeka, aż skończy, zanim zwróci sterowanie, więc skrypt albo zaplanowane zadanie może na niego zaczekać.

### Flagi

| Flaga | Co robi | Przyjmuje też |
|---|---|---|
| `/s` | Tylko skanowanie. Wypisuje, co by usunął, z nazwą, rozmiarem i powodem dla każdego pliku. Niczego nie usuwa. | |
| `/d` | Skanuje, sprawdza jeszcze raz, a następnie trwale usuwa niepotrzebne pliki. | |
| `/m` | Skanuje, sprawdza jeszcze raz, a następnie przenosi je do folderu zapisanego w GUI. | |
| `/m ŚCIEŻKA` | Skanuje, sprawdza jeszcze raz, a następnie przenosi je do folderu `ŚCIEŻKA`, czyli pełnej ścieżki poza `C:\Windows\Installer` i folderami systemowymi Windows. Ujmij ścieżkę w cudzysłów, jeśli zawiera spację. | |
| `--help` | Wypisuje sposób użycia i kończy się kodem `0`. | `/?`, `-h` |
| `--version` | Wypisuje wersję i kończy się kodem `0`. | `-v` |
| `--notices` | Wypisuje uwagi i licencje dotyczące cudzych prac zawartych w InstallerClean i kończy się kodem `0`. | |

Wielkość liter we flagach nie ma znaczenia, więc `/S` i `/D` działają tak samo jak `/s` i `/d`. Tylko jedna z tych flag na przebieg: nie można ich łączyć, a po `/s` i `/d` nie podaje się ścieżki. `/noupdate` można dodać do każdej z nich, przed nią lub po niej ([Zanim wstawisz to do skryptu](#zanim-wstawisz-to-do-skryptu)).

Każdy przebieg, który skanuje, `/s` włącznie, najpierw odkłada na miejsce każdy plik instalatora, który przerwane przenoszenie lub usuwanie zostawiło w tymczasowym folderze InstallerClean, o ile Windows na to pozwala, i mówi o tym. `/d` i `/m` sprawdzają potem każdy plik jeszcze raz przed działaniem, tak jak okno ([Jak to działa](#jak-to-działa)).

Uruchomiony bez argumentu wypisuje sposób użycia i kończy się kodem `1`, więc zaplanowane zadanie, które zgubi swoją flagę, zawodzi w widoczny sposób, zamiast po cichu nie robić nic. Nierozpoznana flaga daje wiersz z błędem, potem sposób użycia, i również kod `1`. Ścieżka przeniesienia ze spacją, nieujęta w cudzysłów, jest odrzucana tak samo, zamiast zostać po cichu ucięta, a komunikat mówi, żeby ująć ją w cudzysłów.

### Kody wyjścia

To kody, które samo narzędzie opisuje w `--help`:

| Kod | Znaczenie |
|---|---|
| `0` | Sukces. Przebieg zrobił to, o co go poproszono, i nic nie zawiodło. |
| `1` | Nic nie przetworzono. Przebieg zawiódł albo został odrzucony. |
| `2` | Częściowo. Część przetworzono, część nie, w tym po Ctrl+C w połowie albo gdy Instalator Windows pozostał zajęty przez 30 minut po przetworzeniu części plików. |
| `75` | Stan przejściowy. Coś, co mija samo, zablokowało przebieg, zanim cokolwiek przetworzono: okno albo inny przebieg InstallerClean trzymający blokadę, Instalator Windows zajęty przez 30 minut, jego rekordy zmieniające się przy każdym sprawdzeniu albo zmiana w folderze czekająca na ponowne uruchomienie. Wypisany komunikat mówi, co z tego. |
| `130` | Anulowano przez Ctrl+C, zanim cokolwiek przetworzono. |

Kod `1` obejmuje zarówno odmowę, jak i awarię, a odmowa nie jest usterką: po prostu zapełniony folder docelowy i wartość rejestru, której aplikacja nie zdołała odczytać, zanim czegokolwiek dotknęła, trafiają tutaj tak samo. Kod `0` oznacza, że nic nie zawiodło, a nie że nic nie zostało: `--help`, `--version` i przebieg z samym skanowaniem kończą się kodem `0` niezależnie od tego, czy skanowanie znalazło sześćdziesiąt osiem plików, czy ani jednego, a plik, którego sprawdzenie przed działaniem już nie potwierdza, zostaje bez zmian i jest zgłaszany, a nie liczony jako awaria.

### Dziennik zdarzeń

Każde skanowanie, usunięcie lub przeniesienie zapisuje wpis z wynikiem w dzienniku aplikacji i może dołożyć obok jedno lub więcej powiadomień. Identyfikator zdarzenia jest stabilnym kontraktem dla maszyn, więc system RMM może filtrować po numerze, nie analizując żadnego tekstu:

| ID | Znaczenie |
|---|---|
| `1000` | Sukces |
| `1002` | Częściowo |
| `2000` | Pominięto, stan przejściowy |
| `4000` | Twarda awaria |
| `3000` | Powiadomienie: skanowanie nie objęło wszystkich zainstalowanych produktów |
| `3001` | Powiadomienie: w folderze brakuje plików, których oczekuje Windows |
| `3002` | Powiadomienie: pliki, co do których InstallerClean nie mógł mieć pewności, pozostawiono bez zmian |
| `3003` | Powiadomienie: pliki zastąpione, co do których InstallerClean nie mógł mieć pewności, pozostawiono bez zmian |
| `3004` | Powiadomienie: skanowanie albo sprawdzenie wykonywane przed przeniesieniem lub usunięciem albo w ich trakcie przestało czekać na dysk lub udział i pozostawiło bez zmian pliki, które nadal musiało z nim porównać |
| `3005` | Powiadomienie: narzędzie wiersza poleceń znalazło nowszą wersję i wykonuje polecenie za jej pomocą |
| `3006` | Powiadomienie: narzędzie wiersza poleceń nie mogło zaktualizować się do nowszej wersji, wraz z powodem |
| `3007` | Powiadomienie: nowsza wersja InstallerClean nie została zainstalowana w miejsce aktualizowanej kopii |
| `3008` | Powiadomienie: pliki, które wcześniejsze przenoszenie lub usuwanie zostawiło w tymczasowym folderze InstallerClean, zostały odłożone do folderu Installer |
| `3009` | Powiadomienie: pliki, które wcześniejsze przenoszenie lub usuwanie zostawiło w tymczasowym folderze InstallerClean, nie mogły jeszcze zostać odłożone |
| `3010` | Powiadomienie: InstallerClean nie zapisał swoich ustawień, raportu ani dziennika awarii, ponieważ jego folder albo folder NoFaff, w którym się znajduje, jest punktem połączenia (junction) lub dowiązaniem symbolicznym |

Zakres `3000` to powiadomienie, a nie wynik, i nie liczy się jako rezultat przebiegu, z jednym wyjątkiem: przebieg anulowany po nieudanej aktualizacji zapisuje swoje `3006` jako jedyny wpis. Okno aplikacji i zaplanowane zadanie, które odkłada pliki na miejsce, zapisują także `3008` i `3009`, okno może zapisać `3010` tak jak wiersz poleceń, a nowsza wersja, którą uruchamia aktualizacja z któregokolwiek z nich, zapisuje `3007`. Typ wpisu to Informacje, gdy w przebiegu nic nie poszło źle, i Ostrzeżenie w przeciwnym razie, także dla `4000`: nic nie jest zapisywane na poziomie Błąd. **Dziennik zdarzeń jest zawsze po angielsku**, niezależnie od języka wyświetlania na komputerze, więc wyszukiwanie znanej frazy ma stały cel. Przetłumaczona jest za to konsola: podąża za językiem samego komputera, a rozmiary i daty zapisuje zgodnie z jego regionem.

### Przykłady użycia

Audyt do pliku, bez usuwania czegokolwiek:

```
installerclean-cli /s > audit.txt
```

Comiesięczne przeniesienie do `D:\InstallerBackup`, z kopią CLI umieszczoną w `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

Zadanie czeka na zakończenie przebiegu i zapisuje kod wyjścia jako swój Wynik ostatniego uruchomienia, więc system RMM może opierać się na powyższych kodach.

Z poziomu PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Gotowe, nic nie zawiodło' }
    2       { 'Częściowo, sprawdź wynik' }
    75      { 'Zablokowane, spróbuj ponownie później' }
    default { "Niepowodzenie ($LASTEXITCODE)" }
}
```

### Zanim wstawisz to do skryptu

- **Stare aktualizacje podawane nowym instalacjom.** Jeśli twoje komputery dostają aktualizacje przez WSUS albo ze wspólnego punktu instalacyjnego, najpierw przeczytaj [tę uwagę](#sysadmins).
- **Wymaga podwyższonych uprawnień.** Wszystko, `/s` włącznie. Z wiersza poleceń bez podwyższonych uprawnień Windows odmawia uruchomienia i przekazuje twojej powłoce `740`.
- **Folder zapisany w GUI jest osobny dla każdego użytkownika.** Zadanie działające jako SYSTEM albo na koncie usługi go nie zobaczy, więc takie przebiegi muszą podać `/m ŚCIEŻKA`.
- **SYSTEM sięga do sieci jako konto komputera**, więc folder docelowy `\\serwer\udział` wymaga nadania uprawnień temu kontu.
- **Samo się aktualizuje.** Zanim zeskanuje, sprawdza na GitHubie, czy jest nowsza wersja, a jeśli jest, pobiera ją i uruchamia polecenie już z nią. Gdy nie ma nikogo przy konsoli, kogo można by zapytać (zaplanowane zadanie albo przekierowane wyjście), aktualizuje się bez pytania. Dodaj `/noupdate`, żeby zostać przy wersji, którą masz, albo wyłącz automatyczne sprawdzanie aktualizacji w oknie O programie dla konta, na którym działa zadanie.
- **`/d` i `/m` czekają na Instalator Windows.** Jeśli jest zajęty (trwa instalacja albo się nie skończyła, albo jego usługa nadal działa po jednej), czekają, przed pierwszym plikiem i znowu za każdym razem, gdy zajmie się w trakcie przebiegu. Jeśli pozostaje zajęty przez 30 minut bez przerwy, przebieg się zatrzymuje: kodem `75`, jeśli żadnego pliku jeszcze nie próbowano przetworzyć, kodem `1`, jeśli plik zawiódł i żadnego nie przetworzono, kodem `2`, jeśli część plików już tak. Na zmianę w folderze czekającą na ponowne uruchomienie się nie czeka: przebieg od razu kończy się kodem `75`. Zaplanowanemu zadaniu lub zadaniu RMM daj limit czasu znacznie dłuższy niż 30 minut.
- **`/s` działa obok aplikacji desktopowej.** Nie zakłada blokady obejmującej cały komputer, więc możesz skanować przy otwartej aplikacji. Jeśli w tej chwili inny przebieg InstallerClean odkłada pliki na miejsce, `/s` czeka na niego do minuty, a potem i tak skanuje. `/d` i `/m` zakładają blokadę i od razu kończą się kodem `75`, jeśli okno aplikacji jest otwarte albo blokadę trzyma inny przebieg InstallerClean lub program odinstalowujący.
- **Wszystko idzie na stdout**, łącznie z błędami, gdy już ruszy. Opieraj się na kodzie wyjścia, a nie na analizowaniu tekstu. Odmowy na komputerze, na którym nie może działać (Windows 10 starszy niż wersja 1607 albo brak .NET Framework 4.8), oraz odmowa z powodu podrzuconego obok pliku konfiguracyjnego idą na stderr i kończą się kodem `1`.
- **Przenoszenie odmawia, zamiast zmieniać nazwę.** Jeśli w folderze docelowym jest już plik o tej nazwie, ten plik zostaje w pamięci podręcznej i zostaje wymieniony z nazwy w wyniku, a reszta partii i tak się przenosi. Przebieg, w którym każdy plik trafia na kolizję, nie przetwarza nic i kończy się kodem `1`.
- **Nic nie opróżnia folderu kopii zapasowej.** `/m` tylko dodaje. Opróżnianie go należy do ciebie.
- **`taskkill /pid` to nie jest łagodne anulowanie.** Blokadę pojedynczej instancji odzyskuje następny przebieg. Przebieg zabity, gdy plik jest w tymczasowym folderze InstallerClean, zostawia go tam, dopóki następne skanowanie albo następne uruchomienie systemu nie odłoży go na miejsce.
- **Pierwszy przebieg rejestruje źródło dziennika zdarzeń**, w `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Zostaw je: Podgląd zdarzeń odczytuje opis wpisu przez jego źródło, więc usunięcie go zamienia każdy wpis, który narzędzie już zapisało, w błąd o nieznanym źródle.

### Dlaczego `installerclean-cli`, a nie `installerclean.exe`

`InstallerClean.exe` to okno i ignoruje argumenty wiersza poleceń. `installerclean-cli.exe` to prawdziwy proces konsolowy, więc blokuje wiersz poleceń do czasu zakończenia, a jego wyjście przekierowuje się i przekazuje potokiem jak każde inne. Instalator Setup instaluje oba. Pobranie Portable zawiera tylko GUI; jeśli chcesz wiersz poleceń bez okna, pobierz sam `installerclean-cli.exe` ze [strony wydań](../../releases/latest).

<a id="sysadmins"></a>
### Jeśli zarządzasz komputerami przez WSUS albo ze wspólnego punktu instalacyjnego

*Jeśli twoje komputery dostają aktualizacje wyłącznie z Windows Update albo od własnych programów aktualizujących, ta sekcja cię nie dotyczy: dają programowi najnowszą aktualizację, a najnowsza działa.*

**Co może się zdarzyć.** InstallerClean sprawdza programy na komputerze w chwili skanowania. Program zainstalowany lub zainstalowany ponownie później, jeśli dostanie wtedy starą aktualizację, którą zastąpiła nowsza, może się nie zainstalować, bo kopia tej starej aktualizacji, którą zachował Windows, zniknęła. Dotyczy to tylko plików wypisanych jako Zastąpione. Udało się to wywołać tylko na programach testowych zbudowanych w tym celu i nikt tego nie zgłosił.

**Czy to cię dotyczy.** Tak, jeśli nowe instalacje na twoich komputerach dostają aktualizacje z miejsca, które nadal trzyma starsze, zastąpione:

- wspólny punkt instalacyjny z folderem Updates (tak można skonfigurować Office 2007, 2010, 2013 i 2016);
- WSUS albo Configuration Manager, w których zastąpione aktualizacje nadal są zatwierdzone;
- skrypt lub pakiet, który instaluje stałą listę aktualizacji `.msp`;
- stary plik aktualizacji zastosowany ręcznie do programu zainstalowanego po czyszczeniu.

**Co zrobić.** Jedno z poniższych:

- najpierw usuń stare, zastąpione aktualizacje z folderu instalacyjnego, zatwierdzeń WSUS albo listy aktualizacji, zostawiając tylko bieżące, a potem uruchom InstallerClean. WSUS pozwala odrzucać zastąpione aktualizacje, Configuration Manager wygasza je po ustalonym czasie, a dla Office 2013 i 2016 Microsoft publikuje listę najnowszych aktualizacji;
- albo użyj Przenieś i zachowaj kopię zapasową: jeśli instalacja się potem nie powiedzie, odłóż pliki do `C:\Windows\Installer` i uruchom instalację ponownie;
- albo nie używaj InstallerClean na tych komputerach.

## Dostępność

InstallerClean jest zaprojektowany tak, aby dało się go w pełni obsługiwać z klawiatury i za pomocą czytnika ekranu.

- **W całości obsługiwany z klawiatury.** Wszystko, co aplikacja robi, da się osiągnąć z klawiatury, a kolumny w oknach szczegółów sortuje się również z klawiatury, więc nic tutaj nie wymaga myszy. Przyciski paska tytułu zachowują się jak te w Windows, a dociera się do nich klawiszami Alt+Spacja lub Alt+F4. Fokus klawiatury pozostaje widoczny wszędzie tam, gdzie się znajdzie.
- **Narrator i Dostęp głosowy.** Każdy element sterujący ma etykietę, a widoczne słowo na przycisku to słowo, które uruchamia go głosem. Gdy przenoszenie lub usuwanie się zakończy, wynik jest odczytywany na głos.
- **Stworzony do czytania.** Tekst spełnia wymogi kontrastu WCAG AA w całym ciemnym motywie.

Jeśli cokolwiek tutaj ci przeszkadza, [zgłoś problem](../../issues). Każdy problem z dostępnością traktuję jak błąd.

## Polityka podpisywania kodu

InstallerClean został przyjęty przez [SignPath Foundation](https://signpath.org) do bezpłatnego podpisywania kodu. To program, który podpisuje oprogramowanie open source, żeby przestało trafiać na twój komputer od nieznanego wydawcy. Sam certyfikat nie został jeszcze wystawiony, więc pliki do pobrania są dziś niepodpisane i Windows będzie przed nimi ostrzegał.

Gdy zostanie wystawiony, każde wydanie będzie opatrzone wierszem, o który prosi SignPath: free code signing provided by SignPath.io, certificate by SignPath Foundation. Certyfikat należy do fundacji, a nie do mnie, bo certyfikat musi zostać wystawiony na podmiot prawny, a jednoosobowy projekt nim nie jest. Nie znaczy to, że InstallerClean jest ich ani że mają z nim coś wspólnego poza podpisem.

**Role.** InstallerClean ma jednego opiekuna. Autorzy commitów i recenzenci, czyli kto może wprowadzać kod do projektu: ja. Zatwierdzający, czyli kto może zezwolić na podpisanie wydania: ja.

## Prywatność

Przy pierwszym uruchomieniu InstallerClean na danym komputerze na ekranie wyników jest pole „Wyślij anonimowy raport”, a raport wychodzi, kiedy zamkniesz ten ekran, chyba że je odznaczysz. W rzadkich przypadkach późniejszy przebieg proponuje jeszcze jeden raport uzupełniający, żebym mógł zobaczyć, czy pliki, które pierwszy przebieg musiał zostawić, dało się posprzątać za drugim razem. Raport podaje, co skanowanie znalazło, co pozostawiono bez zmian i dlaczego, czy przeniosłeś, czy usunąłeś, ile to zwolniło, ile trwało i co się nie udało, a do tego wersję aplikacji, język, w którym ją czytasz, język ustawiony w Windows, wersję twojego Windows i losowy kod utworzony dla raportu, żeby został policzony tylko raz, jeśli zostanie wysłany więcej niż raz. Bez nazw plików, bez nazw folderów, bez nazwy konta, bez niczego, co identyfikuje twój komputer, i bez niczego, co pozwoliłoby powiązać ze sobą dwa raporty. Małe „i” obok pola wylicza, co zawiera raport, a „Zobacz dokładnie, co jest wysyłane” pokazuje sam raport. Z raportów powstaje wykres na górze tej strony, żeby każdy mógł zobaczyć, ile miejsca ludzie naprawdę odzyskują. Dzięki nim wiem też, czy aplikacja działa i co pozostawia bez zmian, na komputerach innych niż mój własny.

Bez reklam. Poza raportami łączy się z siecią tylko w dwóch przypadkach: przy uruchomieniu, żeby sprawdzić wersję (jedno zapytanie do GitHuba, które możesz wyłączyć w oknie O programie), oraz przez przyciski z odnośnikami do GitHuba i do strony, na której możesz przekazać darowiznę, jeśli masz ochotę. Pełna [polityka prywatności](PRIVACY.md) (po angielsku).

## Czego nie robi

- WinSxS (`C:\Windows\WinSxS`) to inny folder o innych zasadach. Do niego użyj `Dism /Online /Cleanup-Image /StartComponentCleanup` z wiersza poleceń z podwyższonymi uprawnieniami.
- Brak usługi w tle i brak automatycznego czyszczenia. Aplikacja działa tylko wtedy, gdy ją uruchomisz. Jeśli przenoszenie albo usuwanie zostanie przerwane, zadanie uruchamiane przy starcie odkłada pliki na miejsce, a potem znika.
- Nie zmienia ani twoich zainstalowanych programów, ani bazy danych Instalatora Windows, tylko je odczytuje. Zapisuje do rejestru dwie rzeczy. Pierwsza to jednorazowa rejestracja źródła zdarzeń, dzięki której wpisy InstallerClean pojawiają się w dzienniku zdarzeń systemu Windows; dokonuje jej to, co pierwsze zapisze wpis: narzędzie wiersza poleceń, aplikacja albo zaplanowane zadanie odkładające pliki na miejsce. Druga to wartość odnotowująca, że na komputerze odbył się pierwszy przebieg, dzięki czemu pierwszy anonimowy raport jest proponowany tylko raz.
- Z własnej inicjatywy aplikacja nawiązuje dwa rodzaje połączeń: przy uruchomieniu szybko sprawdza na stronie wydań GitHuba, czy jest nowsza wersja, co możesz wyłączyć w oknie O programie, oraz wysyła anonimowy raport z pierwszego przebiegu na danym komputerze, a w rzadkich przypadkach jeden raport uzupełniający (liczby o przebiegu, nic, co podaje, jak się nazywasz, ani jak nazywają się twoje pliki), chyba że odznaczysz jego pole. Cała reszta dzieje się tylko wtedy, gdy jej każesz: odnośniki do dokumentacji na GitHubie i do strony z darowiznami, które otwierają się w twojej przeglądarce, jeśli je klikniesz.
- Bez pasków narzędzi, bez dołączanego oprogramowania, bez adware.

## Alternatywy

Jeśli szukałeś już wcześniej informacji o tym folderze, narzędziem, na które najpewniej trafiłeś, jest [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). To on robił tę robotę pierwszy, robił ją przez dekadę przed powstaniem InstallerClean, wciąż radzi sobie dobrze, a bez niego InstallerClean by nie istniał.

Zrobiłem InstallerClean, bo PatchCleaner ma zamknięty kod, nie był aktualizowany od marca 2016 roku i domyślnie wyklucza pliki Adobe. To wykluczenie ma dobry powód, a HomeDev powiedział to wprost w ówczesnym opisie wydania:

> *„We wcześniejszych wersjach występuje znany problem: PatchCleaner błędnie uznaje poprawki Adobe Acrobat Reader za niepotrzebne. Adobe stosuje w swoim automatycznym aktualizowaniu jakieś własne, zastrzeżone rozwiązanie, przez co jeśli PatchCleaner usunie »osierocone« poprawki z katalogu instalatora, automatyczne aktualizacje Adobe Reader przestaną się poprawnie instalować.”*
>
> [Opis wydania PatchCleaner, wersja 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (przetłumaczono z angielskiego oryginału)

Filtr, który wszedł razem z tym, szuka słowa „Acrobat” w metadanych pliku i w jego podpisie. Na maszynach, gdzie Acrobat jest największym winowajcą, może to być większość miejsca:

> *„Pobrałem Patchcleaner, żeby usunąć osierocone pliki `.msp`, ale podobno zwolniłoby to tylko 250 MB miejsca. 29 GB plików jest »wykluczonych przez filtry«, więc Patchcleaner chyba nie pomaga.”*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (przetłumaczono z angielskiego oryginału)

Różnica między tymi narzędziami polega tu na tym, z jakim pytaniem każde z nich zwraca się do Windows, a nie na odmiennym zdaniu o Adobe. Prowadzona przez Instalator Windows lista poprawek *zastosowanych* do danego produktu pomija te, które zastąpiła nowsza poprawka, więc narzędzie czytające tę listę napotyka plik poprawki zastąpionej jako plik, do którego nic się nie przyznaje, tak samo jak każdy inny. To filtr wykluczający wyłapuje te od Adobe po nazwie. InstallerClean pyta zamiast tego Windows o stan poprawki, więc poprawka zastąpiona przychodzi z taką właśnie etykietą, a o tym, co się z nią stanie, rozstrzyga to, co Windows ma o niej zapisane, a nie to, co mówi jej nazwa. Oto jak wypada porównanie obu:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Ostatnia aktualizacja | 2026 (aktywny) | 3 marca 2016 |
| Kod źródłowy | Otwarty kod (Apache 2.0) | Zamknięty kod |
| Środowisko uruchomieniowe | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | API Instalatora Windows w `msi.dll` (w procesie) | COM Instalatora Windows (poza procesem, przez VBScript) |
| Poprawki zastąpione | Rozpoznawane z rekordów poprawek Instalatora Windows | Nieodróżniane od plików, do których nic się nie przyznaje |
| Pliki Adobe | Poprawki zastąpione wykrywane i oznaczane | Wykluczane filtrem nazw, domyślnie włączonym |

> **Uwaga o `Win32_Product`:** Powszechnym, lecz wadliwym sposobem wypisywania zainstalowanych produktów jest `Win32_Product` (WMI), które podczas wyliczania [wyzwala operacje naprawy MSI](https://gregramsey.net/2012/02/20/win32_product-is-evil/) na każdym produkcie. Zarówno InstallerClean, jak i PatchCleaner tego unikają. InstallerClean wywołuje API Instalatora Windows w `msi.dll`; PatchCleaner uruchamia skrypt pomocniczy korzystający z obiektu COM Instalatora Windows. Skrypt ten nazywa się `WMIProducts.vbs`, co sugeruje co innego, ale plik to przerobiony przykładowy skrypt samego Microsoftu i odpytuje Instalator Windows, a nie WMI. Nazwa jest w nim jedyną rzeczą, która wprowadza w błąd.

<a id="recovery"></a>
## Jeśli kiedykolwiek zabraknie pliku w `C:\Windows\Installer`

Jeśli w tym folderze rzeczywiście brakuje pliku, program, do którego należał, nadal działa normalnie. Ale gdy spróbujesz ten program zaktualizować albo odinstalować, prawdopodobnie się nie uda. Windows szuka pliku, nie znajduje go i krok się zatrzymuje.

InstallerClean umieszcza plik na liście plików, które można bezpiecznie usunąć, tylko wtedy, gdy nie jest potrzebny, ale aplikacja rozpoznaje brakujący plik, więc każdy znaleziony oznacza trójkątem ostrzegawczym i odnośnikiem prowadzącym tutaj. Oto, co zrobić, żeby spróbować naprawić program:

- Sprawdź numer wersji zainstalowanego programu (Ustawienia, Aplikacje, Zainstalowane aplikacje)
- Pobierz od producenta instalator **tej właśnie wersji**. Nowszy nie zadziała i odinstalowanie najpierw też nie: jedno i drugie musi usunąć to, co jest zainstalowane, zanim pójdzie dalej, a to właśnie ten krok potrzebuje brakującego pliku.
- Uruchom ten instalator
- To powinno przywrócić plik i zostawić twoje ustawienia w spokoju. Przeskanuj ponownie w InstallerClean, a ostrzeżenie zniknie, jeśli się udało.

Microsoft nie gwarantuje jednak, że to zadziała. Poniżej jego własne, pełniejsze stanowisko:

<details>
<summary>Pełniejsze stanowisko Microsoftu</summary>

*Poniższe cytaty Microsoftu pozostają w angielskim oryginale.*

Pełna instrukcja: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Może nie ujawnić się od razu:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*Pliki są unikalne dla każdego komputera, więc nie skopiujesz żadnego z innego PC:*
> "Missing files cannot be copied between computers because the files are unique."

*Jeśli masz kopię zapasową zrobioną, zanim plik zniknął, Microsoft wymienia cztery drogi, w tej kolejności:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*I haczyk dotyczący wszystkich czterech. Chodzi o kopię zapasową stanu systemu, a nie o folder, do którego sam przeniosłeś pliki: te możesz po prostu skopiować z powrotem, potwierdzając monit administratora, który Windows pokazuje przy kopiowaniu do tego folderu.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*Zalecany sposób odzyskania i jego bezlitosne ograniczenia:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Jeśli InstallerClean kiedykolwiek okaże się powodem braku pliku, chcę o tym wiedzieć. [Zgłoś problem](../../issues), a naprawię to.

## Wymagania

- Windows 10 (wersja 1607 / kompilacja 14393 lub nowsza) lub Windows 11
- .NET Framework 4.8, który Windows 10 zawiera od wersji 1903, a Windows 11 ma zawsze. W starszym Windows 10 bez niego instalator i aplikacja mówią o tym i podają odnośnik do pobrania od Microsoftu.
- 64-bitowy Windows. Instalator nie zainstaluje się na 32-bitowym i powie ci o tym.
- Uprawnienia administratora, dla instalatora i dla aplikacji (`C:\Windows\Installer` może zmieniać tylko administrator)

Zob. [Pobieranie](#pobieranie), aby poznać warianty Setup, Portable i CLI.

## Kompilacja ze źródeł

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Uruchom testy:

```
dotnet test src/InstallerClean.Tests/
```

## Współtworzenie

Znalazłeś błąd albo masz sugestię? [Zgłoś problem](../../issues) lub rozpocznij [dyskusję](../../discussions). Pull requesty mile widziane. Przed zgłoszeniem uruchom `dotnet test`.

Aplikacja, instalator, wiersz poleceń i ten plik README są dostępne w 17 językach, a jest też arabski README. W aplikacji, instalatorze i wierszu poleceń japoński i niderlandzki przekazali w całości coolvitto i RijckAlex, a włoski to moje tłumaczenie maszynowe, które poprawił i zatwierdził bovirus, wszyscy trzej to rodzimi użytkownicy tych języków; resztę przetłumaczyłem maszynowo sam. Każdy plik README jest mój, w każdym języku. Włożyłem w nie dużo pracy, ale nie będą idealne, i postanowiłem wydać je w takiej postaci, zamiast trzymać je, aż każdy z nich sprawdzi rodzimy użytkownik. Jeśli znasz angielski i jeden z tych języków i zauważysz coś, co dałoby się poprawić, chętnie o tym usłyszę, przez [zgłoszenie](../../issues/new?template=translation_review.md), pull request lub [dyskusję](../../discussions).

## Wesprzyj projekt

Jeśli InstallerClean zwolni trochę miejsca, a ty masz ochotę, będę bardzo wdzięczny za [drobną darowiznę](https://nofaff.netlify.app/support). W aplikacji jest przycisk ❤️, który prowadzi w to samo miejsce. Każda kwota zostanie przyjęta z wdzięcznością. Wielkie dzięki wszystkim, którzy do tej pory wsparli projekt. To był ogrom pracy i cieszę się, że się opłaciła.

## Historia gwiazdek

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Wykres liniowy liczby gwiazdek InstallerClean na GitHubie w czasie" src="docs/star-history-light.svg" width="800" />
</picture>

## Licencja

[Apache 2.0](LICENSE)

InstallerClean zawiera czcionki, ikony i kod z innych projektów, każdy na własnej licencji, wszystkie wymienione w [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Każde pobranie zawiera tekst tego pliku: aplikacja pokazuje go w oknie O programie, a `installerclean-cli --notices` go wypisuje.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Miłego słuchania!
