| Área                | Evidência no repositório                                                               | O que falta para a proposta atual                                                                                              |
| ------------------- | -------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------ |
| Núcleo e calendário | `GameManager`, `GameRules`, `GameState`, três turnos e 14 dias configurados            | Modelo final dos atributos, efeitos atômicos, extremos e fluxo de eventos                                                      |
| Escolhas de regras  | `ChoiceData`, dez assets em `data/game_rules/choices`                                  | Identificação por dia/evento; importar o roteiro novo e resolver duplicação com `ChoiceDefinition`                             |
| Escolhas visuais    | `ChoiceController`, `PhoneChoiceView`, cartões e exemplo                               | Remover previsão de atributos e aplicar efeitos reais ao estado central                                                        |
| Telefone            | `PhoneHomeController`, `PhoneAppTile`, perfis de disponibilidade e `phone_home.prefab` | Status reais, rotas dos apps e mudança de contexto por dia/turno                                                               |
| Abertura            | Vídeo, tela preta, título, menu, skip de desenvolvimento e cutscene                    | Garantir início único da sessão e testar fluxo completo                                                                        |
| HUD                 | Barras, calendário, retrato e dívida; prefab ligado ao núcleo antigo                   | Quatro medidores provisórios, alertas nos dois extremos e uso no telefone                                                      |
| Academia            | Minigame de espaço/slider, duração e evento de resultado                               | Retorno ao fluxo, bônus correto e proteção contra finalização repetida                                                         |
| Aula                | Minigame de foco usando espaço                                                         | A versão atual não é o quiz de duas perguntas definido para a aula                                                             |
| Quiz                | Perguntas, alternativas e cronômetro                                                   | Classe/arquivo, banco de conteúdo, duas perguntas, resultado e integração                                                      |
| Procrastinação      | Desvio de notificações, colisão, foco e acessibilidade local                           | Não está no contrato de resultado dos outros minigames; uso no MVP é opcional                                                  |
| Boss                | Combate por turnos, ataques, habilidades e efeitos                                     | Questões integradas, estudo como dificuldade e encerramento definitivo da batalha                                              |
| Testes              | 44 métodos `[Test]` de regras e 26 de HUD                                              | Atualizar expectativas antigas e testar os novos fluxos; não executados nesta revisão                                          |
| Arte                | Cenários de casa/faculdade/academia, personagens, telefone, ícones, fontes e boss      | Mapear A/B/C, completar telas e reparar referências; arte existente não implica visual final                                   |
| Áudio/animações     | `intro.mp4`; pastas de áudio e animação                                                | Não foram encontrados arquivos próprios em `audio/music`, `audio/sfx` ou animações nessas pastas; animações por código existem |

## Situação das cenas

Os caminhos abaixo são relativos a `Assets/_game/scenes/`.

|Cena|Conteúdo identificado|Pendência principal|
|---|---|---|
|`00_opening.unity`|Abertura, menu e `NewGameCutsceneController`; conclusão chama `01_init_screen`|Verificar novo jogo, limpeza/reinício de sessão e execução em build|
|`01_init_screen.unity`|Instância de `phone_home.prefab`, menus antigos preservados|Rotear aplicativos, ligar estado/HUD e corrigir referências locais|
|`choice_prototype.unity`|Escolhas sobrepostas/aditivas com placeholders|Acoplar ao telefone e às regras, ocultar atributos afetados|
|`B02_DebugScene.unity`|Núcleo e HUD de depuração|Ferramenta de teste, não rotina final do jogador|
|`B08_HudTestScene.unity`|Núcleo, depuração e instância de `HUD.prefab`|Atualizar para o modelo novo e reutilizar na sessão|
|`MinigameAula.unity`|Foco com espaço, slider e timer|Substituir no fluxo de aula pelo quiz ou arquivar como protótipo|
|`MinigameQuiz.unity`|Quatro alternativas e timer|Consertar classe/arquivo e padronizar início/resultado/retorno|
|`MinigameAcademia.unity`|Desafio de espaço e progresso|Integrar ao turno da tarde e ao cálculo único dos efeitos|
|`MinigameProcrastinacao.unity`|Jogador, notificações, pausa e opções|Decidir uso opcional; não bloquear MVP por este minigame|
|`Chefe.unity`|`TurnBasedManager`, HUD e habilidades|Adaptar à prova e conectar vitória/derrota aos finais|
|`jogatina.unity`|Botões/cartões de ações arrastáveis|Protótipo sem rotina diária conectada; não confundir com a sessão principal|

