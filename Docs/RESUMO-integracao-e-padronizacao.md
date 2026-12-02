# Resumo: integração das branches e padronização da estrutura

Registro do que foi feito, das decisões e dos motivos. Período: 19 a 20/11/2026.
Repositório: `github.com/0xd0th/amanha_eu_estudo` · Unity 6 (6000.6.0f1), URP 2D.

---

## 1. Ponto de partida

### 1.1 Situação do repositório
- A `feature/B12-debito-exaustao` estava sincronizada com o GitHub (0 à frente, 0 atrás) e 20 commits à frente da `main`.
- A `main` estava parada em 04/11. Nenhuma feature tinha sido mergeada nela.
- Havia trabalho paralelo de outras pessoas que a B12 não continha:

| Branch | Autor | O que tem |
|---|---|---|
| `options` (contém `main-menu`) | Said | Menu, splash, vídeo de intro, escolhas pelo telefone, estrutura `_game` |
| `feature/acessibilidade-e-menus` (contém `Minigames-juntos`) | Samuel | Menu de pausa, modo daltônico, sprites dos minigames |
| `BossAlfa2` | Davi | Boss, turnos, log com fila, gerenciador de tempo |
| `integracao-minigames` | 0xd0th | Minigames Academia e Quiz (commit "Sprint 2 - Evandro") |

### 1.2 Três organizações de pasta convivendo
| Local | Origem | Característica |
|---|---|---|
| `Assets/_Project/` | B02/B08/B12 | `asmdef`, namespaces, testes, nomes em PascalCase |
| `Assets/_game/` | Said | Convenção documentada, `snake_case`, sem namespaces |
| Raiz solta de `Assets/` | Minigames e boss | `Scripts/`, `Scenes/`, `Sprite/`, nomes com espaço e acento |

Além disso, dois sistemas paralelos que fazem a mesma coisa:
- **Escolhas:** `ChoiceData` (nosso, `StatDelta`/`PeriodMask`) e `ChoiceDefinition` (Said, `statId` em texto).
- **Status:** `GameState`/`StatType` (nosso) e `PlayerStatus` (boss).

---

## 2. Parte 1: integração (branch `integracao/tudo-junto`)

### 2.1 Decisão: branch nova, não a B12
Os merges foram feitos numa branch criada a partir da B12.
**Por quê:** a B12 era a única referência limpa do trabalho do José. Se um merge desse errado, bastava apagar a branch nova.

### 2.2 Lista mínima de merges (e por que não eram 5)
- `main-menu` já está dentro de `options`, então não precisava de merge próprio.
- `Minigames-juntos` já está dentro de `feature/acessibilidade-e-menus`.
- `integracao-minigames` precisava, porque o commit do Evandro não estava em nenhuma outra branch.
- Usar sempre `origin/<branch>`: a `integracao-minigames` local estava 1 commit atrás do remoto.

### 2.3 Ordem escolhida
1. `integracao-minigames`: pequena, quase só arquivos novos.
2. `feature/acessibilidade-e-menus`: toca a mesma cena (`MinigameAula`); o conflito aparece cedo.
3. `options`: isolada em `_game`, `ProjectSettings` e docs.
4. `BossAlfa2`: a mais arriscada (renomeia a `SampleScene`), por último para poder abortar só ela.

### 2.4 Conflitos e como foram resolvidos
| Merge | Arquivo | Conflito | Resolução |
|---|---|---|---|
| acessibilidade | `MinigameAula.unity` | `m_AnchoredPosition` de um elemento: `{-277, 102}` (Evandro) vs `{0, 50}` (Samuel) | Ficou a do Samuel (mexeu na UI dessa cena depois). É só posição, ajustável no Unity. |
| options | `iet-framework/Settings.json` | `DisplayWelcomeDialogOnStartup` `true` vs `false` | Ficou `false` (versão do Said, janela de boas-vindas só atrapalha). |
| BossAlfa2 | `Assets/Scripts.meta` | Dois GUIDs diferentes para a mesma pasta | Ficou o GUID já existente. Ninguém referencia o GUID de uma pasta. |

Observação: a `BossAlfa2` **renomeou** `SampleScene` para `Chefe`. O git não deu conflito, mas o Build Settings continuou apontando para a cena antiga (tratado na Fase 5).

### 2.5 Verificação pós-merge
- Todas as branches ficaram com 0 commits faltando em relação à integração.
- Nenhuma classe C# com nome duplicado, nenhum GUID de `.meta` duplicado.
- O `00_opening` já vem com `skipOpening: 1` (atalho do Said para desenvolvimento). O vídeo só toca desmarcando `Skip Opening` no Canvas. Não era bug do merge.

