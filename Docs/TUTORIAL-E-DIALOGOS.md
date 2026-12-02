# Tutorial, diálogos e consequências

## Fluxo do novo jogo

Nome → cutscene “14 DIAS ANTES...” → `01_tutorial` → cartão do dia 1 → tutorial de `feature/esqueleto-jogo` → `02_home` → contexto → ida à faculdade. O tutorial anterior no telefone foi substituído pelo tutorial dessa branch, incluindo sua posição no fluxo.

O tutorial usa cartões de texto com PRÓXIMO, PULAR e COMEÇAR. Nas páginas do HUD, ilumina o próprio prefab compartilhado e apresenta legendas junto às barras e ao calendário. Esc abre a pausa; ao fechar a pausa, o tutorial continua. Não consome turno nem altera os medidores. Continuar não repete o tutorial, mesmo quando o save é da primeira manhã.

## Editar o tutorial

Abra `Assets/_game/data/Resources/tutorial.asset` ou use **Tools > Amanhã eu estudo > Apresentação > Selecionar tutorial**. Edite os títulos, páginas, legendas e botões. `Show Hud` indica as páginas que destacam a HUD.

`TutorialConfig`, `TutorialRule` e `TutorialView` vieram de `feature/esqueleto-jogo`. Os ganchos de início/fim foram adaptados ao controlador de partida de nova-mecanica. O tutorial da prova usa o mesmo apresentador e os textos de `BossHudTexts`; o visual e as regras do boss continuam sendo os de nova-mecanica.

A antiga apresentação `PhoneTutorialView` e seu asset foram removidos. O tutorial contextual opcional continua disponível em `opening_tutorial.asset`, atualmente sem seções. Seu tipo de página foi renomeado para `ContextualTutorialPage`, evitando conflito com `TutorialPage` importado; os campos serializados são os mesmos.

## Conteúdo da partida

O catálogo ativo continua sendo `event_catalog.asset`: 46 eventos, 105 alternativas, 14 conversas e 28 perguntas provisórias importadas dos JSON existentes. A ordem no hub é cartão de turno → contexto → escolhas. Pela manhã, o hub oferece ir ao campus; as conversas e a escolha da atividade da manhã acontecem no campus. Depois de uma atividade, aparece sua consequência narrativa. Conversas e apresentações não consomem turnos nem alteram status.

## Inserir conversas

O catálogo mantém o formato de `Docs/CATALOGO-FORMATO.md`. Edite o JSON autoral em `Docs/mecanica/catalogo.json`; se não existir, o importador usa `Assets/_game/data/catalog/catalogo_provisorio.json`.

Cada conversa usa `dia`, `falas`, `respostas` e `fechamento`. Cada fala usa `quem` e `texto`. Para o protagonista, use `JOGADOR` no campo `quem`; para os demais, os códigos definidos na lista de personagens. Nos textos, `{A}`, `{B}`, `{C}` e `[JOGADOR]` são resolvidos pelo importador/apresentador.

A sequência é: falas iniciais → escolha de uma resposta → falas daquele ramo → fechamento comum. Respostas podem ter um ramo vazio e convergem para o mesmo fechamento. A conversa é marcada como concluída somente depois da última fala. Não cadastre efeitos de status em falas ou respostas; esses efeitos pertencem à decisão de atividade.

Reimporte pelo menu **Tools > Amanhã eu estudo > Importar catálogo** depois de editar o JSON. Alterar somente o JSON não muda automaticamente o asset que a partida utiliza. Evite alterar o asset importado diretamente: uma nova importação substitui seu conteúdo.

## Contexto antes das escolhas

O campo `contexto` do evento é mostrado antes de liberar as alternativas. Ele explica a situação sem antecipar efeitos de status. Depois de confirmado, é lembrado no progresso daquele evento; voltar de uma atividade ou continuar o save não repete um contexto concluído. Mantenha IDs de eventos estáveis.

## Inserir consequências

Preencha `consequencia` em cada alternativa do catálogo. O texto aparece depois de aplicar a atividade, sem antecipar os medidores afetados. Se houver minigame, o jogador vê primeiro seu resultado e depois a consequência narrativa. Um campo vazio pula apenas a mensagem, sem impedir o avanço.

A verificação de derrota continua pertencendo ao núcleo. O fim da partida ou a entrada na prova aguardam a apresentação do resultado, sem aplicar os efeitos novamente. A tela do resultado não dá um turno extra.

## Perguntas da aula

As aulas sorteiam seis perguntas do banco completo classificado por dificuldade, sem repetição dentro da rodada. A ordem das perguntas e das alternativas é embaralhada. Estudo mais alto aumenta a proporção de perguntas difíceis; o débito também aumenta essa proporção e reduz o tempo. O quiz aberto isoladamente usa o mesmo banco, com estudo e débito de prévia configuráveis no Inspector. Perguntas com três alternativas escondem o quarto botão. Veja `QUIZ-ADAPTATIVO.md`.

