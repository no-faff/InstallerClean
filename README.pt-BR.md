<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <strong>Português (BR)</strong> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Uma ferramenta de código aberto para limpar com segurança o <code>C:\Windows\Installer</code>, a pasta oculta do Windows que consome silenciosamente o seu espaço em disco.</strong></p>

<p align="center"><em>Use uma vez na vida e outra na morte. Talvez libere um espaço. Siga em frente, leve e limpo.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Licença: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.0-blue" alt="Versão do GitHub"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-163k-brightgreen" alt="Total de downloads"></a>
</p>

- **O quê:** `C:\Windows\Installer` é uma pasta oculta onde o Windows guarda os instaladores e as atualizações dos programas instalados a partir de um pacote `.msi`, como o Adobe Acrobat Reader, o LibreOffice e os runtimes do Visual C++ que outros programas trazem junto. Com o tempo, ela junta arquivos de que nada no PC precisa mais. A Limpeza de Disco e o Sensor de Armazenamento, que vêm com o Windows, não mexem nela, e os limpadores de terceiros, como o CCleaner e o BleachBit, também não. O InstallerClean faz só esse trabalho: encontra esses arquivos e os exclui ou os move para um backup.

- **Vale uns minutinhos:** Execute-o, principalmente se uma ferramenta de espaço em disco, como o [WinDirStat](https://github.com/windirstat/windirstat), o WizTree ou o TreeSize, mostrou que o `C:\Windows\Installer` está grande, ou se você só precisa de mais espaço no disco C:. Ele analisa sozinho ao abrir, em geral em segundos, e mostra quanto consegue liberar. Excluir os arquivos é um clique e mais um para confirmar. Experimente: a maioria dos PCs tem algum espaço para liberar, e você não precisa saber o que é cada arquivo.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pt-BR-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pt-BR-1-light.svg"><img src="docs/quotes/pt-BR-1-light.svg" width="400" alt="Legally_Alienated, YouTube (traduzido do inglês): Nossa, acabei de liberar quase 200GB de espaço em disco - passei horas tentando descobrir para onde ia o espaço do meu PC de quase 10 anos - agora eu sei e posso resolver, valeu demais"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pt-BR-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pt-BR-2-light.svg"><img src="docs/quotes/pt-BR-2-light.svg" width="400" alt="Um doador gentil (traduzido do inglês): Fácil de instalar e de usar, e as instruções são claras. Muito bem!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pt-BR-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pt-BR-3-light.svg"><img src="docs/quotes/pt-BR-3-light.svg" width="400" alt="Um doador gentil (traduzido do inglês): Me economizou 12 GB em 1 minuto. Brabo."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pt-BR-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pt-BR-4-light.svg"><img src="docs/quotes/pt-BR-4-light.svg" width="400" alt="BSRider, r/sysadmin (traduzido do inglês): Eu sugiro usar o InstallerClean [...], já que ele tem uma opção só de CLI (ou portátil, se você quiser interface gráfica) que dá para automatizar com uma tarefa agendada [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pt-BR-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pt-BR-5-light.svg"><img src="docs/quotes/pt-BR-5-light.svg" width="400" alt="leehelck4606, YouTube (traduzido do inglês): recuperei 4 gb com isso. não é muito, mas cada pouquinho ajuda."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/pt-BR-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/pt-BR-6-light.svg"><img src="docs/quotes/pt-BR-6-light.svg" width="400" alt="Um doador gentil (traduzido do inglês): Obrigado pelo app! Agora posso continuar usando meu notebook!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-pt-BR-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-pt-BR-light.svg" />
    <img alt="Gráfico de barras de quantos relatórios liberaram espaço e de quanto cada um liberou" src="docs/reports-pt-BR-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Quanto espaço:** O gráfico acima mostra os resultados dos relatórios opcionais enviados pelo aplicativo (obrigado a todos). Dos <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> que liberaram espaço, a mediana liberada é <!-- reports-median-start -->1,4 GB<!-- reports-median-end -->. São arquivos que você provavelmente nem sabia que existiam, só ocupando espaço. <!-- reports-over5gb-start -->20,0%<!-- reports-over5gb-end --> de *todas* as máquinas recuperaram 5 GB ou mais, e algumas liberaram centenas de GB. Quanto mais programas baseados em MSI você instala, mais arquivos desnecessários vai ter.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Clique para ver</kbd> como o gráfico ficaria se os relatórios fossem um retrato exato de todos os 163.407 downloads</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-pt-BR-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-pt-BR-scaled-light.svg" />
      <img alt="Gráfico de barras de quantos downloads teriam liberado espaço e de quanto teriam liberado, ampliado a partir dos relatórios" src="docs/reports-pt-BR-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**É seguro:** Sim. Ele só inclui um arquivo na lista quando os registros do Windows Installer, lidos de duas maneiras, mostram que nada instalado no PC precisa dele, e confere cada arquivo de novo logo antes de movê-lo ou excluí-lo. O que ele não consegue resolver, ele deixa de lado. [Como funciona](#como-funciona) traz os detalhes. O InstallerClean já foi baixado mais de 150.000 vezes, e mais de 6.000 PCs enviaram o relatório opcional e detalhado de como foi a primeira execução. Das [issues](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) que as pessoas abriram, nenhuma é sobre ele ter quebrado alguma coisa; onde ele errou quanto aos arquivos, errou para o lado da cautela, e isso foi corrigido. Se você gerencia PCs com WSUS ou um ponto de instalação compartilhado, [leia isto primeiro](#sysadmins).
- **Nada sobre você:** Código aberto (Apache 2.0). Sem conta, sem anúncios, sem rastreamento e nada rodando em segundo plano, a não ser que um Mover ou Excluir seja interrompido: aí uma tarefa de inicialização devolve os arquivos ao lugar. Ele consulta o GitHub em busca de uma versão mais recente quando você o executa, o que você pode desligar, e na primeira vez que você o executa em um PC ele envia um relatório anônimo de como foi a execução (e, em casos raros, um relatório complementar), a menos que você desmarque a caixa na tela de resultado.
- **Como obter:** [Baixe a versão mais recente](../../releases/latest). Execute; passe [por qualquer aviso que o Windows mostrar](#unknown-publisher) e [pelo prompt de administrador](#admin). Mova ou exclua o que o InstallerClean encontrar. Pronto.

[![Me apoie no Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Conteúdo

- [A pasta que ninguém te conta](#a-pasta-que-ninguém-te-conta)
- [A busca por ajuda](#a-busca-por-ajuda)
- [O que o InstallerClean faz](#o-que-o-installerclean-faz)
- [Capturas de tela](#capturas-de-tela)
- [Como funciona](#como-funciona)
- [Download](#download)
  - [Conferir o próprio download](#conferir-o-próprio-download)
- [Perguntas frequentes](#perguntas-frequentes)
- [Linha de comando](#linha-de-comando)
  - [Se você gerencia PCs com WSUS ou um ponto de instalação compartilhado](#sysadmins)
- [Acessibilidade](#acessibilidade)
- [Política de assinatura de código](#política-de-assinatura-de-código)
- [Privacidade](#privacidade)
- [O que ele não faz](#o-que-ele-não-faz)
- [Alternativas](#alternativas)
- [Se algum dia faltar um arquivo em C:\Windows\Installer](#recovery)
- [Requisitos](#requisitos)
- [Compilar a partir do código-fonte](#compilar-a-partir-do-código-fonte)
- [Contribuir](#contribuir)
- [Apoie o projeto](#apoie-o-projeto)
- [Histórico de estrelas](#histórico-de-estrelas)
- [Licença](#licença)

---

## A pasta que ninguém te conta

Existe uma pasta oculta em todo PC com Windows chamada `C:\Windows\Installer`. Toda vez que você instala um programa que usa o sistema Windows Installer, ou aplica um patch ao Microsoft Office, Adobe Acrobat, Visual Studio ou a qualquer outro aplicativo baseado em `.msi`, uma cópia desse instalador ou desse arquivo de patch `.msp` vai parar nessa pasta, e fica lá.

Quando um patch mais novo substitui um antigo, os dois ficam. Os instaladores de programas que você desinstalou há muito tempo também ficam. O DISM cuida de outra pasta, completamente diferente. Com o tempo, a pasta cresce: 1 GB, 5 GB, 20 GB, 50 GB. Em máquinas com programas que usam muito o MSI (o Acrobat é um culpado frequente), ela pode [passar de 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

Não são arquivos temporários que se enchem de novo sozinhos. São peso morto de verdade: instaladores antigos de programas que não existem mais e patches que já foram substituídos várias vezes. Uma vez removidos, não voltam.

O InstallerClean encontra os arquivos desnecessários e os remove com segurança.

## A busca por ajuda

Se você já procurou ajuda com essa pasta, provavelmente sabe como é. Alguém com 180 GB em `C:\Windows\Installer` pergunta como limpá-la. [Mandam rodar a Limpeza de Disco](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). A pessoa tenta. A limpeza libera 600 MB, nenhum deles dessa pasta (porque a Limpeza de Disco não toca em `C:\Windows\Installer`). E o tópico morre.

> *"Todos os tópicos que encontrei tendem a recomendar as mesmas coisas, que não resolvem o problema, e depois morrem."*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (traduzido do inglês)

Ou então mandam não mexer nela de jeito nenhum. Em um tópico, disseram a alguém com uma pasta Installer de 60 GB para [não mexer nisso](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/). Quando essa pessoa perguntou o que deveria fazer no lugar, a resposta foi: *"Acabei de te dizer."*

O conselho padrão confunde duas coisas diferentes. Apagar arquivos a esmo tira de você a possibilidade de atualizar ou desinstalar os programas a que esses arquivos pertenciam. Remover só os arquivos que nada na máquina reivindica, ou que o Windows registra como substituídos, não tira. O InstallerClean faz a segunda coisa.

## O que o InstallerClean faz

1. **Analisa** o `C:\Windows\Installer` em busca de arquivos `.msi` e `.msp`
2. **Pergunta** ao Windows Installer o que ainda é necessário e o próprio InstallerClean lê esses mesmos registros também no Registro do Windows
3. **Deixa de lado** todo arquivo de que um programa ainda precisa, e tudo o que as duas leituras não conseguem resolver entre si
4. **Diz quanto você pode liberar**, e quanto ele está deixando de lado, com janelas de detalhes opcionais que listam cada arquivo
5. **Remove os arquivos desnecessários**: move para uma pasta de backup que você escolher, ou exclui permanentemente

## Capturas de tela

<p>
  <img src="docs/screenshots/pt/01-initial-scan.webp" alt="Tela de abertura com o logo do InstallerClean quando a análise termina" width="900"><br>
  <em>Análise inicial.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pt/02-main-window.webp" alt="Janela principal mostrando 109 arquivos desnecessários para limpar (5,56 GB) e 34 arquivos deixados de lado (785,8 MB), com uma caixa de pasta de backup e os botões Excluir permanentemente e Mover" width="900"><br>
  <em>Resultados: quanto dá para remover, quanto ficou de lado.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pt/03-details-safe-to-delete.webp" alt="Janela de arquivos desnecessários que podem ser excluídos com segurança, listando os arquivos removíveis ordenados por tamanho, com o motivo de cada um ser removível e os detalhes do arquivo selecionado" width="900"><br>
  <em>Detalhes dos arquivos que podem sair: o motivo de cada um não ser necessário e o que o arquivo diz sobre si mesmo.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pt/04-details-left-alone.webp" alt="Janela de arquivos deixados de lado listando os programas instalados, com os detalhes que o pacote selecionado carrega sobre si mesmo" width="900"><br>
  <em>Detalhes dos arquivos deixados de lado: o programa a que o Windows diz que cada um pertence e o que o arquivo diz sobre si mesmo.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pt/05-move-dialog.webp" alt="Confirmação de movimentação perguntando se deve mover 109 arquivos (5,56 GB) para a pasta de backup escolhida" width="900"><br>
  <em>Confirmação antes de qualquer uma das duas ações. Mover faz um backup dos arquivos em uma pasta que você escolher. Ou exclua-os permanentemente.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pt/06-moving.webp" alt="Sobreposição de progresso durante a movimentação: 73 de 109 arquivos (61%), o arquivo que está sendo movido e um botão Cancelar" width="900"><br>
  <em>A movimentação em andamento. Para a mesma unidade é instantânea. Para outra unidade, quanto mais GB, mais demora.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pt/07-success-done.webp" alt="Sobreposição de sucesso mostrando 5,56 GB liberados, com 109 arquivos movidos para a pasta de backup e um aviso para excluir essa pasta quando estiver tudo bem" width="900"><br>
  <em>Pronto. Espaço recuperado. Os arquivos ficam em backup até você se convencer de que está tudo bem. Depois, exclua a pasta de backup.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/pt/08-scanned-again-all-clean.webp" alt="Sobreposição de tudo limpo depois de uma nova análise: nada para limpar em C:\Windows\Installer" width="900"><br>
  <em>Depois de uma nova análise. Nada mais para limpar.</em>
  <br><br>
</p>

## Como funciona

Quando o Windows Installer instala um programa, ele guarda uma cópia do instalador (um arquivo `.msi`) em `C:\Windows\Installer` e, quando aplica uma atualização (um patch `.msp`), guarda uma cópia dela também. Ele parte dessas cópias sempre que o programa é reparado, atualizado ou desinstalado mais tarde, e é por isso que elas ficam lá muito depois de a instalação ter terminado. Cópias de que nada precisa mais também ficam, por exemplo as de programas desinstalados desde então e as de atualizações antigas que uma mais nova substituiu.

O InstallerClean inclui um arquivo na lista dos que podem ser excluídos com segurança por um de dois motivos:

- **Órfão:** nada no PC o reivindica. Nenhum programa instalado e nenhuma atualização registrada o nomeia.
- **Substituído:** o Windows registra que uma atualização mais nova o substituiu, e nenhum programa deste PC poderia voltar a ele. O Windows guarda um arquivo assim até que todos os programas a que ele pertence tenham sido desinstalados, ou até que a atualização seja removida de todos eles, então um PC que tem o Adobe Acrobat há um tempo pode estar guardando vários.

O InstallerClean conhece os programas de que o Windows Installer tem registro no PC quando faz a análise, e tudo o que vem a seguir é sobre eles.

### Como decidir de quais arquivos nada precisa

**Ele pergunta ao Windows Installer e lê os mesmos registros de uma segunda maneira.** Ele pergunta ao Windows Installer, pela API dele em `msi.dll`, todos os programas instalados no PC, em todas as contas, e todas as atualizações registradas para cada um, com o arquivo em cache que cada uma nomeia. O Windows entrega isso um de cada vez até dizer que não há mais nenhum, e uma lista que para antes do fim parece igual a uma que chegou ao fim. Por isso o InstallerClean também lê os mesmos registros direto do Registro do Windows, de todas as contas, onde uma chave entrega a lista inteira de uma vez, e pergunta sobre qualquer programa que o Registro nomeia e que a primeira leitura deixou passar. A segunda leitura só consegue acrescentar ao que ainda é necessário.

**Ele casa cada registro com o arquivo em si, e não com a grafia do nome.** Um registro nomeia o arquivo em cache por um caminho, e o mesmo arquivo pode ser alcançado por vários (um nome curto, um link, outro caminho até a mesma pasta). O InstallerClean pergunta ao Windows qual arquivo no disco cada caminho realmente é, e compara arquivos, não nomes. Se o Windows não identifica o arquivo de um registro, ou não diz para onde um caminho registrado aponta, nenhum arquivo encontrado ao listar a pasta entra na lista naquela vez, porque qualquer um deles poderia ser o que aquele registro queria dizer.

**Ele pergunta também pelo outro lado.** Um arquivo órfão é decidido por algo que falta, e uma falha do InstallerClean em encontrar um registro teria a mesma aparência. Então, antes de incluir um instalador sem dono na lista, ele abre o arquivo, lê para qual programa ele é e pergunta ao Windows se esse programa está instalado. Se estiver, o arquivo fica, a menos que se possa mostrar que toda instalação desse programa usa um arquivo diferente. Ele também compara o arquivo com os lugares de onde cada programa foi instalado, já que um programa pode voltar a eles. De um arquivo de atualização sem dono ele pergunta qual atualização é, e o arquivo fica enquanto o Windows ainda tiver essa atualização registrada, a menos que a cópia em cache da própria atualização registrada seja um arquivo diferente e esteja lá. Um arquivo que ele não consegue abrir, identificar ou comparar fica. Uma unidade de rede ou um compartilhamento que não responde a tempo é abandonado naquela análise: todo arquivo que dependia dele fica, e o InstallerClean diz o nome da unidade ou do compartilhamento para você analisar de novo quando ele responder.

**Uma atualização substituída só entra na lista quando nenhum programa poderia voltar a ela.** Uma atualização pode estar registrada para vários programas e ter sido substituída em só um deles. Então um arquivo Substituído só entra na lista quando:

- o Windows registra que a atualização não pode ser desinstalada;
- todos os programas do PC foram consultados sobre se têm a atualização, e nenhum ainda a tem aplicada;
- os programas que o próprio arquivo da atualização nomeia também foram consultados;
- nenhum dos programas que têm a atualização, ou que ela nomeia, guarda qualquer atualização que o Windows diga que pode ser desinstalada, porque desfazer uma pode ir buscar o arquivo mais antigo;
- nenhum programa instalado a que a atualização ainda poderia ser aplicada está sem ela.

Se qualquer uma dessas perguntas não puder ser respondida, o arquivo fica e, se a análise não conseguiu resolver de jeito nenhum um programa ou um registro, nenhum arquivo Substituído entra na lista naquela vez.

**Se ele não consegue ler o bastante, não lista nada.** Uma lista de programas ou de atualizações que volta ilegível, que o Windows recusa ou que não chega ao fim interrompe a análise, depois de ele tentar de novo. O mesmo vale para uma pasta que não pode ser listada por inteiro e para registros que não apontam para os arquivos da pasta de jeito nenhum. O InstallerClean diz por quê e não lista nada.

**Ele deixa de lado tudo o que possa estar mudando.** Ele lista a pasta antes de ler os registros, então um arquivo acrescentado depois disso não é candidato. Se o Windows Installer está ocupado quando a análise começa (com o Windows Update, ou com um programa sendo instalado ou removido), se uma instalação não terminou, ou se uma alteração na pasta está esperando uma reinicialização, ele deixa de lado, naquela vez, todo arquivo sem dono e avisa para você analisar de novo. Um arquivo sem dono que mudou depois de a análise começar também fica, julgado pelas datas dele e pelo diário de alterações do NTFS, que também pega um arquivo copiado para lá com datas antigas. Se o relógio do PC voltou durante a análise, só entram na lista os arquivos sem dono que o diário de alterações mostra sem mudança.

**Ele só mexe em arquivos `.msi` e `.msp` que estão diretamente em `C:\Windows\Installer`.** Ele não entra nas subpastas e deixa de lado qualquer arquivo que seja um link, ou que o Windows resolva para um lugar fora da pasta.

<details>
<summary>As chamadas do Windows Installer que o InstallerClean usa</summary>

- `MsiEnumProductsEx` para listar cada programa instalado e, de novo, com um único código de produto, para perguntar se um programa específico está instalado
- `MsiEnumPatchesEx` para listar as atualizações registradas, tanto por programa quanto em todo o PC
- `MsiGetProductInfoEx` para ler o nome de um programa, o arquivo em cache que ele nomeia e se ele é uma de várias instalações do mesmo programa
- `MsiGetPatchInfoEx` para ler o estado de uma atualização, se o Windows consegue desinstalá-la e o arquivo em cache que ela nomeia
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` e `MsiSourceListGetInfo` para ler de onde cada programa foi instalado
- `MsiDeterminePatchSequence` para perguntar se uma atualização substituída ainda se aplicaria a um programa que não a tem
- `MsiGetSummaryInformation` e `MsiSummaryInfoGetProperty` para ler, de dentro de um arquivo de atualização, a quais programas ele pode ser aplicado
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` e `MsiRecordGetString` para ler, de dentro de um arquivo de instalador, para qual programa ele é

</details>

### Quando você aperta Mover ou Excluir

**Ele confere de novo antes.** Nada acontece até você confirmar. Aí o InstallerClean espera até o Windows Installer não estar ocupado e refaz a decisão inteira para cada arquivo da lista, lendo os registros de novo, enquanto vigia os registros do Windows Installer no Registro. Se eles mudarem durante a conferência, ele confere de novo. Um arquivo que a segunda conferência não confirma é deixado de lado, e a tela final diz quantos foram. A janela espera o Windows Installer o tempo que for preciso, com o Cancelar ali; a linha de comando espera até 30 minutos ([Antes de colocar num script](#antes-de-colocar-num-script)).

**Depois ele cuida de um arquivo de cada vez.** Para cada arquivo, ele:

1. abre o arquivo de modo que nada mais possa abri-lo, e confere que ainda é o arquivo que a conferência leu;
2. tira o arquivo do lugar e o leva para a pasta temporária do InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, e olha de novo os registros e o Windows Installer. O Windows Installer registra que vai usar um arquivo antes de procurá-lo, então um arquivo que está fora do lugar enquanto os registros continuam iguais não foi requisitado;
3. exclui o arquivo, ou o leva para a sua pasta de backup.

Se algo mudou ou dá errado no caminho, o arquivo volta direto para onde estava, e o InstallerClean confere de novo antes de continuar. Só um arquivo fica fora do lugar de cada vez, e só entre as etapas 2 e 3. O InstallerClean não toma o bloqueio do próprio Windows Installer enquanto trabalha, então uma instalação que começa nesse meio-tempo não fica travada: o InstallerClean percebe isso na próxima olhada, devolve qualquer arquivo que esteja fora do lugar e espera.

**Ele mantém o PC acordado enquanto um Mover ou Excluir está em andamento.** Ele pede ao Windows que não deixe o PC entrar em suspensão por conta própria e retira o pedido quando a execução termina. A tela ainda pode desligar, e fechar a tampa ou escolher Suspender ainda faz o PC entrar em suspensão.

**Mover é um backup que você pode devolver.** Antes de começar, o InstallerClean confere a pasta de backup: um caminho completo, que não fique dentro de `C:\Windows\Installer` nem de uma pasta de sistema do Windows, em um lugar onde ele consiga gravar um arquivo e lê-lo de volta, com espaço para os arquivos se eles forem para outra unidade. Na mesma unidade, Mover é uma renomeação, então o espaço só volta quando você exclui o backup. Para outra unidade, ele copia cada arquivo, confere que a cópia está completa e no disco, e só então remove o original. Se a pasta de backup já tem um arquivo com o mesmo nome, ele não substitui nada: deixa os dois onde estão e diz o nome desse arquivo, para que todo arquivo que ele move possa voltar com o seu próprio nome. Se uma instalação, atualização ou reparo futuro chegar a precisar de um deles, você devolve os arquivos para `C:\Windows\Installer`.

### Se um Mover ou Excluir for interrompido

Se a energia cair, o aplicativo for fechado ou o Windows não deixar um arquivo voltar, um arquivo pode ficar na pasta temporária do InstallerClean, `C:\Windows\Installer\InstallerClean-temp`. O Windows Installer não consegue usar um arquivo que esteja lá e ainda pode precisar dele, então não o exclua. O InstallerClean o devolve:

- na próxima análise, antes de listar qualquer coisa;
- na próxima inicialização ou no próximo login, por meio de uma tarefa agendada que cada Mover ou Excluir cria quando consegue, quer você abra o InstallerClean de novo ou não. A tarefa some quando não resta nada para devolver, ou depois de 30 dias;
- quando o InstallerClean é desinstalado.

Devolver um arquivo não substitui nada. Se um não puder voltar, o InstallerClean diz qual arquivo é, por que ele está lá e como devolvê-lo você mesmo.

## Download

Três builds, escolha um:

- **Portable** (`InstallerClean-portable.exe`): um arquivo só. Sem instalação, sem desinstalador: dois cliques e ele roda. Guarde o arquivo em algum lugar para a próxima vez, ou apague quando terminar.
- **Setup** (`InstallerClean-3.9.0-setup.exe`): um instalador comum do Windows. Adiciona um item no menu Iniciar e um desinstalador. Fica guardadinho nos Programas, fácil de achar daqui a seis meses, ou de rodar com mais frequência do que isso se você instala e desinstala muito programa.
- **CLI** (`installerclean-cli.exe`): a versão de linha de comando sozinha, um arquivo só. Sem instalação, sem desinstalador. Coloque-o num cliente, rode uma análise ou uma limpeza, apague. Feito para scripting, tarefas agendadas e implantação em massa, quando você quer as operações sem um aplicativo de desktop no cliente. Veja [Linha de comando](#linha-de-comando) para os argumentos e códigos de saída.

O nome do arquivo do setup traz o número da versão, então uma cópia baixada diz o que é. A CLI mantém o nome simples `installerclean-cli.exe`, para que tarefas agendadas e scripts que apontam para ela continuem funcionando entre atualizações.

Baixe na [página de versões](../../releases/latest) e execute. O aplicativo não é assinado, então o Windows mostra um aviso de "editor desconhecido"; as [Perguntas frequentes](#unknown-publisher) explicam o que você vai ver e por que é seguro.

O aplicativo analisa automaticamente ao iniciar. Veja os resultados e clique em **Mover** ou **Excluir permanentemente**.

Ou instale pelo [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Ou instale pelo [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Ou instale pelo [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Conferir o próprio download

O InstallerClean não é assinado. Veja o que dá para conferir antes de executá-lo:

- O SHA-256 de cada download está na página da versão correspondente.
- VirusTotal: cada build é escaneado antes de sair, e a página da versão traz o resultado completo, mecanismo por mecanismo, de cada download.
- O código-fonte está aqui em [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). Os serviços de análise, consulta, movimentação, exclusão, configurações e reinicialização pendente são cobertos por uma suíte de testes automatizados que roda no Windows a cada push para a `main` e a cada pull request, e o selo de CI no topo desta página mostra o resultado.
- As versões publicadas são compiladas de forma determinística: o mesmo código-fonte, o mesmo SDK e as mesmas opções de publicação produzem os mesmos bytes, e uma versão não pode receber tag a menos que tudo o que entrou na compilação corresponda ao código-fonte naquela tag. Então você pode fazer checkout da tag, compilar você mesmo e comparar os hashes com os publicados. As notas de cada versão trazem o que você precisa para isso: a versão do SDK com que ela foi compilada e as opções de publicação de qualquer download que não tenha sido compilado com os padrões. O setup é compilado pelo Inno Setup, e não pelo SDK, então reproduzir o hash dele exige também a mesma versão do Inno Setup e uma compilação pelo `scripts/compile-setup.ps1`, que dá a cada arquivo empacotado no setup a data e a hora do commit.
- <!-- downloads-start -->163.000+<!-- downloads-end --> downloads entre o GitHub, o MajorGeeks e a Softpedia.
- O [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) testa cada envio em uma máquina virtual e só publica se passar na avaliação deles.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Certificado 100% limpo pelo MajorGeeks" width="263"></a>
- A [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) avaliou o aplicativo e o certificou livre de spyware, adware e vírus.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Selo 100% gratuito da Softpedia, certificado sem spyware, sem adware e sem vírus" width="190"></a>

## Perguntas frequentes

<a id="admin"></a>

**Por que ele pede Administrador?** Por dois motivos. Qualquer pessoa pode ler o `C:\Windows\Installer`, mas só um administrador pode alterá-lo: mover ou excluir arquivos lá, e criar nele a pasta temporária do InstallerClean, exigem direitos de administrador. E um administrador pode perguntar ao Windows sobre programas instalados em qualquer conta da máquina, coisa que quem não é administrador não pode: sem isso, o Windows diria que um programa não está instalado quando está, justamente dentro da checagem que decide se um arquivo ainda é necessário.

<a id="unknown-publisher"></a>

**Por que o Windows diz "Editor desconhecido"?** O InstallerClean não tem assinatura de código, e o Windows marca os arquivos baixados da internet, então na primeira execução o SmartScreen normalmente mostra "O Windows protegeu o seu PC", com o editor listado como desconhecido. Um certificado de assinatura pago custa dinheiro todo ano e eu prefiro manter o aplicativo gratuito a pagar por um, então me candidatei à SignPath Foundation, que assina software de código aberto de graça, e o InstallerClean foi aceito (veja [Política de assinatura de código](#política-de-assinatura-de-código)). O certificado ainda não foi emitido, então, por enquanto, clique em **Mais informações** e depois em **Executar assim mesmo**. Pode fazer sem medo: o código-fonte é público, e cada versão tem links do VirusTotal e hashes SHA-256 que você pode conferir antes.

**Funciona no Windows 7 ou 8?** Não. Ele precisa do Windows 10 versão 1607 ou posterior, ou do Windows 11. O setup se recusa a instalar em qualquer coisa mais antiga, e a versão portátil e a linha de comando avisam e param.

## Linha de comando

O `installerclean-cli.exe` é a versão de linha de comando: a mesma análise, o mesmo Mover e o mesmo Excluir, sem janela. Ele espera terminar antes de devolver o controle, então um script ou uma tarefa agendada pode esperar por ele.

### Opções

| Opção | O que faz | Também aceita |
|---|---|---|
| `/s` | Apenas análise. Lista o que seria removido, com o nome, o tamanho e o motivo de cada arquivo. Não remove nada. | |
| `/d` | Analisa, confere de novo e depois exclui permanentemente os arquivos desnecessários. | |
| `/m` | Analisa, confere de novo e depois move os arquivos para a pasta salva na interface gráfica. | |
| `/m CAMINHO` | Analisa, confere de novo e depois move os arquivos para `CAMINHO`, um caminho completo fora de `C:\Windows\Installer` e das pastas de sistema do Windows. Use aspas se houver espaço nele. | |
| `--help` | Mostra o modo de uso e sai com `0`. | `/?`, `-h` |
| `--version` | Mostra a versão e sai com `0`. | `-v` |
| `--notices` | Mostra os avisos e as licenças dos trabalhos de terceiros incluídos no InstallerClean e sai com `0`. | |

As opções não diferenciam maiúsculas de minúsculas, então `/S` e `/D` funcionam tanto quanto `/s` e `/d`. Só uma destas opções por execução: elas não podem ser combinadas, e `/s` e `/d` não recebem caminho depois delas. O `/noupdate` pode ser acrescentado a qualquer uma delas, antes ou depois dela ([Antes de colocar num script](#antes-de-colocar-num-script)).

Toda execução que analisa, o `/s` inclusive, primeiro devolve ao lugar qualquer arquivo de instalador que um Mover ou Excluir interrompido tenha deixado na pasta temporária do InstallerClean, quando o Windows deixa, e avisa disso. O `/d` e o `/m` então conferem todos os arquivos de novo antes de agir, como a janela faz ([Como funciona](#como-funciona)).

Executado sem argumento, ele mostra o modo de uso e sai com `1`, para que uma tarefa agendada que perca a opção falhe de forma visível em vez de não fazer nada em silêncio. Uma opção que ele não reconhece imprime uma linha de erro, depois o modo de uso, e também sai com `1`. Um caminho de movimentação com espaço e sem aspas é recusado do mesmo jeito, em vez de ser truncado em silêncio, e a mensagem manda você colocar aspas.

### Códigos de saída

Estes são os códigos que a própria ferramenta documenta no `--help`:

| Código | Significa |
|---|---|
| `0` | Sucesso. A execução fez o que foi pedido e nada falhou. |
| `1` | Nada processado. A execução falhou ou foi recusada. |
| `2` | Parcial. Alguns arquivos foram processados, outros não, incluindo um Ctrl+C no meio do caminho, ou o Windows Installer continuar ocupado por 30 minutos depois de alguns arquivos terem sido processados. |
| `75` | Transitório. Algo que passa sozinho bloqueou a execução antes de qualquer coisa ser processada: a janela ou outra execução do InstallerClean com o bloqueio, o Windows Installer continuar ocupado por 30 minutos, os registros dele mudarem a cada conferência, ou uma alteração na pasta esperando uma reinicialização. A mensagem exibida diz qual. |
| `130` | Cancelado com Ctrl+C antes de qualquer arquivo ser processado. |

O `1` cobre tanto uma recusa quanto uma falha, e uma recusa não é um defeito: um destino que está simplesmente cheio, ou um valor do Registro que o aplicativo não conseguiu ler antes de tocar em nada, caem os dois aqui. O `0` quer dizer que nada falhou, não que não sobrou nada: `--help`, `--version` e uma execução só de análise saem todos com `0`, tenha a análise encontrado sessenta e oito arquivos ou nenhum, e um arquivo que a conferência antes de agir já não confirma é deixado de lado e informado, não contado como falha.

### O log de eventos

Cada análise, Excluir ou Mover grava uma entrada de resultado no log do aplicativo e pode acrescentar um ou mais avisos ao lado dela. O ID do Evento é um contrato estável para máquinas, então um RMM pode filtrar pelo número sem analisar texto nenhum:

| ID | Significa |
|---|---|
| `1000` | Sucesso |
| `1002` | Parcial |
| `2000` | Ignorado, transitório |
| `4000` | Falha grave |
| `3000` | Aviso: a análise não conseguiu cobrir todos os produtos instalados |
| `3001` | Aviso: faltam na pasta arquivos que o Windows espera encontrar |
| `3002` | Aviso: arquivos sobre os quais o InstallerClean não pôde ter certeza foram deixados de lado |
| `3003` | Aviso: arquivos substituídos sobre os quais o InstallerClean não pôde ter certeza foram deixados de lado |
| `3004` | Aviso: a análise, ou uma conferência feita antes ou durante um Mover ou Excluir, parou de esperar por uma unidade ou um compartilhamento e deixou de lado os arquivos que ainda precisava conferir com ele |
| `3005` | Aviso: a ferramenta de linha de comando encontrou uma versão mais nova e está executando o comando com ela |
| `3006` | Aviso: a ferramenta de linha de comando não conseguiu se atualizar para uma versão mais nova, e o motivo |
| `3007` | Aviso: uma versão mais nova do InstallerClean não foi instalada no lugar da cópia que estava sendo atualizada |
| `3008` | Aviso: arquivos que um Mover ou Excluir anterior tinha deixado na pasta temporária do InstallerClean foram devolvidos à pasta Installer |
| `3009` | Aviso: arquivos que um Mover ou Excluir anterior tinha deixado na pasta temporária do InstallerClean ainda não puderam ser devolvidos |
| `3010` | Aviso: o InstallerClean não gravou suas configurações, seu relatório ou seu log de falhas, porque a pasta dele, ou a pasta NoFaff que a contém, é uma junção ou um link simbólico |

A faixa do `3000` é um aviso, e não um desfecho, e não conta como resultado de execução, com uma exceção: uma execução cancelada depois de a atualização dela ter falhado grava o `3006` como única entrada. A janela do aplicativo e a tarefa agendada que devolve os arquivos ao lugar também gravam o `3008` e o `3009`, a janela pode gravar o `3010` como a linha de comando pode, e a versão mais nova que uma atualização iniciada por uma delas abre grava o `3007`. O tipo da entrada é Informações quando nada deu errado na execução e Aviso quando deu, o `4000` inclusive: nada é gravado no nível Erro. **O log de eventos está sempre em inglês**, seja qual for o idioma de exibição da máquina, para que um grep em uma frase conhecida tenha um alvo estável. Quem é traduzido é o console: ele segue o idioma da própria máquina, e os tamanhos e as datas seguem a região dela.

### Exemplos

Gerar uma auditoria em um arquivo, sem remover nada:

```
installerclean-cli /s > audit.txt
```

Movimentação mensal para `D:\InstallerBackup`, com a CLI colocada em `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

A tarefa fica bloqueada até a execução terminar, e registra o código de saída como o Resultado da Última Execução dela, então um RMM pode se orientar pelos códigos acima.

No PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Concluído, nada falhou' }
    2       { 'Parcial, confira a saída' }
    75      { 'Bloqueado, tente de novo mais tarde' }
    default { "Falhou ($LASTEXITCODE)" }
}
```

### Antes de colocar num script

- **Atualizações antigas entregues a instalações novas.** Se os seus PCs recebem atualizações por WSUS ou por um ponto de instalação compartilhado, leia [esta nota](#sysadmins) primeiro.
- **O `installerclean-cli` precisa de elevação.** Tudo nele precisa, inclusive o `/s`. A partir de um prompt que não esteja elevado, o Windows se recusa a iniciá-lo e devolve `740` ao seu shell.
- **A pasta salva na interface gráfica é por usuário.** Uma tarefa rodando como SYSTEM ou com uma conta de serviço não enxerga essa pasta, então essas execuções têm que informar `/m CAMINHO`.
- **A conta SYSTEM alcança a rede como a conta da máquina**, então um destino `\\servidor\compartilhamento` precisa de permissões dadas a essa conta.
- **Ele se atualiza sozinho.** Antes de analisar, ele consulta o GitHub em busca de uma versão mais nova e, havendo uma, baixa e executa o comando com ela. Sem ninguém num console para perguntar (uma tarefa agendada, ou a saída redirecionada), ele atualiza sem perguntar. Acrescente `/noupdate` para ficar com a versão que você tem, ou desligue as consultas automáticas de atualização em Sobre, na conta com que a tarefa roda.
- **O `/d` e o `/m` esperam o Windows Installer.** Se ele está ocupado (uma instalação em andamento ou sem terminar, ou o serviço dele ainda rodando depois de uma), eles esperam, antes do primeiro arquivo e de novo sempre que ele ficar ocupado durante a execução. Se ele continua ocupado por 30 minutos sem pausa, a execução para: `75` se nenhum arquivo foi tentado ainda, `1` se um arquivo falhou e nenhum foi processado, `2` se alguns arquivos foram. Uma alteração na pasta esperando uma reinicialização não é esperada: a execução sai com `75` na hora. Dê a uma tarefa agendada ou a um job de RMM um limite de tempo bem acima de 30 minutos.
- **O `/s` roda ao lado do aplicativo de desktop.** Ele não toma o bloqueio da máquina inteira, então dá para analisar com o aplicativo aberto. Se outra execução do InstallerClean estiver devolvendo arquivos ao lugar nesse momento, o `/s` espera até um minuto por ela e analisa de qualquer jeito. O `/d` e o `/m` tomam o bloqueio e saem com `75` na hora se a janela do aplicativo estiver aberta, ou se outra execução do InstallerClean ou o desinstalador estiver com ele.
- **Tudo vai para o stdout**, inclusive os erros, depois que ele começou. Oriente-se pelo código de saída em vez de analisar o texto. As recusas em um PC em que ele não pode rodar (Windows 10 anterior à versão 1607, ou sem o .NET Framework 4.8), e a de um arquivo de configuração plantado ao lado dele, vão para o stderr e saem com `1`.
- **Mover recusa em vez de renomear.** Se o destino já tem um arquivo com aquele nome, esse arquivo fica no cache e é nomeado na saída, e o resto do lote é movido do mesmo jeito. Uma execução em que todos os arquivos colidem não processa nada e sai com `1`.
- **Nada esvazia a pasta de backup.** O `/m` só acrescenta. Ela precisa ser limpa à parte.
- **O `taskkill /pid` não é um cancelamento limpo.** A execução seguinte recupera o bloqueio de instância única. Uma execução encerrada enquanto um arquivo está na pasta temporária do InstallerClean o deixa lá até a próxima análise ou a próxima inicialização devolvê-lo ao lugar.
- **A primeira execução cadastra uma fonte de log de eventos**, em `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Deixe onde está: o Visualizador de Eventos lê a descrição de uma entrada através da fonte dela, então remover essa fonte transforma toda entrada que a ferramenta já gravou num erro de fonte desconhecida.

### Por que `installerclean-cli` e não `installerclean.exe`?

O `InstallerClean.exe` é a janela e ignora argumentos de linha de comando. O `installerclean-cli.exe` é um processo de console de verdade, então bloqueia o prompt até terminar e aceita redirecionamento e pipes como qualquer outro. O setup instala os dois. O download portátil traz só a interface gráfica; baixe o `installerclean-cli.exe` sozinho na [página de versões](../../releases/latest) se você quer a linha de comando sem a janela.

<a id="sysadmins"></a>
### Se você gerencia PCs com WSUS ou um ponto de instalação compartilhado

*Se os seus PCs recebem atualizações só pelo Windows Update ou pelos atualizadores dos próprios programas, esta nota não é para você: eles dão a um programa a atualização mais nova, e a mais nova funciona.*

**O que pode acontecer.** O InstallerClean confere os programas do PC quando faz a análise. Um programa instalado ou reinstalado depois disso, se receber então uma atualização antiga que uma mais nova havia substituído, pode falhar ao instalar, porque a cópia que o Windows guardava dessa atualização antiga já se foi. Só os arquivos listados como Substituído estão envolvidos. Isso só foi provocado com programas de teste criados para isso, e ninguém relatou.

**Se é o seu caso.** É, se as instalações novas nos seus PCs recebem as atualizações de um lugar que ainda guarda atualizações mais antigas, já substituídas:

- um ponto de instalação compartilhado com uma pasta Updates (o Office 2007, 2010, 2013 e 2016 podem ser configurados assim);
- o WSUS ou o Configuration Manager, com atualizações substituídas ainda aprovadas;
- um script ou pacote que instala uma lista fixa de atualizações `.msp`;
- um arquivo de atualização antigo aplicado à mão a um programa instalado depois da limpeza.

**O que fazer.** Uma destas:

- primeiro tire as atualizações antigas e substituídas da pasta de instalação, das aprovações do WSUS ou da lista de atualizações, deixando só as atuais, e depois execute o InstallerClean. O WSUS permite recusar as atualizações substituídas, o Configuration Manager as expira depois de um tempo definido, e para o Office 2013 e 2016 a Microsoft lista as atualizações mais recentes;
- ou use Mover e guarde o backup: se uma instalação falhar depois, devolva os arquivos para `C:\Windows\Installer` e rode a instalação de novo;
- ou não use o InstallerClean nesses PCs.

## Acessibilidade

O InstallerClean foi feito para ser totalmente utilizável pelo teclado e com leitor de tela.

- **Operável inteiramente pelo teclado.** Tudo o que o aplicativo faz é alcançável pelo teclado, e as colunas das janelas de detalhes também são ordenadas pelo teclado, então nada aqui precisa de mouse. Os botões da barra de título se comportam como os do Windows e são alcançados com Alt+Espaço ou Alt+F4. O foco do teclado fica sempre visível onde quer que ele caia.
- **Narrador e Acesso por Voz.** Todos os controles têm rótulo, e a palavra visível em um botão é a palavra que o aciona por voz. Quando um Mover ou um Excluir termina, o resultado é lido em voz alta.
- **Feito para ser lido.** O texto atende ao contraste WCAG AA em todo o tema escuro.

Se algo aqui atrapalhar você, [abra uma issue](../../issues). Eu trato qualquer problema de acessibilidade como um bug.

## Política de assinatura de código

O InstallerClean foi aceito pela [SignPath Foundation](https://signpath.org) para assinatura de código gratuita, um programa que assina software de código aberto para que ele deixe de chegar à sua máquina vindo de um editor desconhecido. O certificado em si ainda não foi emitido, então hoje os downloads daqui não têm assinatura e o Windows vai avisar sobre eles.

Assim que ele for emitido, cada versão vai trazer a linha que a SignPath pede: free code signing provided by SignPath.io, certificate by SignPath Foundation. O certificado é da fundação, e não meu, porque um certificado precisa ser emitido para uma pessoa jurídica, e um projeto de uma pessoa só não é uma. Isso não quer dizer que o InstallerClean seja deles, nem que eles participem dele além da assinatura.

**Papéis.** O InstallerClean tem um mantenedor só. Quem faz commits e quem revisa, ou seja, quem pode colocar código no projeto: eu. Quem aprova, ou seja, quem pode autorizar a assinatura de uma versão: eu.

## Privacidade

Na primeira vez que você executa o InstallerClean em um PC, a tela de resultado tem uma caixa "Enviar relatório anônimo", e o relatório é enviado quando você fecha essa tela, a menos que você a desmarque. Em casos raros, uma execução posterior oferece um relatório complementar, para que eu veja se arquivos que a primeira execução teve de deixar de lado puderam ser limpos na segunda. O relatório diz o que a análise encontrou, o que ela deixou de lado e por quê, se você moveu ou excluiu, quanto isso liberou, quanto tempo levou e o que falhou, junto com a versão do aplicativo, o idioma em que você o lê, o idioma configurado no Windows, a sua versão do Windows e um código aleatório criado para o relatório, para que ele seja contado só uma vez se for enviado mais de uma vez. Nenhum nome de arquivo, nenhum nome de pasta, nenhum nome de conta, nada que identifique a sua máquina e nada que possa ligar dois relatórios um ao outro. O pequeno "i" ao lado da caixa lista o que o relatório contém, e "Ver exatamente o que é enviado" mostra o próprio relatório. É a partir dos relatórios que o gráfico no topo desta página é desenhado, para que qualquer pessoa possa ver quanto espaço as pessoas estão realmente recuperando. Eles também me dizem se o aplicativo está funcionando, e o que ele está deixando de lado, em máquinas que não são a minha.

Sem anúncios. As únicas outras conexões são a checagem de versão quando o aplicativo abre (uma requisição ao GitHub que você pode desligar na janela Sobre) e os botões que levam ao GitHub e a uma página onde você pode doar, se estiver se sentindo generoso. A [política de privacidade](PRIVACY.md) completa (em inglês).

## O que ele não faz

- O WinSxS (`C:\Windows\WinSxS`) é uma pasta diferente, com regras diferentes. Para essa, rode `Dism /Online /Cleanup-Image /StartComponentCleanup` em um prompt elevado.
- Sem serviço em segundo plano e sem limpeza automática. O aplicativo roda só quando você o abre. Se um Mover ou Excluir for interrompido, uma tarefa de inicialização devolve os arquivos ao lugar e some.
- Ele não altera seus programas instalados nem o banco de dados do Windows Installer, apenas os consulta. Ele escreve duas coisas no Registro: o cadastro, feito uma única vez, da fonte de eventos que permite que as entradas dele apareçam no log de eventos do Windows, que fica a cargo de quem gravar uma entrada primeiro (a ferramenta de linha de comando, o aplicativo ou a tarefa agendada que devolve os arquivos ao lugar), e um valor que registra que o PC já teve sua primeira execução, para que o primeiro relatório anônimo só seja oferecido uma vez.
- Ele faz dois tipos de conexão por conta própria: uma consulta rápida à página de versões do GitHub em busca de uma versão mais recente quando você o executa (dá para desligar em Sobre), e um relatório anônimo da primeira execução de um PC e, em casos raros, um relatório complementar (números sobre a execução, nada que nomeie você ou os seus arquivos), a menos que você desmarque a caixa dele. Todo o resto só acontece quando você manda: links para a documentação no GitHub e para uma página de doação, que abrem no seu navegador se você clicar.
- Sem barras de ferramentas, sem software empacotado, sem adware.

## Alternativas

Se você já procurou por essa pasta antes, a ferramenta que você provavelmente encontrou é o [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Ele fez esse trabalho primeiro, fez por uma década antes de o InstallerClean existir, continua firme, e o InstallerClean não existiria sem ele.

Eu fiz o InstallerClean porque o PatchCleaner tem código fechado, não recebe atualização desde março de 2016 e, por padrão, deixa os arquivos da Adobe de fora. Esse filtro existe por um bom motivo, e a HomeDev disse isso com todas as letras nas notas de versão da época:

> *"Existe um problema conhecido em versões anteriores em que o PatchCleaner identifica por engano os patches do Adobe Acrobat Reader como não sendo necessários. A Adobe faz algo proprietário na atualização automática dos seus produtos, de modo que, se o PatchCleaner remover os patches 'órfãos' do diretório do instalador, as atualizações automáticas do Adobe Reader deixam de ser instaladas com sucesso."*
>
> [Notas de versão do PatchCleaner, versão 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (traduzido do inglês)

O filtro que entrou junto procura a palavra "Acrobat" nos metadados de um arquivo e na assinatura dele. Nas máquinas em que o Acrobat é o maior responsável, isso pode ser a maior parte do espaço:

> *"Baixei o PatchCleaner para excluir os arquivos .msp órfãos, mas aparentemente isso só liberaria 250 MB de espaço. 29 GB dos arquivos estão 'excluídos por filtros', então o PatchCleaner não parece ajudar."*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (traduzido do inglês)

A diferença entre as duas ferramentas aqui é o que cada uma pergunta ao Windows, e não uma divergência de opinião sobre a Adobe. A lista que o Windows mantém dos patches *aplicados* a um produto deixa de fora aqueles que um patch mais novo substituiu, então uma ferramenta que lê essa lista encontra o arquivo de um patch substituído como um arquivo que ninguém reivindica, igual a qualquer outro. Quem pega os da Adobe pelo nome é o filtro. O InstallerClean, em vez disso, pergunta ao Windows o estado do patch, então um patch substituído chega rotulado como tal, e o que acontece com ele é decidido pelo que o Windows registra sobre ele, e não pelo que o nome dele diz. Veja como os dois se comparam:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Última atualização | 2026 (ativo) | 3 de março de 2016 |
| Código-fonte | Código aberto (Apache 2.0) | Código fechado |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | API do Windows Installer em `msi.dll` (no próprio processo) | COM do Windows Installer (fora do processo, via VBScript) |
| Patches substituídos | Identificados pelos registros de patch do Windows | Não são distinguidos dos arquivos sem dono |
| Arquivos da Adobe | Patches substituídos detectados e rotulados | Deixados de fora por um filtro de nome, ligado por padrão |

> **Uma observação sobre o `Win32_Product`:** A abordagem comum, mas problemática, para listar produtos instalados é o `Win32_Product` (WMI), que [dispara operações de reparo do MSI](https://gregramsey.net/2012/02/20/win32_product-is-evil/) em cada produto durante a enumeração. Tanto o InstallerClean quanto o PatchCleaner evitam isso. O InstallerClean chama a API do Windows Installer em `msi.dll`; o PatchCleaner roda um script auxiliar que usa o objeto COM do Windows Installer. Esse script se chama `WMIProducts.vbs`, o que faz parecer outra coisa, mas o arquivo é o próprio script de exemplo da Microsoft com uma edição, e ele pergunta ao Windows Installer, não ao WMI. O nome é a única coisa enganosa nele.

<a id="recovery"></a>
## Se algum dia faltar um arquivo em `C:\Windows\Installer`

Se você está mesmo com um arquivo faltando nessa pasta, o programa a que ele pertencia continua rodando normalmente. Mas, quando você for atualizar ou desinstalar esse programa, a operação provavelmente vai falhar. O Windows procura o arquivo, não encontra, e a etapa para ali.

O InstallerClean só inclui um arquivo na lista dos que podem ser excluídos com segurança quando o arquivo não é necessário, mas ele sabe quando um arquivo está faltando, então sinaliza cada um que encontra com um triângulo de aviso e um link apontando para cá. Veja o que fazer para tentar reparar o programa:

- Descubra o número da versão do programa instalado (Configurações, Aplicativos, Aplicativos instalados)
- Baixe o instalador **daquela versão** no site do fabricante. Um mais novo não funciona, e desinstalar antes também não: os dois precisam remover o que está instalado antes de poder seguir, e remover é justamente a etapa que precisa do arquivo que falta.
- Execute esse instalador
- Isso deve restaurar o arquivo e deixar as suas configurações intactas. Clique em **Reanalisar** no InstallerClean e o aviso terá sumido, se o reparo tiver funcionado.

A Microsoft não garante que isso vá funcionar, no entanto. O que vem a seguir é o relato mais completo dela própria:

<details>
<summary>A posição mais completa da Microsoft</summary>

*As citações da Microsoft a seguir estão no original em inglês.*

Orientação completa: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Pode não aparecer de imediato:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*Os arquivos são únicos por máquina, então você não pode copiar um de outro PC:*
> "Missing files cannot be copied between computers because the files are unique."

*Se você tem um backup feito antes de o arquivo sumir, a Microsoft lista quatro caminhos, nesta ordem:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*E a pegadinha que vale para os quatro. Isto é sobre um backup do sistema, não sobre uma pasta para onde você mesmo moveu arquivos: esses você pode copiar de volta direto, confirmando o prompt de administrador que o Windows mostra quando você copia para dentro da pasta.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*A recuperação recomendada, e os limites dela, sem rodeios:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Se algum dia o InstallerClean for o motivo de um arquivo estar faltando, eu quero saber. [Abra uma issue](../../issues) e eu conserto.

## Requisitos

- Windows 10 (versão 1607 / build 14393 ou posterior) ou Windows 11
- .NET Framework 4.8, que o Windows 10 inclui desde a versão 1903 e o Windows 11 sempre tem. Em um Windows 10 anterior que não o tenha, o setup e o aplicativo avisam e apontam para o download da Microsoft.
- Windows de 64 bits. O setup não instala em 32 bits e avisa você.
- Direitos de administrador, para o setup e para o aplicativo (só um administrador pode alterar o `C:\Windows\Installer`)

Veja [Download](#download) para as opções de setup, portable e CLI.

## Compilar a partir do código-fonte

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Rodar os testes:

```
dotnet test src/InstallerClean.Tests/
```

## Contribuir

Encontrou um bug ou tem uma sugestão? [Abra uma issue](../../issues) ou comece uma [discussão](../../discussions). Pull requests são bem-vindas. Por favor, rode `dotnet test` antes de enviar.

O aplicativo, o instalador, a linha de comando e este README vêm em 17 idiomas, e há também um README em árabe. No aplicativo, no instalador e na linha de comando, o japonês e o holandês foram enviados completos por coolvitto e RijckAlex, e o italiano é a minha própria tradução automática corrigida e aprovada por bovirus, os três falantes nativos; o resto são traduções automáticas minhas. Todos os READMEs são meus, em todos os idiomas. Me esforcei muito neles, mas não vão ser perfeitos, e decidi publicá-los como estão em vez de segurá-los até que um falante nativo pudesse revisar cada um. Se você fala inglês e um destes idiomas e nota qualquer coisa que dê para melhorar, eu vou adorar saber, seja em uma [issue](../../issues/new?template=translation_review.md), um pull request ou uma [discussão](../../discussions).

## Apoie o projeto

Se o InstallerClean liberar algum espaço e você estiver se sentindo generoso, eu agradeceria muito uma [pequena doação](https://nofaff.netlify.app/support). Tem um botão ❤️ no aplicativo que leva para o mesmo lugar. Qualquer valor será recebido com gratidão. Muito obrigado a todo mundo que já doou. Foi uma quantidade enorme de trabalho e fico feliz que tenha valido a pena.

## Histórico de estrelas

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Gráfico de linhas das estrelas do InstallerClean no GitHub ao longo do tempo" src="docs/star-history-light.svg" width="800" />
</picture>

## Licença

[Apache 2.0](LICENSE)

O InstallerClean inclui fontes, ícones e código de outros projetos, cada um sob a sua própria licença, todos listados em [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Todo download traz o texto desse arquivo: o aplicativo o mostra na janela "Sobre", e `installerclean-cli --notices` o imprime.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Aproveite!
