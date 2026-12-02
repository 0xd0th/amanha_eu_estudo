# Relatório: o que foi feito e como está o projeto

Projeto: **Amanhã eu estudo** (Unity 6000.6.0f1, URP 2D, UNIFOR). Repositório: `github.com/0xd0th/amanha_eu_estudo`.
Data de referência: 22/11/2026. Branch atual: `refactor/padronizar-estrutura`.

Este relatório foi montado a partir do que foi lido e verificado no repositório. O que não foi possível confirmar está marcado como tal.

---

## 1. Resumo

- O trabalho de todas as branches (B02, B08, B12, minigames, menu, opções, acessibilidade e boss) **já está na `main`**.
- A reorganização para `Assets/_game` está feita em 5 fases e **já está no GitHub**, mas **ainda não foi mergeada na `main`**. Faltam o PR e o merge.
- O jogo existe em **peças que funcionam sozinhas**. Nenhum minigame, o boss, a pausa nem as escolhas do telefone usam o `GameManager` ainda.
- Pendências diretas: Scene List desatualizado, botão "voltar ao menu" quebrado na Procrastinação, `skipOpening` ligado, `RESUMO-integracao-e-padronizacao.md` sem commit.
- Maior risco: o time continuar trabalhando nos caminhos antigos depois do merge do refactor.

---

## 2. O que foi feito (em ordem)

### 2.1 Diagnóstico do repositório
- Comparação da branch `feature/B12-debito-exaustao` com as outras branches remotas, para saber o que ela não tinha.
- Conclusão: faltavam `main-menu`, `options`, `Minigames-juntos`, `BossAlfa2`, `integracao-minigames` e `acessibilidade-e-menus`.

### 2.2 Integração das branches
- Criada a branch `integracao/tudo-junto`. José rodou os comandos, eu guiei.
- Merges: `integracao-minigames`, `feature/acessibilidade-e-menus`, `options`, `BossAlfa2`.
- Três conflitos resolvidos:

| Arquivo | Resolução | Observação |
|---|---|---|
| `Assets/_game/scenes/MinigameAula.unity` | `m_AnchoredPosition: {x: 0, y: 50}` (do Samuel) | Diferença só de posição de UI |
| `ProjectSettings/Packages/com.unity.learn.iet-framework/Settings.json` | `--theirs` | Só muda `DisplayWelcomeDialogOnStartup` para `false`. Nada útil se perdeu. |
| `Assets/Scripts.meta` | `--ours` (GUID `d6a403fb...`) | Os dois lados criaram a mesma pasta com GUIDs diferentes. Nenhum arquivo referenciava nenhum dos GUIDs. |

- PR aberto e **mergeado na `main`**.

### 2.3 Teste de cenas no Unity
- Explicado o **Build Profiles** (substitui o Build Settings no Unity 6) e o Scene List.
- A cena `00_opening` parecia não rodar o vídeo. Não era bug: `skipOpening: 1` estava ligado. Depois de desmarcar, funcionou.

### 2.4 Padronização da estrutura (`Assets/_game`)
Regras combinadas: Unity fechado durante as movimentações, `.meta` movido junto com o arquivo (preserva GUID), **nenhuma lógica de colegas alterada** (só strings de caminho), e **eu nunca commito**: José roda `git add/commit/push`.

| Fase | Commit | O que foi feito |
|---|---|---|
| 1 | `b01c2ac` | Cenas dos minigames e do boss movidas para `_game/scenes` |
| 2 | `2bd3d47` | Scripts de minigames, boss e pausa movidos para `_game/scripts` |
| 3 | `13a8410` | Sprites movidos para `_game/art`. `B08Menu.cs` ajustado (7 linhas de caminho). |
| 4 | `3a2ad39` | `_Project` fundido em `_game`. `B02Menu.cs` (4 linhas) e `B12Menu.cs` (1 linha) ajustados. |
| 5 | `d570b01` | Documentação reunida em `Docs/` e `estrutura.md` atualizado |