**Build atual:** `ProjectSettings/EditorBuildSettings.asset` habilita apenas `00_opening` e `01_init_screen`. Não basta adicionar todas as cenas: incluir as necessárias à partida e manter cenas de depuração fora da distribuição.

## Divergências prioritárias encontradas

1. `StatType` contém `Health`, `Intelligence` e `Psychological`, sem `Social`. `StatCount` é 3. O modelo proposto usa três medidores de equilíbrio mais estudo, mas seus nomes finais ainda precisam ser confirmados.
2. `GameConfig.asset` começa todos os atributos em 60 e aplica −5 diário em cada um. A proposta usa `[50, 50, 50, 30]` e não aplica desgaste adicional fora dos eventos.
3. `GameRules.ApplyChoice` altera um atributo de cada vez e interrompe no mínimo. A proposta exige somar os efeitos da decisão antes de verificar os extremos; estudo em zero não deve causar derrota.
4. `ApplyChoice` avança sempre o período. Eventos extras e minigames precisam de controle para não consumir dois turnos nem transformar o evento extra em um quarto turno.
5. Dívida de estudo e exaustão existem, mas não foram adotadas como recursos adicionais obrigatórios no modelo v0.1. Decidir sua retirada do fluxo ou conversão, evitando dois sistemas acadêmicos simultâneos.
6. `ChoiceCardView.Bind` revela nomes/ícones dos atributos afetados. Isso conflita com a decisão de efeitos ocultos.
7. O telefone exibe três valores demonstrativos; o evento `onAppSelected` do prefab não tem callbacks persistentes e não foi encontrado assinante C# que roteie os apps. O núcleo é chamado principalmente pelo `DebugHud`, não pela rotina real.
8. `MinigameQuiz.cs` declara `QuizManager`; `ArrastarAcao.cs` declara `DraggableAction`. Verificar importação e anexação desses componentes no Unity e alinhar nomes preservando os `.meta`. Não é, por si só, prova de erro de compilação C#.
9. O quiz substitui a lista de perguntas no `Start` por três perguntas fixas e não publica um resultado para o fluxo central. `MinigameAula` e `MinigameAcademia` publicam resultado; não foi localizado consumidor de gameplay desse resultado.
10. O boss lê `PlayerStatus`, com vitalidade/força/inteligência independentes do `GameState`. Vitória e derrota atualmente atualizam mensagens; falta terminal de batalha e encaminhamento aos finais.
11. A análise de GUIDs, incluindo pacotes locais, encontrou quatro referências de assets não resolvidas em `01_init_screen` e um GUID não resolvido no prefab do telefone. Três referências da cena correspondem aos antigos `opt_acess`, `opt_config` e `opt_sair`; o prefab ainda usa `rounded_panel`, removido localmente. O quarto GUID da cena precisa ser identificado: `435b286b66ad642c1816cbb19ee3b49d`.
12. Um botão legado de `01_init_screen` chama `BeginNewGame` com `m_Target: {fileID: 0}`. Corrigir ou remover a ligação e confirmar se o objeto deve continuar desativado.

## Divisão para duas pessoas

**Pessoa A:** regras, estado central, sequência de dias, carregamento/retorno de cenas, integração e boss.

**Pessoa B:** telefone/HUD, escolhas visuais, diálogos, dados narrativos, minigames e apresentação.

**Revisão:** a outra pessoa revisa cada entrega. A integração de cada tarefa pertence ao seu responsável; não deixar todas as conexões para o fim.

Cada uma deve trabalhar em sua branch. Evitar editar simultaneamente a mesma cena, prefab ou asset serializado. Combinar o contrato de dados antes de dividir o conteúdo. Assets/pastas próprios em `snake_case`; scripts/classes e objetos da hierarquia em `PascalCase`; preservar GUIDs e nomes especiais do Unity.

## Checklist — 25 entregas

