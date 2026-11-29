# Auditoria do projeto "amanhã eu estudo" — 29/11/2026

Auditoria **somente leitura** (nenhum arquivo do projeto foi alterado; este é o único arquivo criado). Referência: `04_Estado-do-projeto.md` (última atualização 22/11/2026, lido em `~/Downloads`). Branch auditada: `refactor/padronizar-estrutura` @ `f7bf592`. Quando o Estado e o código divergem, o código vence.

Legenda dos níveis de confiança:
- **[V] VERIFICADO NO CÓDIGO**: li o arquivo/saída e confirmei.
- **[I] INFERIDO**: provável, sem prova direta (a base vem junto).
- **[E] PRECISA VALIDAR NO EDITOR**: só dá para saber rodando a Unity.

Limites desta auditoria: não abri a Unity, não rodei testes e não fiz `fetch` (usei o estado dos remotos do último fetch, de hoje, antes da auditoria). `gh pr list` funciona (conta `Jose3Pastor`).

---

## 1. Resumo executivo

- **Desde 22/11 só a `refactor/padronizar-estrutura` andou**: 4 commits novos, todos da Said (cutscene "14 dias antes…", `01_init_screen`, telefone com disponibilidade por contexto, ícones, painéis arredondados). Ela está **9 commits à frente da `main`, 0 atrás, sem PR** (`gh pr list` vazio). Nenhuma outra branch tem commit que a `main` não tenha.
- **Pronto de fato e coerente com o código**: Core B02+B12, HUD B08 e os 70 testes Edit Mode (contagem estática 44+26 bate). Nada do Core mudou desde 22/11.
- **Novo e funcional por leitura**: Novo Jogo → cutscene → `LoadNextScene("01_init_screen")` → tela do telefone com apps liberados por perfil (`first_morning`/`all_apps_preview`). Tudo isso ainda **sem ligação ao Core** (o próprio `Docs/phone_home.md` diz isso).
- **Integração Core ↔ resto continua em zero**: ninguém além do HUD e do `DebugHud` assina um evento do `GameManager`; `ApplyChoice` só é chamado pelo `DebugHud`; o `GameManager` não está em nenhuma cena jogável e não persiste entre cenas.
- **Divergência importante do Estado**: Aula e Academia **disparam** `OnMinigameCompleted` (`MinigameAula.cs:95`, `MinigameAcademia.cs:96`); o Estado diz que não. O evento só não tem ninguém escutando.
- **Maior risco para a Sprint 3**: o jogo não tem um caminho jogável de ponta a ponta. A Scene List tem só 2 cenas (`00_opening`, `01_init_screen`); os minigames e o boss só abrem direto no Editor, e `LoadScene` por nome para qualquer um deles falha.
- **Input**: `activeInputHandler: 2` (Both), não 1. `PauseManager`, `MinigameAula` e `MinigameAcademia` usam `Input.GetKeyDown` (legado). Funciona hoje, mas quebra se alguém trocar para "Input System only".
- **Pendências do Estado**: `"Amanha eu estudo"` (Procrastinação), `DebtPileView.cs:7`, `B12 doc:102`, `templateDefaultScene` e os dois `.md` não commitados **continuam abertos**; a `SampleScene` na Scene List **já foi resolvida** (commit `aff0c04`).

---

## 2. Divergências Estado × código

| # | Item do Estado | O que o código mostra | Evidência |
|---|---|---|---|
| 1 | "`refactor/padronizar-estrutura` (5 commits à frente da `main`)" | **9** commits à frente, 0 atrás. Os 4 novos são da Said | `git rev-list --left-right --count main...refactor/padronizar-estrutura` → `0 9`; `aff0c04`, `b9a2c1e`, `252d58c`, `f7bf592` |
| 2 | "Abertura: botões só ativam/desativam painéis; nenhum carrega cena" | Novo Jogo chama `NewGameCutsceneController.BeginNewGame()`; ao fim da cutscene `LoadNextScene("01_init_screen")` carrega a cena em modo Single | `00_opening.unity:773-774`, `:2979-2987`; `NewGameCutsceneController.cs:44`, `:132-141` |
| 3 | "Minigames Aula e Academia: **nenhum dispara** `OnMinigameCompleted`" (§1 e §4) | **Disparam**, com `?.Invoke(resultado)` em `FinalizarMinigame`. Sem assinante, o efeito é nulo | `MinigameAula.cs:95`; `MinigameAcademia.cs:96`; `grep` mostra só declaração (`MinigameBase.cs:19`) e esses 2 `Invoke` |
| 4 | "Scene List ainda aponta para `SampleScene` (inexistente)" | **Já corrigido**: lista = `00_opening` (índice 0) + `01_init_screen`. Mas só essas 2 | `ProjectSettings/EditorBuildSettings.asset:9,12` |
| 5 | "`skipOpening: 1` ligado" | Continua `1` em `00_opening`, e a cena nova `01_init_screen` carrega uma cópia do componente com `0` | `00_opening.unity:2948`; `01_init_screen.unity:2733` |
| 6 | "Cenas: 10" | **11** (`01_init_screen` é nova) | `find Assets/_game -name '*.unity'` (sem contar `Assets/Settings/Scenes/URP2DSceneTemplate`) |
| 7 | "Cenas planejadas não criadas: `01_intro`, `02_home`, `03_college`, `04_gym`" | Continuam não existindo, mas surgiu `01_init_screen`, que **não está no plano** de `Docs/estrutura.md:21-24` (lá `01_` é `01_intro`) | `Docs/estrutura.md:21-24`; lista de cenas |
| 8 | "Telefone (`choices/`)… autoria a confirmar" | Autoria: Said Gomes (`95a7982`, 16/11). Há agora um **segundo telefone**, `PhoneHomeController` (tela inicial com apps), também da Said, sem relação de código com `ChoiceController` | `git log --follow` em `ChoiceController.cs`; `scripts/ui/PhoneHome*.cs` |
| 9 | "`stash@{0}` antigo (unity-autogen…)" | Agora é o **`stash@{1}`**; o `stash@{0}` novo é "skipOpening local" (criado em 26/11) | `git stash list` |
| 10 | §4: "`scripts/ui/` (PauseManager, OpeningController)" | Também: `NewGameCutsceneController`, `OpeningDevelopmentOptions`, `PhoneHomeController`, `PhoneAppTile`, `PhoneAvailabilityProfile` (7 arquivos, todos **sem namespace**, em `Assembly-CSharp`) | `wc -l scripts/ui/*.cs`; `grep namespace` vazio nessa pasta |
| 11 | §4: `scripts/editor` | 3 builders (`PhoneHomeBuilder`, `ChoiceSceneBuilder`, `MenuPlaceholderBuilder`), sem asmdef, caem em `Assembly-CSharp-Editor` | `ls scripts/editor` |
| 12 | "`ProjectSettings/` sem mudança em relação à `main`" | Mudou `EditorBuildSettings.asset` (esperado: cenas na lista) | `git diff --stat main...HEAD` |
| 13 | Premissa do projeto: "Input System novo" | `activeInputHandler: 2` (Both). Input legado em 3 scripts | `ProjectSettings.asset:693`; `PauseManager.cs:41`, `MinigameAula.cs:60`, `MinigameAcademia.cs:61` |
| 14 | "Minigame Quiz… autoria a confirmar" | Primeiro commit do arquivo: `de360b0` (08/11, "Sprint 2 - Evandro"), conta `0xd0th`. **Autoria a confirmar** (conta `0xd0th` é a dona do repo) | `git log --follow` em `MinigameQuiz.cs` |
| 15 | `.vscode/settings.json` | Commit `aff0c04` gravou `dotnet.defaultSolution` apontando para `amanha_eu_estudo-2026-11-24-21-53-10.slnx` (não existe); seu working tree tem o valor correto (`amanha_eu_estudo.slnx`) | `git diff .vscode/settings.json` |

