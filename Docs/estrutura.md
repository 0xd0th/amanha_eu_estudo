# estrutura do jogo

os arquivos próprios do jogo ficam em `Assets/_game`. use nomes em minúsculas e snake_case para pastas e assets, sem espaços ou acentos. objetos e elementos da hierarquia usam PascalCase. scripts e identificadores c# seguem as convenções abaixo. mantenha os nomes especiais exigidos pelo unity e os arquivos de pacotes externos.

## importação da arte existente

- `font` → `art/fonts`
- `hud` → `art/ui/hud`
- `menus` → `art/ui/menus`
- `personagens` → `art/characters`
- `screens/abertura` → `art/screens/opening`
- `screens/casa` → `art/screens/home`
- `screens/facul` → `art/screens/college`
- `screens/academia` → `art/screens/gym`

preserve as subpastas dos assets e normalize os nomes na importação. mova assets já importados pela janela project do unity para preservar as referências. não importe os arquivos de ícones de pasta do macos.

## cenas planejadas

- `00_opening.unity`: splash e menu principal
- `01_intro.unity`: introdução
- `02_home.unity`: casa
- `03_college.unity`: faculdade
- `04_gym.unity`: academia

as cenas acima são planejadas; ainda não foram criadas. a sequência narrativa depende do gdd e do storyboard.

## cenas existentes

todas ficam em `Assets/_game/scenes`:

- `00_opening`: splash, vídeo de introdução e menu principal
- `choice_prototype`: escolhas pelo telefone
- `minigame_aula`, `minigame_procrastinacao`, `minigame_academia`, `minigame_quiz`: minigames
- `chefe`, `jogatina`: boss e fase de turnos
- `b02_debug_scene`, `b08_hud_test_scene`: cenas de teste do núcleo de regras e do hud (geradas pelos menus de editor)

as cenas próprias do jogo seguem snake_case. ao renomear uma cena, preserve seu `.meta` e atualize as rotas, a Scene List, os geradores e os nomes usados em eventos serializados. scripts/classes e objetos da hierarquia mantêm PascalCase.

## responsabilidades

pastas de código em `Assets/_game/scripts`:

- `core`: regras, estado do jogo, dias e status (`AmanhaEuEstudo.Core`, sem dependência de ui)
- `hud`: barras, calendário, retrato e pilha de débito (`AmanhaEuEstudo.UI`)
- `debug_tools`: hud de depuração (`AmanhaEuEstudo.DebugTools`)
- `editor_tools`: menus `Tools > Amanhã eu estudo` e drawers do inspector (`AmanhaEuEstudo.EditorTools`)
- `ui`: abertura, menu, pausa, configurações e transições
- `choices`: escolhas pelo telefone
- `minigames`: minigames e seus componentes
- `boss`: boss, turnos e gerenciador de tempo
- `flow`: lógica pura do fluxo, save e hub (`AmanhaEuEstudo.Flow`, depende só do `core`)
- `gameplay`: fluxo da partida, telas sobrepostas, hub e adaptadores das cenas existentes (`AmanhaEuEstudo.Gameplay`, em `Assembly-CSharp`)
- `dialogue`: reservada, ainda vazia
- `editor`: ferramentas de editor dos menus e das escolhas pelo telefone

outras pastas de `Assets/_game`:

- `tests/edit_mode`: testes do núcleo de regras e do hud
- `prefabs`: elementos reutilizáveis (`ui`, `minigames`)
- `data/game_rules`: `GameConfig`, `HudConfig` e `choices/` (escolhas com `ChoiceData`)
- `data/choices`: situações das escolhas pelo telefone (`ChoiceDefinition`)
- `animations`: animações de interface e personagens
- `audio`: músicas e efeitos
- `art/minigames`, `art/screens/boss`: arte dos minigames e do boss

regra importante: uma pasta com `.asmdef` agrupa todos os scripts dentro dela num assembly próprio. coloque um `.asmdef` somente em pasta dedicada, nunca em pasta que misture scripts de outras áreas.

## caminhos fixos no código

os menus de editor gravam assets por caminho e nome. se mover ou renomear algo, atualize as constantes:

- `editor_tools/B02Menu.cs`: dados, `choices`, cena `b02_debug_scene`
- `editor_tools/B08Menu.cs`: `art/ui/hud/placeholder`, `HudConfig`, `GameConfig`, `prefabs/ui` e cena `b08_hud_test_scene`
- `editor_tools/B12Menu.cs`: `data/game_rules/choices`
- `editor/ChoiceSceneBuilder.cs`: cena `choice_prototype`, `prefabs/ui/choice_card` e `data/choices`

## fluxo da partida

- `prefabs/Resources/game_root.prefab` persiste entre cenas (`GameManager`, fluxo, carregamento com fade e telas sobrepostas). nas cenas novas ele nasce pelo `GameRootEnsurer`; nas já existentes, pelo `GameRootBootstrap`. cenas com `GameManager` próprio (B02 e B08) são ignoradas.
- só o botão INICIAR (`GameFlowController.StartNewGame`) começa uma partida; CONTINUAR carrega o save. abrir a `02_home` direto no editor inicia uma partida de desenvolvimento.
- save: um slot em `Application.persistentDataPath/save_slot_1.json`, gravado só quando o jogador responde SIM, com o estado do início do período. burnout apaga.
- textos, tempos e layout do hub ficam em `data/flow/`; perfis do telefone em `data/phone/home_*`.
- a tela inicial dos quadros 07 e 08 é sobreposta em tempo de execução ao `MainMenuPanel`; a cena `00_opening` não é editada. ao fim da cutscene o fluxo vai para a `02_home`; `01_init_screen` ficou fora do fluxo.

