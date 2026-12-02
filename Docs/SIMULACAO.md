# simulação do catálogo

Catálogo: `provisorio_v1`. Sorteio com semente 20261129, 1 acerto por aula e academia concluída.

## critérios do §12

| | esperado | observado | situação |
|---|---|---|---|
| a | aula + estudar + dormir: dia 5, noite, social no extremo baixo | extra 1: dia 5, noite, social no extremo baixo; extra 2: dia 5, noite, social no extremo baixo | ok |
| b | aula + academia + dormir: dia 10, tarde, psicológico no extremo baixo | extra 1: dia 10, tarde, psicológico no extremo baixo; extra 2: dia 10, tarde, psicológico no extremo baixo | ok |
| c | aula + encontros + saídas: dia 5, tarde, social no extremo alto | extra 1: dia 5, tarde, social no extremo alto; extra 2: dia 5, tarde, social no extremo alto | ok |
| d | existe rota com E=100 que chega à prova sem bônus de minigame | melhor E = 100 | ok |
| e | sobrevivência aleatória entre 3% e 10% (provisório) | 1185 de 20000 = 5.93% | ok |
| f | nenhum estado sem saída, ou justificado | 376470 de 20453112 (1.84%); o mais distante de um extremo está a 7 pontos | NÃO FECHA |
| dia1 | nenhuma alternativa do dia 1 causa derrota imediata | 0 derrota(s) em 62 decisões possíveis | ok |

## derrotas no sorteio (20 mais frequentes)

| dia | etapa | medidor | lado | rotas |
|---|---|---|---|---|
| 6 | noite | físico | extremo baixo | 1572 |
| 9 | tarde | físico | extremo baixo | 1548 |
| 7 | tarde | físico | extremo baixo | 1243 |
| 9 | noite | físico | extremo baixo | 1158 |
| 6 | extra | físico | extremo baixo | 930 |
| 9 | extra | físico | extremo baixo | 798 |
| 10 | tarde | físico | extremo baixo | 672 |
| 8 | noite | físico | extremo baixo | 668 |
| 9 | manhã | físico | extremo baixo | 665 |
| 6 | tarde | físico | extremo baixo | 574 |
| 8 | tarde | físico | extremo baixo | 498 |
| 6 | noite | social | extremo alto | 462 |
| 11 | tarde | físico | extremo baixo | 455 |
| 12 | noite | físico | extremo baixo | 379 |
| 8 | manhã | físico | extremo baixo | 331 |
| 11 | noite | físico | extremo baixo | 323 |
| 11 | manhã | físico | extremo baixo | 315 |
| 12 | manhã | físico | extremo baixo | 305 |
| 13 | tarde | físico | extremo baixo | 299 |
| 5 | tarde | físico | extremo baixo | 298 |

## estados sem saída

376470 de 20453112 estados alcançáveis. Distância do medidor mais próximo de um extremo (0 ou 100):

| distância | estados |
|---|---|
| 1 | 183489 |
| 2 | 123784 |
| 3 | 46976 |
| 4 | 17853 |
| 5 | 3102 |
| 6 | 1160 |
| 7 | 106 |

Primeiro caso: dia 4, tarde, F=1, P=48, S=77. Rota: d01_manha/aula, d01_tarde/academia, d01_noite/social, d02_manha/aula, d02_tarde/academia, d02_noite/social, d03_manha/faltar, d03_tarde/academia, d03_extra/coordenar, d03_noite/social, d04_manha/faltar.

## rota de referência (sem bônus de minigame)