Confirmadas (Estado = código), sem divergência:
- Core: campos, ordem do `ApplyChoice`, eventos, `[DefaultExecutionOrder(-100)]`, `IsMaxDifficultyForced`, 10 `Choice_*`, `GameConfig` (60/0/100/14, desgaste −5 × 3).
- Procrastinação não herda `MinigameBase` e a string `"Amanha eu estudo"` está em `MinigameProcrastinacao.unity:3360`.
- `DebtPileView.cs:7` desatualizado; `Docs/B12-Debito-e-Exaustao.md:102` com caminho antigo; `templateDefaultScene: Assets/Scenes/SampleScene.unity` em `ProjectSettings.asset:264`.
- `GerenciadorDeTempo` é esqueleto vazio (`GerenciadorDeTempo.cs`, 16 linhas, `Start`/`Update` vazios).
- `Docs/RESUMO-integracao-e-padronizacao.md` e `Docs/RELATORIO-estado-do-projeto.md` continuam **untracked**.

---

## 3. Resultado por etapa

### Etapa 0 — Linha do tempo desde 22/11

- **[V]** Branch atual `refactor/padronizar-estrutura` = `origin/refactor/padronizar-estrutura` = `f7bf592`. Remoto: `github.com/0xd0th/amanha_eu_estudo`.
- **[V]** `git status --short`: `.vscode/settings.json` modificado; `Docs/RELATORIO-estado-do-projeto.md` e `Docs/RESUMO-integracao-e-padronizacao.md` untracked.
- **[V]** `git stash list`: `stash@{0}` "skipOpening local" (26/11) e `stash@{1}` "unity-autogen antes de integracao-minigames" (`feature/B08-hud-status`).
- **[V]** Commits desde 19/11, `--all`:

| Hash | Autor | Data | Resumo |
|---|---|---|---|
| `f7bf592` | said-gomes | 29/11 | arredonda painéis e botões do telefone (`rounded_panel.png`, 9-slice, `PhoneHomeBuilder`) |
| `252d58c` | said-gomes | 29/11 | ícones dos apps e indicadores (`app_*`, `opt_*`, `status_*`) |
| `b9a2c1e` | said-gomes | 29/11 | tela inicial do telefone + disponibilidade por contexto + `Docs/phone_home.md` |
| `aff0c04` | Said Gomes | 25/11 | cutscene "novo jogo" + `01_init_screen` + Scene List |
| `d570b01`…`b01c2ac` | JosePastor | 20/11 | 5 fases do refactor (já no Estado) |

- **[V]** `main` = `origin/main` = `ac4fc71` (merge de 19/11). **Nada entrou na `main` desde 22/11.** A refactor está 9 à frente: 5 do José + 4 da Said (por autor: JosePastor 5, Said Gomes 1, said-gomes 3). O diff `main...HEAD` toca 260 arquivos (+10.899/−211), dos quais 96 em `scripts/` (+4.463).
- **[V]** Branches de outros integrantes: **nenhuma branch nova** e nenhuma com commit fora da `main`. Contagem `branch-only` = 0 para BossAlfa2, Minigame-aula, Minigame-procrastinacao, Minigames-juntos, B02, B08, B12, acessibilidade-e-menus, integracao-minigames, main-menu, options (todas já mergeadas). Único remoto à frente da `main`: `gerenciar-minigames` (5 commits = fases 1-5 do refactor, já contidos na refactor).
- **[V]** `gh pr list --state all --limit 20`: **nenhum PR** (lista vazia).
- **[I]** O trabalho da Said (cutscene/telefone) foi commitado direto em cima da branch de refactor, o que mistura "padronizar estrutura" com "feature" num PR só (ver riscos).

### Etapa 1 — Estrutura e higiene

- **[V]** Em `Assets/` só existem `_game`, `Settings`, `TextMesh Pro`, `UI Toolkit`, `Welcome` (+ `.meta`). **Não existem** `Assets/_Project`, `Assets/Scripts` nem `.meta` soltos deles; `git ls-files` também não tem nada nesses caminhos.
- **[V]** `.meta`: nenhum arquivo/pasta de `Assets/` sem `.meta`, nenhum `.meta` órfão, nenhum GUID duplicado.
- **[V]** `.gitignore`: ignora `Library`, `Temp`, `Logs`, `UserSettings`, `Obj`, `Build(s)`, `*.csproj`, `*.sln`, `*.slnx`, `.DS_Store`. Nada de lixo versionado (`git ls-files` sem csproj/sln/Library; 0 `.DS_Store`). `.vscode/` é versionado (intencional).
- **[V]** Unity `6000.6.0f1`. Pacotes relevantes: `inputsystem 1.20.0`, `urp 17.6.0`, `ugui 2.6.0`, `test-framework 1.8.0`, `2d.*`, `timeline 6.6.0`.
- **[V]** `activeInputHandler: 2` (Both) em `ProjectSettings.asset:693`. **Não é Input System puro.** Input legado em `PauseManager.cs:41`, `MinigameAula.cs:60`, `MinigameAcademia.cs:61`; Input System novo em `PlayerProcrastinacao.cs:2,14-20`.
- **[V]** EventSystem: todas as cenas de jogo que têm EventSystem usam `InputSystemUIInputModule` (`00_opening`, `01_init_screen`, `jogatina`, `Chefe`, `MinigameAula/Academia/Procrastinacao/Quiz`). `B02_DebugScene`, `B08_HudTestScene` e `choice_prototype` criam o EventSystem por código (`DebugHud.cs:138-148`, `ChoiceSceneInput.cs:11-18`), também com `InputSystemUIInputModule`, e removem o `StandaloneInputModule`. Nenhum `StandaloneInputModule` serializado em cena/prefab.
- **[V]** Scene List (`EditorBuildSettings.asset`): `[0] 00_opening`, `[1] 01_init_screen`. `SampleScene` **não** está mais lá. **As outras 9 cenas estão fora da lista**: `MinigameAula/Academia/Procrastinacao/Quiz`, `Chefe`, `jogatina`, `choice_prototype`, `B02_DebugScene`, `B08_HudTestScene`.
- **[V]** Cenas em `Assets/_game/scenes` (11): `00_opening`, `01_init_screen`, `B02_DebugScene`, `B08_HudTestScene`, `Chefe`, `choice_prototype`, `jogatina`, `MinigameAcademia`, `MinigameAula`, `MinigameProcrastinacao`, `MinigameQuiz`.
- **[V]** Carregamento de cena por nome:
  - `NewGameCutsceneController.cs:141` → `"01_init_screen"` (existe e está na lista ✓; o método ainda checa `Application.CanStreamedLevelBeLoaded`, `:135`).
  - `PauseManager.cs:103` → `LoadScene(nomeCenaMenu)`; único chamador serializado: `MinigameProcrastinacao.unity:3353-3360` com `"Amanha eu estudo"` → **cena inexistente** (a correta é `00_opening`, que está na lista). Nenhuma outra string de cena em `.unity`/`.prefab`.