### T01 — Fechar o contrato de design e os medidores · 0% (0/3)

**Responsável:** A, decisão com B. **Prioridade:** P0. **Dependências:** nenhuma. **Peso:** 4%.

- [ ] **Lógica:** confirmar quantidade/nomes, extremos de cada barra, estado inicial, relação estudo/boss, combo experimental e destino da dívida/exaustão. Registrar que não há 2× nem previsão dos efeitos.
- [ ] **Sprites:** aprovar rótulos e representação de cada medidor; reutilizar os ícones existentes somente após mapear seu significado.
- [ ] **Conexão:** publicar o mesmo contrato para núcleo, HUD, telefone, escolhas e boss; revisar a mecânica com os dois responsáveis antes de migrar os dados.

### T02 — Sanear as referências e componentes existentes · 0% (0/3)

**Responsável:** B. **Prioridade:** P0. **Dependências:** nenhuma. **Peso:** 4%.

- [ ] **Lógica:** alinhar nomes de classe/arquivo do quiz e arraste, revisar callbacks vazios e conferir assemblies/compilação sem sobrescrever as alterações locais.
- [ ] **Sprites:** reparar os GUIDs ausentes do telefone usando as imagens novas ou recuperando referências corretas; conferir cena e prefab, não apenas a instância visível.
- [ ] **Conexão:** abrir as 11 cenas no Unity, verificar componentes/referências ausentes e registrar o que é protótipo, depuração ou gameplay; não apagar protótipos sem avaliar dependências.

### T03 — Migrar o cálculo matemático central · 0% (0/3)

**Responsável:** A. **Prioridade:** P0. **Dependências:** T01. **Peso:** 4%.

- [ ] **Lógica:** migrar `StatType/GameState/GameRules/GameConfig` para o contrato final, aplicar efeitos atômicos, extremos dos medidores, estudo sem derrota e bônus/combos explícitos; remover desgaste duplicado.
- [ ] **Sprites:** atualizar a apresentação de depuração com todos os medidores identificados, sem exigir arte nova, para inspecionar seus limites.
- [ ] **Conexão:** adaptar assinantes e dados antigos; testar valores iguais a 0/100, ultrapassagem, deltas repetidos e estudo em ambos os limites sem vitória/derrota automática.

### T04 — Criar a sessão única e o gerenciamento de cenas · 0% (0/3)

**Responsável:** A. **Prioridade:** P0. **Dependências:** T03. **Peso:** 4%.

- [ ] **Lógica:** manter um estado único entre telefone, atividades e boss; novo jogo reinicia tudo e a transição não recria o estado nem duplica gerenciadores.
- [ ] **Sprites:** revisar o uso dos fundos/transições existentes ao carregar e retornar; nenhuma tela deve expor elementos da cena anterior involuntariamente.
- [ ] **Conexão:** implementar carregamento, retorno e limpeza de cenas/minigames com um EventSystem ativo e inscrições de eventos sem duplicação; restaurar pausa/tempo ao reiniciar.

### T05 — Unificar os dados de escolhas e eventos · 0% (0/3)

**Responsável:** A. **Prioridade:** P0. **Dependências:** T01, T03. **Peso:** 4%.

- [ ] **Lógica:** definir uma fonte de verdade entre `ChoiceData` e `ChoiceDefinition`, com IDs, dia, etapa, alternativas, deltas, tipo de atividade, resultado e condições de combo.
- [ ] **Sprites:** permitir referências opcionais de cenário/retrato na apresentação, sem revelar por elas quais barras serão alteradas; dados de regras não devem depender de sprites obrigatórios.
- [ ] **Conexão:** criar adaptador/importador validado para o catálogo v0.1; rejeitar IDs inválidos e oferecer os mesmos dados ao telefone, diálogos, execução e histórico.

### T06 — Orquestrar os 14 dias e os três turnos · 0% (0/3)

**Responsável:** A. **Prioridade:** P0. **Dependências:** T04, T05. **Peso:** 4%.

- [ ] **Lógica:** executar manhã → tarde → noite por 14 dias; cada atividade consome um turno e eventos extras não consomem turno; após a última noite, encaminhar à prova.
- [ ] **Sprites:** apresentar dia/turno com os elementos de calendário existentes e transição breve, sem depender de telas provisórias de debug.
- [ ] **Conexão:** atualizar contexto do telefone, abrir atividade correta, aguardar conclusão e aplicar consequências uma única vez antes de avançar.

