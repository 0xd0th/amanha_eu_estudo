# Amanhã eu estudo — mecânica de escolhas e equilíbrio

**Versão:** 0.1 — proposta para prototipação e discussão com a equipe  
**Data:** 29/11/2026  
**Situação:** modelo numérico experimental, ainda não integrado ao projeto Unity e não aprovado como balanceamento final.

## 1. Objetivo da experiência

O jogador tem 14 dias para se preparar para uma prova. Cada dia possui manhã, tarde e noite. Uma atividade principal ocupa um turno inteiro.

O desafio é manter os medidores de equilíbrio longe dos extremos enquanto aumenta o estudo para facilitar o confronto final. Uma escolha pode ajudar em determinada situação e prejudicar em outra. Não deve existir uma rotina repetível que resolva toda a partida sem considerar o contexto.

Depois da noite do dia 14, o jogador enfrenta o boss da prova. Vencer ou perder essa batalha leva a dois encerramentos cômicos diferentes. Uma derrota por desequilíbrio durante a preparação encerra a partida antecipadamente.

O telefone é a interface central das decisões. A duração pretendida para uma partida é de aproximadamente 20 minutos.

## 2. Decisões de design já adotadas

- Os efeitos das alternativas são definidos previamente em cada evento.
- O jogador não vê valores, sinais, ícones ou previsões dos medidores afetados antes de confirmar uma escolha.
- O contexto narrativo deve oferecer pistas para a decisão, sem revelar numericamente seu resultado.
- Depois da confirmação, uma resposta narrativa e o movimento das barras mostram a consequência.
- Não existe recurso de avanço em 2×.
- As conversas matinais podem ter respostas e falas diferentes, mas convergem para o mesmo acontecimento. Essas respostas de diálogo, por si só, não alteram os medidores.
- As decisões que comprometem atividades ou eventos alteram o estado do personagem.
- Os personagens são chamados provisoriamente de A, B e C.
- O primeiro dia obriga o jogador a assistir à aula e ensina o funcionamento da rotina.

## 3. Medidores e condição de derrota

O modelo numérico usa provisoriamente quatro medidores:

| Código | Medidor provisório | Objetivo | Condição de derrota |
| --- | --- | --- | --- |
| F | Físico/repouso | Permanecer longe dos extremos | Valor menor ou igual a 0, ou maior ou igual a 100 |
| P | Bem-estar mental | Permanecer longe dos extremos | Valor menor ou igual a 0, ou maior ou igual a 100 |
| S | Social | Permanecer longe dos extremos | Valor menor ou igual a 0, ou maior ou igual a 100 |
| E | Estudo | Chegar o mais alto possível | Nunca provoca derrota diretamente |

**Os nomes e o significado dos medidores F e P ainda precisam ser confirmados.** A formulação anterior repetiu o nome “social”, deixando uma ambiguidade sobre a quantidade e os nomes definitivos das barras. Este documento usa três medidores de equilíbrio mais estudo como hipótese de trabalho.

Se F for chamado de “saúde”, será necessário explicar por que 100 representa um extremo negativo. Uma barra de repouso, por exemplo, pode representar tanto falta quanto excesso de descanso. O nome final deve comunicar a regra com clareza.

Os extremos devem representar consequências narrativas concretas, sem associar automaticamente uma porcentagem a um diagnóstico clínico.

Estado inicial proposto:

```text
F = 50
P = 50
S = 50
E = 30
```

O estudo é limitado ao intervalo de 0 a 100. Estudo em 0 torna o boss mais difícil; estudo em 100 é o resultado desejável. Nenhum desses valores encerra a preparação.

## 4. Mecânica matemática de uma decisão

Cada alternativa de cada evento possui seu próprio vetor de efeitos:

```text
Δevento = [ΔF, ΔP, ΔS, ΔE]

estado_bruto = estado_atual + Δevento + Δminigame + Δcombo
```

Todos os efeitos da mesma decisão são calculados juntos. Depois:

```text
se qualquer valor de F, P ou S for <= 0 ou >= 100:
    encerrar a partida por desequilíbrio

E = limitar E ao intervalo [0, 100]
```

