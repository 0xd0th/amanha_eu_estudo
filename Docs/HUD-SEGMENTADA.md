# HUD com dez quadrados

Cada medidor usa o sprite vazio como fundo fixo e dez imagens de UI sobre a área interna. O ícone e a moldura continuam visíveis em zero. Não foi importada a referência preenchida `STORYBOARD - MODELOS-5.png`.

## Assets importados

- `Assets/_game/art/ui/hud/barra_psicologica_vazia.png`: modelo 6, quadrados `#F3898B`.
- `Assets/_game/art/ui/hud/barra_social_vazia.png`: modelo 8, quadrados `#102B42`.
- `Assets/_game/art/ui/hud/barra_fisica_vazia.png`: modelo 9, quadrados `#490100`.

Importação como Sprite Single, Point, sem mipmaps e sem compressão. Os arquivos anteriores foram preservados; o HUD passa a referenciar os novos vazios.

## Funcionamento

`SegmentedBarMath.Fill` calcula `clamp(valor / 10 - indice, 0, 1)`, com índice de 0 a 9. Cada célula representa dez pontos: 25 resulta em dois quadrados completos e metade do terceiro. O preenchimento parcial cresce da esquerda para a direita, mantendo o espaço entre os quadrados.

`SegmentedBarFill` posiciona os dez filhos `Segment01` a `Segment10`. O campo `Spacing` tem padrão de 3 unidades de UI: o intervalo é fixo, igual nas três barras, sem redistribuição fracionada. O preenchimento parcial não desloca as células. São imagens de UI sólidas, sem PNG adicional. Sua largura varia com o preenchimento; quando completas, largura e altura são iguais. `Segment Area` no `HudConfig` define a área segura, normalizada em relação ao sprite, sem invadir o ícone ou a moldura.

`StatBarView` mantém `SetInstant`, `AnimateTo` e `OnFillAnimationCompleted`. A animação usa os quadrados, sem arredondar para dezenas. Valores exibidos ficam limitados à faixa configurada, 0–100; isso não altera os status nem as regras de derrota do núcleo. As cores dos quadrados permanecem exatamente como configuradas, sem o escurecimento de alerta da barra antiga.

## Prefabs e configuração

- `Assets/_game/prefabs/ui/StatBar.prefab`: contém o fundo e os dez quadrados serializados.
- `Assets/_game/prefabs/ui/HUD.prefab`: mantém o layout e configura cada medidor com a arte correspondente.
- `Assets/_game/data/game_rules/HudConfig.asset`: arte vazia, cor e área interna por medidor.

Telas que configuram `StatBarView` com esse `HudConfig`, incluindo resultados de minigames, usam o novo preenchimento. Sprites e percentuais próprios do telefone não foram alterados. Ilustrações estáticas do tutorial continuam independentes da HUD funcional.

O menu **Tools > Amanhã eu estudo > HUD > Aplicar barras segmentadas** reaplica esta configuração aos dois prefabs; use-o quando quiser reconstruir essa configuração padrão. Ajustes autorais de cor/área podem ser feitos diretamente no `HudConfig`; o menu restaura os padrões descritos acima.

## Verificação

374 testes EditMode passaram, incluindo distribuição dos 0–100 pontos, limites, preenchimento parcial, dez células no prefab, cores exatas e preservação da arte em zero. A prévia renderizada conferiu as três barras em 0, 25, 55 e 100 numa cópia isolada do projeto.

## Alerta de extremos

As três barras de status piscam em **0–20%** e **80–100%**, incluindo 20 e 80. O intervalo é calculado proporcionalmente ao mínimo/máximo configurados. O alerta usa o valor mostrado durante a animação e cessa quando ele retorna à faixa central. Preenchimento, ícone e arte vazia recebem o efeito, mantendo o alerta visível mesmo em 0%.

A HUD e os resultados de todas as atividades usam `StatBarView` e o mesmo `HudConfig.asset`. Ajustes: margem por extremo (20%), `Blink Speed` e `Low Min Brightness`. A barra de estudo não pisca: seus extremos não causam derrota.