- **[V]** Namespaces: nenhum `namespace …Debug` nem `…Editor`. Namespaces existentes: `AmanhaEuEstudo.Core` (8 arquivos), `.UI` (11, em `scripts/hud`), `.DebugTools` (1), `.EditorTools` (4), `.Tests` (2).
- **[V]** `.asmdef` (5 do projeto + `Unity.2D.Welcome`):

| asmdef | pasta | referências | notas |
|---|---|---|---|
| `AmanhaEuEstudo.Core` | `scripts/core` | **nenhuma** | `autoReferenced: true` |
| `AmanhaEuEstudo.UI` | `scripts/hud` | Core, UnityEngine.UI, Unity.TextMeshPro | |
| `AmanhaEuEstudo.DebugTools` | `scripts/debug_tools` | Core, UI, UnityEngine.UI, Unity.InputSystem | |
| `AmanhaEuEstudo.EditorTools` | `scripts/editor_tools` | Core, DebugTools, UI, UnityEngine.UI, Unity.TextMeshPro | só Editor |
| `AmanhaEuEstudo.Tests.EditMode` | `tests/edit_mode` | Core, UI, TestRunner (+nunit) | só Editor, `UNITY_INCLUDE_TESTS` |

- **[V]** Core não importa UGUI, Input System, TMP nem UnityEditor (`grep using` vazio em `scripts/core`) e não referencia nada. Scripts em `Assembly-CSharp` (`boss`, `choices`, `minigames`, `ui`) **não têm nenhum `using AmanhaEuEstudo.*`**: nem enxergam o Core hoje nem o Core os enxerga. Sem dependência circular possível.
- **[V]** Caminhos antigos: só `Docs/B12-Debito-e-Exaustao.md:102` (`Assets/Scripts/Minigame*.cs`) em arquivos versionados; os dois `.md` untracked citam `_Project`/`Scripts` apenas como histórico. Nenhum no código ou nos menus de Editor (constantes de `B02/B08/B12Menu` apontam para `Assets/_game/...`).
- **[V]** Pendências conhecidas:

| Pendência | Situação | Evidência |
|---|---|---|
| `"Amanha eu estudo"` na Procrastinação | **aberta** | `MinigameProcrastinacao.unity:3360` |
| comentário em `DebtPileView.cs:7` | **aberta** ("The debt rules do not exist yet") | `DebtPileView.cs:7` |
| caminho antigo `B12 doc:102` | **aberta** | `Docs/B12-Debito-e-Exaustao.md:102` |
| `templateDefaultScene` | **aberta** | `ProjectSettings.asset:264` |
| dois `.md` do José | **untracked** | `git status` |
| `SampleScene` na Scene List | **resolvida** | `EditorBuildSettings.asset` |

### Etapa 2 — Core (B02 + B12)

- **[V]** `GameState` (`GameState.cs`): `day`, `period`, `stats[3]`, `exhaustedToday/Tomorrow`, `phase`, `burnoutStat`, `studyDebt`; `Reset` aloca array novo.
- **[V]** `GameRules.ApplyChoice(choice, performanceMultiplier = 1f)` (`GameRules.cs:51-81`): ordem = deltas normais (ganhos × multiplicador × fator; custos integrais) → nota baixa (`lowScoreThreshold`, sem multiplicador) → débito → exaustão → `AdvancePeriod`. `ChangeStat` devolve `true` no Burnout e o `ApplyChoice` retorna na hora (`:63`, `:71`), cortando o resto.
- **[V]** `BeginNewGame` (`GameRules.cs:105-118`) = [`OnGameRestarted`] → `OnStatChanged` (old==new) por barra → `OnStudyDebtChanged(0,0)` → `OnDayStarted(1)` → `OnPeriodChanged(Morning)`. `StartGame()` e `Restart()` passam por ele.
- **[V]** `GameManager` (`GameManager.cs`): `[DefaultExecutionOrder(-100)]` (`:9`), `Instance` no `Awake`, `rules.StartGame()` no `Start` (`:59-62`), `IsMaxDifficultyForced`, `RestartGame`. **Sem `DontDestroyOnLoad`** (único `DontDestroyOnLoad` do projeto é o do `PlayerStatus`, `PlayerStatus.cs:17`).
- **[V]** Dia final: `EndDay` mantém `day` em 14, seta `FinalDayReached` e dispara `OnFinalDayReached` (`GameRules.cs:154-159`); Burnout vence o dia final porque `ChangeStat` retorna antes (`:147`).
- **[V]** Assinantes dos 8 eventos do `GameManager`:
  - `HudView.cs:38-42` (`OnStatChanged`, `OnStudyDebtChanged`, `OnDayStarted`, `OnPeriodChanged`, `OnGameRestarted`);
  - `DebugHud.cs:44-50` (os 7 principais);
  - testes (nos `GameRules`).
  - **Ninguém assina** `OnDayEnded`, `OnBurnout` ou `OnFinalDayReached` fora de `DebugHud`/testes. **Nenhum minigame, boss, telefone ou pausa se inscreve em nada** → integração = zero.
- **[V]** `GameManager` aparece em 2 cenas: `B02_DebugScene` e `B08_HudTestScene`. `HUD.prefab` só em `B08_HudTestScene` (22 referências). Nenhuma cena de jogo tem `GameManager` nem HUD.
- **[V]** Dados: `GameConfig.asset` (`initialValue 60`, `min 0`, `max 100`, `totalDays 14`, desgaste −5 nas 3 barras, 10 escolhas), `HudConfig.asset`, 10 `Choice_*.asset`: `all_nighter`, `friends`, `go_tired`, `go_to_college`, `gym`, `memes`, `nightclub`, `skip_and_sleep`, `sleep_early`, `study`. `memes`: `debtDelta 1`, `lowScoreThreshold 0.5`; `skip_and_sleep`: `debtDelta 1`; `go_tired`: `forceMaxDifficulty 1`. Há ainda `data/choices/exam_invitation.asset` (é um `ChoiceDefinition` do telefone antigo, usado só em `choice_prototype`).
- **[V]** Números mágicos no Core: os valores de balanceamento vivem em `ScriptableObject` (`GameConfig`/`ChoiceData`/`HudConfig`). Defaults do `GameConfig.cs` (`60/0/100/14`, desgaste −5) são só valores iniciais de campo. Fora do Core, `DebugHud` tem notas de teste (`normalScore`/`lowScore`) serializadas (`DebugHud.cs:25`).
- **[V]** Testes Edit Mode (contagem **estática**): `GameRulesTests.cs` = 44 `[Test]`, `HudLogicTests.cs` = 26 `[Test]`; 0 `[TestCase]`, 0 `[UnityTest]`. **Total 70 = Estado.** Nenhum teste novo ou removido (a pasta só tem commit do refactor, `3a2ad39`). Não há testes para `scripts/ui`, `choices`, `minigames`, `boss` nem telefone.
- **[E]** Que os 70 passem de fato (Test Runner).
- **[V]** B12b (Gripou/Boiando/Crise): **não existe** código, campo ou asset. Aparece só em `Docs/B12-Debito-e-Exaustao.md:3` e `:104-106`, marcado "nada implementado". (`grep -i gripou|boiando|crise` em `.cs` → vazio.)