`QuizManager.cs` substitui o antigo nome de arquivo `MinigameQuiz.cs`, preservando o `.meta` e seu GUID, para corresponder à classe do componente. Não renomeie a classe ou o arquivo sem atualizar o outro.

## Progresso e saves

O save formato 2 recebe um campo opcional `presentation`, sem invalidar os saves antigos. Ele contém IDs de seções de tutorial concluídas, dias de conversas concluídas e IDs de contextos de eventos já lidos. As listas são copiadas ao capturar o save para não compartilhar estado mutável.

Novo jogo limpa o progresso de apresentação e apresenta o tutorial após a cutscene e o cartão da primeira manhã. Continuar restaura as seções e conversas concluídas. Se sair antes de terminar uma seção/conversa, ela recomeça do início; não é salvo o cursor de cada fala. Saves antigos sem esse campo continuam funcionando; carregar uma partida não inicia o tutorial de novo jogo.

O arquivo de save continua sendo escrito somente ao confirmar salvar. A estrutura não altera essa política nem apaga saves existentes.

## Validação e testes

Use **Tools > Amanhã eu estudo > Apresentação > Validar conteúdo da partida**. A revisão não altera arquivos: informa eventos ausentes, alternativas sem texto/consequência, banco insuficiente para a rodada, perguntas inválidas e problemas nas conversas. Ela informa qual catálogo está ativo, evitando confundir o JSON completo com o asset parcial do primeiro dia.

Os novos testes cobrem respostas convergentes, ramos vazios, sequência sem respostas, tutorial contextual/concluído, cópias independentes no save, compatibilidade com formato 2 e detecção de conteúdo incompleto.

## Pontos que continuam de conteúdo e design

- Revisar os nomes e significados dos medidores e os valores provisórios.
- Escrever/revisar as conversas e perguntas finais dos 14 dias.
- Trocar a apresentação provisória por arte final quando desejado.
- Revisar o equilíbrio com jogadores, especialmente estados sem saída.
- Gerar/conectar os assets de prova e finais ainda ausentes. O tutorial não fecha a implementação do boss.

### Verificação desta implementação

Em 29/11/2026, a suíte EditMode passou com **355 testes, zero falhas** em uma cópia temporária do projeto. Também foi exercitado em Play Mode o primeiro dia: tutorial, conversa, contexto, duas perguntas da aula, bônus, consequência, tutorial da tarde, estudo, tutorial da noite, sono e conversa do segundo dia. Foram verificados o bloqueio de escolhas durante a apresentação, a rejeição de cliques repetidos e a ausência de turnos/efeitos adicionais causados por diálogos.

Essa validação não inclui revisão visual da arte nem uma partida completa até o boss. Nenhum gerador de cena ou prefab foi executado no projeto original.

### Histórico: tutorial do telefone substituído na integração

O teste em execução confirmou o novo jogo com telefone instanciado, digitação, cancelamento e nova tentativa, conclusão sem consumir turnos e início da cutscene somente depois do tutorial. A composição foi conferida em imagem renderizada numa cópia do projeto, sem controlar a tela do usuário. O prefab compartilhado foi preservado.

## Cena dedicada e HUD de referência

O tutorial inicial pertence à cena `Assets/_game/scenes/01_tutorial.unity`. Ela contém uma instância completa de `HUD.prefab`, com o mesmo visual de `02_home`, câmera, AudioListener, EventSystem e fundo de home. A comparação com os arquivos salvos confirmou que a HUD de home e o prefab já estavam alinhados; ambos foram preservados sem alteração.

`TutorialSceneController` recebe referências explícitas à HUD, fonte e configuração do tutorial. O apresentador utiliza essa HUD para destacar os medidores, sem desmontar o prefab nem desativar seu controlador. A apresentação pertence à cena e é destruída ao sair. O tutorial da prova mantém a chamada existente ao mesmo apresentador.

`FlowConfig.Tutorial Scene` define a rota. `GoHome` encaminha um novo jogo à cena de tutorial quando há tutorial pendente. O controlador consome essa pendência, mostra o cartão do dia e as páginas; concluir ou pular leva ao hub. A pausa funciona na cena nova. Continuar carrega o hub sem entrar no tutorial. Abrir home diretamente também respeita a pendência inicial; abrir a cena de tutorial diretamente começa uma partida de teste no dia 1.

O hub não cria mais um tutorial sobreposto. O cartão do primeiro dia não é repetido ao entrar em home após o tutorial. Nenhum turno ou efeito é aplicado pela mudança de cena.

A cena dedicada passou nos 378 testes EditMode e no teste em execução: propriedade da apresentação e da HUD na cena nova, quatro páginas, pausa/retomada, nenhum turno/efeito adicional, continuar sem tutorial e percurso faculdade–quiz–consequência–tarde.

## Design dos contextos e consequências

O visual dessas apresentações agora pertence a `Assets/_game/prefabs/Resources/narrative_panel.prefab`. Consulte `PAINEL-NARRATIVO.md` para editar fonte, cores, espaçamentos e botões uma vez e aplicar em todas as instâncias. O campo Font do tutorial contextual antigo não sobrescreve mais o estilo desse painel.