### 2.6 Resultado
PR `integracao/tudo-junto` → `main`, mergeado. A `main` passou a ter tudo.

---

## 3. Parte 2: padronização (branch `refactor/padronizar-estrutura`)

### 3.1 Decisões de método
| Decisão | Motivo |
|---|---|
| Integrar na `main` **antes** de mexer nas pastas | Mover pastas muda o caminho de quase todo arquivo. Antes da integração, toda branch aberta conflitaria com tudo. |
| Reorganizar numa branch + PR, não direto na `main` | A `main` é compartilhada; uma fase com problema se corrige sem afetar ninguém. |
| Uma fase por commit | Se algo quebrar, desfaz-se só aquela fase. |
| Mover sempre `arquivo` + `arquivo.meta` juntos, com o Unity **fechado** | O Unity guarda a identidade do asset no `.meta` (GUID). Mantendo o GUID, cenas e prefabs continuam apontando certo. |
| Não mexer na lógica do código dos colegas | Só texto de caminho, e só em arquivos do José. |
| Verificar por GUID após cada fase | Comparação automática dos GUIDs antes e depois: nenhum asset perdido, nenhuma referência quebrada. |
| O assistente não faz commit | O José roda `git add` / `commit` / `push` e fica com o controle do histórico. |

### 3.2 Fase 1: cenas
- 6 cenas de `Assets/Scenes/` → `Assets/_game/scenes/`.
- **Deixei no lugar** `B02_DebugScene`, `B08_HudTestScene` e `choice_prototype`, porque o código de menu de Editor grava essas cenas por caminho fixo. Isso foi resolvido na Fase 4.
- Nomes **não** foram renomeados, porque cenas são carregadas por nome (`PauseManager`).

### 3.3 Fase 2: scripts da raiz
| Destino | Conteúdo |
|---|---|
| `scripts/minigames/` | `MinigameBase`, `MinigameAula`, `MinigameProcrastinacao`, `MinigameAcademia`, `MinigameQuiz`, `PlayerProcrastinacao`, `SpawnerNotificacoes`, `NotificacaoItem` |
| `scripts/boss/` | `ArrastarAcao`, `TurnBasedManager`, `PlayerStatus`, `GerenciadorDeTempo` |
| `scripts/ui/` | `PauseManager` |
| `prefabs/minigames/` | `NotificacaoPrefab` |

O destino de `PlayerStatus` e `GerenciadorDeTempo` é provisório: se o Davi disser que são do jogo inteiro, vão para `scripts/core/`.

### 3.4 Fase 3: sprites
- 19 imagens movidas para `art/screens/boss/`, `art/minigames/aula/`, `art/minigames/procrastinacao/` e `art/ui/hud/placeholder/`.
- Renomeadas para `snake_case` (`Sala de aula.png` → `sala_de_aula.png`, etc.). Seguro porque cenas e prefabs referenciam por GUID e nenhum código carrega sprite por nome.
- **Única edição de código:** `B08Menu.cs`, 1 constante com o caminho dos placeholders do HUD.

### 3.5 Fase 4: fusão de `_Project` em `_game`
| De `_Project` | Para `_game` |
|---|---|
| `Scripts/Core` | `scripts/core` |
| `Scripts/UI` | `scripts/hud` |
| `Scripts/DebugTools` | `scripts/debug_tools` |
| `Scripts/Editor` | `scripts/editor_tools` |
| `Tests/EditMode` | `tests/edit_mode` |
| `Data` | `data/game_rules` (com `choices/`) |
| `Prefabs/UI` | `prefabs/ui` |
| `Scenes` | `scenes` |

**Decisão mais importante da fase:** o HUD e os menus **não** foram para `scripts/ui` e `scripts/editor`, embora essas pastas já existissem.
**Por quê:** um `.asmdef` agrupa todos os scripts dentro da pasta num assembly próprio. O `asmdef` do HUD em `scripts/ui` teria engolido `PauseManager` e `OpeningController` e eles deixariam de compilar. Daí as pastas `hud` e `editor_tools`, dedicadas.

`data/game_rules` ficou separada de `data/choices` do Said porque são dois sistemas de escolhas diferentes e misturá-los na mesma pasta confundiria.

**Edições de código (12 linhas, só texto de caminho):**
- `B02Menu.cs`: 4 linhas
- `B08Menu.cs`: 6 linhas
- `B12Menu.cs`: 1 linha

Nomes de arquivo (`Choice_*.asset`, `HUD.prefab`, cenas B02/B08) foram mantidos: os menus criam esses arquivos **por nome**, e renomear faria o menu duplicar tudo.