### Etapa 3 — HUD (B08)

- **[V]** Scripts em `scripts/hud` (11): `HudView`, `StatBarView`, `DebtPileView`, `CalendarView`, `PortraitView`, `HudConfig` + lógica pura (`BarFillAnimation`, `PixelSnap`, `DaysRemaining`, `DebtFill`, `PortraitSelector`). Prefabs `HUD.prefab` e `StatBar.prefab` em `prefabs/ui`.
- **[V]** `HudView` escuta `OnStatChanged` e `OnStudyDebtChanged` (e `OnDayStarted`, `OnPeriodChanged`, `OnGameRestarted`) no `OnEnable` (`HudView.cs:38-42`); sem `GameManager` desliga-se com warning (`:29-34`).
- **[V]** HUD instanciado só em `B08_HudTestScene` (via prefab). **Não está em nenhuma cena de jogo.**
- **[V]** Constantes de caminho dos menus apontam para locais que existem: `B02Menu` (`data/game_rules`, `scenes/B02_DebugScene.unity`), `B08Menu` (`art/ui/hud/placeholder`, `data/game_rules/HudConfig.asset`/`GameConfig.asset`, `prefabs/ui`, `scenes/B08_HudTestScene.unity`, `TextMesh Pro/Resources/TMP Settings.asset`), `B12Menu` (`data/game_rules/choices`). Pasta `art/ui/hud/placeholder` existe com os sprites.
- **[V]** Risco de sobrescrita pelos menus: `B02Menu` pula assets e cena existentes; `B08Menu` pula `HudConfig`/prefab existentes e **pede confirmação** antes de recriar a cena de teste (`:330`); `B12Menu` é idempotente. Ver exceção do `PhoneHomeBuilder` na Etapa 6.
- **[I]** Ícone da Inteligência continua emprestado de `icon_social_pessoas` (pasta `placeholder` ainda tem esse nome); não reverifiquei `HudConfig.asset`.

### Etapa 4 — Integração

| # | Pergunta | Resposta (evidência) | Ponto de encaixe / menor passo |
|---|---|---|---|
| 1 | Algum minigame dispara `OnMinigameCompleted` ou chama `ApplyChoice`? | **[V]** `MinigameAula` e `MinigameAcademia` herdam `MinigameBase` e **disparam** o evento (`MinigameAula.cs:95`, `MinigameAcademia.cs:96`) com `NormalizedScore` 0–1. **Ninguém assina** e **ninguém além do `DebugHud` chama `ApplyChoice`** (`DebugHud.cs:119-120`). `MinigameProcrastinacao : MonoBehaviour` (`:6`; `FinalizarMinigame` em `:77` calcula a nota e **não emite evento**). `QuizManager : MonoBehaviour` (`MinigameQuiz.cs:7`; `FinalizarQuiz` em `:187`, sem nota 0–1 nem evento) | Um MonoBehaviour fino (ponte) que faça `minigame.OnMinigameCompleted += r => GameManager.Instance.ApplyChoice(choice, r.NormalizedScore)`. Começar por Aula (já pronta) |
| 2 | Telefone/escolhas: alguém assina `Selected`/`onSelected`? Adaptador `ChoiceDefinition`→`ChoiceData`? | **[V]** Ninguém assina `ChoiceController.Selected` (`ChoiceController.cs:10`) nem `onSelected` (`:11`, sem chamada persistente em `choice_prototype.unity`). `ChoiceDefinition` (`statId` string, `amount` float) segue **separado** de `ChoiceData` (enum `StatType`); **não existe adaptador**. O novo `PhoneHomeController` expõe `AppSelected`/`onAppSelected` (`PhoneHomeController.cs:14-15,77-78`); também **sem assinantes** | Mapear `appId` → `ChoiceData` (ex.: `college` → `Choice_go_to_college`) num componente que assine `PhoneHomeController.AppSelected` e chame `GameManager`; para `ChoiceDefinition`, criar tradução `statId` → `StatType` |
| 3 | Boss: `PlayerStatus` vem do Core? Alguém assina `OnFinalDayReached`? `GerenciadorDeTempo`? | **[V]** `PlayerStatus` (vitalidade/força/inteligência em %, padrão 50) é próprio (`PlayerStatus.cs`); `TurnBasedManager` o lê em `:72-76`; ninguém chama `ModifyStats` e **ninguém assina `OnFinalDayReached`**. `GerenciadorDeTempo` segue esqueleto vazio. Na cena `Chefe` **não há** `PlayerStatus` (guid ausente) → usa o fallback quando `Instance == null` [**I**: `:72` testa `Instance != null`] | `GameManager.OnFinalDayReached` → preencher `PlayerStatus` (precisa da decisão de mapeamento Psicológico→força, G03) |
| 4 | Fluxo abertura → casa → … → boss existe? Botões do menu? `skipOpening`? | **[V]** Só existe `00_opening` → (Novo Jogo + cutscene) → `01_init_screen`. Daí em diante **nenhuma ponte**: `onAppSelected` sem assinante, `PauseManager` só em Procrastinação, `Chefe`/minigames fora da Scene List. Em `00_opening` nenhum outro botão carrega cena (só `SetActive` de painéis: `:206,218,2185,2197`); **`Application.Quit` não existe em nenhum script** (botão Sair sem ação); "Continuar" sem save. `skipOpening: 1` em `00_opening.unity:2948` (efeito só no Editor, `#if UNITY_EDITOR`, `OpeningDevelopmentOptions.cs`); `0` em `01_init_screen.unity:2733` | Criar a ponte de cenas e pôr os minigames/`Chefe` na Scene List |
| 5 | `PauseManager` usa o `GameManager`? Volta ao menu sem erro? | **[V]** Não usa o `GameManager` (nenhum `GameManager` no arquivo). Volta ao menu via `LoadScene(nomeCenaMenu)` (`:100-104`), mas o botão da Procrastinação passa `"Amanha eu estudo"` (`MinigameProcrastinacao.unity:3360`) → **erro de cena inexistente**. Outro ponto: lê `Input.GetKeyDown(Escape)` (legado, `:41`). Só 1 cena tem `PauseManager` (Procrastinação) | Trocar a string por `00_opening` (cena do Samuel: avisar) |
| 6 | Cenas `01_intro`, `02_home`, `03_college`, `04_gym` existem? | **[V]** Não. Existe `01_init_screen` (não planejada) | — |
| 7 | Código novo de outros integrantes desde 22/11 muda alguma resposta? | **[V]** Só a Said: muda a resposta 4 (agora existe um passo de cena) e acrescenta o telefone home (resposta 2). Davi, Evandro e Samuel: **nada novo** | — |

