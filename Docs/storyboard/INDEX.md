# Storyboard "amanhã eu estudo" — índice para o Claude Code

Fonte: `STORYBOARD - MODELOS.pdf` (Canva, autor Said Gomes, 63 quadros 16:9).
Quadros em `frames/frame_NN.jpg`. Sprites extraídos do PDF (com transparência) em `sprites/`; textos rasterizados (borrados, inúteis) em `sprites/_textos_rasterizados/`; contato visual em `catalogo/`.

**Regra:** o storyboard é a ESPECIFICAÇÃO VISUAL. Replique layout, textos, cores e ordem dos elementos. Só desvie se quebrar uma regra do Core/GDD, e então me avise com o número do quadro.

## Quadros → telas → cena/sistema

| Quadros | O que mostra | Texto exato / elementos | Cena / sistema | Dono |
|---|---|---|---|---|
| 01 | Splash | "PASSOU TÁ ÓTIMO STUDIOS" branco em fundo preto | `00_opening` | Said (pronto) |
| 02-03 | Mão segurando celular que liga | celular preto → tela branca | `00_opening` (vídeo) | Said (pronto) |
| 04 | HUD isolado | 3 barras (cérebro rosa, pessoas azul, coração vermelho) + calendário + pilha de livros | HUD | José |
| 05 | Elenco | Player (moletom azul, mochila), Ronaldo (capuz cinza, notebook), personagem de óculos com fichário, Sky (preto, pele roxa) | arte | — |
| 06 | Título | "amanhã eu estudo" branco em fundo preto | `00_opening` | Said (pronto) |
| **07** | **TELA INICIAL (igual à imagem enviada pelo José)** | quarto desfocado (beliche, cama, mesa com personagem camisa 15), título neon índigo/rosa no topo, mão com celular; tela do celular com gato, "SEG. 1 ABRIL", "9:41", botões translúcidos **NOVO JOGO** e **CONTINUAR**, engrenagem (inferior esquerdo), ícone de saída (inferior direito) | `00_opening` | Said |
| **08** | **Digitar nome** | mesmo fundo; título; celular com seta "<" (voltar), "DIGITE SEU NOME", campo translúcido, botão amarelo **INICIAR** | `00_opening` | NOVO |
| 09 | Tutorial 1 | home do celular + legendas do HUD: "SAÚDE PSICOLÓGICO", "SAÚDE SOCIAL", "SAÚDE FÍSICA", "DIAS RESTANTES", "CONTEÚDO ACUMULADO" (pilha de livros = Débito), "EXAUSTO" (retrato do personagem); título amarelo "TUTORIAL" | overlay no hub | NOVO |
| 10 | Tutorial 2 | idem + "PRESSIONE ESC A QUALQUER MOMENTO PARA ACESSAR MENU PRINCIPAL" (ESC em amarelo) | overlay no hub | NOVO |
| 11 | Pausa | fundo escurecido; "VOLTAR AO MENU" / "CONTINUAR" / "OPÇÕES" (branco, amarelo no selecionado) | PauseManager | Samuel |
| 12 | Opções | ícone alto-falante "SOM", ícone nota "MÚSICA", slider "VELOCIDADE DO DIÁLOGO", "VOLTAR" | Opções | Samuel |
| 13 | Acessibilidade | "TEXTO MAIOR", "ALTO CONTRASTE" (meio círculo), "REDUZIR ANIMAÇÕES" (corredor), "VOLTAR" | Opções | Samuel |
| 14 | Hub (casa) | quarto desfocado, HUD no canto superior esquerdo (3 barras, calendário "14", pilha de livros), celular com 3 indicadores 14%/50%/46% e apps | `02_home` | José/Said |
| 15 | Cutscene | "14 DIAS ANTES..." amarelo | cutscene | Said (pronto) |
| 16-19 | Despertador 7:00 | falas amarelas: "2 SEMANAS PRAS PROVAS..", "MINHA NAMORADA TERMINOU COMIGO...", "FICAR PENSANDO NO PASSADO NÃO VAI MUDAR NADA, MELHOR SEGUIR A VIDA" | cutscene | Said (pronto) |
| 20-21 | Quarto visto de cima | chão de tábua amarela, cama, tênis, tapete cinza, mochila, controle, mesinha com planta; celular na mão | `02_home` fundo | NOVO |
| 22-28 | Hub com balões | celular na mão + **balão branco de escolha** ao lado ("IR PARA FACULDADE" no quadro 28), HUD à esquerda | `02_home` | NOVO |
| 29-30 | Faculdade (fachada) | "UNIVERSIDADE DE FORTALEZA", 4 personagens na entrada, HUD | cena de transição | NOVO |
| 31 | Pátio | gramado, bancos, poste | `06_event` fundo | NOVO |
| 32-34 | Diálogo Ronaldo | balão com rabinho azul-claro; nome "RONALDO" ao lado; texto "VISH, CARA, QUE PAIA QUE ELA TERMINOU COM VOCÊ" → "ELA FALOU O MOTIVO?" → opção amarela "NÃO QUERO FALAR SOBRE" | `06_event` | NOVO |
| 35 | Diálogo Flávio | balão vazio + dois botões "EMA" / "AULA" (**texto provisório, ambíguo**) | `06_event` | NOVO |
| 36 | Sala de computadores | monitor preto grande no centro | MinigameAula (fundo) | Samuel |
| 37 | Hub da tarde | celular + balões "ACADEMIA" / "ESTUDAR" sobre a fachada da faculdade | `02_home` | NOVO |
| 38 | Academia — treinador | "E AÍ, [JOGADOR]! QUAL TREINO DE HOJE?" (treinador de camisa azul fazendo bíceps) | `06_event` | NOVO |
| 39 | Academia | salão, personagem de bermuda, homem levantando barra | fundo | NOVO |
| 40 | Escolha da máquina | título amarelo "ESCOLHA A MÁQUINA"; esteira, puxador, halteres | MinigameAcademia | Samuel |
| 41 | Ícone halteres | — | — | — |
| 42-49 | Minigame barra | instrução "APERTE ESPAÇO PARA MANTER A BARRA CHEIA" (ESPAÇO amarelo) / "CASO O NÍVEL CHEGUE NO VERMELHO, O EXERCÍCIO FALHA" (VERMELHO em vermelho); tubo vertical com nível vermelho/azul e seta amarela; resultado: bíceps amarelo | MinigameAcademia | Samuel |
| 50 | POV máquina | mãos agarrando puxador | MinigameAcademia | Samuel |
| 51 | Hub da noite | celular + balões "ESTUDAR" / "VER OS MEMES QUE MANDARAM" (subtexto "(amanhã eu estudo)") | `02_home` | NOVO |
| 52 | Instrução academia | barra de espaço branca | MinigameAcademia | Samuel |
| 53 | Instrução doomscroll | "APERTE ESPAÇO QUANDO AVISTAR O SÍMBOLO" (zZ amarelo) / "CASO PERCA 3 SEGUIDOS, VOCÊ PERDERÁ O JOGO" | MinigameProcrastinacao | Samuel |
| 54 | Celular com gato + "zZ" | — | MinigameProcrastinacao | Samuel |
| 55-56 | Resultado doomscroll | "SÓ MAIS UM..." / "03:00" / "VOCÊ PASSOU A NOITE VENDO VÍDEOS E ACORDARÁ EXAUSTO" (EXAUSTO amarelo); variante 56: "...SCROLLANDO E ACORDARÁ EXAUSTO" | resultado | NOVO |
| 57 | Crítico Saúde | vírus ciano; "COF.. COF.. COF.." / "SAÚDE ABAIXO DE 25%" / "VOCÊ GRIPOU E TERÁ QUE PASSAR SUA PRÓXIMA TARDE DESCANSANDO" | overlay crítico | NOVO |
| 58 | Crítico "Social" | "HELLO, DARKNESS, MY OLD FRIEND...." / "SOCIAL ABAIXO DE 25%" / "VOCÊ TÁ MEIO BOLADO E SÓ PODERÁ DORMIR HOJE À NOITE" | overlay crítico | NOVO |
| 59 | Crítico Inteligência | "ERRRGHHUUUUU........" / "INTELIGÊNCIA ABAIXO DE 25%" / "VOCÊ NÃO ESTUDOU EM CASA E NÃO ESTÁ ENTENDENDO NADA DA AULA" | overlay crítico | NOVO |
| 60 | Game Over | "GAME OVER" vermelho / "VOCÊ TEVE UM BURNOUT E AGORA PRECISA SE CUIDAR" | `09_ending` | NOVO |
| 61 | Evento Thais | fundo azul pixelado; balão "QUEM É VOCÊ?"; nome "THAIS"; opções amarelas "> PIADA RUIM" / "> FALAR SEU NOME" | `06_event` | NOVO |
| 62 | Dia final | fundo vermelho; "DIA DA AVALIAÇÃO MAIS TEMIDA" | transição para `Chefe` | NOVO |
| 63 | Sprite do chefe | homem musculoso, tronco nu, faixa vermelha no braço, calça jeans, cinto | `Chefe` | Davi |

