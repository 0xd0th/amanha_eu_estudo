# formato do catálogo (versão 1)

Dois arquivos JSON em UTF-8. Para usar o catálogo de autor, coloque-os em `Docs/mecanica/` com os nomes `catalogo.json` e `perguntas.json` e rode `Tools > Amanhã eu estudo > Importar catálogo`.

- Se `Docs/mecanica/catalogo.json` não existir, são usados os provisórios de `Assets/_game/data/catalog/`.
- Se existir `catalogo.json` mas não `perguntas.json`, as perguntas provisórias continuam valendo.
- Com qualquer erro, **nada é importado** e todos os erros aparecem no Console.
- Chave desconhecida, chave repetida ou campo obrigatório ausente é erro. Não há comentários nem vírgula sobrando.

## catalogo.json

```json
{
  "formato": 1,
  "id": "nome_do_catalogo",
  "personagens": [ { "codigo": "A", "nome": "RONALDO" } ],
  "tags": ["aula", "estudo", "social", "sair"],
  "combos": [
    { "id": "revisao_interrompida", "tagTarde": "estudo", "tagNoite": "sair", "efeito": [0, 3, 0, -3] }
  ],
  "eventos": [
    {
      "id": "d01_manha",
      "dia": 1,
      "estagio": "manha",
      "contexto": "TEXTO DO CONTEXTO",
      "personagens": ["A"],
      "alternativas": [
        {
          "id": "aula",
          "rotulo": "ASSISTIR À AULA",
          "efeito": [-3, 3, -2, 3],
          "minigame": "aula",
          "tags": ["aula"],
          "consequencia": "TEXTO MOSTRADO DEPOIS DA ESCOLHA",
          "provisorio": true
        }
      ]
    }
  ],
  "conversas": [
    {
      "dia": 1,
      "falas": [ { "quem": "A", "texto": "..." } ],
      "respostas": [ { "texto": "...", "falas": [] } ],
      "fechamento": []
    }
  ]
}
```

| campo | regra |
|---|---|
| `efeito` | quatro inteiros `[F, P, S, E]` |
| `estagio` | `manha`, `tarde`, `extra` ou `noite` |
| `minigame` | `nenhum`, `aula` ou `academia` |
| `rotulo` | só apresentação; combos e rotinas usam `id` e `tags`. Até 28 caracteres para caber no balão |
| `provisorio` | `true` enquanto o valor não for o final |
| `subtexto` | opcional, segunda linha do balão |
| `disponivel` | opcional; `false` esconde a alternativa |
| `condicoes` | reservado: se vier preenchido, o importador recusa |
| `{A}`, `{B}`, `{C}` | trocados pelo nome do personagem **na importação** |
| `quem` | código do personagem ou `JOGADOR` |

## obrigatório para a partida rodar

- Um evento para cada um dos 46 pontos: manhã, tarde e noite dos 14 dias e extra nos dias 3, 6, 9 e 12.
- No dia 1, a manhã tem **somente** a aula.
- Uma conversa por dia, com falas e ao menos uma resposta. Respostas não têm efeito: não existe campo de valor em conversa.

## convenções do catálogo provisório

O jogo e o simulador dependem delas. Se o seu catálogo usar outras, avise.

| o quê | convenção | quem usa |
|---|---|---|
| ids de alternativa | `aula`, `faltar`, `estudar`, `academia`, `encontro`, `dormir`, `social` | atalhos do telefone (`aula`, `academia`) |
| ids de evento | `d01_manha`, `d01_tarde`, `d03_extra`, `d01_noite` | save e histórico |
| tags | `aula`, `estudo`, `academia`, `encontro`, `sono`, `social` | rotinas do §12 no simulador |
| tag `estudo` | só na alternativa Estudar da tarde | combo |
| tag `sair` | noites dos dias 3, 6, 9 e 13 | combo |

## perguntas.json

```json
{
  "formato": 1,
  "perguntas": [
    { "id": "q01_1", "dia": 1, "pergunta": "...", "opcoes": ["...", "...", "..."], "correta": 0, "provisorio": true }
  ]
}
```

O banco deve ter pelo menos seis perguntas. Cada uma contém três ou quatro opções diferentes, com `correta` contando a partir de 0.

## Dificuldade e sorteio do quiz

Cada pergunta aceita `"dificuldade": "facil"`, `"medio"` ou `"dificil"`. O campo é opcional para arquivos anteriores; sem ele, a pergunta é considerada média. Valores desconhecidos são rejeitados na importação.

`dia` permanece como metadado editorial. O sorteio usa o banco completo: não fica limitado às perguntas associadas ao dia atual. O banco deve ter pelo menos a quantidade configurada em `balance_config > rules > quiz > questionsPerRound` (seis por padrão). O índice `correta` continua se referindo à ordem original de `opcoes`; o jogo ajusta esse índice ao embaralhar as respostas.