| dia | etapa | escolha | F | P | S | E |
|---|---|---|---|---|---|---|
| 1 | manhã | aula | 47 | 53 | 48 | 33 |
| 1 | tarde | estudar | 45 | 58 | 45 | 41 |
| 1 | noite | dormir | 53 | 53 | 42 | 41 |
| 2 | manhã | aula | 48 | 55 | 39 | 43 |
| 2 | tarde | estudar | 47 | 58 | 33 | 49 |
| 2 | noite | dormir | 51 | 54 | 30 | 49 |
| 3 | manhã | faltar | 46 | 59 | 28 | 50 |
| 3 | tarde | academia | 40 | 57 | 31 | 50 |
| 3 | extra | coordenar | 36 | 60 | 34 | 53 |
| 3 | noite | dormir | 41 | 55 | 31 | 53 |
| 4 | manhã | faltar | 38 | 49 | 31 | 51 |
| 4 | tarde | estudar | 37 | 54 | 26 | 56 |
| 4 | noite | social | 33 | 51 | 32 | 55 |
| 5 | manhã | aula | 29 | 53 | 29 | 57 |
| 5 | tarde | estudar | 26 | 55 | 24 | 63 |
| 5 | noite | dormir | 33 | 48 | 20 | 63 |
| 6 | manhã | faltar | 33 | 45 | 26 | 61 |
| 6 | tarde | academia | 28 | 42 | 27 | 61 |
| 6 | extra | refazer | 21 | 44 | 29 | 66 |
| 6 | noite | dormir | 27 | 39 | 25 | 66 |
| 7 | manhã | aula | 25 | 43 | 20 | 68 |
| 7 | tarde | academia | 17 | 43 | 25 | 68 |
| 7 | noite | dormir | 24 | 35 | 24 | 68 |
| 8 | manhã | aula | 20 | 39 | 19 | 73 |
| 8 | tarde | estudar | 19 | 41 | 13 | 82 |
| 8 | noite | dormir | 25 | 36 | 7 | 82 |
| 9 | manhã | aula | 24 | 39 | 4 | 86 |
| 9 | tarde | encontro | 17 | 39 | 13 | 91 |
| 9 | extra | recusar | 15 | 40 | 6 | 92 |
| 9 | noite | dormir | 19 | 36 | 3 | 92 |
| 10 | manhã | aula | 16 | 37 | 2 | 96 |
| 10 | tarde | academia | 9 | 33 | 8 | 96 |
| 10 | noite | dormir | 16 | 27 | 7 | 96 |
| 11 | manhã | aula | 11 | 28 | 6 | 100 |
| 11 | tarde | academia | 5 | 24 | 10 | 100 |
| 11 | noite | dormir | 15 | 16 | 6 | 100 |
| 12 | manhã | aula | 10 | 21 | 5 | 100 |
| 12 | tarde | academia | 4 | 17 | 11 | 100 |
| 12 | extra | apresentar | 2 | 18 | 15 | 100 |
| 12 | noite | dormir | 8 | 12 | 10 | 100 |
| 13 | manhã | aula | 3 | 17 | 6 | 100 |
| 13 | tarde | academia | 1 | 15 | 8 | 100 |
| 13 | noite | dormir | 5 | 11 | 5 | 100 |
| 14 | manhã | faltar | 6 | 4 | 1 | 100 |
| 14 | tarde | academia | 2 | 4 | 4 | 100 |
| 14 | noite | social | 1 | 1 | 14 | 100 |

## rotina: aula + estudar + dormir

| dia | etapa | escolha | F | P | S | E |
|---|---|---|---|---|---|---|
| 1 | manhã | aula | 47 | 53 | 48 | 35 |
| 1 | tarde | estudar | 45 | 58 | 45 | 43 |
| 1 | noite | dormir | 53 | 53 | 42 | 43 |
| 2 | manhã | aula | 48 | 55 | 39 | 47 |
| 2 | tarde | estudar | 47 | 58 | 33 | 53 |
| 2 | noite | dormir | 51 | 54 | 30 | 53 |
| 3 | manhã | aula | 48 | 57 | 27 | 57 |
| 3 | tarde | estudar | 47 | 59 | 24 | 62 |
| 3 | extra | coordenar | 43 | 62 | 27 | 65 |
| 3 | noite | dormir | 48 | 57 | 24 | 65 |
| 4 | manhã | aula | 45 | 60 | 21 | 70 |
| 4 | tarde | estudar | 44 | 65 | 16 | 75 |
| 4 | noite | dormir | 52 | 60 | 12 | 75 |
| 5 | manhã | aula | 48 | 62 | 9 | 79 |
| 5 | tarde | estudar | 45 | 64 | 4 | 85 |
| 5 | noite | dormir | 52 | 57 | 0 | 85 |