### 3.6 Fase 5: documentação e Scene List
- `estrutura.md`, `choices_readme.md` e `organizacao_assets.json` foram para `Docs/`.
- `estrutura.md` atualizado com as cenas reais, a lista real de pastas, a regra do `asmdef` e a lista de caminhos fixos no código.
- Removida a pasta vazia `Assets/Minigames`.
- Scene List do Build Profiles a ser montada no Unity (Unity 6: `File > Build Profiles`). Cena 0: `00_opening`. Ficam de fora as cenas de teste B02 e B08.

---

## 4. Estrutura final

```
Assets/
├── _game/
│   ├── animations/  art/  audio/  video/
│   │   art/: characters, fonts, minigames/{aula,procrastinacao},
│   │         screens/{boss,college,gym,home,opening}, ui/{hud,menus}
│   ├── data/        choices (telefone) · game_rules (regras, com choices/) · dialogue · game_settings
│   ├── prefabs/     characters · interactables · minigames · ui
│   ├── scenes/      todas as cenas
│   ├── scripts/     core · hud · debug_tools · editor_tools · ui · choices
│   │                minigames · boss · editor · dialogue · gameplay
│   └── tests/edit_mode/
├── Settings/  "TextMesh Pro"/  "UI Toolkit"/  Welcome/     (Unity e pacotes, não mexer)
Docs/    B02, B08, B12, estrutura.md, choices_readme.md, organizacao_assets.json, este resumo
```

---

## 5. Pontos de atenção e pendências

### 5.1 Precisam de decisão do time
1. **Dois sistemas de escolhas** (`ChoiceData` vs `ChoiceDefinition`) e **dois de status** (`GameState` vs `PlayerStatus`). A reorganização só os separou por pasta. O jogo precisa de um só de cada.
2. **Botão "voltar ao menu"** do `MinigameProcrastinacao` (`MinigameProcrastinacao.unity:3360`) carrega a cena `"Amanha eu estudo"`, que não existe. Provavelmente deveria ser `00_opening`. Cena do Samuel.
3. **`Duvida.webp`** (186 bytes, ninguém usa): perguntar ao Davi se pode sair.
4. **Nomes de cena fora do padrão** (`MinigameAula`, `Chefe`, `jogatina`...): só renomear depois de conferir todo `LoadScene` por nome, em código e em eventos de cena.
5. **Cenas de teste B02/B08** continuam com PascalCase por causa dos menus de Editor. Dá para renomear editando as constantes `ScenePath`.
6. **Skip Opening**: o atalho `skipOpening: 1` na `00_opening` é do Said. Combinar o valor que fica no repositório.

### 5.2 Menores
- Avisos `CS0618` (APIs obsoletas do Unity 6) em `PauseManager`, `ChoiceSceneInput` e `MenuPlaceholderBuilder`. Não quebram nada.
- Cada pessoa nomeava sprites de um jeito. Os 5 do boss ainda têm nomes sem significado (`gemini_generated_image_...`, `whatsapp_image_...`).
- Os `.csproj` na raiz são gerados pelo Unity e não ficam no git; é normal aparecerem na pasta.

---

## 6. Lições e dicas

- **Mover assets só com o `.meta`:** mover `.png` sem o `.meta` faz o Unity gerar um GUID novo e quebrar todas as referências. Sempre os dois juntos, Unity fechado.
- **`git mv` ou `mv` + `git add -A`:** o git detecta renomeações pelo conteúdo, então o histórico de cada arquivo se mantém (`R` no `git status`).
- **Conflito em arquivo `.unity`/`.prefab`:** se for um valor só (posição, flag), dá para resolver à mão. Se forem muitos, é melhor escolher uma versão e refazer a alteração pequena dentro do Unity.
- **Antes de cada commit:** abrir o Unity, ver o Console sem erro vermelho, rodar a cena afetada e só então `git add`.
- **Checagem de integridade:** comparar os GUIDs do commit anterior com os atuais (nenhum sumido, referências intactas) é o teste mais barato para provar que uma reorganização não quebrou nada.
- **`.DS_Store`** já está no `.gitignore` (linha 117, veio da `options`).

---

## 7. Próximos passos
1. Terminar o Scene List e commitar (`ProjectSettings/EditorBuildSettings.asset`).
2. Abrir o PR `refactor/padronizar-estrutura` → `main` e avisar o time.
3. Pedir a todos que atualizem as branches a partir da `main` depois do merge.
4. Resolver os pontos da seção 5.1 em conjunto com o time.