### T07 — Consolidar abertura, menu e primeira cutscene · 67% (2/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T02, T04. **Peso:** 4%.

- [x] **Lógica:** há sequência implementada de vídeo/tela preta/título/menu, skip de desenvolvimento e cutscene com avanço de texto (`OpeningController`, `OpeningDevelopmentOptions`, `NewGameCutsceneController`).
- [x] **Sprites:** há vídeo `intro.mp4`, arte de abertura/despertador e fontes no projeto para essa apresentação; a revisão visual final ocorre na conexão.
- [ ] **Conexão:** validar em Play/build o novo jogo completo até a primeira manhã, sessão reiniciada, clique repetido bloqueado e ausência de callbacks inválidos; testar reinício após derrota/final.

### T08 — Integrar a tela inicial do telefone · 0% (0/3)

**Responsável:** B. **Prioridade:** P0. **Dependências:** T02, T05, T06. **Peso:** 4%.

- [ ] **Lógica:** reutilizar perfis/tiles e liberar apps por dia, turno e evento; rotas de configuração/acessibilidade/sair não consomem turnos e ações de atividade não podem disparar duas vezes.
- [ ] **Sprites:** finalizar os ícones/dock/mão/telefone em edição local e remover referências quebradas ou placeholders que não serão usados na versão jogável.
- [ ] **Conexão:** ligar `AppSelected` ao fluxo central e substituir os três 60% demonstrativos pelos medidores do contrato final, sempre atualizados após retornar de uma atividade.

### T09 — Adaptar cartões para escolhas de efeitos ocultos · 0% (0/3)

**Responsável:** B. **Prioridade:** P0. **Dependências:** T05, T08. **Peso:** 4%.

- [ ] **Lógica:** reaproveitar seleção única e bloqueios, remover a geração de ícones/rótulos de impactos antes da decisão e mostrar texto narrativo do resultado depois da confirmação.
- [ ] **Sprites:** integrar `choice_card.prefab` à tela do telefone, ajustar fonte e área rolável, remover a mão/moldura provisórias duplicadas quando o telefone hospedeiro já as fornece.
- [ ] **Conexão:** entregar a seleção ao executor de eventos, aplicar os efeitos no núcleo e só então liberar a próxima etapa; não aplicar efeitos pelo Inspector e pelo evento C# simultaneamente.

### T10 — Atualizar HUD e feedback dos extremos · 0% (0/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T01, T03, T08. **Peso:** 4%.

- [ ] **Lógica:** atualizar `HudView/HudConfig` para todos os medidores, alertas baixos e altos somente nas barras de equilíbrio e estudo alto como benefício; adaptar retrato para distância dos extremos.
- [ ] **Sprites:** reutilizar barras/calendário/retrato, completar o indicador de estudo e distinguir avisos com texto/forma além de cor, respeitando o telefone.
- [ ] **Conexão:** usar os eventos/estado reais em novo jogo, mudança de turno e retorno; decidir retirada ou conversão da pilha de dívida para não exibir um recurso inexistente no design.

### T11 — Implementar o tutorial da primeira manhã · 0% (0/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T06, T09, T10, T13. **Peso:** 4%.

- [ ] **Lógica:** explicar os limites, estudo/boss, navegação e efeitos ocultos; liberar apenas faculdade como atividade inicial, obrigar a aula e permitir escolha arriscada à tarde sem derrota inevitável imediata.
- [ ] **Sprites:** montar destaques, balões e instruções legíveis com a arte de UI disponível, sem revelar os efeitos das alternativas seguintes.
- [ ] **Conexão:** tutorial usa a mesma rotina de gameplay, termina sem consumir turno extra e é reiniciado corretamente em novo jogo.

### T12 — Construir conversas e apresentação da faculdade · 33% (1/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T05, T06. **Peso:** 4%.

