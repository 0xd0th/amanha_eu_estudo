# Balanceamento: bem-estar mental e variedade de escolhas

Implementado em 02/12/2026. Este documento atualiza a interpretação de P e os valores do catálogo provisório. Auditorias antigas descrevem versões anteriores.

## Multiplicador de intensidade para playtest

O preset atual usa `balance_config.asset > rules > consequenceMultiplier = 2.5`. Antes desta alteração, os valores eram aplicados em 1×. Alterar para 3 ou 4 acelera ainda mais os ganhos e perdas; voltar a 1 restaura a intensidade base. O ajuste cobre eventos, bônus de minigame, combos e repetição, nas quatro áreas. Os valores originais do catálogo são preservados; arredondamento simétrico para o inteiro mais próximo, com metades afastadas de zero. O histórico registra os efeitos já multiplicados, sem aplicar a intensidade duas vezes.

Exemplos: −4 → −10; +6 → +15; +10 → +25. As simulações e a rota de referência descritas abaixo correspondem ao preset base de 1×, antes deste ajuste de playtest.

## Significado das barras

- F: físico/repouso; P: bem-estar mental; S: social; E: estudo.
- Aumento de P representa melhora do bem-estar. Cobrança e desgaste reduzem P.
- F, P e S continuam provocando derrota nos extremos (valor bruto ≤ 0 ou ≥ 100), conforme a regra de jogo adotada. A barra mental não mede pressão.
- E varia de 0 a 100 e não causa derrota. O estudo acumulado mantém a ligação existente com a prova.

## Escolhas e progressão

Os efeitos foram definidos por evento nos dois arquivos do catálogo. Não há multiplicador oculto adicional: a progressão dos dias 1–3, 4–9 e 10–14 já está nos valores.

Das 105 alternativas, 37 afetam uma das três áreas, 43 afetam duas e 25 afetam três, antes de combos, repetição e bônus. Estudo é contabilizado separadamente.

Exemplo da primeira tarde, no formato [F, P, S, E]:

| Escolha | Efeito base |
|---|---|
| Estudar | [0, −4, 0, +6] |
| Academia | [−6, +4, 0, 0] |
| Conhecer a turma | [0, 0, +6, 0] |

A academia concluída acrescenta +2 de bem-estar mental. A festa do dia 9 tem custo mental; a despedida curta do dia 13 melhora o bem-estar. Os efeitos respeitam o contexto de cada evento.

Os eventos importantes recebem avisos nas manhãs dos dias 2, 5, 8 e 11. Os textos do primeiro dia explicam a regra de repetição antes de ela poder disparar.

## Repetição

A partir da terceira escolha seguida da mesma atividade no mesmo turno, aplicar também:

| Rotina | Turno comparado | Efeito adicional |
|---|---|---|
| Estudar | Tarde | [0, −4, −3, 0] |
| Dormir cedo | Noite | [0, 0, −4, 0] |
| Socializar | Noite | [−4, −2, 0, 0] |

Aulas e eventos extras não interrompem a sequência de outro turno. Fazer outra atividade no turno comparado interrompe a sequência. O custo é fixo da terceira repetição em diante, não cresce indefinidamente. O histórico existente preserva a sequência ao salvar/carregar.

A configuração fica em `balance_config.asset > rules > repetitionRules`. O cálculo passa pelo `DecisionResolver`, então aplicação da decisão, histórico e pista de hover usam a mesma regra.

## Verificação

Executados 50 casos de teste do Core, incluindo terceira repetição, interrupção da sequência, histórico clonado, prévia sem mutação e bônus mental da academia: 50 passaram.

Simulações executadas com as regras reais, os 14 dias, seed 20261202, acerto de 3/6 nas aulas e academia concluída:

| Estratégia | Resultado |
|---|---|
| Aula + estudar + dormir | Derrota no dia 5, bem-estar mental baixo |
| Aula + academia + dormir | Derrota no dia 11, físico baixo |
| Aula + encontros + socializar | Derrota no dia 4, social alto |
| Escolher conforme a distância das barras ao centro | Chega à prova: [53, 48, 61, 100] |
| 20.000 rotas aleatórias | 1.657 sobrevivem: 8,285%; dia médio de encerramento 8,84 |

A rota de referência está em `balanceamento_rota_referencia.json`. É um teste de viabilidade, não uma garantia de dificuldade para jogadores reais; requer playtest com desempenho variável no quiz.

O explorador exato antigo compacta estados sem guardar sequências. Ele agora informa explicitamente que não suporta o preset com repetição, em vez de gerar resultados incorretos. Para este preset, usar simulações com o histórico completo (`RouteSimulator`/`MatchRules`).

## Cronômetro do quiz (atualização)

A rodada mantém seis questões e usa um único orçamento inicial de 30 segundos, reduzido até 18 pelo débito de estudo. Trocar de questão não reinicia o tempo. Acertar soma 2 segundos ao saldo; errar desconta 3 imediatamente. A contagem pausa durante o feedback de cor e na pausa do jogo. Chegar a zero encerra a rodada com os acertos obtidos e o total original de seis questões. A barra representa o saldo em relação ao tempo inicial; bônus acima do tempo inicial são preservados e aparecem como barra cheia.

Os ajustes por resposta ficam no Inspector do `QuizManager`. O orçamento inicial e a redução por débito ficam em `balance_config.asset > rules > quiz`.
