# Quiz adaptativo

## Rodada

A aula integrada ao fluxo diário (`minigame_aula`) e a prévia de `minigame_quiz` usam o mesmo banco de 28 perguntas: **10 fáceis, 9 médias e 9 difíceis**. São sorteadas **6 perguntas sem repetição dentro da rodada**. Perguntas e alternativas são embaralhadas, preservando a resposta correta. Uma pergunta pode reaparecer em rodadas posteriores. Todos os assuntos do banco podem ser sorteados desde o primeiro dia; o campo `dia` serve para organização editorial.

O banco está em `Assets/_game/data/catalog/perguntas_provisorias.json`, e a cópia usada pelo jogo em `Assets/_game/data/core/event_catalog.asset`. A revisão está em `Docs/QUIZ-REVISAO.md`. Ao alterar o JSON, importe o catálogo pelo menu existente. A classificação é provisória, para revisão da equipe.

## Estudo e débito

- Matar aula: **+1 débito**, na decisão da manhã com a tag `faltar`.
- Estudar: **−1 débito**, em atividades com a tag `estudo`, sem ficar negativo.
- Assistir à aula impede um novo débito; não quita o acumulado.
- Outras atividades mantêm o débito. Ele é salvo, restaurado, zerado no novo jogo e mostrado na pilha de livros da HUD.

O débito é independente da barra de estudo. Seu efeito no sorteio é calculado antes da rodada começar. Os valores de estudo ganhos nessa rodada afetam as próximas.

## Proporções e tempo

Com `s = clamp(estudo / 100, 0, 1)` e `d = clamp(débito / 4, 0, 1)`:

- Peso difícil: `clamp(0,15 + 0,35 × s + 0,35 × d, 0,05, 0,85)`.
- Peso fácil: `clamp(0,50 − 0,35 × s − 0,30 × d, 0,05, 0,95 − peso_difícil)`.
- Peso médio: `1 − peso_fácil − peso_difícil`.

A cada retirada, o jogo sorteia uma dificuldade entre os grupos ainda disponíveis e uma pergunta desse grupo. Se um grupo esgotar, os outros continuam elegíveis. Por serem apenas seis perguntas, a proporção de cada rodada varia: os pesos indicam chances, não quantidades garantidas. Com as configurações padrão, estudo alto aumenta a dificuldade, conforme solicitado.

| Estudo | Débito | Fácil | Médio | Difícil | Tempo por pergunta |
| --- | --- | --- | --- | --- | --- |
| 0 | 0 | 50% | 35% | 15% | 30 s |
| 50 | 0 | 32,5% | 35% | 32,5% | 30 s |
| 100 | 0 | 15% | 35% | 50% | 30 s |
| 50 | 2 | 17,5% | 32,5% | 50% | 24 s |
| 100 | 4 ou mais | 5% | 10% | 85% | 18 s |

O tempo é `30 − 12 × d`, com piso de 18 segundos. A barra visual usa a duração real da pergunta. O tempo reinicia em cada pergunta; esgotá-lo conta como erro e avança para a próxima.

## Pontuação e configuração

A tela mostra acertos sobre seis e o resultado normalizado é `acertos / 6`. O bônus máximo da aula permanece em **+4 estudo**: `arredondar(4 × acertos / 6)`, com metade arredondada para longe de zero. Os resultados possíveis para zero a seis acertos são `0, 1, 1, 2, 3, 3, 4`. Efeitos das escolhas e limites das barras foram preservados. O contrato antigo de duas perguntas continua sendo aceito para históricos e código legado.

Abra `Assets/_game/data/core/balance_config.asset`, em **Rules > Quiz**, para ajustar tamanho da rodada, tempo base/mínimo, débito acumulado/recuperado e fatores de dificuldade. Na cena `minigame_quiz`, o componente `QuizManager` permite definir **Preview Study** e **Preview Debt** para testes isolados; durante a partida, o controlador usa os valores reais.

Saves anteriores sem o campo de débito carregam com zero débito; decisões históricas não são reaplicadas.

## Cena da aula e monitor

O caminho ativo é `03_college_interaction` → **ASSISTIR À AULA** → `minigame_aula`. Essa cena contém uma instância do prefab `skin_aula`, com sala e monitor, e o quiz de seis perguntas. A lógica anterior de manter o foco pressionando espaço não está mais nessa cena.

Na Hierarchy de `minigame_aula`, a base visual está em `skin_aula`. Os objetos `Background`, `Shade` e `Monitor` vêm do prefab. `Monitor/QuizPanel` contém a pergunta e os quatro botões da cena. `Monitor/TimerBar` mostra o tempo restante, esvaziando da direita para a esquerda. A barra usa âncoras proporcionais ao monitor, com margem interna, e reinicia cheia a cada pergunta. O objeto `Time` fica oculto: a aula não exibe o cronômetro numérico. A cena configura o quiz; o prefab continua responsável pelo visual compartilhado. O Canvas da `skin_aula` tem `GraphicRaycaster` para receber cliques nos botões; não remova esse componente ao editar o prefab. Alterar o prefab afeta sua instância, respeitando os ajustes locais de posicionamento, texto e tamanho.

A configuração `data/minigames/minigame_aula.asset` não instancia outra skin durante a partida, evitando duplicar o monitor. Suas instruções agora orientam a clicar na resposta. `minigame_quiz` foi preservada como cena independente, com o mesmo sistema de perguntas e o visual anterior.