## rotina: aula + academia + dormir

| dia | etapa | escolha | F | P | S | E |
|---|---|---|---|---|---|---|
| 1 | manhã | aula | 47 | 53 | 48 | 35 |
| 1 | tarde | academia | 42 | 51 | 51 | 35 |
| 1 | noite | dormir | 50 | 46 | 48 | 35 |
| 2 | manhã | aula | 45 | 48 | 45 | 39 |
| 2 | tarde | academia | 40 | 44 | 50 | 39 |
| 2 | noite | dormir | 44 | 40 | 47 | 39 |
| 3 | manhã | aula | 41 | 43 | 44 | 43 |
| 3 | tarde | academia | 35 | 39 | 47 | 43 |
| 3 | extra | coordenar | 31 | 42 | 50 | 46 |
| 3 | noite | dormir | 36 | 37 | 47 | 46 |
| 4 | manhã | aula | 33 | 40 | 44 | 51 |
| 4 | tarde | academia | 28 | 37 | 48 | 51 |
| 4 | noite | dormir | 36 | 32 | 44 | 51 |
| 5 | manhã | aula | 32 | 34 | 41 | 55 |
| 5 | tarde | academia | 27 | 28 | 41 | 55 |
| 5 | noite | dormir | 34 | 21 | 37 | 55 |
| 6 | manhã | aula | 32 | 27 | 36 | 60 |
| 6 | tarde | academia | 27 | 22 | 37 | 60 |
| 6 | extra | refazer | 20 | 24 | 39 | 65 |
| 6 | noite | dormir | 26 | 19 | 35 | 65 |
| 7 | manhã | aula | 24 | 23 | 30 | 69 |
| 7 | tarde | academia | 16 | 21 | 35 | 69 |
| 7 | noite | dormir | 23 | 13 | 34 | 69 |
| 8 | manhã | aula | 19 | 17 | 29 | 76 |
| 8 | tarde | academia | 16 | 12 | 31 | 76 |
| 8 | noite | dormir | 22 | 7 | 25 | 76 |
| 9 | manhã | aula | 21 | 10 | 22 | 82 |
| 9 | tarde | academia | 13 | 7 | 23 | 82 |
| 9 | extra | confirmar | 10 | 9 | 27 | 80 |
| 9 | noite | dormir | 14 | 5 | 24 | 80 |
| 10 | manhã | aula | 11 | 6 | 23 | 86 |
| 10 | tarde | academia | 4 | 0 | 29 | 86 |

## rotina: aula + encontros + saídas

| dia | etapa | escolha | F | P | S | E |
|---|---|---|---|---|---|---|
| 1 | manhã | aula | 47 | 53 | 48 | 35 |
| 1 | tarde | encontro | 45 | 49 | 56 | 35 |
| 1 | noite | social | 41 | 50 | 63 | 34 |
| 2 | manhã | aula | 36 | 52 | 60 | 38 |
| 2 | tarde | encontro | 35 | 53 | 69 | 39 |
| 2 | noite | social | 30 | 51 | 76 | 35 |
| 3 | manhã | aula | 27 | 54 | 73 | 39 |
| 3 | tarde | encontro | 25 | 55 | 80 | 42 |
| 3 | extra | coordenar | 21 | 58 | 83 | 45 |
| 3 | noite | social | 17 | 60 | 89 | 42 |
| 4 | manhã | aula | 14 | 63 | 86 | 47 |
| 4 | tarde | encontro | 13 | 66 | 93 | 49 |
| 4 | noite | social | 9 | 63 | 99 | 48 |
| 5 | manhã | aula | 5 | 65 | 96 | 52 |
| 5 | tarde | encontro | 3 | 60 | 107 | 51 |
