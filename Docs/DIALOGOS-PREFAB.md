# Design compartilhado dos diálogos

Abra `Assets/_game/prefabs/Resources/dialogue_panel.prefab` em Prefab Mode ou use **Tools > Amanhã eu estudo > Apresentação > Editar diálogos compartilhados**.

## O que editar

- `Frame/Character`: tamanho, posição e proporção do retrato.
- `Frame/Speaker`: fonte, tamanho, cor e alinhamento do nome.
- `Frame/SpeechBubble`: sprite, tamanho, posição e cor do balão.
- `Frame/Dialogue`: fonte, tamanho, cor e área do texto digitado.
- `Frame/Hint`: estilo da indicação de avançar/revelar.
- `Frame/Responses`: tamanho da área de respostas e rolagem.
- `Frame/Responses/Content`: espaçamento e alinhamento, pelo Vertical Layout Group.
- `Content/ResponseTemplate`: imagem, cor, tamanho e transição dos botões, pelo Button e Layout Element.
- `ResponseTemplate/Label`: fonte, tamanho e alinhamento do texto das respostas.

O modelo de resposta fica visível no prefab para facilitar a edição; é ocultado nas instâncias de jogo. O controlador instancia cópias dele e preenche somente seus textos e ações. Não redefine fonte, cores, dimensões ou espaçamentos.

Salve o prefab fora do Play Mode e execute novamente para aplicar o design às conversas. Nomes, falas, respostas e retratos continuam vindo do catálogo e de `college_interaction.asset`; os textos e o retrato presentes no prefab são apenas uma prévia visual.

A fonte do balão, nome, dicas e respostas passa a ser definida nos respectivos componentes TextMeshPro do prefab. O campo Font antigo de college_interaction não sobrescreve essa configuração. A arte do balão também é editada diretamente em SpeechBubble.

## Comportamento preservado

CollegeInteractionView mantém a chegada ao campus, digitação, clique para revelar e avançar, respostas convergentes, progresso por dia e encaminhamento para a atividade. A apresentação pertence à cena da faculdade e é descartada ao sair dela. A HUD e os fundos continuam como objetos da própria cena; não fazem parte do prefab dos diálogos.

Explicações e mensagens de consequência continuam em `narrative_panel.prefab`, sem balão. Este prefab é usado somente para a apresentação das falas dos personagens e suas respostas.

## Validação

Foi exercitado o fluxo de tutorial, contexto, chegada à faculdade, falas digitadas, avanço, escolha da atividade, quiz, consequência e retorno à tarde com os prefabs compartilhados.
