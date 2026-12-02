# Interações na faculdade

## Fluxo

`02_home` → contexto da manhã → ir ao campus → `03_college_interaction` → chegada com `cenario_facul_1` → conversa com `cenario_facul_2` → respostas abaixo do balão → fechamento comum → escolher a atividade da manhã → aula/atividade → consequência → `02_home` no próximo turno.

No primeiro dia, a aula continua obrigatória. Nos demais, as alternativas do catálogo, incluindo matar aula, são oferecidas depois da conversa no campus. Chegar e conversar não consomem turnos nem mudam barras. O efeito da atividade é aplicado pelo núcleo, uma única vez; em caso de minigame, aguarda seu resultado.

`HubNarrativePresenter` mantém os contextos e eventuais tutoriais pontuais, mas não apresenta mais as conversas da manhã. O clique de uma atividade matinal em `GameFlowController.Choose` abre primeiro a faculdade. `ChooseCollegeActivity` aceita a decisão feita nessa apresentação, sem abrir outra instância de conversa.

## Arte e textos

Edite `Assets/_game/data/Resources/college_interaction.asset` para trocar fundos, balão, HUD, fonte, velocidade e retratos. Todos referenciam assets existentes; não foram duplicadas imagens.

Os diálogos continuam no catálogo JSON e seguem falas → resposta → ramo → fechamento comum. As respostas aparecem abaixo do balão; se excederem a área, a lista permite rolagem. Clique em continuar, Enter ou Espaço revela primeiro a fala completa e depois avança. As respostas só são disponibilizadas depois das falas anteriores.

O retrato é encontrado pelo nome do personagem (`RONALDO`, `FLÁVIO`, `SKY`). `Portrait` é a pose padrão; `Response Portrait` é opcional e passa a ser usado depois de uma resposta do jogador. Sem retrato correspondente, a imagem fica oculta e a fala continua identificada pelo nome, sem atribuir um sprite incorreto.

Ronaldo usa `ronaldo_1` e `ronaldo_2`. Flávio usa `flavio`. SKY usa o antigo `menina_1`, renomeado para `sky.png` com o mesmo `.meta` e GUID. Os demais assets disponíveis são `nakara`, `cara_academia` e `npc_academia`; não foram atribuídos a personagens diferentes automaticamente.

Sky usa o sub-sprite `sky_0` da imagem atual, com a referência do retrato corrigida para seu identificador importado. O PNG e o recorte manual foram preservados.

## Progresso

As conversas concluídas continuam registradas por dia em `PresentationProgress`. Ao voltar de uma aula abortada, a conversa concluída não se repete; o campus libera suas atividades. Um save antigo que já marcou a conversa do dia como concluída também preserva essa conclusão. Se a conversa for interrompida antes do fim, recomeça na próxima visita.

## Testar

Abra `02_home`, dê Play, avance o contexto e escolha IR AO CAMPUS. Para testar os ramos, use dias cuja conversa tenha respostas: o primeiro dia do roteiro atual tem apenas falas. Os sprites e o prefab do telefone, os valores do catálogo e as regras de derrota foram preservados.

## Validação realizada

A suíte EditMode passou com 374 testes. Em Play Mode, foi verificado o primeiro dia e um cenário de segundo dia com resposta ramificada: conversa ausente em casa, chegada ao campus, retrato, digitação, respostas, fechamento, escolha da atividade e só então entrada no quiz. A chegada e a conversa mantiveram os status e o histórico de atividades intactos. A composição foi conferida por uma imagem renderizada na cópia de testes.

## Cena própria e integração diária

A interação deixou de ser uma sobreposição persistente de `02_home`. A cena `Assets/_game/scenes/03_college_interaction.unity` contém `CollegeSceneController`, `GameRootEnsurer`, câmera com AudioListener e EventSystem com Input System. O controlador cria sua apresentação como filha de um objeto da cena; ela é descartada junto com a cena. O `GameRoot` e o estado da partida permanecem compartilhados.

A rota fica no campo `College Scene` de `Assets/_game/data/flow/FlowConfig.asset`. A cena já está habilitada na lista de cenas, mantendo as entradas anteriores. O registrador de cenas também conhece seu nome.

- Aula: `02_home` → `03_college_interaction` → `minigame_quiz` → resultado/consequência → `02_home`, à tarde.
- Atividade sem minigame: `02_home` → `03_college_interaction` → consequência → `02_home`, à tarde.
- Minigame abortado: volta à manhã em `02_home`, sem aplicar a atividade. Uma nova visita ao campus preserva a conclusão da conversa.

Abrir `03_college_interaction` diretamente e dar Play permite testar a interação: sem partida ativa, começa o dia 1. Para validar o percurso diário, comece em `02_home`. Se a cena for aberta durante uma etapa que não é a manhã, retorna ao hub.