Para apresentação, valores de F, P e S que ultrapassem o intervalo podem ser exibidos como 0 ou 100. A derrota deve ser verificada sobre o resultado bruto, antes de qualquer tentativa de normalização.

Nesta versão não existe desgaste diário adicional. Os custos da passagem do tempo já estão incluídos nos efeitos dos eventos. Não adicionar uma segunda redução automática ao final do dia sem revisar o balanceamento.

## 5. Pontuação por evento, não por categoria de atividade

“Ir à festa” não tem um vetor universal de efeitos. Cada festa é um evento com contexto e pontuação próprios.

Exemplos do roteiro:

- A festa longa do dia 9 acontece antes de uma entrega e tem efeitos mais negativos sobre preparação e pressão.
- A despedida breve do dia 13 tem uma proposta de apoio e convivência, com efeitos diferentes.

Essas diferenças são escritas previamente pelos autores. Não há sorteio dos efeitos durante a partida.

O contexto deve justificar as diferenças. Consequências completamente desconectadas do texto transformariam a escolha em adivinhação.

## 6. Minigames e combinações explícitas

Regras propostas para o primeiro protótipo:

| Situação | Efeito adicional |
| --- | --- |
| Aula | +2 de estudo por resposta correta, com duas perguntas: bônus de 0, 2 ou 4 |
| Academia concluída | +2 de bem-estar mental, além do efeito básico do evento |
| Academia sem conclusão | Sem bônus adicional; mantém o efeito básico da atividade |
| Estudar à tarde e sair à noite | −3 de bem-estar mental e −3 de estudo, aplicados na decisão noturna |

O combo de estudo e saída noturna é uma regra experimental explícita. Seu contexto pode representar uma revisão interrompida e preocupação com o conteúdo. Ele precisa de validação narrativa e de jogabilidade.

Não existe penalidade secreta por escolher a mesma atividade três vezes. A repetição se torna perigosa porque os efeitos normais aproximam algum medidor de um extremo.

As condições de combo devem usar identificadores de atividade, não depender do texto exibido no botão.

## 7. Exemplo de cálculo de um dia

No primeiro dia, escolhendo assistir à aula, estudar à tarde e dormir cedo, com um acerto no quiz:

| Etapa | F | P | S | E |
| --- | ---: | ---: | ---: | ---: |
| Início | 50 | 50 | 50 | 30 |
| Após a aula | 47 | 53 | 48 | 35 |
| Após estudar | 45 | 58 | 45 | 43 |
| Após dormir | 53 | 53 | 42 | 43 |

O jogador aumenta a preparação, mas reduz social. Repetir essa rotina ao longo do roteiro acaba causando derrota.

Uma soma diária não é suficiente para decidir se a sequência é viável: um extremo atingido pela manhã encerra a partida antes de uma possível recuperação à noite.

Também é importante aplicar o limite do estudo a cada decisão. Ganhos desperdiçados em 100 não ficam guardados para compensar perdas futuras.

## 8. Estrutura diária e roteiro inicial

Cada manhã começa com uma conversa curta. Depois, o jogador assiste à aula ou participa de uma atividade específica daquele dia ao faltar. No tutorial, a aula é obrigatória.

À tarde há três alternativas: estudar, academia e uma atividade contextual de convivência. À noite há duas: dormir e uma alternativa contextual. Nos dias 3, 6, 9 e 12, uma decisão extra aparece entre a tarde e a noite, sem consumir outro turno.