menus, nesta ordem (`Tools > Amanhã eu estudo`): `Importar sprites do storyboard`, `Fase 1 > 1 - Criar dados do fluxo`, `Fase 1 > 2 - Criar GameRoot e telas`, `Fase 1 > 3 - Ajustar HUD (storyboard)`, `Criar cena 02_home`, `Registrar cenas na Scene List`.

## minigames

- `data/minigames/MinigameCatalog` define qual escolha abre qual cena (com rodízio por dia: manhã alterna aula e quiz) e se a manhã descansada começa direto. há um `MinigameInfo` por minigame (instrução, hud, skin, regra do vermelho), além de `GymConfig` e `DoomscrollConfig`.
- contrato único: o minigame termina com nota de 0 a 1. o `MinigameBridge`, criado em tempo de execução quando a cena carrega, assina o evento (`MinigameBase.OnMinigameCompleted` ou `QuizManager.OnQuizCompleted`), aplica a escolha no core e mostra o resultado. as cenas dos minigames não são editadas.
- `memes` abre `minigame_doomscroll` (quadros 53 a 56). `minigame_procrastinacao` continua no projeto, fora do fluxo; para voltar a usá-la é preciso trocar a rota no catálogo e fazer o script dela emitir a nota.
- pendências para os donos dos minigames: aula e academia ignoram `Dificuldade`; o quiz não recebe dificuldade; aula e academia usam o input legado e contam espaço mesmo pausadas.

menus da fase 2, depois dos da fase 1: `Importar sprites do storyboard`, `Fase 2 > 1 - Criar dados e telas dos minigames`, `Fase 2 > 2 - Criar cena minigame_doomscroll`, `Registrar cenas na Scene List`.

## convenções de nomes

- pastas e assets (imagens, fontes, áudio, cenas e prefabs): `snake_case`, como `splash_screen.png` e `00_opening.unity`.
- objetos da cena e elementos da interface na hierarquia: `PascalCase`, como `OpeningController`, `SplashPanel`, `MainMenuPanel` e `NewGameButton`. o nome do objeto é independente do nome do arquivo de asset.
- scripts e classes c#: `PascalCase`, como `OpeningController.cs` e `OpeningController`. mantenha o nome do arquivo igual ao da classe principal, especialmente para componentes do unity.
- métodos e propriedades c#: `PascalCase`, como `StartGame()` e `SplashDuration`.
- campos privados, variáveis locais e parâmetros: `camelCase`, como `splashDuration`.
- exemplos de scripts planejados: `OpeningController.cs`, `MainMenuController.cs`, `SettingsPanel.cs`, `ScreenTransition.cs` e `IntroController.cs`.

as pastas dos scripts continuam em minúsculas, por exemplo: `Assets/_game/scripts/ui/OpeningController.cs`.

os arquivos do template original foram preservados. os assets visuais de `organizar` foram distribuídos em `Assets/_game/art`, com nomes em minúsculas e snake_case. o registro dessa importação está em `Docs/organizacao_assets.json`.

o guia das escolhas pelo telefone está em `Docs/choices_readme.md`. a documentação das tarefas B02, B08 e B12 está na mesma pasta.

## hierarquia planejada da abertura

```text
00_opening.unity
├── MainCamera
├── EventSystem
├── OpeningController
└── Canvas
    ├── SplashPanel
    │   └── SplashImage
    ├── MainMenuPanel
    │   ├── Background
    │   ├── TitleText
    │   └── Buttons
    │       ├── NewGameButton
    │       └── SettingsButton
    └── SettingsPanel
        ├── TitleText
        └── BackButton
```

o arquivo da cena continua como `00_opening.unity`. o objeto `OpeningController` recebe o script `OpeningController.cs`. um arquivo de prefab pode se chamar `new_game_button.prefab`, enquanto seu objeto na hierarquia se chama `NewGameButton`.

## primeira cutscene — novo jogo

Na cena `Assets/_game/scenes/00_opening.unity`, o botão `NewGameButton` chama `NewGameCutsceneController.BeginNewGame()`. O componente está no objeto `OpeningController`, junto do controlador da abertura, mas mantém uma sequência independente.

Fluxo: título “14 DIAS ANTES...” por 2,5 segundos → despertador por 1,2 segundo → três falas amarelas com digitação → tela preta e evento de conclusão (`On Completed`). Clique ou Enter revela a fala; a próxima confirmação avança. A sequência usa tempo independente de `Time.timeScale`.

No Inspector do componente é possível mudar a fonte, cor, título, falas, duração do título/despertador, velocidade de digitação e as artes. A apresentação é construída ao clicar em Novo Jogo, sob `NewGamePresentation`; altere as configurações fora do Play Mode para persistir. Os assets originais e o menu anterior são preservados.

O telefone e a primeira manhã serão implementados em outra cena. O controlador não cria essa interface. Ao terminar, emite `On Completed` uma única vez; na cena `00_opening`, esse evento chama `LoadNextScene("01_init_screen")`. A cena seguinte é carregada em modo Single, substituindo a abertura. Ambas estão habilitadas na lista de build.