- **[E]** Que o fluxo `00_opening` → Novo Jogo → cutscene → `01_init_screen` rode sem erro no Console e que o clique/Enter avance (a cutscene usa `Button`/EventSystem, não `Input.*`).
- **[V]** `01_init_screen.unity` é uma **cópia do `00_opening`** (menu antigo incluso) com o `phone_home` instanciado e o `Canvas` antigo desativado (`:437-442`, `m_IsActive: 0`; `PhoneHomeBuilder.cs`, `oldCanvas.gameObject.SetActive(false)`). O `NewGameButton` dessa cópia tem chamada persistente com **alvo nulo** (`01_init_screen.unity:769`, `m_Target: {fileID: 0}`): inerte porque o Canvas está desativado, mas é referência quebrada.

### Etapa 5 — Entregas por card

| Card | Dono | Entregue? | Onde está | Testado? | Observações |
|---|---|---|---|---|---|
| B02 GameManager | José | **Sim** | `scripts/core`; mergeado na `main` | 44 testes Edit Mode (estático) | `GameManager` em 2 cenas de debug, em nenhuma cena de jogo |
| B08 HUD | José | **Sim** | `scripts/hud`, `prefabs/ui`; na `main` | 26 testes (lógica pura); views só manual | só em `B08_HudTestScene`; arte placeholder |
| B12 Débito/Exaustão | José | **Sim** | `ChoiceData`, `GameRules`, `HudView`; na `main` | coberto nos 44 de `GameRulesTests` [**I**: por contagem] | doc em `Docs/B12-…md` |
| B12b Gripou/Boiando/Crise | José | **Não** | só proposta em `Docs/B12-…md:104-106` | — | falta aprovação da equipe e dividir o card |
| Refactor de estrutura | José | **Sim, fora da `main`** | `refactor/padronizar-estrutura` (9 à frente, sem PR) | verificação por script (relatada no Estado); não refeita aqui | 2 docs untracked; Scene List ok; strings pendentes |
| Abertura/menu (splash, vídeo, título) | Said | Sim | `scripts/ui/OpeningController.cs`, `00_opening.unity`; na `main` | só manual | `Sair` sem ação; `Continuar` sem save |
| Cutscene "Novo Jogo" | Said | **Sim (nova)** | `NewGameCutsceneController.cs`, `aff0c04`; só na refactor | só manual (README no `Docs/estrutura.md`) | fonte/falas configuráveis; carrega `01_init_screen` |
| Telefone home (apps por contexto) | Said | **Sim (novo)** | `PhoneHomeController/AppTile/AvailabilityProfile`, `phone_home.prefab`, `Docs/phone_home.md`; só na refactor | o commit relata Play Mode manual; sem testes automáticos | sem ligação ao `GameManager`; `AppSelected` sem assinante |
| Telefone/escolhas (`choice_prototype`) | Said | Sim | `scripts/choices` (5 arquivos), `95a7982`; na `main` | só manual | sem adaptador para `ChoiceData` |
| Pausa/opções/acessibilidade | Samuel | Parcial | `PauseManager.cs`; `0bdfd74`/`5ce4775`; na `main` | só manual | só na Procrastinação; botão "voltar" quebrado; Input legado |
| Minigame Aula | Samuel | Sim | `MinigameAula.cs`, cena `MinigameAula` | só manual | dispara `OnMinigameCompleted`; Input legado; fora da Scene List |
| Minigame Academia | Samuel (criou) + `0xd0th` | Sim | `MinigameAcademia.cs` | só manual | **autoria a confirmar** (`git log --follow`: Samuel 1, JosePastor 1, 0xd0th 1) |
| Minigame Procrastinação | Samuel | Sim (protótipo) | `MinigameProcrastinacao.cs`, `PlayerProcrastinacao.cs` | só manual | não herda `MinigameBase`; único com Input System novo |
| Minigame Quiz | 0xd0th / Evandro | Sim | `MinigameQuiz.cs` (`QuizManager`) | só manual | **autoria a confirmar** (1º commit `de360b0`, conta `0xd0th`); sem nota 0–1 |
| Boss | Davi | Parcial | `scripts/boss` (4), cena `Chefe`; `a77197a` na `main` | só manual | `PlayerStatus` isolado; `GerenciadorDeTempo` vazio |

### Etapa 6 — Riscos e dívida técnica

Ordenados por gravidade para a próxima sprint.

1. **ALTA — Não existe jogo jogável de ponta a ponta [V].** Zero ligações Core ↔ minigames/boss/telefone/pausa; `GameManager` fora das cenas de jogo; sem `DontDestroyOnLoad`, **o estado se perde a cada troca de cena** (`GameManager.cs`; só o `PlayerStatus` persiste). Sem decidir a arquitetura (cena única + additive, ou `GameManager` persistente), qualquer ponte nasce errada.
2. **ALTA — Scene List com 2 cenas [V].** Minigames, `Chefe` e `choice_prototype` não estão na lista; `LoadScene` por nome falha ali (no Editor e no build).
3. **ALTA — "Voltar ao menu" da Procrastinação quebrado [V]** (`MinigameProcrastinacao.unity:3360`). Correção de 1 linha, em cena do Samuel.
4. **MÉDIA-ALTA — Mistura de Input [V].** `activeInputHandler: 2`. Se alguém mudar para "Input System Package (New)" (premissa do projeto), `PauseManager.cs:41`, `MinigameAula.cs:60`, `MinigameAcademia.cs:61` lançam `InvalidOperationException` em runtime. **[E]** confirmar em `Edit > Project Settings > Player > Active Input Handling`.
5. **MÉDIA — PR gigante e misturado [V].** A refactor traz 260 arquivos/+10,9k linhas misturando renomes de pasta (José) e features (Said). Revisão difícil; qualquer commit de terceiros em `Assets/_Project`/`Assets/Scripts` (caminhos que não existem mais) gera conflito/pastas fantasma ao dar pull. Sem PR aberto e sem revisor.
6. **MÉDIA — Três modelos de status/escolha [V].** Core (`StatType` Health/Intelligence/Psychological), telefone antigo (`statId` string), boss (`vitality/strength/intelligence`). O `Docs/phone_home.md` admite que os rótulos do mockup (sprites `status_psi/saude/social`) não batem com o Core [**I**: pelos nomes dos sprites]. Sem decisão G03, cada ponte cria uma terceira tradução.
7. **MÉDIA — `PhoneHomeBuilder` pode sobrescrever dados [V].** O guard é só `File.Exists(PrefabPath)` (`PhoneHomeBuilder.cs:55`); se o prefab for apagado e o menu rodado, `CreateAsset` recria `first_morning.asset` e `all_apps_preview.asset` (`:94,97`) por cima das edições, e o `.Single(c=>c.name=="Canvas")` quebra com a hierarquia atual. Hoje inofensivo.
8. **MÉDIA — Duplicação de cena [V].** `01_init_screen.unity` (2.613 linhas) é cópia do `00_opening` com menu desativado, `OpeningDevelopmentOptions` próprio (`skipOpening: 0`), `NewGameButton` com alvo nulo (`:769`). Manutenção em dois lugares.
9. **BAIXA — Convenções [V].** 24 scripts de `boss` (4), `choices` (5), `minigames` (8) e `ui` (7) ficam em **namespace global** (`PauseManager`, `ChoiceController`, `PhoneHomeController`…); nomes genéricos podem colidir com pacotes. `scripts/ui` (Assembly-CSharp) × `scripts/hud` (`AmanhaEuEstudo.UI`) confunde. Nenhum teste cobre esses scripts.
10. **BAIXA — `.vscode/settings.json` [V].** O commit `aff0c04` gravou um `.slnx` com timestamp que não existe; o seu working tree está certo. Decida o que commitar.
11. **BAIXA — Botão Sair sem ação, Continuar sem save [V].** `grep Application.Quit` vazio.
12. **BAIXA — Warnings prováveis [I].** Cena `01_init_screen` com chamada de alvo nulo ao carregar; `Text`/`Font` legados (`PhoneHomeController`, `PhoneAppTile`) enquanto o resto usa TMP. **[E]** olhar o Console.

