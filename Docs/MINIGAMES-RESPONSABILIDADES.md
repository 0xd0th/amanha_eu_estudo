# Responsabilidades dos minigames

A academia foi separada da apresentação compartilhada. A cena continua sendo `minigame_academia`, integrada ao fluxo diário existente.

## Onde editar

| Arquivo | Responsabilidade |
| --- | --- |
| `Assets/_game/prefabs/minigames/minigame_overlays.prefab` | Somente instruções e resultado comuns. Mantém os ajustes visuais existentes. |
| `Assets/_game/prefabs/minigames/gym_intro.prefab` | Saudação do treinador e seleção do aparelho, extraídas do overlay sem recriar o design. |
| `Assets/_game/prefabs/minigames/skin_academia.prefab` | Apresentação da academia e da barra; não calcula o exercício. |
| `Assets/_game/prefabs/minigames/gym_puller.prefab` | Estado e parâmetros do puxador. |
| `Assets/_game/prefabs/minigames/gym_treadmill.prefab` | Estado e parâmetros da esteira. |
| `Assets/_game/prefabs/minigames/gym_dumbbell.prefab` | Estado e parâmetros dos halteres. |
| `Assets/_game/prefabs/minigames/doomscroll_result.prefab` | Apresentação específica retirada do overlay e preservada para uso futuro. Continua sem utilização pelo fluxo atual. |

## Fluxo

1. `MinigameBridge` conecta o minigame ao fluxo diário, à HUD, à pausa, às instruções e ao resultado. Ao instanciar o overlay, inicializa o Canvas e oculta suas páginas antes de usá-las. Assim, salvar o prefab desativado durante a edição não impede a exibição do resultado nem o início das animações.
2. Um `MinigameDriver` adapta a cena ao contrato comum: preparar, iniciar e comunicar o resultado. `GymMinigameDriver` cuida da academia; `QuizMinigameDriver`, do quiz; `StandardMinigameDriver`, dos minigames com o contrato legado.
3. `MinigameAcademia` coordena a saudação e a escolha. Instancia somente o prefab do aparelho escolhido e encaminha sua conclusão.
4. `GymExerciseMinigame` controla entrada, duração, estado e pontuação do exercício. Cada instância possui suas próprias regras, sem compartilhar estado com outros aparelhos.
5. `GymPressureRules` calcula ganho por pressionamento, queda por segundo e falha na zona vermelha. `GymMachineView` apenas apresenta a máquina escolhida e sua barra.

As três máquinas já usavam a mesma mecânica de pressionar espaço. Essa regra foi preservada e compartilhada em código; os três prefabs têm parâmetros independentes. No Inspector de cada prefab, ajuste duração, ganho por pressionamento, queda por segundo e limites. Uma futura mecânica diferente deve ser implementada no exercício correspondente, mantendo a comunicação por `MinigameBase`.

Os parâmetros antigos de zona vermelha em `MinigameInfo` permanecem por compatibilidade com os dados e o gerador existentes. Durante a partida, quem controla esses limites é o prefab do exercício. `GymConfig` continua definindo saudação, nomes e apresentação dos aparelhos, na ordem puxador, esteira e halteres.

A barra começa vazia: a falha só é habilitada depois de sair da zona vermelha. Nunca sair dela não conta como treino concluído. A conclusão é emitida uma única vez. Nenhuma nova mecânica ou alteração de balanceamento foi introduzida.

## Validação

- Testes de regras: ganho, queda, tempo, limites, pausa sem avanço, falha, conclusão e isolamento entre exercícios.
- Validação dos três aparelhos com os prefabs e a cena carregados no Unity: seleção, criação do exercício, sucesso, falha, reinício e conclusão única.
- Conferência dos objetos comuns do overlay: preservados os 58 blocos de conteúdo e estilo; alteradas somente as referências do controlador e a lista dos filhos removidos.