- [ ] **Lógica:** implementar diálogo convergente, um roteiro por manhã e oportunidade específica de faltar nos dias 2–14; respostas de conversa não alteram status por si só.
- [x] **Sprites:** estão disponíveis os três cenários da faculdade e a biblioteca de personagens para compor a apresentação; ainda precisam ser mapeados e montados na conexão.
- [ ] **Conexão:** mapear A/B/C, montar a apresentação com retratos/balões e encaminhar à aula ou à atividade específica sem aplicar a mesma consequência duas vezes.

### T13 — Transformar o quiz na atividade de aula · 33% (1/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T02, T05, T06. **Peso:** 4%.

- [ ] **Lógica:** substituir perguntas fixas no `Start` por banco editável, selecionar duas por aula, controlar tempo e emitir acertos de 0 a 2 uma única vez; decidir e registrar se dificuldade varia nas aulas ou apenas no boss.
- [x] **Sprites:** existe a cena de quiz com pergunta, timer e quatro controles de alternativa aproveitáveis como base visual; não significa layout final aprovado.
- [ ] **Conexão:** trocar a atividade de foco com espaço pelo quiz no fluxo, aplicar estudo básico +2 por acerto e retornar à tarde sem depender de fechar a cena manualmente.

### T14 — Concluir a atividade de academia · 0% (0/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T05, T06. **Peso:** 4%.

- [ ] **Lógica:** reaproveitar o desafio existente, definir critério de conclusão, zerar estado ao iniciar e proteger início/fim contra repetição; converter a nota ao bônus adotado, sem multiplicar todos os ganhos automaticamente.
- [ ] **Sprites:** montar o cenário/equipamentos existentes e revisar instruções, espaço, barra e resultado na composição final; conferir animação e duração.
- [ ] **Conexão:** abrir a partir da tarde, emitir resultado, aplicar efeito base do evento e bônus de pressão uma única vez, limpar objetos e retornar à noite.

### T15 — Implementar estudar em casa · 33% (1/3)

**Responsável:** A. **Prioridade:** P1. **Dependências:** T05, T06. **Peso:** 4%.

- [ ] **Lógica:** executar estudo como escolha com resultado e animação breve, sem minigame obrigatório nem espera propositalmente longa; guardar a atividade para o combo noturno.
- [x] **Sprites:** o fundo `art/screens/home/cenario_casa_1.png` e elementos de computador/diálogo estão disponíveis para reaproveitar; a composição e animação ainda não foram montadas.
- [ ] **Conexão:** aplicar o evento específico daquele dia, atualizar estudo/barras e avançar à etapa seguinte sem iniciar o minigame de procrastinação por obrigação.

### T16 — Implementar convivência, descanso e alternativas noturnas · 0% (0/3)

**Responsável:** A. **Prioridade:** P1. **Dependências:** T05, T06, T09. **Peso:** 4%.

- [ ] **Lógica:** executar atividades contextuais de convivência à tarde e sono/alternativa à noite; aplicar valores por evento, inclusive festas diferentes e o combo aprovado; não implementar 2×.
- [ ] **Sprites:** montar apresentações reutilizáveis com telefone, personagens, fundos de casa e variações econômicas para festas/encontros; identificar os fundos ainda faltantes antes de encomendar arte.
- [ ] **Conexão:** atualizar barras, apresentar consequência e avançar corretamente de dia; horários e retorno ao telefone sempre vêm do estado central.

### T17 — Implementar os quatro eventos extras · 0% (0/3)

**Responsável:** A. **Prioridade:** P1. **Dependências:** T05, T06, T09. **Peso:** 4%.

- [ ] **Lógica:** disparar uma vez nos dias 3, 6, 9 e 12 entre tarde e noite; avaliar extremos após a decisão sem avançar o turno.
- [ ] **Sprites:** reaproveitar janela de conversa/notificação e retratos, apresentando cada evento sem exigir uma cena ou sprite exclusivo por alternativa.
- [ ] **Conexão:** usar o mesmo executor de escolhas, registrar evento consumido e impedir repetição ao reabrir o telefone ou retornar de uma cena.

### T18 — Cadastrar e revisar o conteúdo dos 14 dias · 0% (0/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T01, T05, T12. **Peso:** 4%.

