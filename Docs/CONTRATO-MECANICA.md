# contrato da mecânica v0.1

Resumo para as duas pessoas revisarem antes de migrar dados. Fonte: `mecanica_de_escolhas_v0_1.md`. Itens "G03" são decisões que o documento não fecha.

## medidores

| código | no código | nome provisório | início | limites | derrota |
|---|---|---|---|---|---|
| F | `Meter.Physical` | Físico / repouso | 50 | 0–100 | valor bruto ≤ 0 ou ≥ 100 |
| P | `Meter.Psychological` | Psicológico / pressão | 50 | 0–100 | valor bruto ≤ 0 ou ≥ 100 |
| S | `Meter.Social` | Social | 50 | 0–100 | valor bruto ≤ 0 ou ≥ 100 |
| E | `Meter.Study` | Estudo | 30 | 0–100 | nunca |

Nomes e números ficam em `data/core/balance_config.asset`.

## ordem de aplicação

1. `bruto = atual + evento + minigame + combo`, tudo junto.
2. F, P e S são checados no bruto. Vários extremos: reporta na ordem F, P, S e o histórico guarda todos (G03).
3. E é limitado a 0–100 em toda decisão; ganho perdido não volta.
4. Na derrota o estado guarda o bruto; telas e eventos mostram 0–100 (G03).
5. Sem desgaste diário.

## ids

- Evento: `dDD_etapa` (`d01_manha`, `d01_tarde`, `d03_extra`, `d01_noite`). Único no catálogo.
- Alternativa: curta, em `snake_case`, única dentro do evento (`aula`, `estudar`, `dormir`).
- Efeito: `[ΔF, ΔP, ΔS, ΔE]`, inteiros, definido por evento e alternativa. Nada é sorteado.
- Valor ainda não aprovado pelo autor: campo `provisional` ligado na alternativa.

## estrutura do dia

Manhã → tarde → (evento extra nos dias 3, 6, 9 e 12, sem consumir turno) → noite. 14 dias, 46 pontos de decisão. No dia 1 a manhã só oferece a aula. Depois da noite do dia 14 vem o boss.

## bônus e combo

| regra | efeito |
|---|---|
| aula | +1 E por resposta correta, 4 perguntas de 4 alternativas, máximo +4 (G03: pedido de José; a mecânica v0.1 previa 2 perguntas de +2) |
| academia concluída | −2 P além do efeito do evento |
| minigame não realizado | nada |
| combo experimental: tag `estudo` à tarde + tag `sair` à noite, no mesmo dia | +3 P e −3 E na decisão da noite |

Combos usam só tags, listadas no catálogo. `estudo`: apenas a alternativa Estudar da tarde. `sair`: noites dos dias 3, 6, 9 e 13 (G03). A festa do dia 9 continua disponível mesmo se o convite for recusado (G03).

## escolhas

- Sem 2× e sem qualquer previsão de efeitos antes de confirmar (valor, sinal, ícone ou seta).
- Depois de confirmar: resposta narrativa e movimento das barras. A tela de resultado não escreve números dos medidores (G03).

## retirados do fluxo

Débito de Estudo, Exausto, estados críticos, desgaste diário, doomscrolling e o minigame de Procrastinação. O código antigo fica em pastas `legacy`.

## estudo e boss

Só E altera a dificuldade, por função linear em ScriptableObject. F, P e S não entram. E=0 é vencível, E=100 não vence sozinho, combate determinístico (G03).

## save (formato 2)

Guarda a foto do início do estágio, e o arquivo só muda quando o jogador confirma "salvar?". O burnout e o resultado da prova apagam o save: depois deles só há NOVO JOGO. Começar um NOVO JOGO não apaga o save. O fim do dia 14 é salvável. Save do formato 1 conta como "sem save".

## catálogo e conteúdo

- O catálogo (`data/core/event_catalog.asset`, importado de JSON: ver `CATALOGO-FORMATO.md`) é a única fonte de verdade de eventos, valores, textos, conversas e perguntas. `ChoiceData` e `ChoiceDefinition` estão fora do fluxo.
- O catálogo atual é **provisório**: valores calibrados para os critérios (a)–(e) do §12 (ver `SIMULACAO.md`), não aprovados como balanceamento.
- Perguntas do quiz: banco provisório de 168 (doze por dia), quatro por aula. Não repete enquanto houver inédita: primeiro as do dia, depois qualquer uma; esgotado o banco, voltam as vistas há mais tempo. O registro (`quiz_history.json`) fica fora do save e sobrevive a burnout, prova e NOVO JOGO (G03: pedido de José).
- Tutorial: quatro telas sobre o quarto na primeira manhã de um jogo novo (conteúdo dos quadros 09-10, com layout em cartão sobre fundo quase opaco), sem consumir turno; CONTINUAR não o repete. Legendas de "conteúdo acumulado" e "exausto" omitidas porque essas mecânicas não existem (G03: pedido de José).
- Prova: ao entrar, cinco telas explicam o que o estudo virou (vida da prova), os turnos, as ações, os feitiços e uma dica; podem ser puladas (G03: pedido de José).
- Nome obrigatório: INICIAR só fica disponível com um nome digitado; espaços não contam (G03: pedido de José).
- Conversa do dia 1: só os textos dos quadros 32-34, com uma resposta (G03). Quadros 35 (Flávio) e 61 (Thais) não usados (G03).
- Estados sem saída existem (cerca de 1,8% dos estados alcançáveis) e todos têm um medidor a no máximo 7 pontos de um extremo (G03: aceito como consequência de escolhas anteriores).

## decisões G03 abertas e perguntas ao Said

1. Nomes definitivos de F e P e o significado dos extremos. O quadro 09 do storyboard usa "saúde física / psicológica / social"; chamar F de "saúde" exige explicar por que 100 é ruim.
2. HUD: coração = F, cérebro = P, pessoas = S; E no lugar da pilha de livros.
3. **Academia concluída = atingir a meta da máquina em 30 s** (puxador: 8 repetições sem bater no topo; esteira: 15 s na faixa; halteres: 8 acertos antes de 3 erros). Substitui a regra anterior do vermelho (G03: pedido de José). Está certo?
4. Catálogo real (46 eventos, 105 alternativas, textos e perguntas) no formato de `CATALOGO-FORMATO.md`. Revisar também `QUIZ-REVISAO.md`.
5. Quais noites contam como "sair" e se estudo em grupo conta como "estudar".
6. Fórmula do boss.
7. No catálogo provisório a derrota mais comum em escolhas aleatórias é por F baixo: é a intenção?
8. O quiz passou a ter 4 perguntas valendo +1 (antes 2 valendo +2), com o mesmo máximo de +4. Confirmar e atualizar a mecânica.
