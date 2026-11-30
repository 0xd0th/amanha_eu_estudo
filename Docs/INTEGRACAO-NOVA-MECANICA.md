# Integração de esqueleto-jogo em nova-mecanica

## Política aplicada

Destino: `refactor/nova-mecanica`, a partir de `b8afc3e`.
Origem: `feature/esqueleto-jogo`, commit `e50daa3`.

O merge registra as duas linhas de histórico e usa nova-mecanica como base do conteúdo. Apenas os tutoriais de esqueleto-jogo e seus adaptadores entram na árvore final. A estratégia de merge preserva a árvore de nova-mecanica antes da importação explícita dos arquivos do tutorial; não depende de haver conflitos de texto para proteger os arquivos.

Sprites, prefabs, cenas, core, catálogo, minigames, configurações da HUD, Packages e ProjectSettings são idênticos a nova-mecanica. Não foram adotadas as mudanças independentes de quiz, academia, boss, nome obrigatório ou exclusão de save dos seis commits exclusivos de esqueleto-jogo.

## Tutorial que prevalece

Importados sem alteração de origem: TutorialConfig, TutorialRule, TutorialView, BossHudTexts e TutorialTests, com seus metadados. O asset `Resources/tutorial.asset` materializa as páginas padrão para edição no Inspector.

O tutorial inicial aparece depois da cutscene e do cartão do primeiro dia, como em esqueleto-jogo. O tutorial antigo no telefone foi removido. As páginas da prova são exibidas pelo BossBridge existente, sem importar a nova HUD de combate ou suas mudanças de regras. O tutorial da prova depende da entrada na prova já configurada no projeto; este merge não conecta assets de boss/finais ausentes na base de nova-mecanica.

Os adaptadores alteram somente o ciclo de abertura/fechamento dos tutoriais, a pausa durante sua exibição e o encaminhamento dos botões. As cenas de faculdade, diálogos, respostas e preenchimento da HUD permanecem na implementação de nova-mecanica.

## Compatibilidade

Havia dois tipos chamados TutorialPage. O tipo contextual de nova-mecanica foi renomeado para ContextualTutorialPage, mantendo os campos serializados; TutorialPage passa a ser o tipo importado. Saves formato 2 continuam funcionando. Carregar um save não marca um novo tutorial como pendente.

A cópia de integração fica em `/Users/saidgomes/Documents/ChatGPT/JOGO/integracao-nova-mecanica`. A pasta original não foi usada para resolver o merge.

## Validação

A compilação e o teste em execução passaram em uma cópia temporária. Foram exercitados: quatro páginas do tutorial, HUD original de nova-mecanica, pausa/retomada, ausência de efeitos e avanço de turno, carregar sem repetir tutorial, cena da faculdade, quiz, consequência e retorno à tarde. O save utilizado foi redirecionado a `/tmp`, sem escrever no save do jogador.

Resultado final: 378 testes EditMode passaram, zero falhas. A auditoria confirmou GUIDs sem colisões nos arquivos importados e igualdade integral das áreas protegidas com o commit b8afc3e de nova-mecanica.