A política de save continua por etapa. Continuar carrega o hub da etapa salva; conversas concluídas são preservadas, sem salvar uma atividade pela metade.

Os testes de execução confirmaram ambos os retornos (aula e atividade sem minigame), uma única aplicação dos efeitos, preservação de um único GameRoot e descarte da apresentação ao trocar de cena.

A revisão da cena própria também passou nos 374 testes EditMode. Abrir a nova cena diretamente em Play Mode foi validado nos dois caminhos, incluindo a inicialização dos serviços da partida.

## Fundos orquestrados pelo evento

A cena mantém `BackgroundCanvas/CollegeEntranceBackground` e `BackgroundCanvas/CollegeCampusBackground` como objetos editáveis, com os sprites existentes. Ambos usam referência 1920×1080 e `AspectRatioFitter: Envelope Parent`, igual ao fundo de `02_home`: cobrem a tela preservando a proporção da imagem. Não há esticamento independente em X/Y. O Canvas tem a mesma ordem -10 do fundo do hub.

`CollegeInteractionView` emite as fases Arrival, Dialogue e Activity. `CollegeSceneController` encaminha a fase e o ID do evento atual para `CollegeBackgroundDirector`, que ativa somente o fundo escolhido. O padrão é entrada na chegada e campus na conversa e nas atividades.

Para personalizar um evento, edite `Backgrounds By Event` em `Assets/_game/data/Resources/college_interaction.asset`: preencha `Event Id` (por exemplo, `d03_manha`) e escolha o fundo de cada fase. Sem uma entrada específica, vale o padrão. Para trocar a imagem de um fundo, edite o `Sprite` do objeto correspondente na cena e mantenha seu fitter. O campo `Preview` no diretor permite alternar os fundos no editor sem executar o jogo.

As antigas referências `Arrival Background` e `Conversation Background` no asset de apresentação ficam como referência das artes originais; os objetos da cena são a origem das imagens exibidas.

## Balão somente para falas

Chegada, contexto e instruções usam texto branco sobre uma área de contraste simples, sem balão, nome de interlocutor ou retrato. As falas do catálogo usam o balão, texto preto, nome e retrato do personagem quando disponível. Durante as respostas, a última fala permanece visível e as opções ficam abaixo. Ao passar para a escolha da atividade, o balão e o retrato são ocultados novamente. A digitação continua disponível para as falas.

A revisão dos fundos passou nos 374 testes EditMode e nos dois caminhos de execução da cena (aula e atividade sem minigame). A configuração por evento foi validada inclusive com substituição do padrão em um evento de teste.

## HUD compartilhada com home

A HUD é uma instância completa de `Assets/_game/prefabs/ui/HUD.prefab` na cena da faculdade, com Canvas, CanvasScaler e HudView ativos. Ela não é recriada nem desmontada pela apresentação de diálogos. As conexões com GameManager e suas atualizações de status permanecem ativas durante as interações.

Os ajustes salvos na instância de HUD de `02_home` foram incorporados ao prefab compartilhado. As sobrescritas já aplicadas foram removidas dessa instância, mantendo seu visual e permitindo herdar futuras mudanças no prefab. Somente o bloco dessa instância foi atualizado no arquivo de home; os demais objetos foram preservados.

A comparação verificou hierarquia, posições, tamanhos, escalas, sprites e cores entre a HUD de referência e o prefab. Em execução, a faculdade tem apenas uma HUD ativa e íntegra nos caminhos de aula e atividade sem minigame.

## Prefab de diálogos

O balão, retrato, nome, texto digitado e botões de resposta agora pertencem a `Assets/_game/prefabs/Resources/dialogue_panel.prefab`. O controlador não recria o layout em código. Consulte `DIALOGOS-PREFAB.md` para editar o visual compartilhado. Os dados do roteiro e a seleção de retratos continuam no catálogo e no asset college_interaction; fontes e arte do balão são configuradas no novo prefab.

## Escolhas dentro do campus

O telefone oferece **IR AO CAMPUS**. Depois da chegada e da conversa do dia, o jogador escolhe **ASSISTIR À AULA** ou uma alternativa de matar aula dentro do campus. No primeiro dia, a aula continua obrigatória.

Os quatorze contextos matinais e as consequências das alternativas foram revisados. As opções passam pela cantina, biblioteca, pista, estande no pátio, cineclube, laboratório e jardins. As ações de dormir mais, arrumar o quarto, ajudar em casa e sair pela cidade foram substituídas por atividades no campus. Pausas e trabalho individual também deixam claro que a aula foi perdida.

As alterações estão no JSON de origem e no catálogo ativo. IDs, efeitos nos status, tags, minigames, conversas e atividades dos outros turnos foram preservados. Dormir à noite continua disponível.