**Stash:**
- `stash@{0}` ("skipOpening local"): **[V]** patch = só `skipOpening: 1 → 0` em `00_opening.unity`. O estado atual do arquivo já é `1` (a Said regravou `1` em `f7bf592`) e a cena nova já tem `0`. **Descartável.**
- `stash@{1}` ("unity-autogen antes de integracao-minigames"): **[V]** patch = só `ProjectSettings/Packages/com.unity.learn.iet-framework/Settings.json` (flags `DataMigrationV6`, `DisplayWelcomeDialogOnStartup`). **[I]** Descartável (a Unity regenera; o Estado já resolveu esse arquivo com `--theirs`).

---

## 4. Checklist do que precisa ser validado na Unity

Fazer nesta ordem, com a Unity aberta no projeto (versão `6000.6.0f1`):

1. **Console limpo ao abrir.** Esperado: 0 erros de compilação. Anotar warnings; procurar "Missing", "null" e "01_init_screen".
2. **Test Runner** (`Window > General > Test Runner > EditMode > Run All`). Esperado: **70/70 verdes** (44 `GameRulesTests` + 26 `HudLogicTests`).
3. **Build Profiles** (`File > Build Profiles > Scene List`). Esperado hoje: 2 cenas (`00_opening` = 0, `01_init_screen` = 1), sem `SampleScene`. Decidir quais mais entram (minigames, `Chefe`).
4. **Player Settings > Active Input Handling.** Esperado: "Both" (valor 2). Se mudar para "New", `PauseManager`/Aula/Academia quebram.
5. **Play `00_opening`** (abrir a cena). Esperado: com `skipOpening: 1`, vai direto ao menu; **Novo Jogo** → título "14 DIAS ANTES..." → despertador → 3 falas (clique/Enter) → carrega `01_init_screen` sem erro. **Sair** não faz nada (esperado hoje).
6. **Play `01_init_screen`.** Esperado: tela do telefone; `college`, `settings`, `accessibility`, `exit` ativos; demais apagados (alpha 0,3) e não clicáveis. Trocar `Initial Profile` para `all_apps_preview` libera todos. Verificar que o menu antigo está desativado.
7. **Play `B08_HudTestScene`.** Esperado: HUD + DebugHud; botões "nota normal/baixa" movem barras e a pilha do débito; "Reiniciar" volta a 60/60/60 e débito 0.
8. **Play `B02_DebugScene`.** Esperado: as mesmas escolhas e eventos no painel de debug.
9. **Play `MinigameAula` e `MinigameAcademia`.** Esperado: jogam ~30 s com Espaço, mostram "Fim! Nota: X%" e o Console imprime "Minigame concluído! Nota normalizada: …". Nada mais acontece (sem assinante).
10. **Play `MinigameProcrastinacao`**: Esc abre pausa; **voltar ao menu**. Esperado hoje: **erro** de cena não encontrada. Depois da correção (`00_opening`): volta ao menu sem erro.
11. **Play `MinigameQuiz`, `Chefe`, `jogatina`, `choice_prototype`.** Esperado: abrem e funcionam isoladamente; `Chefe` sem `PlayerStatus` usa o valor padrão.
12. **Atualizar a lista de pacotes/solução**: se o Console mostrar reimportação ou arquivos novos em `git status` depois do Play (`.meta`, `Library`), não commitar até conferir.

---

## 5. Proposta de texto atualizado para `04_Estado-do-projeto.md`

Cole substituindo as seções indicadas; o restante do arquivo (seções 2, 3 e 6) fica como está, salvo as linhas marcadas `_confirmar_`.

### 5.1 Cabeçalho

```markdown
> Última atualização: 29/11/2026
```

### 5.2 Seção 1 — Sprint atual (substituir inteira)

````markdown
## 1. Sprint atual

**Sprint 3** (1 semana) — período: _preencher_

Repositório: `github.com/0xd0th/amanha_eu_estudo`. O trabalho de B02, B08, B12, minigames, menu, opções, acessibilidade e boss **já está na `main`** (integração em `integracao/tudo-junto`, 19/11). **Nada entrou na `main` desde então.** Branch atual de trabalho: `refactor/padronizar-estrutura`, **9 commits à frente da `main`** (5 do refactor do José + 4 da Said: cutscene e telefone), todos no GitHub, **ainda sem PR**.

### Meus cards

#### [S3][P0] B12 · Implementar débito, exaustão e estados críticos · José
- **Status: B12 (débito + exaustão) ENTREGUE e mergeado na `main`.** Auditoria de 29/11 reconfirmou o Core contra o código (nada mudou desde 22/11). Testes: 70 (GameRulesTests 44 + HudLogicTests 26), contagem estática; _confirmar_ 70/70 no Test Runner.
- **Em aberto:** estados críticos Gripou/Boiando/Crise = **B12b** (regra proposta em `Docs/B12-Debito-e-Exaustao.md`; nenhum código existe; falta a equipe aprovar e dividir o card no Trello com o Samuel).
- Detalhes pendentes menores: `DebtPileView.cs:7` com comentário desatualizado; `Docs/B12-Debito-e-Exaustao.md:102` ainda cita `Assets/Scripts/Minigame*.cs`.

#### Refactor · Padronizar estrutura do projeto · José
- Branch `refactor/padronizar-estrutura`, 5 fases (20/11), tudo no GitHub (`b01c2ac`, `2bd3d47`, `13a8410`, `3a2ad39`, `d570b01`). Depois vieram **4 commits da Said na mesma branch**: `aff0c04` (cutscene + `01_init_screen` + Scene List), `b9a2c1e`, `252d58c`, `f7bf592` (telefone).
- Scene List já corrigida pela Said: `00_opening` (0) e `01_init_screen` (1); `SampleScene` saiu.

