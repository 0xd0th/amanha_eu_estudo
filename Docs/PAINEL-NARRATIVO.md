# Painel narrativo compartilhado

## Onde editar o visual

Abra `Assets/_game/prefabs/Resources/narrative_panel.prefab` em Prefab Mode. Também há o atalho **Tools > Amanhã eu estudo > Apresentação > Editar painel narrativo compartilhado**.

Todos os contextos antes das escolhas, mensagens de consequência e explicações da faculdade usam esse mesmo prefab. As falas dos personagens continuam usando o balão e os retratos; as respostas dessas conversas mantêm sua apresentação própria.

## Hierarquia

- `Backdrop`: cor, transparência e imagem do fundo da apresentação.
- `Backdrop/Content`: posição e tamanho do conjunto.
- `Content/Title`: fonte, tamanho, cor e alinhamento do título.
- `Content/Body`: fonte, tamanho, cor e alinhamento do texto.
- `Content/OptionalIllustration`: posição e proporção de uma imagem opcional.
- `Content/ResponseViewport`: tamanho da área dos botões e comportamento da rolagem.
- `Content/ResponseViewport/Actions`: espaçamento, alinhamento e organização dos botões, via Vertical Layout Group.
- `Actions/ActionTemplate`: imagem, cor, transição e altura do botão, via Button e Layout Element.
- `ActionTemplate/Label`: fonte, cor, tamanho e alinhamento do texto do botão.

O botão modelo fica visível no prefab para facilitar a edição. Durante o jogo, o modelo é ocultado e suas cópias recebem as opções reais. O código copia seu design; não define de novo fontes, tamanhos ou cores.

## Aplicar no projeto todo

1. Pare o Play Mode e abra o prefab pelo Project ou pelo menu.
2. Altere o visual dos objetos acima, mantendo as referências do componente NarrativePanel.
3. Salve o prefab e teste novamente. As próximas instâncias de todas as telas citadas usam o mesmo design.

Edite o asset do prefab, e não uma cópia temporária criada durante Play. Para alterar a fonte de todos os textos do painel, selecione Title, Body e ActionTemplate/Label e escolha a fonte no componente Text. Esses textos usam o componente UI Text; o restante do jogo pode continuar usando TextMeshPro.

Os títulos, mensagens, imagens de evento e opções são preenchidos pelo catálogo e pelos controladores. O texto do prefab serve como prévia visual; editar essa prévia não muda o roteiro. Alterações no Canvas podem afetar a ordem de exibição; o padrão 5000 mantém o painel acima da apresentação da faculdade.

## Integração

NarrativePanel.Create instancia o prefab de Resources. GameFlowController o utiliza para contextos e consequências; CollegeInteractionView mantém sua própria instância da mesma origem para chegada e escolha da atividade, ocultando-a durante as falas. As instâncias pertencem aos seus respectivos controladores e não aplicam regras de status nem consomem turnos.

Os sprites de cenário, a HUD, o telefone e o balão dos personagens não foram modificados.

## Validação

Foram verificados a propagação de tamanho de fonte e cor do botão em duas instâncias, a rejeição de duplo clique e o fluxo tutorial → contexto → faculdade → quiz → consequência → tarde. As explicações da faculdade foram verificadas sem balão e com a instância do painel na própria cena.

A suíte EditMode final passou com 378 testes, zero falhas. O código e o prefab aplicados na cópia de integração correspondem aos utilizados na validação.
