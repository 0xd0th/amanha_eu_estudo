# Tutorial, diálogos e consequências

## Fluxo do novo jogo

Nome → tutorial do telefone → cutscene “14 DIAS ANTES...” → `02_home` → ir à faculdade → interação no campus → escolha da atividade. “Continuar” não passa pelo tutorial de abertura.

O tutorial instancia o prefab atual `Assets/_game/prefabs/ui/phone_home.prefab`, sem alterar o original. Exibe fundo escurecido, indicadores à esquerda, telefone ao centro, título amarelo e explicações à direita. Os aplicativos são demonstrativos: não aplicam decisões durante a apresentação. Os percentuais do telefone são 50/50/50, compatíveis com o início da partida; o calendário mostra 14 dias.

O texto usa digitação com TextMeshPro. Clique em CONTINUAR, Enter ou Espaço: primeiro revela a frase inteira; depois avança. O último avanço inicia a cutscene. Esc cancela o novo jogo e volta ao menu principal, sem escrever ou apagar o save existente. Durante a partida, Esc continua abrindo a pausa, que oferece voltar ao menu.

## Editar o tutorial

Abra `Assets/_game/data/Resources/phone_tutorial.asset` ou use **Tools > Amanhã eu estudo > Apresentação > Selecionar tutorial**.

- `Phone Prefab`: referência ao telefone compartilhado; suas alterações de sprites serão usadas nas próximas instâncias.
- `Background`: fundo estático substituível.
- `Font`: fonte TextMeshPro; configurada como `pressstart2p_tmp`.
- `Indicator Sprites` e `Indicator Labels`: indicadores e legendas, na ordem psicológico, social, físico, calendário, conteúdo, personagem.
- `Pages`: textos das páginas. Distribua explicações longas entre páginas para manter a leitura confortável.
- `Characters Per Second`: velocidade de digitação; zero revela imediatamente.

`PhoneTutorialView.cs` controla a apresentação e sua composição visual. `TitleScreenView.cs` conecta sua conclusão à cutscene. A conclusão é registrada como `phone_opening` no progresso da partida; um novo jogo apresenta o tutorial novamente.

As antigas explicações contextuais por turno foram desativadas: `opening_tutorial.asset` mantém a lista `sections` vazia. A infraestrutura continua disponível para futuras orientações pontuais, sem repetir a abertura atual.

## Conteúdo da partida

O catálogo ativo continua sendo `event_catalog.asset`: 46 eventos, 105 alternativas, 14 conversas e 28 perguntas provisórias importadas dos JSON existentes. A ordem no hub é cartão de turno → contexto → escolhas. Pela manhã, o hub oferece ir à faculdade; as conversas e a escolha da atividade da manhã acontecem no campus. Depois de uma atividade, aparece sua consequência narrativa. Conversas e apresentações não consomem turnos nem alteram status.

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

As aulas usam as duas perguntas do dia do catálogo importado. O banco está no JSON de perguntas conforme `CATALOGO-FORMATO.md`; há um conjunto provisório para revisão. Perguntas com três alternativas escondem o quarto botão. O quiz aberto isoladamente mantém seu conjunto de demonstração.

`QuizManager.cs` substitui o antigo nome de arquivo `MinigameQuiz.cs`, preservando o `.meta` e seu GUID, para corresponder à classe do componente. Não renomeie a classe ou o arquivo sem atualizar o outro.

## Progresso e saves

O save formato 2 recebe um campo opcional `presentation`, sem invalidar os saves antigos. Ele contém IDs de seções de tutorial concluídas, dias de conversas concluídas e IDs de contextos de eventos já lidos. As listas são copiadas ao capturar o save para não compartilhar estado mutável.

Novo jogo limpa o progresso de apresentação e apresenta o tutorial antes da cutscene. Continuar restaura as seções e conversas concluídas. Se sair antes de terminar uma seção/conversa, ela recomeça do início; não é salvo o cursor de cada fala. Saves antigos sem esse campo continuam funcionando; carregar uma partida não inicia o tutorial de novo jogo.

O arquivo de save continua sendo escrito somente ao confirmar salvar. A estrutura não altera essa política nem apaga saves existentes.

## Validação e testes

Use **Tools > Amanhã eu estudo > Apresentação > Validar conteúdo da partida**. A revisão não altera arquivos: informa eventos ausentes, alternativas sem texto/consequência, aulas sem duas perguntas, perguntas inválidas e problemas nas conversas. Ela informa qual catálogo está ativo, evitando confundir o JSON completo com o asset parcial do primeiro dia.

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

### Revisão do tutorial do telefone

O teste em execução confirmou o novo jogo com telefone instanciado, digitação, cancelamento e nova tentativa, conclusão sem consumir turnos e início da cutscene somente depois do tutorial. A composição foi conferida em imagem renderizada numa cópia do projeto, sem controlar a tela do usuário. O prefab compartilhado foi preservado.