Verificação feita por script: comparação de GUIDs entre o commit antes e o estado atual. **Nenhum GUID perdido** (fora das pastas apagadas de propósito) e **0 referências quebradas**.

Decisões e motivos:
- **`Assets/_game`**: tudo que é do jogo fica numa pasta só, e o que pertence à Unity ou a pacotes (`Settings`, `TextMesh Pro`, `UI Toolkit`, `Welcome`) fica fora.
- **`snake_case` em pastas e assets**, PascalCase em classes C# e na hierarquia (convenção do `estrutura.md` do Said).
- **Cada `.asmdef` só em pasta dedicada**: um `.asmdef` agrupa todos os scripts da pasta. Por isso `hud`, `debug_tools`, `editor_tools`, `core` e `tests/edit_mode` são pastas separadas.
- **Nomes de cena mantidos**: `PauseManager` e os menus de editor carregam cenas por nome. Renomear sem checar quebra o jogo.
- **Menus de editor com caminhos fixos**: só as constantes de caminho foram trocadas.

### 2.5 Documentação criada ou atualizada
- `Docs/estrutura.md`: estrutura real, regra do `.asmdef`, seção de caminhos fixos.
- `Docs/B02-GameManager.md`, `B08-HUD.md`, `B12-Debito-e-Exaustao.md`: caminhos atualizados.
- `Docs/organizacao_assets.json`: movido da raiz.
- `Docs/RESUMO-integracao-e-padronizacao.md`: registro da integração e das 5 fases (**ainda sem commit**).
- Texto para a equipe, escrito no chat.

### 2.6 Auditorias (somente leitura)
Duas auditorias confirmaram o estado do B12, os `.asmdef`, os conflitos, o `.gitignore` e as chamadas de cena. Os resultados estão nas seções 4 a 6.

---

## 3. Estado do Git

- **Branch:** `refactor/padronizar-estrutura`, 5 commits à frente da `main`, todos já enviados.
- **Árvore de trabalho:** limpa, exceto `?? Docs/RESUMO-integracao-e-padronizacao.md` e este relatório.
- **Já na `main`:** `BossAlfa2`, `options`, `main-menu`, `Minigames-juntos`, `integracao-minigames`, `acessibilidade-e-menus`, B02, B08, B12, `Minigame-aula`, `Minigame-procrastinacao`, `integracao/tudo-junto`.
- **Só na branch atual:** as 5 fases do refactor.
- **`ProjectSettings/`, `Packages/` e `UserSettings/`:** sem alterações em relação à `main`.
- **`B08_HudTestScene.unity.meta`:** só renomeação pura (`R100`), GUID preservado.
- **`.meta`:** nenhum faltando e nenhum órfão em `Assets/`.
- **`.gitignore`:** cobre `*.csproj`, `*.sln`, `*.slnx`, `Library`, `Temp`, `Logs` e `UserSettings`. Nenhum desses está rastreado.
- **Stash:** existe `stash@{0}` antigo (da `feature/B08-hud-status`). Não foi inspecionado.
- **Duplicatas por maiúscula e minúscula:** nenhuma nos arquivos rastreados.

---

## 4. Estado do projeto

### 4.1 Estrutura atual

```
Assets/_game/
├── animations/
├── art/            characters, fonts, minigames/{aula,procrastinacao}, screens/{boss,college,gym,home,opening}, ui/{hud,menus}
├── audio/
├── data/           choices (telefone), game_rules (GameConfig, HudConfig, choices/), dialogue, game_settings
├── prefabs/        characters, interactables, minigames, ui
├── scenes/         10 cenas
├── scripts/        core, hud, debug_tools, editor_tools, ui, choices, minigames, boss, editor, dialogue*, gameplay*
├── tests/edit_mode/
└── video/
(* pastas reservadas, ainda vazias)
```
Fora de `_game`: `Settings`, `TextMesh Pro`, `UI Toolkit`, `Welcome`.