Checklist:
- [x] Integração das branches na `main` (19/11)
- [x] 5 fases do refactor commitadas e enviadas
- [x] Auditorias somente leitura (22/11 e 29/11)
- [x] Scene List: `SampleScene` removida, `00_opening` no índice 0 (Said, `aff0c04`)
- [ ] Test Runner no meu Editor: 70/70
- [ ] Corrigir string `"Amanha eu estudo"` → `00_opening` em `MinigameProcrastinacao.unity:3360` (1 linha; avisar o Samuel, a cena é dele); validar no Play o "voltar ao menu"
- [ ] Decidir quais cenas entram na Scene List (hoje só 2; minigames e `Chefe` ficam de fora e `LoadScene` por nome falha)
- [ ] Commitar `Docs/RESUMO-integracao-e-padronizacao.md`, `Docs/RELATORIO-estado-do-projeto.md` e `Docs/AUDITORIA-2026-11-29.md` (`docs:`); decidir o que fazer com `.vscode/settings.json`
- [ ] PR `refactor/padronizar-estrutura` → `main`, revisão por outro integrante, merge (considerar abrir o PR agora: a Said já empilhou 4 commits de feature em cima)
- [ ] Avisar o time: `git pull` na `main`, reabrir a Unity, atualizar branches próprias; **não criar arquivos em `Assets/_Project` nem `Assets/Scripts`**
- [ ] Dividir o card no Trello (B12 / B12b) com o Samuel
- [ ] Limpar `stash@{0}` (só `skipOpening`) e `stash@{1}` (só flags do IET): ambos descartáveis

### Cards da equipe nesta sprint (conforme o que está no repositório)
_Colar só os títulos dos cards dos outros integrantes._
- Abertura, vídeo, título e menu (Said)
- **Cutscene de Novo Jogo e tela inicial do telefone com apps por contexto (Said) — só na `refactor/padronizar-estrutura`**
- Menu de pausa, opções (volume, modo daltônico) e acessibilidade (Samuel)
- Minigames Aula, Academia, Procrastinação (Samuel); Quiz (autoria _confirmar_: 1º commit da conta `0xd0th`); Academia (Samuel criou, `0xd0th` também mexeu: _confirmar_)
- Boss / combate por turnos (Davi)
- Escolhas pelo telefone, cena `choice_prototype` (Said)

### Panorama do que existe (29/11)
O jogo existe em **peças que funcionam sozinhas**. Só o núcleo (B02/B12) e o HUD (B08) conversam entre si. **Nenhum minigame, o boss, a pausa, as escolhas nem o telefone novo usam o `GameManager`/`ApplyChoice`**; quem altera status hoje é só o `DebugHud`. O `GameManager` não está em nenhuma cena jogável e não persiste entre cenas.

| Área | Situação |
|---|---|
| Core (B02+B12) | Completo: 14 dias, 3 períodos, 3 barras, desgaste, Burnout, dia final, débito, exaustão. 10 escolhas de exemplo. Inalterado desde 22/11 |
| HUD (B08) | Completo com arte placeholder; só instanciado em `B08_HudTestScene` |
| Abertura/menu (Said) | Splash, vídeo, título, Novo Jogo e Opções. **Novo Jogo agora roda a cutscene e carrega `01_init_screen`** (só na refactor). `Sair` sem ação e `Continuar` sem save. `skipOpening: 1` em `00_opening` |
| Telefone home (Said, novo) | Prefab `phone_home`, apps liberados por `PhoneAvailabilityProfile` (`first_morning`, `all_apps_preview`), evento `AppSelected` **sem assinante**; indicadores 60% demonstrativos, sem ligação ao Core |
| Minigames Aula e Academia | Herdam `MinigameBase`, calculam `NormalizedScore` 0–1 e **disparam `OnMinigameCompleted`, mas ninguém assina**. Input legado (`Input.GetKeyDown`) |
| Minigame Procrastinação | Calcula nota (vida/foco), não herda `MinigameBase`, não emite evento; botão "voltar ao menu" quebrado (string `"Amanha eu estudo"`) |
| Minigame Quiz | `QuizManager`; conta acertos; sem nota 0–1, sem `MinigameBase` |
| Telefone antigo (`choices/`) | `ChoiceDefinition` com `statId` (string); dispara `Selected`, ninguém assina; sem adaptador para `ChoiceData` |
| Boss (Davi) | Combate por turnos; `PlayerStatus` próprio (vitalidade, força, inteligência em %); ninguém chama `ModifyStats`; `GerenciadorDeTempo` é só esqueleto |
| Scene List (Build) | 2 cenas: `00_opening`, `01_init_screen`. As outras 9 ficam fora |
| Cenas planejadas não criadas | `01_intro`, `02_home`, `03_college`, `04_gym` (existe `01_init_screen`, fora do plano de `Docs/estrutura.md`) |
````

### 5.3 Seção 4 — só o que mudou

````markdown
### Estrutura de pastas (29/11)
Mudanças em relação a 22/11: `scenes/` passa de 10 para **11 cenas** (`+ 01_init_screen`); `data/` ganha `phone/` (`first_morning.asset`, `all_apps_preview.asset`); `art/ui/hud/phone/` (ícones dos apps, opções e status, `rounded_panel.png`); `prefabs/ui/phone_home.prefab`. `scripts/ui/` agora tem 7 arquivos; `scripts/editor/` tem 3 builders.
Cenas: `00_opening`, **`01_init_screen`**, `choice_prototype`, `MinigameAula`, `MinigameAcademia`, `MinigameProcrastinacao`, `MinigameQuiz`, `Chefe`, `jogatina`, `B02_DebugScene`, `B08_HudTestScene`.

### Assemblies
Sem mudança nos `.asmdef`. Scripts de `scripts/ui/` (agora também `NewGameCutsceneController`, `OpeningDevelopmentOptions`, `PhoneHomeController`, `PhoneAppTile`, `PhoneAvailabilityProfile`), `choices/`, `minigames/` e `boss/` continuam em `Assembly-CSharp`, **em namespace global**, sem `using AmanhaEuEstudo.*` (o Core não conhece nem é conhecido por eles).

### Abertura → telefone (novo, Said)
- `NewGameCutsceneController` (no `OpeningController` da cena `00_opening`): `BeginNewGame()` → título "14 DIAS ANTES..." (2,5 s) → despertador (1,2 s) → 3 falas com digitação (clique ou Enter) → `onCompleted` → `LoadNextScene("01_init_screen")` (modo Single; checa `CanStreamedLevelBeLoaded`).
- `01_init_screen`: cópia do menu (Canvas antigo **desativado**) + `phone_home.prefab`. `PhoneHomeController`: `ApplyProfile`, `SetAvailableApps`, `SetAppAvailable`, `SetStatusPercentages`, evento `AppSelected(string id)` e `onAppSelected`. IDs: `college`, `gym`, `transport`, `instagram`, `tiktok`, `spark`, `settings`, `accessibility`, `exit`. Doc: `Docs/phone_home.md`.
- Menu `Tools > Game > Create Phone Home` só roda se o prefab não existir.

### B02 — GameManager, dias e status
Sem mudança. Ponto de atenção novo: `GameManager` **sem `DontDestroyOnLoad`**; o estado vive só na cena onde ele está.