- [ ] **Lógica:** importar/revisar os 46 pontos e 105 alternativas experimentais; completar contextos, respostas, textos de resultado e efeitos por evento; valores v0.1 não são aprovação final de balanceamento.
- [ ] **Sprites:** associar retratos, fundos e elementos existentes a cada situação e produzir uma lista finita das artes faltantes; não pedir um sprite para cada combo matemático.
- [ ] **Conexão:** validar IDs, dias, turnos, referências e condições; percorrer os 14 dias com o catálogo carregado na rotina real. As 568 combinações são casos de teste, não 568 cenas ou assets obrigatórios.

### T19 — Implementar game over pelos extremos e reinício · 0% (0/3)

**Responsável:** A. **Prioridade:** P1. **Dependências:** T03, T04, T09. **Peso:** 4%.

- [ ] **Lógica:** registrar qual medidor e qual extremo encerrou a sessão, bloquear novas escolhas e interromper transições/minigames; estudo nunca dispara esta derrota.
- [ ] **Sprites:** criar tela reutilizável com variação de texto/ilustração para os extremos, mantendo humor coerente e botões de reinício/menu legíveis.
- [ ] **Conexão:** abrir a apresentação uma vez após calcular a decisão completa; reiniciar limpa histórico, atributos, flags, inscrições e cenas, incluindo derrota na última noite.

### T20 — Conectar o estudo à entrada da prova · 0% (0/3)

**Responsável:** A. **Prioridade:** P1. **Dependências:** T01, T06, T18. **Peso:** 4%.

- [ ] **Lógica:** aprovar fórmula/faixas de dificuldade por estudo; estudo 0 continua vencível e 100 facilita sem vitória automática; remover dependência conflitante de dívida e de força/vitalidade separadas, conforme contrato.
- [ ] **Sprites:** apresentar início da avaliação e dificuldade por linguagem visual/narrativa, sem transformar estudo 100 em alerta de perigo.
- [ ] **Conexão:** consumir o estado ao terminar o dia 14, carregar boss uma única vez e congelar o calendário de preparação durante a batalha.

### T21 — Adaptar o combate para quiz + turnos · 33% (1/3)

**Responsável:** A. **Prioridade:** P1. **Dependências:** T13, T20. **Peso:** 4%.

- [ ] **Lógica:** reaproveitar turnos/HUD do boss, integrar perguntas, acerto/erro/tempo e dificuldade; implementar estado terminal que cancele ataques/corrotinas após vitória ou derrota; revisar o uso de sorte no combate com a equipe.
- [x] **Sprites:** há composição de boss em `Chefe.unity`, barras e imagens de efeitos disponíveis para reaproveitamento; falta validar a apresentação com as perguntas.
- [ ] **Conexão:** substituir leitura isolada de `PlayerStatus` pelo contrato aprovado e publicar resultado único para os finais, sem continuar atacando após a batalha terminar.

### T22 — Produzir os dois finais e o resumo da partida · 0% (0/3)

**Responsável:** B. **Prioridade:** P1. **Dependências:** T19, T21. **Peso:** 4%.

- [ ] **Lógica:** apresentar final de aprovação e de reprovação, resumo dos medidores e escolhas marcantes; ambos são encerramentos completos, distintos do game over antecipado.
- [ ] **Sprites:** montar duas sequências cômicas com arte reaproveitada ou nova quando necessária, títulos/créditos e botões de retorno.
- [ ] **Conexão:** receber o resultado do boss sem mudar o histórico, permitir novo jogo/menu e limpar a sessão anterior ao recomeçar.

### T23 — Unificar pausa, opções, fonte, áudio e acessibilidade · 0% (0/3)

**Responsável:** B. **Prioridade:** P2. **Dependências:** T08, T10, T13, T14. **Peso:** 4%.

- [ ] **Lógica:** reaproveitar o PauseManager e fechar um conjunto viável de controles: volume, contraste, legibilidade e redução das animações; não considerar os ícones como prova de funcionamento das opções.
- [ ] **Sprites:** revisar Press Start 2P, tamanhos/contraste, foco de teclado e sprites acessíveis; adicionar música/efeitos mínimos ou registrar a decisão de escopo sobre áudio.
- [ ] **Conexão:** fazer os atalhos do telefone abrirem as opções reais e aplicar preferências/pausa em todas as cenas; restaurar `Time.timeScale` ao sair/reiniciar e pausar timers corretamente.