### 4.2 Cenas (10)
`00_opening` (menu principal), `choice_prototype`, `MinigameAula`, `MinigameProcrastinacao`, `MinigameAcademia`, `MinigameQuiz`, `Chefe`, `jogatina`, `B02_DebugScene`, `B08_HudTestScene`.
Planejadas e **ainda não criadas**: `01_intro`, `02_home`, `03_college`, `04_gym`.

### 4.3 O que cada área tem

**Núcleo de regras (B02 + B12): a área mais completa**
- `GameManager` e `GameRules`: 14 dias, 3 períodos por dia, 3 barras (Saúde, Inteligência, Psicológico), desgaste diário, Burnout e dia final.
- Escolhas por dados (`ChoiceData`): períodos, deltas, multiplicador de desempenho, nota baixa, débito, exaustão, fatores de ganho e dificuldade forçada. 10 escolhas de exemplo.
- B12: débito de estudo, exaustão no dia seguinte, `OnStudyDebtChanged` e `IsMaxDifficultyForced`.
- Ordem do `ApplyChoice`: deltas, nota baixa, débito, exaustão, avanço de período. Burnout interrompe o resto.
- Core sem referência a UGUI, Input System ou Editor.
- **70 testes** em Edit Mode (44 de regras e 26 do HUD). Não foram rodados nesta auditoria. Confirme no Test Runner.

**HUD (B08)**
- Barras animadas, calendário, pilha de débito, retrato pela menor barra e alerta de barra baixa. Tudo por `HudConfig`, escutando eventos do `GameManager`.
- Arte **placeholder**. Ícone de Inteligência emprestado (`icon_social_pessoas`).

**Abertura e menu (Said)**
- Splash, vídeo, título e menu (Novo Jogo e Opções). `skipOpening` está em `1` na cena (atalho de desenvolvimento).
- Os botões só ativam e desativam painéis. Nenhum carrega outra cena.

**Escolhas pelo telefone**
- Cena `choice_prototype` com uma situação de exemplo (`exam_invitation`). Usa `ChoiceDefinition`, com `statId` em string, **modelo diferente do `ChoiceData`**.
- Dispara `ChoiceController.Selected`, mas nenhum script assina esse evento.

**Minigames**
- Aula e Academia: 3 s de instrução e cerca de 30 s de jogo. Herdam `MinigameBase` e calculam `NormalizedScore` de 0 a 1.
- Procrastinação: barra de foco que as distrações machucam. Calcula a nota, mas não herda `MinigameBase`.
- Quiz: lista de perguntas com contagem de acertos. Sem nota de 0 a 1.
- **Nenhum dispara `OnMinigameCompleted`.** A nota só aparece em texto.

**Pausa e acessibilidade (Samuel)**
- Menu de pausa, painel de opções com volume e modo daltônico.

**Boss (Davi)**
- Combate por turnos: vida, foco, ataque, crítico, esquiva e status negativos (por exemplo "Dúvida"). Ações de arrastar e soltar.
- `PlayerStatus` guarda vitalidade, força e inteligência em % (padrão 50), e o `TurnBasedManager` os lê no `Start`. Ninguém chama `ModifyStats`.
- `GerenciadorDeTempo` ainda é só o esqueleto da Unity.

### 4.4 Assemblies (`.asmdef`)
Conferidos contra o commit anterior ao refactor. Conteúdo idêntico, referências por nome, GUIDs preservados.

| asmdef | Referências |
|---|---|
| `Core` | nenhuma |
| `UI` | Core, UnityEngine.UI, TextMeshPro |
| `DebugTools` | Core, UI, UnityEngine.UI, Input System |
| `EditorTools` | Core, DebugTools, UI, UnityEngine.UI, TextMeshPro |
| `Tests.EditMode` | Core, UI, TestRunner |

Scripts de minigames, boss, `ui/` e `choices/` não têm `.asmdef` (ficam em `Assembly-CSharp`, como antes).

---

## 5. Problemas conhecidos

