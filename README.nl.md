<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <strong>Nederlands</strong>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Een opensourcetool om <code>C:\Windows\Installer</code> veilig op te schonen, de verborgen Windows-map die stilletjes je schijfruimte opvreet.</strong></p>

<p align="center"><em>Gebruik het eens in de zoveel tijd. Wie weet levert het wat ruimte op. En dan weer door, lekker opgeruimd.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Licentie: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.2-blue" alt="GitHub-release"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-173k-brightgreen" alt="Totaal aantal downloads"></a>
</p>

- **Wat:** `C:\Windows\Installer` is een verborgen map waarin Windows de installers en updates bewaart van programma's die met een `.msi`-pakket zijn geïnstalleerd, zoals Adobe Acrobat Reader, LibreOffice en de Visual C++-runtimes die andere software meebrengt. Na verloop van tijd verzamelen zich daar bestanden die niets op de pc nog nodig heeft. Schijfopruiming en Opslaginzicht, die bij Windows zitten, laten de map met rust, en cleaners van derden zoals CCleaner en BleachBit ook. InstallerClean doet alleen dit ene werk: het vindt die bestanden en verwijdert ze of verplaatst ze naar een back-up.

- **Een paar minuten waard:** Draai het, vooral als een tool voor schijfruimte zoals [WinDirStat](https://github.com/windirstat/windirstat), WizTree of TreeSize je heeft laten zien dat `C:\Windows\Installer` groot is, of als je gewoon meer ruimte nodig hebt op je C:-schijf. Het scant uit zichzelf bij het openen, meestal in een paar seconden, en laat zien hoeveel het kan vrijmaken. Verwijderen is één klik en nog één om te bevestigen. Probeer het gewoon: de meeste pc's hebben wel wat ruimte vrij te maken, en je hoeft niet te weten wat de bestanden zijn.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/nl-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/nl-1-light.svg"><img src="docs/quotes/nl-1-light.svg" width="400" alt="Legally_Alienated, YouTube (vertaald uit het Engels): Wow, net bijna 200GB schijfruimte vrijgemaakt - ik heb uren geprobeerd uit te zoeken waar de ruimte op mijn bijna 10 jaar oude pc bleef - nu weet ik het en kan ik het oplossen, heel erg bedankt"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/nl-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/nl-2-light.svg"><img src="docs/quotes/nl-2-light.svg" width="400" alt="Een vriendelijke donateur (vertaald uit het Engels): Makkelijk te installeren en te gebruiken, en de instructies zijn duidelijk. Goed gedaan!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/nl-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/nl-3-light.svg"><img src="docs/quotes/nl-3-light.svg" width="400" alt="Een vriendelijke donateur (vertaald uit het Engels): Scheelde me 12 GB in 1 minuut. Top."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/nl-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/nl-4-light.svg"><img src="docs/quotes/nl-4-light.svg" width="400" alt="BSRider, r/sysadmin (vertaald uit het Engels): Ik zou InstallerClean aanraden [...] omdat het een optie met alleen CLI heeft (of portable als je een gui wilt) die je gewoon via een geplande taak kunt scripten [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/nl-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/nl-5-light.svg"><img src="docs/quotes/nl-5-light.svg" width="400" alt="leehelck4606, YouTube (vertaald uit het Engels): hiermee 4 gb teruggekregen. niet veel, maar alle beetjes helpen."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/nl-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/nl-6-light.svg"><img src="docs/quotes/nl-6-light.svg" width="400" alt="Een vriendelijke donateur (vertaald uit het Engels): Bedankt voor de app! Nu kan ik mijn laptop blijven gebruiken!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-nl-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-nl-light.svg" />
    <img alt="Staafdiagram van hoeveel rapporten ruimte hebben vrijgemaakt en hoeveel dat was" src="docs/reports-nl-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Hoeveel ruimte:** De grafiek hierboven toont de uitkomsten van de optionele rapporten die via de app zijn verstuurd (bedankt allemaal). Van de <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> die ruimte heeft vrijgemaakt, is de mediaan van wat er vrijkwam <!-- reports-median-start -->1,4 GB<!-- reports-median-end -->. Dat zijn bestanden waarvan je waarschijnlijk niet wist dat ze bestonden en die alleen maar ruimte innemen. <!-- reports-over5gb-start -->19,1%<!-- reports-over5gb-end --> van *alle* machines haalde er 5 GB of meer uit, en sommige maakten honderden GB vrij. Hoe meer MSI-software je installeert, hoe meer overbodige bestanden je krijgt.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Klik om te zien</kbd> hoe de grafiek eruit zou zien als de rapporten een exact beeld gaven van alle 173.638 downloads</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-nl-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-nl-scaled-light.svg" />
      <img alt="Staafdiagram van hoeveel downloads ruimte zouden hebben vrijgemaakt en hoeveel, opgeschaald vanuit de rapporten" src="docs/reports-nl-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Is het veilig:** Ja. Het merkt een bestand alleen aan als de records van Windows Installer, op twee manieren gelezen, laten zien dat niets wat op de pc is geïnstalleerd het nodig heeft, en het controleert elk bestand nog eens vlak voordat het dat verplaatst of verwijdert. Alles waar het niet uit komt, laat het ongemoeid. De details staan onder [Hoe het werkt](#hoe-het-werkt). InstallerClean is meer dan 150.000 keer gedownload, en meer dan 6.000 pc's hebben het optionele, uitgebreide rapport over hun eerste run ingestuurd. Van de [issues](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) die mensen hebben aangemaakt gaat er geen over dat het iets kapotmaakt; waar het zich over de bestanden heeft vergist, was dat aan de voorzichtige kant, en dat is verholpen. Beheer je pc's via WSUS of een gedeeld installatiepunt? [Lees dit dan eerst](#sysadmins).
- **Niets over jou:** Open source (Apache 2.0). Geen account, geen advertenties, geen tracking, en niets dat op de achtergrond draait. Het kijkt op GitHub of er een nieuwere versie is wanneer je het start, wat je kunt uitzetten, en de eerste keer dat je het op een pc draait, verstuurt het één anoniem rapport over hoe de run ging (en, in zeldzame gevallen, één vervolgrapport), tenzij je op het resultaatscherm het vinkje weghaalt.
- **Downloaden:** [Download de nieuwste versie](../../releases/latest). Voer hem uit; klik je door [een eventuele waarschuwing van Windows](#unknown-publisher) en [de beheerdersvraag](#admin) heen. Verplaats of verwijder wat het vindt. Klaar.

[![Steun me op Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Inhoud

- [De map waar niemand het over heeft](#de-map-waar-niemand-het-over-heeft)
- [De zoektocht naar hulp](#de-zoektocht-naar-hulp)
- [Wat InstallerClean doet](#wat-installerclean-doet)
- [Screenshots](#screenshots)
- [Hoe het werkt](#hoe-het-werkt)
- [Download](#download)
  - [De download zelf controleren](#de-download-zelf-controleren)
- [FAQ](#faq)
- [Opdrachtregel](#opdrachtregel)
  - [Als je pc's beheert via WSUS of een gedeeld installatiepunt](#sysadmins)
- [Toegankelijkheid](#toegankelijkheid)
- [Beleid voor code-ondertekening](#beleid-voor-code-ondertekening)
- [Privacy](#privacy)
- [Wat het niet doet](#wat-het-niet-doet)
- [Alternatieven](#alternatieven)
- [Als er ooit een bestand ontbreekt in C:\Windows\Installer](#recovery)
- [Vereisten](#vereisten)
- [Bouwen vanaf de broncode](#bouwen-vanaf-de-broncode)
- [Bijdragen](#bijdragen)
- [Het project steunen](#het-project-steunen)
- [Sterrengeschiedenis](#sterrengeschiedenis)
- [Licentie](#licentie)

---

## De map waar niemand het over heeft

Op elke Windows-pc staat een verborgen map met de naam `C:\Windows\Installer`. Elke keer dat je software installeert die het Windows Installer-systeem gebruikt, of een patch toepast op Microsoft Office, Adobe Acrobat, Visual Studio of een andere toepassing op `.msi`-basis, gaat er een kopie van die installer of dat `.msp`-patchbestand naar deze map, en daar blijft hij.

Als een nieuwere patch een oudere vervangt, blijven ze allebei staan. Dat geldt ook voor de installers van software die je lang geleden hebt verwijderd. DISM is voor een heel andere map. Na verloop van tijd groeit de map: 1 GB, 5 GB, 20 GB, 50 GB. Op machines met zware MSI-software (Acrobat is een veelvoorkomende boosdoener) kan hij [de 100 GB passeren](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

Dit zijn geen tijdelijke bestanden die zichzelf weer vullen. Het is echte dode last: oude installers van software die er niet meer is en patches die al meerdere keren zijn vervangen. Eenmaal weg komen ze niet terug.

InstallerClean vindt de overbodige bestanden en verwijdert ze veilig.

## De zoektocht naar hulp

Als je ooit hulp hebt gezocht bij deze map, weet je waarschijnlijk hoe dat gaat. Iemand met 180 GB in `C:\Windows\Installer` vraagt hoe je die opruimt. Diegene krijgt [het advies om Schijfopruiming te draaien](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Dat probeert diegene. Het levert 600 MB op, waarvan niets uit die map (want Schijfopruiming komt niet aan `C:\Windows\Installer`). De discussie valt stil.

> *“Alle discussies die ik vind, raden steeds dezelfde dingen aan, die het probleem niet oplossen, en daarna bloeden ze dood.”*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (vertaald uit het Engels)

Of ze krijgen te horen dat ze er helemaal vanaf moeten blijven. In één discussie kreeg iemand met een Installer-map van 60 GB te horen: [“niet aankomen.”](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) Toen diegene vroeg wat je dan wél moest doen, was het antwoord: *“Dat zei ik je net.”*

Het standaardadvies haalt twee dingen door elkaar. Lukraak bestanden verwijderen zorgt ervoor dat je de programma's waar die bestanden bij hoorden niet meer kunt bijwerken of verwijderen. Alleen die bestanden weghalen die door niets op de machine worden opgeëist, of die door Windows als vervangen zijn vastgelegd, doet dat niet. InstallerClean doet het tweede.

## Wat InstallerClean doet

1. **Scant** `C:\Windows\Installer` op `.msi`- en `.msp`-bestanden
2. **Vraagt** Windows Installer wat er nog nodig is, en leest dezelfde records ook uit het register
3. **Laat** elk bestand dat een programma nog nodig heeft **ongemoeid**, en ook wat de twee lezingen samen niet kunnen uitmaken
4. **Vertelt je hoeveel je kunt vrijmaken**, en hoeveel het ongemoeid laat, met optionele detailvensters die elk bestand op een rij zetten
5. **Haalt de overbodige bestanden weg**: verplaats ze naar een back-upmap die je zelf kiest, of verwijder ze definitief

## Screenshots

<p>
  <img src="docs/screenshots/nl/01-initial-scan.webp" alt="Opstartscherm met het InstallerClean-logo als de scan klaar is" width="900"><br>
  <em>De eerste scan.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/nl/02-main-window.webp" alt="Hoofdvenster met 109 overbodige bestanden om op te ruimen (5,56 GB) en 34 bestanden ongemoeid gelaten (785,8 MB), met een veld voor de back-upmap en de knoppen Definitief verwijderen en Verplaatsen" width="900"><br>
  <em>De resultaten: hoeveel er weg kan, hoeveel er ongemoeid is gelaten.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/nl/03-details-safe-to-delete.webp" alt="Het venster Overbodige bestanden die veilig kunnen worden verwijderd, met de bestanden die weg kunnen, gesorteerd op grootte, per bestand de reden waarom het weg kan, en de details van het geselecteerde bestand" width="900"><br>
  <em>Details van de bestanden die weg kunnen: de reden waarom elk ervan niet meer nodig is, en wat het bestand over zichzelf zegt.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/nl/04-details-left-alone.webp" alt="Het venster Ongemoeid gelaten bestanden, met de geïnstalleerde programma's op een rij en de details die het geselecteerde pakket over zichzelf bevat" width="900"><br>
  <em>Details van de bestanden die ongemoeid zijn gelaten: het programma waar Windows zegt dat elk bestand bij hoort, en wat het bestand over zichzelf zegt.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/nl/05-move-dialog.webp" alt="Bevestiging van het verplaatsen, met de vraag of 109 bestanden (5,56 GB) naar de gekozen back-upmap mogen" width="900"><br>
  <em>Bevestiging vóór beide acties. Verplaatsen zet de bestanden als back-up in een map naar keuze. Of verwijder ze definitief.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/nl/06-moving.webp" alt="Voortgangsvenster terwijl het verplaatsen loopt: 73 van 109 bestanden (61%), het bestand dat op dat moment wordt verplaatst en een knop Annuleren" width="900"><br>
  <em>Het verplaatsen loopt. Naar dezelfde schijf gaat het in één keer. Naar een andere schijf duurt het langer naarmate er meer GB's zijn.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/nl/07-success-done.webp" alt="Succesvenster met 5,56 GB vrijgemaakt, 109 bestanden verplaatst naar de back-upmap en de tip om die map te verwijderen zodra alles goed blijkt" width="900"><br>
  <em>Klaar. Ruimte terug. De bestanden staan veilig in de back-up tot je ervan overtuigd bent dat alles goed is. Verwijder daarna de back-upmap.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/nl/08-scanned-again-all-clean.webp" alt="Venster Alles schoon na opnieuw scannen: niets op te ruimen in C:\Windows\Installer" width="900"><br>
  <em>Na opnieuw scannen. Niets meer op te ruimen.</em>
  <br><br>
</p>

## Hoe het werkt

Als Windows Installer een programma installeert, bewaart het een kopie van de installer (een `.msi`-bestand) in `C:\Windows\Installer` en, wanneer het een update (een `.msp`-patch) toepast, ook een kopie daarvan. Het werkt met die kopieën wanneer het programma later wordt gerepareerd, bijgewerkt of gedeïnstalleerd, en daarom blijven ze nog lang na de installatie staan. Kopieën die niets meer nodig heeft, blijven ook staan, bijvoorbeeld die van programma's die inmiddels zijn verwijderd en van oude updates die een nieuwere heeft vervangen.

InstallerClean merkt een bestand om een van twee redenen aan als veilig te verwijderen:

- **Verweesd:** niets op de pc eist het op. Geen enkel geïnstalleerd programma en geen enkele geregistreerde update noemt het.
- **Vervangen:** Windows heeft vastgelegd dat een nieuwere update het heeft vervangen, en geen enkel programma hier kan er nog op terugvallen. Windows bewaart zo'n bestand tot elk programma waartoe het hoort is gedeïnstalleerd, of de update bij al die programma's is verwijderd, dus een pc die Adobe Acrobat al een tijd heeft, kan er meerdere bewaren.

InstallerClean kent de programma's waarvan Windows Installer bij het scannen een record op de pc heeft, en alles hieronder gaat over die programma's.

### Bepalen welke bestanden nergens voor nodig zijn

**Het vraagt het aan Windows Installer en leest dezelfde records op een tweede manier.** Het vraagt Windows Installer, via de API in `msi.dll`, om elk programma dat op de pc is geïnstalleerd, onder elk account, en om elke update die bij elk ervan is geregistreerd, met het bestand in de cache dat elk ervan noemt. Windows geeft die één voor één door tot het zegt dat er geen meer zijn, en een lijst die te vroeg stopt, ziet er hetzelfde uit als een lijst die het eind heeft gehaald. Daarom leest InstallerClean dezelfde records ook rechtstreeks uit het register, voor elk account, waar een sleutel zijn hele lijst in één keer doorgeeft, en vraagt het naar elk programma dat het register noemt en dat de eerste lezing heeft gemist. De tweede lezing kan alleen aanvullen wat nog nodig is.

**Het koppelt elk record aan het bestand zelf, niet aan de spelling van de naam.** Een record noemt het bestand in de cache met een pad, en hetzelfde bestand kan via meerdere paden worden bereikt (een korte naam, een symbolische koppeling, een andere route naar dezelfde map). InstallerClean vraagt aan Windows welk bestand op schijf elk pad werkelijk is, en vergelijkt bestanden, geen namen. Wil Windows het bestand van een record niet identificeren, of zegt het niet waar een vastgelegd pad naartoe wijst, dan wordt die keer geen enkel bestand uit de mapinventaris aangemerkt, want elk ervan kan het bedoelde bestand zijn.

**Het vraagt het ook vanaf de andere kant.** Een verweesd bestand wordt bepaald door iets wat ontbreekt, en dat InstallerClean een record niet vindt, ziet er hetzelfde uit. Voordat het een onopgeëiste installer aanmerkt, opent het daarom het bestand, leest het voor welk programma het is, en vraagt het aan Windows of dat programma is geïnstalleerd. Is dat zo, dan blijft het bestand staan, tenzij kan worden aangetoond dat elke installatie van dat programma een ander bestand gebruikt. Het vergelijkt het bestand ook met de plaatsen waar elk programma vandaan is geïnstalleerd, omdat een programma daarop kan terugvallen. Van een onopgeëist updatebestand wordt gevraagd welke update het is, en het blijft staan zolang Windows die update nog geregistreerd heeft, tenzij de eigen kopie in de cache van de geregistreerde update een ander bestand is dat er is. Een bestand dat het niet kan openen, identificeren of vergelijken, blijft staan. Een netwerkschijf of share die niet op tijd antwoordt, wordt voor die scan opgegeven: elk bestand dat ervan afhing, blijft staan, en InstallerClean noemt de schijf of share bij naam zodat je opnieuw kunt scannen zodra die reageert.

**Een vervangen update wordt alleen aangemerkt als geen enkel programma ernaar kan teruggrijpen.** Een update kan bij meerdere programma's geregistreerd staan en maar bij één zijn vervangen. Een bestand met de reden Vervangen wordt dus alleen aangemerkt wanneer:

- Windows vastlegt dat de update niet te deïnstalleren is;
- aan elk programma op de pc is gevraagd of het de update heeft, en geen ervan hem nog heeft toegepast;
- ook de programma's die het updatebestand zelf noemt, zijn geraadpleegd;
- geen van de programma's die de update hebben, of die hij noemt, een update bevat waarvan Windows zegt dat die te deïnstalleren is, want het ongedaan maken van zo'n update kan naar het oudere bestand teruggrijpen;
- geen geïnstalleerd programma waarop de update nog kan worden toegepast, hem mist.

Kan iets daarvan niet worden beantwoord, dan blijft het bestand staan en, als de scan een programma of een record helemaal niet kon vaststellen, wordt die keer geen enkel Vervangen-bestand aangemerkt.

**Kan het niet genoeg lezen, dan merkt het niets aan.** Een lijst met programma's of updates die onleesbaar terugkomt, die Windows weigert of die niet ophoudt, stopt de scan, nadat het opnieuw heeft geprobeerd. Dat geldt ook voor een map die niet volledig te inventariseren is, en voor records die helemaal niet naar de bestanden van de map wijzen. InstallerClean zegt waarom, en merkt niets aan.

**Het laat alles ongemoeid wat misschien verandert.** Het inventariseert de map voordat het de records leest, dus een bestand dat daarna is toegevoegd, komt niet in aanmerking. Is Windows Installer bij het begin van de scan bezig (met Windows Update, of met een programma dat wordt geïnstalleerd of verwijderd), is een installatie niet afgerond, of wacht een wijziging in de map op een herstart, dan laat het die keer elk onopgeëist bestand ongemoeid en zegt het dat je opnieuw moet scannen. Een onopgeëist bestand dat na het begin van de scan is veranderd, blijft ook staan, beoordeeld op zijn tijden en op het NTFS-wijzigingenjournaal, dat ook een bestand opvangt dat met oude tijden is binnengekopieerd. Is de klok van de pc tijdens de scan teruggezet, dan worden alleen onopgeëiste bestanden aangemerkt die volgens het wijzigingenjournaal ongewijzigd zijn.

**Het komt alleen aan `.msi`- en `.msp`-bestanden die direct in `C:\Windows\Installer` staan.** Het gaat de submappen niet in, en laat elk bestand ongemoeid dat een symbolische koppeling is of dat Windows naar ergens buiten de map herleidt.

<details>
<summary>De Windows Installer-aanroepen die hiervoor worden gebruikt</summary>

- `MsiEnumProductsEx` om elk geïnstalleerd programma op te sommen, en nog eens met één productcode om te vragen of dat ene programma geïnstalleerd is
- `MsiEnumPatchesEx` om geregistreerde updates op te sommen, zowel per programma als over de hele pc
- `MsiGetProductInfoEx` om de naam van een programma te lezen, het bestand in de cache dat het noemt, en of het een van meerdere installaties van hetzelfde programma is
- `MsiGetPatchInfoEx` om de status van een update te lezen, of Windows hem kan deïnstalleren, en het bestand in de cache dat hij noemt
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` en `MsiSourceListGetInfo` om te lezen waar elk programma vandaan is geïnstalleerd
- `MsiDeterminePatchSequence` om te vragen of een vervangen update nog zou worden toegepast op een programma dat hem niet heeft
- `MsiGetSummaryInformation` en `MsiSummaryInfoGetProperty` om uit een updatebestand te lezen op welke programma's het kan worden toegepast
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` en `MsiRecordGetString` om uit een installerbestand te lezen voor welk programma het is

</details>

### Als je op Verplaatsen of Definitief verwijderen klikt

**Het controleert eerst opnieuw.** Er gebeurt niets voordat je bevestigt. Daarna wacht InstallerClean tot Windows Installer niet bezig is, en voert het de hele beslissing opnieuw uit op elk bestand dat is aangemerkt, waarbij het de records opnieuw leest terwijl het de records van Windows Installer in het register in de gaten houdt. Veranderen die tijdens de controle, dan controleert het opnieuw. Een bestand dat de tweede controle niet bevestigt, blijft ongemoeid, en het eindscherm zegt hoeveel dat er zijn. Het venster wacht zo lang als nodig is op Windows Installer, met Annuleren erbij; de opdrachtregel wacht maximaal 30 minuten ([Voordat je het in een script zet](#voordat-je-het-in-een-script-zet)).

**Daarna behandelt het één bestand tegelijk.** Voor elk bestand:

1. opent het bestand zo dat niets anders het kan lezen, schrijven of uitvoeren;
2. markeert het bestand voor verwijdering op de plek waar het staat;
3. controleert nog één keer dat de records van Windows Installer niet zijn veranderd en dat er niets wordt geïnstalleerd;
4. laat de verwijdering doorgaan. Bij een verplaatsing staat het bestand dan al in je back-upmap.

Is er iets veranderd of gaat er iets mis, dan blijft het bestand op zijn plek staan. In het zeldzame geval dat Windows dat niet toestaat, zegt het eindscherm waar het bestand staat en waar het hoort.

**Het houdt de pc wakker terwijl een verplaatsing of verwijdering loopt.** Het vraagt Windows de pc niet vanzelf in de slaapstand te laten gaan, en trekt dat verzoek in als de run klaar is. Het scherm kan nog steeds uitgaan, en als je het deksel dichtdoet of Slaapstand kiest, gaat de pc nog steeds in de slaapstand.

**Verplaatsen is een back-up die je kunt terugzetten.** Voordat het begint, controleert InstallerClean de back-upmap: een volledig pad, niet in `C:\Windows\Installer` of een Windows-systeemmap, ergens waar het een bestand kan schrijven en terug kan lezen, met ruimte voor de bestanden als ze naar een andere schijf gaan. Op dezelfde schijf is verplaatsen een hernoeming, dus de ruimte komt pas terug als je de back-up verwijdert. Naar een andere schijf kopieert het elk bestand, controleert het dat de kopie compleet is en op schijf staat, en haalt het pas dan het origineel weg. Staat er in de back-upmap al een bestand met dezelfde naam, dan vervangt het niets: het laat beide staan waar ze zijn en noemt dat bestand, zodat elk bestand dat het verplaatst onder zijn eigen naam terug kan. Mocht een latere installatie, update of reparatie er ooit een van nodig hebben, dan zet je de bestanden terug in `C:\Windows\Installer`.

### Als een verplaatsing of verwijdering wordt afgebroken

**Valt de stroom uit,** dan gaat er niets verloren: elk bestand staat op zijn plek, is verwijderd of staat in je back-upmap. Een verplaatsing die halverwege wordt afgebroken, kan een bestand op beide plekken achterlaten.

**Wordt InstallerClean gesloten of beëindigd op het moment dat een bestand wordt gemarkeerd,** dan haalt Windows de naam van het bestand uit `C:\Windows\Installer`, maar het bestand zelf blijft heel en onder zijn eigen naam bewaard in een map binnen `C:\Windows\Installer\InstallerClean-temp`. Verwijder het niet: Windows Installer heeft het misschien nog nodig. InstallerClean zet het terug bij de volgende scan, voordat het iets aanmerkt, en wanneer het wordt gedeïnstalleerd. Lukt dat niet, dan noemt het het bestand en zegt het waar het hoort, zodat je het zelf kunt terugzetten.

Versies 3.9.0 en 3.9.1 maakten een geplande taak aan om zulke bestanden terug te zetten. Deze versie maakt er geen aan. Het verwijdert die taken zodra er niets meer terug te zetten is, en bij het deïnstalleren verwijdert het ze allemaal.

## Download

Drie varianten, kies er een:

- **Portable** (`InstallerClean-portable.exe`): één bestand. Geen installatie, geen de-installatieprogramma: dubbelklikken en het draait. Bewaar het bestand ergens voor de volgende keer, of verwijder het als je klaar bent.
- **Setup** (`InstallerClean-3.9.2-setup.exe`): een gewone Windows-installer. Voegt een vermelding in het Startmenu en een de-installatieprogramma toe. Staat tussen je programma's, zodat je het over een half jaar zo terugvindt, of vaker kunt draaien als je veel software installeert en verwijdert.
- **CLI** (`installerclean-cli.exe`): de opdrachtregelversie op zichzelf, één bestand. Geen installatie, geen de-installatieprogramma. Zet hem op een client, draai een scan of een opschoning, verwijder hem weer. Gemaakt voor scripts, geplande taken en massa-uitrol, waar je de bewerkingen wilt zonder desktopapp op de client. Zie [Opdrachtregel](#opdrachtregel) voor de argumenten en afsluitcodes.

De bestandsnaam van de setup bevat het versienummer, zodat een gedownloade kopie zegt wat hij is. De CLI houdt zijn kale naam `installerclean-cli.exe`, zodat geplande taken en scripts die ernaar wijzen over updates heen blijven werken.

Download vanaf de [releasepagina](../../releases/latest) en voer het uit. Het is niet ondertekend, dus Windows toont een waarschuwing over een onbekende uitgever; de [FAQ](#unknown-publisher) legt uit wat je te zien krijgt en waarom het veilig is.

De app scant automatisch bij het starten. Bekijk de resultaten en klik dan op **Verplaatsen** of **Definitief verwijderen**.

Of installeer via [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Of installeer via [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Of installeer via [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### De download zelf controleren

InstallerClean is niet ondertekend. Dit kun je controleren voordat je het uitvoert:

- De SHA-256 van elke download staat op de bijbehorende releasepagina, zodat je kunt nagaan dat jouw exemplaar het gepubliceerde bestand is.
- De broncode staat hier op [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). De services voor scannen, opvragen, verplaatsen, verwijderen, instellingen en een openstaande herstart worden gedekt door een geautomatiseerde testsuite die op Windows draait bij elke push naar `main` en bij elke pull request, en de CI-badge boven aan deze pagina meldt de uitkomst.
- Release-builds zijn deterministisch: dezelfde broncode, dezelfde SDK en dezelfde publicatieopties leveren dezelfde bytes op, en een release kan pas worden getagd als elke bouwinvoer overeenkomt met de broncode op die tag. Je kunt de tag dus uitchecken, zelf bouwen en de hashes vergelijken met de gepubliceerde. In de release-notes van elke versie staat wat je daarvoor nodig hebt: de SDK-versie waarmee is gebouwd, en de publicatieopties voor elke download die niet met de standaardopties is gebouwd. De setup wordt door Inno Setup gecompileerd in plaats van door de SDK, dus om die hash te reproduceren heb je ook dezelfde Inno Setup-versie nodig en een compilatie via `scripts/compile-setup.ps1`, dat elk bestand dat de setup inpakt de datum en tijd van de commit geeft.
- <!-- downloads-start -->173.000+<!-- downloads-end --> downloads via GitHub, MajorGeeks en Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) test elke inzending in een virtuele machine en neemt haar alleen op als ze hun beoordeling doorstaat.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Door MajorGeeks gecertificeerd: 100% schoon" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) heeft het beoordeeld en gecertificeerd als vrij van spyware, adware en virussen.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia-award 100% gratis, gecertificeerd vrij van spyware, adware en virussen" width="190"></a>

## FAQ

<a id="admin"></a>

**Waarom wil het beheerdersrechten?** Twee redenen. Iedereen kan `C:\Windows\Installer` lezen, maar alleen een beheerder kan hem wijzigen: bestanden erin verplaatsen of verwijderen, en de tijdelijke map van InstallerClean erin aanmaken, vragen beheerdersrechten. En een beheerder mag Windows vragen naar programma's die onder elk account op de machine geïnstalleerd zijn, terwijl iemand zonder beheerdersrechten dat niet mag: draai je het zonder, dan zou Windows zeggen dat een programma niet geïnstalleerd is terwijl het dat wel is, en wel midden in de controle die bepaalt of een bestand nog nodig is.

<a id="unknown-publisher"></a>

**Waarom zegt Windows “Onbekende uitgever”?** InstallerClean is niet code-ondertekend, en Windows markeert bestanden die van internet komen, dus bij de eerste start toont SmartScreen meestal de melding dat Windows je pc heeft beschermd, met de uitgever als onbekend. Een betaald certificaat om te ondertekenen kost elk jaar geld, en ik houd de app liever gratis dan daarvoor te betalen, dus heb ik me aangemeld bij de SignPath Foundation, die opensourcesoftware gratis ondertekent, en InstallerClean is aangenomen (zie [Beleid voor code-ondertekening](#beleid-voor-code-ondertekening)). Het certificaat is nog niet uitgegeven, dus klik voorlopig op **Meer informatie** en dan op **Toch uitvoeren**. Dat kan met een gerust hart: de broncode is openbaar, en onder [De download zelf controleren](#de-download-zelf-controleren) lees je hoe je nagaat dat jouw exemplaar het gepubliceerde is.

**Werkt het op Windows 7 of 8?** Nee. Het heeft Windows 10 versie 1607 of nieuwer nodig, of Windows 11. De setup weigert op iets ouders te installeren, en de portable en de opdrachtregel zeggen dat en stoppen.

## Opdrachtregel

`installerclean-cli.exe` is de opdrachtregelversie: dezelfde scan, hetzelfde Verplaatsen en Verwijderen, zonder venster. Het wacht tot het klaar is voordat het terugkeert, zodat een script of een geplande taak erop kan wachten.

### Opties

| Optie | Wat het doet | Accepteert ook |
|---|---|---|
| `/s` | Alleen scannen. Somt op wat het zou weghalen, met per bestand de naam, de grootte en de reden. Haalt niets weg. | |
| `/d` | Scant, controleert opnieuw en verwijdert daarna de overbodige bestanden definitief. | |
| `/m` | Scant, controleert opnieuw en verplaatst ze daarna naar de map die in de GUI is opgeslagen. | |
| `/m PAD` | Scant, controleert opnieuw en verplaatst ze daarna naar `PAD`, een volledig pad buiten `C:\Windows\Installer` en de Windows-systeemmappen. Zet het tussen aanhalingstekens als er een spatie in staat. | |
| `--help` | Drukt de helptekst af en sluit af met `0`. | `/?`, `-h` |
| `--version` | Drukt de versie af en sluit af met `0`. | `-v` |
| `--notices` | Drukt de kennisgevingen en licenties af van het werk van derden dat in InstallerClean zit, en sluit af met `0`. | |

Opties zijn niet hoofdlettergevoelig, dus `/S` en `/D` werken net zo goed als `/s` en `/d`. Maar één van deze opties per run: ze zijn niet te combineren, en `/s` en `/d` accepteren geen pad erachter. `/noupdate` kan aan elk ervan worden toegevoegd, ervoor of erachter ([Voordat je het in een script zet](#voordat-je-het-in-een-script-zet)).

Elke run die scant, `/s` inbegrepen, zet eerst elk installerbestand terug dat een afgebroken verplaatsing of verwijdering in de tijdelijke map van InstallerClean heeft achtergelaten, waar Windows dat toestaat, en zegt dat. `/d` en `/m` controleren daarna elk bestand opnieuw voordat ze iets doen, zoals het venster doet ([Hoe het werkt](#hoe-het-werkt)).

Draai je het zonder argument, dan drukt het de helptekst af en sluit het af met `1`, zodat een geplande taak die zijn optie kwijtraakt zichtbaar faalt in plaats van stilletjes niets te doen. Een optie die het niet herkent, levert een foutregel op, daarna de helptekst, en eveneens afsluitcode `1`. Een verplaatspad met een spatie erin dat niet tussen aanhalingstekens staat, wordt op dezelfde manier geweigerd in plaats van stilletjes afgekapt, en de melding vraagt je het pad tussen aanhalingstekens te zetten.

### Afsluitcodes

Dit zijn de codes die het programma zelf in `--help` documenteert:

| Code | Betekent |
|---|---|
| `0` | Geslaagd. De run deed wat hem gevraagd was en er is niets misgegaan. |
| `1` | Niets verwerkt. De run is mislukt of is geweigerd. |
| `2` | Gedeeltelijk. Een deel verwerkt, een deel niet, ook bij een Ctrl+C halverwege, of als Windows Installer 30 minuten bezig blijft nadat een deel van de bestanden klaar was. |
| `75` | Tijdelijk. Iets dat vanzelf overgaat, blokkeerde de run voordat er iets was verwerkt: het venster of een andere run van InstallerClean die de vergrendeling vasthoudt, Windows Installer dat 30 minuten bezig blijft, records die bij elke controle veranderen, of een wijziging in de map die op een herstart wacht. De afgedrukte melding zegt wat. |
| `130` | Geannuleerd met Ctrl+C voordat er iets was verwerkt. |

`1` dekt zowel een weigering als een mislukking, en een weigering is geen fout: een bestemming die simpelweg vol is, of een registerwaarde die de app niet kon lezen voordat het ergens aan kwam, komen allebei hier terecht. `0` betekent dat er niets is misgegaan, niet dat er niets meer over is: `--help`, `--version` en een run die alleen scant sluiten alle drie af met `0`, of de scan nu achtenzestig bestanden vond of geen, en een bestand dat de controle voor het uitvoeren niet meer bevestigt, blijft ongemoeid en wordt gemeld, en telt niet als mislukking.

### Het gebeurtenislogboek

Elke scan, verwijdering of verplaatsing schrijft een vermelding met de uitkomst naar het toepassingslogboek, en kan daar een of meer meldingen naast zetten. De gebeurtenis-id is een vast machinecontract, dus een RMM kan op het nummer filteren zonder tekst te parsen:

| ID | Betekent |
|---|---|
| `1000` | Geslaagd |
| `1002` | Gedeeltelijk |
| `2000` | Overgeslagen, tijdelijk |
| `4000` | Harde fout |
| `3000` | Melding: de scan kreeg niet elk geïnstalleerd programma in beeld |
| `3001` | Melding: er ontbreken bestanden in de map die Windows wel verwacht |
| `3002` | Melding: bestanden waar InstallerClean niet zeker over kon zijn, zijn ongemoeid gelaten |
| `3003` | Melding: vervangen bestanden waar InstallerClean niet zeker over kon zijn, zijn ongemoeid gelaten |
| `3004` | Melding: de scan, of een controle vóór of tijdens een verplaatsing of verwijdering, wachtte niet langer op een schijf of share en liet de bestanden ongemoeid die hij er nog tegen moest controleren |
| `3005` | Melding: de opdrachtregelversie vond een nieuwere versie en voert de opdracht ermee uit |
| `3006` | Melding: de opdrachtregelversie kon zichzelf niet bijwerken naar een nieuwere versie, en waarom |
| `3007` | Melding: een nieuwere versie van InstallerClean is niet geïnstalleerd in plaats van de kopie die werd bijgewerkt |
| `3008` | Melding: bestanden die een eerdere verplaatsing of verwijdering in de tijdelijke map van InstallerClean had achtergelaten, zijn teruggezet in de map Installer |
| `3009` | Melding: bestanden die een eerdere verplaatsing of verwijdering in de tijdelijke map van InstallerClean had achtergelaten, konden nog niet worden teruggezet |
| `3010` | Melding: InstallerClean heeft zijn instellingen, rapport of crashlog niet opgeslagen, omdat zijn map, of de NoFaff-map waarin die staat, een junction of symbolische koppeling is |

De `3000`-reeks is een melding en geen uitkomst, en telt niet als resultaat van de run, op één uitzondering na: een run die is geannuleerd nadat zijn update mislukte, schrijft zijn `3006` als enige vermelding. Het venster van de app schrijft ook `3008` en `3009`, het venster kan `3010` schrijven zoals de opdrachtregel dat kan, en de nieuwere versie die een update vanuit een van beide start, schrijft `3007`. Het type vermelding is Informatie waar er niets is misgegaan met de run, en Waarschuwing waar dat wel zo is, `4000` inbegrepen: er wordt niets op niveau Fout geschreven. **Het gebeurtenislogboek is altijd in het Engels**, wat de weergavetaal van de machine ook is, zodat een zoekactie op een bekende zin een vast doelwit heeft. Vertaald is de console: die volgt de taal van de machine zelf, en schrijft groottes en datums volgens de regio ervan.

### Voorbeelden

Een audit naar een bestand, zonder iets weg te halen:

```
installerclean-cli /s > audit.txt
```

Maandelijks verplaatsen naar `D:\InstallerBackup`, met de CLI neergezet op `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

De taak blokkeert tot de run klaar is en legt de afsluitcode vast als het laatste uitvoeringsresultaat, dus een RMM kan afgaan op de codes hierboven.

Vanuit PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Klaar, niets mislukt' }
    2       { 'Gedeeltelijk, controleer de uitvoer' }
    75      { 'Geblokkeerd, probeer het later opnieuw' }
    default { "Mislukt ($LASTEXITCODE)" }
}
```

### Voordat je het in een script zet

- **Oude updates voor nieuwe installaties.** Krijgen je pc's updates via WSUS of een gedeeld installatiepunt, lees dan eerst [deze toelichting](#sysadmins).
- **Het heeft beheerdersrechten nodig.** Alles ervan, `/s` inbegrepen. Vanuit een prompt zonder beheerdersrechten weigert Windows het te starten en geeft het `740` terug aan je shell.
- **De map die in de GUI is opgeslagen, geldt per gebruiker.** Een taak die als SYSTEM of onder een serviceaccount draait, ziet hem niet, dus zulke runs moeten `/m PAD` meegeven.
- **SYSTEM bereikt het netwerk als het machineaccount**, dus een bestemming `\\server\share` vraagt om rechten die aan dat account zijn gegeven.
- **Het werkt zichzelf bij.** Voordat het scant, kijkt het op GitHub of er een nieuwere versie is en, als die er is, downloadt het hem en voert het de opdracht ermee uit. Is er niemand bij een console om het te vragen (een geplande taak, of omgeleide uitvoer), dan werkt het bij zonder te vragen. Voeg `/noupdate` toe om de versie te houden die je hebt, of zet automatische updatecontroles uit in Over voor het account waaronder de taak draait.
- **`/d` en `/m` wachten op Windows Installer.** Is die bezig (een installatie die loopt of niet is afgerond, of de service die na een installatie nog draait), dan wachten ze, vóór het eerste bestand en opnieuw wanneer het tijdens de run bezig raakt. Blijft het 30 minuten achter elkaar bezig, dan stopt de run: `75` als er nog geen bestand was geprobeerd, `1` als een bestand was mislukt en er niets was verwerkt, `2` als er al bestanden waren verwerkt. Op een wijziging in de map die op een herstart wacht, wordt niet gewacht: de run sluit meteen af met `75`. Geef een geplande taak of RMM-taak een tijdslimiet ruim boven de 30 minuten.
- **`/s` draait naast de desktopapp.** Het neemt de vergrendeling voor de hele machine niet, dus je kunt scannen terwijl de app openstaat. Zet een andere run van InstallerClean op dat moment bestanden terug, dan wacht `/s` er maximaal een minuut op en scant daarna in elk geval. `/d` en `/m` nemen de vergrendeling en sluiten meteen af met `75` als het venster van de app openstaat, of als een andere run van InstallerClean of het de-installatieprogramma hem vasthoudt.
- **Alles gaat naar stdout**, fouten inbegrepen, zodra het is gestart. Ga af op de afsluitcode in plaats van de tekst te parsen. De weigeringen op een pc waar het niet op kan draaien (Windows 10 ouder dan versie 1607, of geen .NET Framework 4.8), en die voor een configuratiebestand dat ernaast is geplant, gaan naar stderr en sluiten af met `1`.
- **Verplaatsen weigert in plaats van te hernoemen.** Staat er op de bestemming al een bestand met die naam, dan blijft dat bestand in de cache staan en wordt het in de uitvoer genoemd, en de rest van de batch wordt gewoon verplaatst. Een run waarin elk bestand botst, verwerkt niets en sluit af met `1`.
- **Niets leegt de back-upmap.** `/m` voegt alleen maar toe. Die map moet je zelf opruimen.
- **`taskkill /pid` is geen nette annulering.** De volgende run herstelt de vergrendeling die maar één instantie toelaat. Een run die wordt beëindigd terwijl een bestand is gemarkeerd, laat het in de tijdelijke map van InstallerClean staan tot de volgende scan het terugzet.
- **De eerste run registreert een bron voor het gebeurtenislogboek**, op `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Laat die staan: Logboeken leest de beschrijving van een vermelding via de bron ervan, dus als je hem weghaalt, wordt elke vermelding die het programma al heeft geschreven een fout over een onbekende bron.

### Waarom `installerclean-cli` en niet `installerclean.exe`

`InstallerClean.exe` is het venster en negeert opdrachtregelargumenten. `installerclean-cli.exe` is een echt consoleproces, dus het blokkeert de prompt tot het klaar is en laat zich omleiden en doorsluizen als elk ander programma. De setup installeert allebei. De portable download is alleen de GUI; download `installerclean-cli.exe` apart van de [releasepagina](../../releases/latest) als je de opdrachtregel zonder venster wilt.

<a id="sysadmins"></a>
### Als je pc's beheert via WSUS of een gedeeld installatiepunt

*Krijgen je pc's hun updates alleen van Windows Update of van de eigen updaters van de programma's, dan geldt dit niet voor jou: die geven een programma de nieuwste update, en de nieuwste werkt.*

**Wat er kan gebeuren.** InstallerClean controleert de programma's op de pc wanneer het scant. Een programma dat daarna wordt geïnstalleerd of opnieuw geïnstalleerd, kan, als het dan een oude update krijgt die een nieuwere had vervangen, mislukken bij het installeren, omdat de kopie die Windows van die oude update bewaarde, weg is. Alleen bestanden met de reden Vervangen zijn erbij betrokken. Het is alleen met speciaal daarvoor gebouwde testprogramma's te laten gebeuren, en niemand heeft het gemeld.

**Of het voor jou geldt.** Dat is zo als nieuwe installaties op je pc's hun updates krijgen van een plek die nog oudere, vervangen updates bewaart:

- een gedeeld installatiepunt met een map Updates (Office 2007, 2010, 2013 en 2016 kunnen zo worden ingericht);
- WSUS of Configuration Manager, met vervangen updates die nog zijn goedgekeurd;
- een script of pakket dat een vaste lijst `.msp`-updates installeert;
- een oud updatebestand dat met de hand is toegepast op een programma dat na het opruimen is geïnstalleerd.

**Wat je kunt doen.** Een van deze:

- haal eerst de oude, vervangen updates uit de installatiemap, de WSUS-goedkeuringen of de updatelijst, zodat alleen de actuele overblijven, en draai daarna InstallerClean. WSUS laat je vervangen updates afwijzen, Configuration Manager laat ze na een ingestelde tijd verlopen, en voor Office 2013 en 2016 vermeldt Microsoft de nieuwste updates;
- of gebruik Verplaatsen en bewaar de back-up: mislukt een installatie dan, zet de bestanden terug in `C:\Windows\Installer` en voer de installatie opnieuw uit;
- of gebruik InstallerClean niet op die pc's.

## Toegankelijkheid

InstallerClean is gebouwd om volledig bruikbaar te zijn met het toetsenbord en met een schermlezer.

- **Overal met het toetsenbord te bedienen.** Alles wat de app doet is vanaf het toetsenbord te bereiken, en ook de kolommen van de detailvensters sorteer je vanaf het toetsenbord, dus niets hier heeft een muis nodig. De knoppen in de titelbalk gedragen zich als die van Windows en bereik je met Alt+Spatie of Alt+F4. De toetsenbordfocus blijft zichtbaar, waar hij ook landt.
- **Verteller en spraaktoegang.** Elk element heeft een label, en het zichtbare woord op een knop is het woord waarmee je hem met je stem activeert. Wanneer een verplaatsing of verwijdering klaar is, wordt de uitkomst voorgelezen.
- **Gemaakt om te lezen.** De tekst haalt overal in het donkere thema het WCAG AA-contrast.

Zit iets je hier in de weg, [open dan een issue](../../issues). Een toegankelijkheidsprobleem behandel ik als een bug.

## Beleid voor code-ondertekening

InstallerClean is aangenomen door de [SignPath Foundation](https://signpath.org) voor gratis code-ondertekening, een programma dat opensourcesoftware ondertekent zodat ze niet langer van een onbekende uitgever op je machine aankomt. Het certificaat zelf is nog niet uitgegeven, dus de downloads hier zijn vandaag niet ondertekend en Windows zal ervoor waarschuwen.

Zodra het is uitgegeven, staat bij elke release de regel waar SignPath om vraagt: free code signing provided by SignPath.io, certificate by SignPath Foundation. Het certificaat is van de stichting en niet van mij, want een certificaat moet op naam van een rechtspersoon staan, en een project van één persoon is dat niet. Dat betekent niet dat InstallerClean van hen is, of dat ze er verder iets mee te maken hebben dan het ondertekenen.

**Rollen.** InstallerClean heeft één onderhouder. Wie commit en wie nakijkt, oftewel wie er code in het project mag zetten: ik. Wie goedkeurt, oftewel wie toestemming mag geven om een release te laten ondertekenen: ik.

## Privacy

De eerste keer dat je InstallerClean op een pc draait, staat er op het resultaatscherm een vakje “Anoniem rapport versturen”, en het rapport gaat weg wanneer je dat scherm sluit, tenzij je het vinkje weghaalt. In zeldzame gevallen biedt een latere run één vervolgrapport aan, zodat ik kan zien of bestanden die de eerste run moest laten liggen de tweede keer wel konden worden opgeruimd. In het rapport staat wat de scan heeft gevonden, wat het ongemoeid heeft gelaten en waarom, of je hebt verplaatst of verwijderd, hoeveel dat heeft vrijgemaakt, hoe lang het duurde, en wat er is mislukt, samen met de versie van de app, de taal waarin je hem leest, de taal waarop Windows is ingesteld, je Windows-versie en een willekeurige code die voor het rapport is gemaakt, zodat het maar één keer wordt meegeteld als het meer dan eens wordt verstuurd. Geen bestandsnamen, geen mapnamen, geen accountnaam, niets dat je machine identificeert en niets waarmee twee rapporten aan elkaar te knopen zijn. De kleine “i” naast het vakje laat zien wat het rapport bevat, en “Precies zien wat er wordt verstuurd” toont je het rapport zelf. De grafiek bovenaan deze pagina wordt uit de rapporten opgebouwd, zodat iedereen kan zien hoeveel ruimte mensen echt terugwinnen. Ze vertellen me ook of de app werkt, en wat hij ongemoeid laat, op andere machines dan de mijne.

Geen advertenties. De enige andere verbindingen zijn de versiecontrole bij het starten van de app (één verzoek aan GitHub, dat je in het venster Over kunt uitzetten) en knoppen met links naar GitHub en naar een pagina waar je kunt doneren als je je gul voelt. Het volledige [privacybeleid](PRIVACY.md) (in het Engels).

## Wat het niet doet

- WinSxS (`C:\Windows\WinSxS`) is een andere map met andere regels. Draai daarvoor `Dism /Online /Cleanup-Image /StartComponentCleanup` vanaf een opdrachtprompt met beheerdersrechten.
- Geen achtergrondservice, geen automatisch opruimen. De app draait alleen wanneer jij hem start.
- Het verandert niets aan je geïnstalleerde programma's of aan de Windows Installer-database, het leest ze alleen. Het schrijft twee dingen naar het register: de eenmalige registratie van de gebeurtenisbron waardoor zijn vermeldingen in het Windows-gebeurtenislogboek verschijnen, gedaan door het opdrachtregelprogramma of de app, afhankelijk van welke als eerste een vermelding schrijft, en een waarde die vastlegt dat de pc zijn eerste run heeft gehad, zodat het eerste anonieme rapport maar één keer wordt aangeboden.
- Het maakt uit zichzelf twee soorten verbinding: een korte blik op de releasepagina van GitHub wanneer je het start, om te zien of er een nieuwere versie is (dat kun je uitzetten in Over), en een anoniem rapport van de eerste run op een pc, en in zeldzame gevallen één vervolgrapport (getallen over de run, niets dat jou of je bestanden noemt), tenzij je het vinkje bij het rapport weghaalt. Al het andere gebeurt alleen als jij het zegt: links naar de GitHub-documentatie en een donatiepagina, die in je browser openen als je erop klikt.
- Geen werkbalken, geen meegeleverde software, geen adware.

## Alternatieven

Als je al eens naar deze map hebt gezocht, is de tool die je waarschijnlijk hebt gevonden [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Die deed dit werk als eerste, deed het al tien jaar voordat InstallerClean bestond, draait nog altijd prima, en zonder die tool zou InstallerClean er niet zijn.

Ik heb InstallerClean gemaakt omdat PatchCleaner closed source is, sinds maart 2016 geen update meer heeft gehad en Adobe-bestanden standaard uitsluit. Die uitsluiting heeft een goede reden, en HomeDev zei dat destijds onomwonden in de release-notes:

> *“In eerdere versies zit een bekend probleem waarbij PatchCleaner patches van Adobe Acrobat Reader ten onrechte aanmerkt als niet nodig. Adobe doet bij het automatisch bijwerken iets eigens, waardoor de automatische updates van Adobe Reader niet meer goed installeren als PatchCleaner de ‘verweesde’ patches uit de installermap weghaalt.”*
>
> [Release-notes van PatchCleaner, versie 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (vertaald uit het Engels)

Het filter dat daarmee inging, zoekt naar het woord “Acrobat” in de metadata van een bestand en in de handtekening ervan. Op de machines waar Acrobat de grootste boosdoener is, kan daar juist de meeste ruimte zitten:

> *“Ik heb PatchCleaner gedownload om de verweesde .msp-bestanden te verwijderen, maar dat zou blijkbaar maar 250 MB aan ruimte vrijmaken. 29 GB aan bestanden is ‘uitgesloten door filters’, dus PatchCleaner lijkt niet te helpen.”*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (vertaald uit het Engels)

Het verschil tussen de twee tools zit hier in wat elk aan Windows vraagt, niet in een meningsverschil over Adobe. De lijst die Windows bijhoudt van de patches die op een product zijn *toegepast*, laat de patches weg die door een nieuwere patch zijn vervangen, dus een tool die die lijst leest, komt het bestand van een vervangen patch tegen als een bestand dat door niets wordt opgeëist, net als elk ander. Het uitsluitfilter is wat de Adobe-bestanden op naam onderschept. InstallerClean vraagt Windows in plaats daarvan naar de status van een patch, dus komt een vervangen patch als zodanig gelabeld binnen, en wat ermee gebeurt, wordt beslist op wat Windows erover heeft vastgelegd en niet op wat de naam zegt. Zo verhouden de twee zich:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Laatst bijgewerkt | 2026 (actief) | 3 maart 2016 |
| Broncode | Open source (Apache 2.0) | Closed source |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | Windows Installer-API in `msi.dll` (in-process) | Windows Installer-COM (out-of-process via VBScript) |
| Vervangen patches | Herkend aan de patchrecords van Windows Installer | Niet onderscheiden van onopgeëiste bestanden |
| Adobe-bestanden | Vervangen patches worden herkend en gelabeld | Uitgesloten door een naamfilter, standaard aan |

> **Een opmerking over `Win32_Product`:** De gangbare maar kapotte aanpak om geïnstalleerde producten op te sommen is `Win32_Product` (WMI), dat tijdens het opsommen [op elk product MSI-reparaties start](https://gregramsey.net/2012/02/20/win32_product-is-evil/). InstallerClean en PatchCleaner vermijden het allebei. InstallerClean roept de Windows Installer-API in `msi.dll` aan; PatchCleaner draait een hulpscript dat het Windows Installer-COM-object gebruikt. Dat script heet `WMIProducts.vbs`, waardoor het anders lijkt, maar het bestand is Microsofts eigen voorbeeldscript met een aanpassing, en het vraagt het aan Windows Installer en niet aan WMI. De naam is het enige misleidende eraan.

<a id="recovery"></a>
## Als er ooit een bestand ontbreekt in `C:\Windows\Installer`

Windows heeft een bestand in die map alleen nodig als het het bijbehorende programma bijwerkt, herstelt of verwijdert. Ontbreekt het bestand, dan hangt wat er dan gebeurt af van het soort:

- **Een installatiebestand** (`.msi`): Windows gebruikt in plaats daarvan het oorspronkelijke installatieprogramma van het programma, als het daar nog bij kan. Kan het dat niet, dan mislukt de stap en blijft het programma zoals het was.
- **Een update** (`.msp`): een herstelactie, of het verwijderen van een latere update, kan die update ongemerkt ongedaan maken, en het programma verliest zijn fixes.

InstallerClean merkt een bestand alleen aan als veilig te verwijderen wanneer het niet nodig is, maar het weet wel wanneer er een bestand ontbreekt, dus markeert het elk ontbrekend bestand dat het tegenkomt met een waarschuwingsdriehoek en een link naar deze plek. Zo zet je een ontbrekend `.msi`-bestand terug:

1. Zoek het versienummer op van het programma zoals je het hebt geïnstalleerd (Instellingen, Apps, Geïnstalleerde apps).
2. Download de installer **voor die versie** bij de maker. Een nieuwere werkt niet, en eerst deïnstalleren ook niet: allebei moeten ze weghalen wat er geïnstalleerd staat voordat ze verder kunnen, en juist die stap heeft het ontbrekende bestand nodig.
3. Eindigt de naam van de installer op `.msi`, open dan het Startmenu, typ `cmd`, klik met de rechtermuisknop op Opdrachtprompt en kies Als administrator uitvoeren. Typ dan dit, met het pad naar het bestand dat je hebt gedownload:

   ```
   msiexec /fv "C:\Users\you\Downloads\the-installer.msi"
   ```

   De installer op de gewone manier openen werkt niet: Windows vraagt dan waar het origineel staat.
4. Eindigt de naam op `.exe`, voer de installer dan uit en kies Herstellen als dat wordt aangeboden.
5. Scan opnieuw in InstallerClean. De waarschuwing verdwijnt zodra het bestand terug is.

Dit zou het bestand moeten terugzetten en je instellingen ongemoeid moeten laten, maar Microsoft geeft daar geen garantie op. Wat volgt is het eigen, uitgebreidere verhaal van Microsoft:

<details>
<summary>Het uitgebreidere standpunt van Microsoft</summary>

*De citaten van Microsoft hieronder staan er in het oorspronkelijke Engels.*

Volledige uitleg: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Het hoeft niet meteen zichtbaar te zijn:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*De bestanden zijn per machine uniek, dus je kunt er geen van een andere pc kopiëren:*
> "Missing files cannot be copied between computers because the files are unique."

*Heb je een back-up van voordat het bestand verdween, dan noemt Microsoft vier routes, in deze volgorde:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*En de adder onder het gras bij alle vier. Dit gaat over een back-up van de systeemstatus, niet over een map waar je zelf bestanden naartoe hebt verplaatst: die kun je zo terugkopiëren, waarbij je de beheerdersvraag bevestigt die Windows toont als je in de map kopieert.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*De aanbevolen route, en de nuchtere grenzen ervan:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Is InstallerClean ooit de reden dat een bestand ontbreekt, dan wil ik dat weten. [Open een issue](../../issues) en ik los het op.

## Vereisten

- Windows 10 (versie 1607 / build 14393 of nieuwer) of Windows 11
- .NET Framework 4.8, dat Windows 10 sinds versie 1903 bevat en Windows 11 altijd. Op een eerdere Windows 10 zonder dat zeggen de setup en de app dat en verwijzen ze naar de download van Microsoft.
- 64-bits Windows. De setup installeert niet op 32-bits en zegt dat ook.
- Beheerdersrechten, voor de setup en voor de app (alleen een beheerder kan `C:\Windows\Installer` wijzigen)

Zie [Download](#download) voor de varianten setup, portable en CLI.

## Bouwen vanaf de broncode

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Draai de tests:

```
dotnet test src/InstallerClean.Tests/
```

## Bijdragen

Een bug gevonden of een suggestie? [Open een issue](../../issues) of begin een [discussie](../../discussions). Pull requests zijn welkom. Draai `dotnet test` voordat je iets instuurt.

De app, de installer, de opdrachtregel en dit README-bestand zijn er in 17 talen, en er is ook een Arabisch README-bestand. In de app, de installer en de opdrachtregel zijn het Japans en het Nederlands compleet bijgedragen door coolvitto en RijckAlex, en is het Italiaans mijn eigen machinevertaling die door bovirus is gecorrigeerd en goedgekeurd, alle drie moedertaalsprekers; de rest is mijn eigen machinevertaling. Elk README-bestand is van mijzelf, in elke taal. Ik heb er veel werk in gestoken, maar perfect zullen ze niet zijn, en ik heb besloten ze te leveren zoals ze zijn in plaats van ze vast te houden tot een moedertaalspreker er stuk voor stuk naar kon kijken. Spreek je Engels en een van deze talen en zie je iets dat beter kan, dan hoor ik het graag, in een [issue](../../issues/new?template=translation_review.md), een pull request of een [discussie](../../discussions).

## Het project steunen

Maakt InstallerClean wat ruimte vrij en voel je je gul, dan stel ik een [kleine donatie](https://nofaff.netlify.app/support) erg op prijs. In de app zit een ❤️-knop die naar dezelfde plek verwijst. Elk bedrag wordt dankbaar aanvaard. Hartelijk dank aan iedereen die tot nu toe heeft gedoneerd. Het is een enorme hoop werk geweest en ik ben blij dat het de moeite waard is gebleken.

## Sterrengeschiedenis

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Lijndiagram van de GitHub-sterren van InstallerClean in de loop van de tijd" src="docs/star-history-light.svg" width="800" />
</picture>

## Licentie

[Apache 2.0](LICENSE)

InstallerClean bevat lettertypen, pictogrammen en code uit andere projecten, elk onder een eigen licentie, allemaal vermeld in [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Elke download bevat de tekst van dat bestand: de app toont hem in het venster Over, en `installerclean-cli --notices` drukt hem af.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Veel plezier!