| Dia | Tema da manhã | Alternativa contextual da tarde | Alternativa noturna ao sono |
| --- | --- | --- | --- |
| 1 | Boas-vindas e tutorial | Conhecer a turma | Conversa breve com A |
| 2 | Primeira cobrança | Café com B | Jogar online com B |
| 3 | Entrega anunciada | Organizar anotações com C | Encontro da turma |
| 4 | Conteúdo acumulando | Ajudar A | Conversa com A |
| 5 | Primeiro simulado | Lanche com B | Jogos com B |
| 6 | Trabalho em grupo | Estudo em grupo com C | Festa de integração |
| 7 | Metade do caminho | Passeio com A | Chamada com A |
| 8 | Assunto novo | Visitar B | Partida online |
| 9 | Prazo apertado | Resolver tarefa em dupla | Festa longa antes da entrega |
| 10 | Devolutiva | Conversa tranquila com A | Conversa no grupo |
| 11 | Último assunto | Ajudar B à tarde | Jogos competitivos |
| 12 | Revisão coletiva | Revisar em grupo | Encontro de revisão |
| 13 | Despedida da turma | Encontro com A | Festa breve de despedida |
| 14 | Véspera da prova | Trocar resumos com C | Última chamada com a turma |

Eventos extras propostos:

| Dia | Situação | Alternativas |
| --- | --- | --- |
| 3 | Mensagens sobre a entrega | Assumir a coordenação ou limitar sua participação |
| 6 | Arquivo do grupo incompleto | Refazer a parte que falta ou negociar a divisão |
| 9 | Convite apesar do prazo | Confirmar presença ou recusar o convite |
| 12 | Revisão de última hora | Apresentar para o grupo ou revisar individualmente |

O catálogo experimental possui 46 pontos de decisão, contando a etapa obrigatória do tutorial, e 105 alternativas. As conversas completas e as perguntas dos quizzes ainda precisam ser escritas.

## 9. O que significa “pontuar cada combo”

O modelo separa três coisas:

1. **Alternativa:** efeito de uma escolha em um evento específico.
2. **Combinação diária:** sequência de alternativas do mesmo dia, com resultados de minigames e modificadores explícitos.
3. **Rota completa:** sequência de decisões dos 14 dias, carregando os valores intermediários das barras.

Foram enumeradas 568 combinações diárias, incluindo as variações de acertos da aula e conclusão da academia. Combinações que incluem um minigame não realizado não recebem variações artificiais desse resultado.

Cada combinação registra os efeitos em ordem e a soma dos deltas. O estado final e a sobrevivência dependem do estado de entrada e da aplicação de cada etapa.

Não é necessário escrever manualmente uma pontuação para todas as rotas completas. O resultado é calculado compondo os efeitos cadastrados, respeitando as verificações de derrota.

## 10. Como visualizar e editar o sistema

Usar três visões complementares:

| Visão | Finalidade |
| --- | --- |
| Grafo do roteiro | Mostrar ordem, ramificações, condições e convergência dos eventos |
| Catálogo de eventos | Editar textos, alternativas, valores e regras de combo |
| Simulador de rotas | Acompanhar as barras após cada decisão e identificar derrotas |

O roteiro proposto possui 10.271.347.716.390.912 sequências de alternativas, antes de considerar o desempenho nos minigames e eliminar as derrotas antecipadas. Expandir tudo em uma única árvore seria ilegível.

No grafo narrativo, diferentes caminhos podem convergir para o mesmo evento. Isso não significa que chegaram ao mesmo estado: os valores das barras e quaisquer condições de história precisam continuar sendo carregados.

Fluxo resumido:

```mermaid
flowchart TD
    Inicio[Início do dia] --> Conversa[Conversa da manhã]
    Conversa --> Manha{Decisão da manhã}
    Manha --> Aula[Aula e quiz]
    Manha --> Falta[Atividade específica ao faltar]
    Aula --> V1{Atingiu um extremo?}
    Falta --> V1
    V1 -->|sim| Fim[Game over]
    V1 -->|não| Tarde[Atividade da tarde]
    Tarde --> V2{Atingiu um extremo?}
    V2 -->|sim| Fim
    V2 -->|não| TemEvento{Dia 3, 6, 9 ou 12?}
    TemEvento -->|sim| Evento[Decisão do evento extra]
    Evento --> V3{Atingiu um extremo?}
    V3 -->|sim| Fim
    V3 -->|não| Noite[Decisão da noite]
    TemEvento -->|não| Noite
    Noite --> V4{Atingiu um extremo?}
    V4 -->|sim| Fim
    V4 -->|não| Ultimo{Terminou o dia 14?}
    Ultimo -->|não| Inicio
    Ultimo -->|sim| Boss[Prova final]
```