| # | Problema | Onde | Gravidade |
|---|---|---|---|
| 1 | Scene List só lista `Assets/Scenes/SampleScene.unity` (não existe). Em build, `LoadScene` falharia. | `ProjectSettings/EditorBuildSettings.asset:9` | Alta |
| 2 | Botão "voltar ao menu" da Procrastinação chama a cena `"Amanha eu estudo"`, que não existe. O nome certo seria `00_opening`. | `MinigameProcrastinacao.unity:3360` | Média |
| 3 | `skipOpening: 1` pula a abertura. Decidir o valor final com o Said. | `00_opening.unity` (~linha 2935) | Média |
| 4 | Dois modelos de escolha (`ChoiceData` e `ChoiceDefinition`) e três de status (`StatType`, `statId` em string e `PlayerStatus` em %). | Core, `choices/`, `boss/` | Alta (arquitetura) |
| 5 | Nenhum minigame, boss, pausa nem telefone usa `GameManager`/`ApplyChoice`. | vários | Alta (arquitetura) |
| 6 | Comentário desatualizado em `DebtPileView.cs:7` ("debt rules do not exist yet"). | `scripts/hud/DebtPileView.cs` | Baixa |
| 7 | `B12-Debito-e-Exaustao.md:102` cita `Assets/Scripts/Minigame*.cs`. O caminho atual é `Assets/_game/scripts/minigames`. | `Docs/` | Baixa |
| 8 | `templateDefaultScene` aponta para `SampleScene`. | `ProjectSettings.asset:264` | Baixa (inofensivo) |
| 9 | Cenas planejadas (`01_intro` a `04_gym`) não existem. | docs | Informativo |
| 10 | Estados críticos (Gripou, Boiando e Crise) não implementados. Adiados para o B12b. | — | Esperado |

---

## 6. O que falta para fechar o ciclo do jogo

1. **Decidir um modelo de status e um de escolhas.**
2. **Ligar escolha, minigame e `ApplyChoice`:** a escolha abre o minigame, a nota (0 a 1) volta pelo `OnMinigameCompleted` e entra no `ApplyChoice(choice, multiplicador)`.
3. **Ligar `OnFinalDayReached` ao boss** e decidir como os status do jogador entram no combate.
4. **Fluxo de cenas:** abertura, casa, faculdade ou academia, minigame, próximo período, dia final, boss. As cenas de casa, faculdade e academia ainda não existem.
5. **Valores de balanceamento** em aberto (G03): desgaste diário, nomes definitivos das barras, valores de cada escolha, limite da nota baixa, débito máximo visual.
6. **Salvar e continuar:** o estado é serializável, mas não há API de carga.
7. **Arte definitiva** do HUD, menus e telas.

---

## 7. Próximos passos

**Com José (Git e Unity):**
1. Rodar o Test Runner (`Window > General > Test Runner > EditMode > Run All`) e confirmar 70/70.
2. Fechar o Scene List em Build Profiles.
3. Commitar o que falta:
   ```bash
   git add Docs/RESUMO-integracao-e-padronizacao.md Docs/RELATORIO-estado-do-projeto.md
   git commit -m "docs: adiciona resumo e relatório do estado do projeto"
   git add ProjectSettings/EditorBuildSettings.asset
   git commit -m "chore(build): atualiza scene list com as cenas do jogo"
   git push
   ```
4. Abrir o PR `refactor/padronizar-estrutura` → `main` e mergear.
5. Avisar o time: `git pull` na `main` e reabrir a Unity. Quem tem branch própria atualiza antes de continuar.

**Com o time:**
1. Escolher o modelo único de escolhas e status.
2. Corrigir `"Amanha eu estudo"` para `00_opening` e decidir o `skipOpening`.
3. Definir quem faz a ligação minigame → `ApplyChoice` e o fluxo de cenas.

---

## 8. O que não consegui confirmar
- Se os 70 testes passam hoje (não rodei, a Unity pode estar aberta).
- O conteúdo do `stash@{0}`.
- Se o Scene List já foi alterado dentro do Unity (o `git status` mostra `ProjectSettings` sem mudanças, então ainda não foi salvo).