### Pontos de encaixe já existentes nas peças dos outros (ainda sem ligação ao Core)
- `MinigameBase.OnMinigameCompleted(MinigameResult)` com `NormalizedScore` 0–1: Aula e Academia **disparam** o evento em `FinalizarMinigame` (`MinigameAula.cs:95`, `MinigameAcademia.cs:96`); **ninguém assina**
- Procrastinação: nota existe em `FinalizarMinigame` (`:77`), sem evento. Quiz: `FinalizarQuiz` (`:187`), sem nota 0–1
- Telefone antigo: `ChoiceController.Selected` e `onSelected`. **Telefone home:** `PhoneHomeController.AppSelected` / `onAppSelected` (`appId`)
- Boss: `PlayerStatus.ModifyStats(vit, str, int)` e `TurnBasedManager.Start` (lê o `PlayerStatus`)
````

### 5.4 Seção 5 — Pendências G03 e limpeza (trocar os blocos "Integração" e "Limpeza técnica")

````markdown
**Integração (prioridade alta, risco para a Sprint 3):**
- **Arquitetura de cenas e persistência do `GameManager`.** Hoje o estado se perde ao trocar de cena. Decidir: `GameManager` com `DontDestroyOnLoad` vs. uma cena principal com cenas aditivas (minigames em additive). Bloqueia toda a integração
- **Modelo único de escolha e de status.** `ChoiceData` × `ChoiceDefinition` e três modelos de status (`StatType`, `statId` em string, `PlayerStatus` em %) + o mockup do telefone (psi/saúde/social). Proposta: o Core é a fonte de verdade; adaptador `statId`/`appId` → `StatType`/`ChoiceData`
- **Contrato minigame → Core.** Aula e Academia **já disparam** `OnMinigameCompleted`; falta a ponte (MonoBehaviour fino) que assine e chame `GameManager.ApplyChoice(choice, nota)`; Procrastinação e Quiz precisam do mesmo evento. Consultar `IsMaxDifficultyForced(choice)` antes de iniciar. Falta decidir como cada escolha referencia a cena do seu minigame
- **Core → Boss.** Mapeamento Saúde/Inteligência/Psicológico → vitalidade/força/inteligência sem regra nos documentos (Psicológico→força precisa do GDD); preencher `PlayerStatus` no `OnFinalDayReached`
- **Telefone home → Core.** Ligar `AppSelected` às escolhas (ex.: `college` → `Choice_go_to_college`) e os indicadores aos status reais (hoje 60% fixo)
- **Fluxo de cenas** abertura → casa → faculdade/academia → minigame → próximo período → dia final → boss: só existe `00_opening` → `01_init_screen`. Nome `01_init_screen` não está no plano (`01_intro`…`04_gym`): _confirmar com a Said_
- **Scene List:** decidir quais cenas entram (minigames, `Chefe`); sem isso o `LoadScene` por nome falha
- **Input:** unificar no Input System novo (`PauseManager`, `MinigameAula`, `MinigameAcademia` usam `Input.GetKeyDown`; `activeInputHandler` está em "Both")
- Confirmar `Assets/_game` como estrutura oficial e a regra "não criar arquivos em `Assets/_Project` nem `Assets/Scripts`"
- Valor final de `skipOpening` (hoje `1` em `00_opening`, `0` na cópia em `01_init_screen`) e se a abertura toca só na primeira vez da sessão: decidir com o Said

(Balanceamento e design: sem mudança em relação a 22/11. Acrescentar: nomes e ícones definitivos dos 3 indicadores do telefone.)

**Limpeza técnica (baixa prioridade):**
- `"Amanha eu estudo"` → `00_opening` em `MinigameProcrastinacao.unity:3360`
- `templateDefaultScene` em `ProjectSettings.asset:264` ainda aponta para `Assets/Scenes/SampleScene.unity` (inofensivo)
- Comentário desatualizado em `DebtPileView.cs:7`; caminho antigo em `Docs/B12-Debito-e-Exaustao.md:102`
- `NewGameButton` em `01_init_screen.unity:769` com alvo nulo (Canvas desativado); a cena é cópia do `00_opening`
- Botão `Sair` sem `Application.Quit`; `Continuar` sem save
- `.vscode/settings.json` apontando para um `.slnx` com timestamp inexistente (commit `aff0c04`)
- `stash@{0}` ("skipOpening local") e `stash@{1}` ("unity-autogen…"): ambos descartáveis
- Cenas `01_intro`, `02_home`, `03_college`, `04_gym` só em docs
````

---

## 6. Próximos passos sugeridos (ordem de prioridade)

1. **Fechar a base (José, S3 Refactor) — 1 dia.** Corrigir a string da Procrastinação (avisar o Samuel), rodar o Test Runner, commitar os docs e **abrir o PR da refactor → `main`**, pedindo revisão. *Por quê primeiro:* tudo o que vier depois (inclusive o trabalho da Said) se acumula numa branch que ainda não está na `main`; quanto mais cresce, mais difícil revisar. *Entregável defensável:* `main` com a estrutura `_game` única, 70/70 testes e Scene List coerente.
2. **Decisão de arquitetura (equipe, 30 min).** `GameManager` persistente (`DontDestroyOnLoad`) ou cena principal com minigames aditivos; e a Scene List final. *Por quê:* bloqueia 3, 4 e 5. *Entregável:* 2 linhas no Estado (§3 Decisões).
3. **Primeiro fatiamento vertical: Aula → Core → HUD (integração).** Cena `02_home`/provisória com `GameManager` + `HUD.prefab` + uma ponte que assina `MinigameAula.OnMinigameCompleted` e chama `GameManager.ApplyChoice(Choice_study, NormalizedScore)`. Pontos de encaixe: `MinigameAula.cs:95`, `GameManager.cs:75`, `HudView` (reage sozinho). *Por quê:* é a menor ligação que **prova o jogo funcionando** (jogar o minigame e ver as barras e o período mudarem). *Entregável para o professor:* demo de 1 minuto, "joguei Aula, a Inteligência subiu, a manhã virou tarde".
4. **Telefone → escolhas → minigame.** Assinar `PhoneHomeController.AppSelected` e mapear `college`/`gym` para `ChoiceData` + carregar a cena do minigame (depende de 2). *Por quê:* a Said já entregou o telefone; falta só a cola. *Entregável:* clicar em "Faculdade" no telefone abre o minigame e volta aplicando o resultado.
5. **Contrato único dos minigames.** Procrastinação e Quiz passam a emitir `OnMinigameCompleted` (nota 0–1). *Entregável:* os 4 minigames entregam nota ao Core.
6. **Core → Boss.** Assinar `OnFinalDayReached` e preencher `PlayerStatus` (precisa da regra do GDD para Psicológico→força). *Entregável:* terminar o dia 14 abre `Chefe` com o jogador refletindo o estado real.
7. **Input System único.** Trocar `Input.GetKeyDown` por `Keyboard.current` (`PauseManager`, Aula, Academia) e passar `activeInputHandler` para 1. *Por quê depois:* é risco latente, não bloqueio.
8. **B12b e G03 de balanceamento** (estados críticos, nomes das barras, desgaste). *Por quê por último:* dependem de aprovação da equipe e não bloqueiam o fluxo de ponta a ponta.