### T24 — Atualizar testes e balancear a partida · 0% (0/3)

**Responsável:** A, sessões de teste com B. **Prioridade:** P1. **Dependências:** T03–T06, T18–T22. **Peso:** 4%.

- [ ] **Lógica:** atualizar os 70 testes existentes para as regras finais e cobrir efeitos atômicos, limites, estudo, combos, eventos sem turno, reinício, seleção repetida e resultados de minigame.
- [ ] **Sprites:** testar leitura das pistas, alertas, resultados, fontes e tempo de animação com pessoas; registrar se entendem a derrota e conseguem melhorar sem consultar a tabela de efeitos.
- [ ] **Conexão:** executar partidas completas e simulações, testar rotinas repetitivas/alternadas e estados sem saída, medir duração próxima de 20 minutos e registrar evidências de execução, não apenas existência de testes.

### T25 — Preparar e validar a versão distribuível · 0% (0/3)

**Responsável:** A. **Prioridade:** P1. **Dependências:** T02, T07–T24. **Peso:** 4%.

- [ ] **Lógica:** gerar build no alvo definido, sem falhas de compilação ou dependência de ferramentas Editor; manter o skip de abertura restrito ao desenvolvimento e registrar versão/limitações.
- [ ] **Sprites:** revisar resolução, proporção, importação de pixel art, fonte, vídeo e ausência de referências visuais quebradas na versão compilada.
- [ ] **Conexão:** configurar Scene List/Build Profile e provar o fluxo menu → cutscene → tutorial → rotina → prova → finais e a rota alternativa de game over/reinício no executável; excluir cenas de depuração da distribuição.

## Ordem de trabalho para a dupla

|Marco|Pessoa A|Pessoa B|Resultado para revisar juntos|
|---|---|---|---|
|1 — Contrato e saneamento|T01 e T03|T02 e inventário visual para T10/T12|Mesmos medidores, dados e referências válidas|
|2 — Um dia completo|T04–T06|T08–T09, com T07 em paralelo após T04|Telefone → atividade → consequência → próximo turno|
|3 — Primeira manhã jogável|Suporte ao executor e T19|T10, T12, T13 e T11|Tutorial e aula funcionando com status reais|
|4 — Rotina e conteúdo|T15–T17|T14 e T18|14 dias percorríveis, eventos e combos|
|5 — Partida com começo e fim|T20–T21|T22–T23|Prova, dois finais, opções e reinício|
|6 — Entrega|T24–T25|Revisão de conteúdo/arte e testes de T24–T25|Executável validado com evidências|

Começar por uma fatia de **um dia completo**, usando dados e arte provisórios. Não esperar escrever todos os diálogos ou produzir todas as imagens para testar o ciclo real.

## Fora do checklist principal até decisão de escopo

- Salvar/continuar a partida entre execuções: há dados serializáveis, mas não foi localizado sistema completo de persistência. O escopo principal acima cobre reinício e estado entre cenas; se continuar for obrigatório, criar tarefa própria e recalcular pesos.
- Minigame de procrastinação e cartões arrastáveis de `jogatina`: reaproveitáveis, porém não exigidos pela mecânica atual de estudo como escolha com animação breve.
- Relações individuais com A/B/C, rotas narrativas extensas e consequências adiadas entre dias: exigem regras adicionais; não são automaticamente cobertas pelo medidor social.
- Renomeação geral de arquivos: tratar separadamente depois do saneamento, preservando `.meta`, caminhos de código e carregamento de cenas. Não é necessário refazer a estrutura inteira para entregar a partida.

## Como atualizar esta lista

Marcar um item somente quando seu texto estiver atendido. Atualizar `N/3` e o percentual da tarefa. Depois contar as 75 caixas para o progresso global e as tarefas com três itens para as entregas completas. Se o contrato mudar, registrar a alteração e recalcular o escopo; não aumentar a porcentagem apenas removendo requisitos silenciosamente.

Os pontos de decisão e a importação do catálogo ficam condicionados ao fechamento de T01: os quatro medidores e os valores v0.1 ainda são uma proposta, não uma migração autorizada nesta auditoria.