O diagrama pode ser visualizado em leitores de Markdown com suporte a Mermaid. A aresta de faltar não fica disponível no primeiro dia.

## 11. Estrutura mínima dos dados

Cada evento deve conter:

- Identificador único.
- Dia e etapa: manhã, tarde, evento extra ou noite.
- Contexto narrativo e personagens envolvidos.
- Alternativas com identificadores próprios.
- Vetor de efeitos de cada alternativa.
- Tipo de minigame, quando houver.
- Texto de consequência.
- Condições e modificadores de combo, quando previstos.

O estado da partida precisa guardar:

- Dia e etapa atuais.
- Valores dos quatro medidores.
- Identificadores das escolhas relevantes para combos.
- Resultados dos minigames.
- Histórico necessário para salvar e reproduzir a rota.

Nesta versão, a dependência de combo implementada no modelo matemático é apenas entre tarde e noite do mesmo dia. Consequências adiadas para outros dias exigem regras explícitas adicionais.

## 12. Resultados dos testes exploratórios

Foram simuladas 20.000 rotas com alternativas escolhidas uniformemente ao acaso. Para essa amostra, o desempenho foi fixado em um acerto por aula e conclusão da academia.

| Resultado | Observação |
| --- | --- |
| 1.127 rotas chegaram à prova | 5,635% da amostra |
| Repetir aula, estudo e sono | Derrota social no dia 5, à noite |
| Repetir aula, academia e sono | Derrota psicológica no dia 10, à tarde |
| Repetir aula, encontros e saídas | Derrota por excesso social no dia 5, à tarde |
| Há uma rota de referência com estudo 100 | Confirma que preparação máxima e sobrevivência podem coexistir |
| A rota de referência sobrevive sem bônus dos minigames | Não exige acertar perguntas ou concluir academia para chegar ao boss |

Esses testes comprovam que existem rotas viáveis e que determinadas rotinas repetitivas falham. Não comprovam equilíbrio global, ausência de estados sem saída ou qualidade da experiência.

A taxa de sobrevivência aleatória é baixa. Ela não prevê a taxa de vitória de jogadores que leem o contexto, mas indica que o modelo merece atenção antes de ser tratado como versão final.

A amostragem das rotas usa aleatoriedade apenas como ferramenta de teste. As consequências dentro de uma partida continuam sendo determinísticas.

## 13. Pontos pendentes antes da implementação definitiva

- Confirmar a quantidade e os nomes dos medidores de equilíbrio, especialmente F e P.
- Definir o significado narrativo dos extremos de cada um.
- Validar se as pistas textuais permitem aprender as consequências sem revelar valores.
- Revisar o combo experimental de estudo e saída noturna.
- Ajustar a dificuldade com testes de jogadores, não apenas com rotas aleatórias.
- Procurar alternâncias automáticas que substituam o spam de uma única atividade.
- Investigar estados em que todas as escolhas disponíveis levam a uma derrota inevitável.
- Definir a relação numérica entre estudo e dificuldade do boss. Nesta proposta, o princípio está fechado, mas a fórmula final da batalha ainda não está.
- Escrever as conversas, os resultados narrativos e o banco de perguntas.
- Conferir se a partida completa cabe em aproximadamente 20 minutos.

## 14. Sequência sugerida para desenvolvimento

1. Fechar os medidores e seus extremos.
2. Implementar a aplicação atômica de efeitos e a verificação de derrota.
3. Cadastrar um dia completo e testar os minigames com resultados provisórios.
4. Carregar o catálogo dos 14 dias e os quatro eventos extras.
5. Registrar histórico, salvar estado e permitir reproduzir rotas para depuração.
6. Integrar o boss e os encerramentos.
7. Fazer testes de compreensão e ajustar valores.
8. Substituir os elementos provisórios por arte, áudio e roteiro final.

O catálogo deve ser a fonte dos valores. O grafo descreve o roteiro, e o simulador permite avaliar a consequência de cada caminho sem manter uma árvore completa de possibilidades.