## Padrões visuais recorrentes
- **Texto amarelo** (`#FFD21F` aprox.) = destaque/ação/opção selecionada; branco = texto comum; vermelho = perigo.
- **Balão de fala:** retângulo branco com cantos "escada" (pixel), borda preta, base com faixa azul-clara e rabinho no canto inferior; nome do falante ao lado em branco; opção de resposta em amarelo precedida de ">".
- **Balão de escolha do hub:** retângulo branco de cantos pixelados, texto preto, ao lado do celular.
- **HUD:** canto superior ESQUERDO, ícone + barra, abaixo o calendário com número e a pilha de livros.
- **Fonte:** pixel (Press Start-like) em caixa alta.

## Divergências (marcar G03 e me perguntar quando impactar)
1. **Barras:** storyboard rotula "Saúde Psicológico / Saúde Social / Saúde Física" (cérebro/pessoas/coração), mas os quadros 58-59 falam em "Social" e "Inteligência". GDD e código: Saúde / Inteligência / Psicológico. O Core NÃO muda. Padrão: HUD usa ícones do storyboard e rótulo "INTELIGÊNCIA" para a barra de pessoas, até eu decidir.
2. **Crise:** storyboard (58) dispara por "Social < 25"; GDD por "Psicológico < 25". Padrão: segue o Core (Psicológico) com o TEXTO do quadro 58.
3. **HUD à esquerda (storyboard)** × direita (GDD, decisão de 04/11). Padrão novo: ESQUERDA, como no storyboard.
4. **Opções:** storyboard = Som, Música, Velocidade do diálogo, Texto maior, Alto contraste, Reduzir animações; GDD = modo daltônico, teclas reconfiguráveis. Padrão: layout do storyboard; manter o que a Samuel já implementou; novos itens só se baratos.
5. **Quadro 35 (Flávio "EMA/AULA")** é texto provisório. GDD diz manhã fixa. Padrão: manhã continua fixa; evento do Flávio só dá o contexto antes da aula.
6. **Quem comenta o término:** Ronaldo (storyboard) × Sky (Narrativa). Padrão: storyboard.
7. **Thais (storyboard 61, GDD)** × Bianca (Narrativa). Padrão: Thais.
8. **Quadro 63:** o sprite do chefe é tronco nu com faixa vermelha; o GDD descreve Nakara de camisa regata e caneta vermelha. Padrão: usar o sprite do storyboard e avisar o José.
9. **Nome do jogador:** quadro 08 pede o nome; diálogos usam `[JOGADOR]` (quadro 38). Padrão: nome vazio vira "Estudante".

## Sprites úteis em `sprites/` (por página do PDF)
- p02/p03: mão + celular · p04: ícones das barras, coração, calendário, pilha de livros · p05: Ronaldo, Flávio, personagem de óculos, Sky, player
- p07: quartos (vazio e com beliche), gato, botão amarelo INICIAR, ícone sair · p09: ícones dos apps (faculdade/wifi, academia/halter, uber, instagram, tiktok, spark), retrato do player (Exausto)
- p12/p13/p14: ícones som, música, contraste, reduzir animações · p16: despertador 7:00
- p20: itens do quarto (cama, tênis, tapete, mochila, controle, mesa com planta, piso) · p26/p29/p31: faculdade, pátio, poste, banco
- p33: Ronaldo (gesto) · p36: sala de computadores e monitor · p37-p40: academia, treinador, halterofilista, esteira, puxador, halteres · p45/p52: bíceps amarelo
- p50: POV da máquina, tecla de espaço · p53: zZ · p57: vírus ciano · p61: fundo azul e círculo (lua) · p63: chefe
