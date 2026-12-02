# Academia: preset curto e intenso

Os três prefabs (`gym_dumbbell`, `gym_puller`, `gym_treadmill`) usam:

| Parâmetro do exercício | Antes | Atual |
|---|---|---|
| Tempo Duracao | 30 s | 12 s |
| Press Gain | 0,10 | 0,025 |
| Decay Per Second | 0,05 | 0,08 |

Cada toque de Espaço adiciona 2,5 pontos percentuais; a barra perde 8 pontos por segundo, inclusive nos frames com toque. Segurar a tecla não gera novos apertos. A zona vermelha permanece em 25% e o alvo visual em 65%.

Aumentar `Press Gain` facilita a subida; aumentar `Decay Per Second` exige maior frequência; reduzir `Tempo Duracao` encurta a sessão. Estes parâmetros ficam no componente `GymExerciseMinigame` de cada prefab, não no overlay nem no coordenador da academia.

Validado: um toque e espera não concluem o exercício; uma sequência rápida de aproximadamente 8,6 toques por segundo consegue superar o alvo e concluir. A volta ao vermelho após sair dele continua causando falha. A queda do último frame é limitada ao tempo efetivo restante.

Compilação sem erros e 66 casos de regras passaram. A exigência física de apertos ainda precisa de playtest.
