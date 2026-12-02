# Efeitos sonoros atuais

O pacote anterior foi substituído pelos novos arquivos de `Assets/_game/audio/sfx/`. A configuração fica em `Assets/_game/data/Resources/sound_effects.asset`. Volume geral, volume de cada evento e cooldown são editáveis. O volume global do AudioListener continua sendo respeitado.

| Arquivo | Uso |
| --- | --- |
| interacao/personagem-falando.wav | Loop durante a digitação de falas no campus e nas cutscenes. Interrompe ao terminar, revelar tudo, fechar ou trocar a tela. |
| ui/gameover.wav | Toca uma vez ao abrir o game over por extremo de status. A ambientação para; o texto é digitado e o botão volta ao menu. |
| ui/status_mudando.wav | Loop enquanto as barras do resultado da atividade sobem ou descem; para ao terminar ou fechar a tela. |
| quiz/acertou-questao.wav | Resposta correta. |
| quiz/errou-questao.wav | Resposta incorreta ou tempo esgotado. |
| ui/abriu-tela-tutorial.wav | Abertura do tutorial. |
| ui/click-tutorial-overlay.wav | Avançar, pular ou concluir tutorial. |
| ui/click-em-escolha.wav | Confirmar atividade ou resposta de diálogo. |
| ui/click_generico.wav | Apenas ações explícitas do menu; não há associação automática a todos os botões. |
| ui/notificacao-efeito-social.ogg | Overlay que apresenta o evento/contexto antes da escolha, incluindo convites para sair. Não depende de alteração do status social. |

O som de fala possui fonte dedicada em loop (clip de 70 ms), evitando empilhar várias reproduções. Textos que aparecem inteiros não mantêm o som tocando enquanto o jogador espera para avançar.

O efeito de status usa uma fonte própria em loop, compartilhada pelas barras que animam ao mesmo tempo. Não toca na espera inicial, em resultados sem mudança nem enquanto o jogador aguarda para continuar.

## Game over

`MatchEndView` revela a frase do final a 35 caracteres por segundo (editável no prefab). Clique no painel, Espaço ou Enter revela o restante. O botão **VOLTAR AO MENU** fica disponível depois da revelação. O SFX de game over toca uma vez; o som de fala acompanha a digitação. Fechar a tela interrompe a fala.

## Ambientação

`environment_ambience.asset` associa `campus.mp3` à cena `03_college_interaction` e `gym.mp3` à `minigame_academia`. O volume inicial é 0,2. `EnvironmentAmbience` aguarda o carregamento do clip, começa em uma amostra aleatória e fica em loop. A fonte pertence à cena e para ao desativar o ambiente ou sair da cena. O componente também pode ser colocado manualmente em outro ambiente e receber seu clip no Inspector.

`ambience/aula.wav` toca em loop nas cenas `minigame_aula` e `minigame_quiz`, com volume 0,15. Ao finalizar o quiz, o mesmo canal troca para `campus.mp3` (0,2). Em `02_home`, o campus toca apenas no turno da tarde, coerente com o cenário; à noite fica silenciado. Os trechos iniciais continuam aleatórios. Tudo é configurável em `environment_ambience.asset`.

A pasta `audio/music` está disponível para as músicas, separada dos efeitos.

Validação: cobertura dos arquivos de SFX mapeados na configuração e compilação do serviço de áudio e dos scripts de ambientação contra as bibliotecas do Unity. Conferir a mixagem e o volume pelo Play no Editor.

## Prova final: música e impactos

Na cena `04_nakara_exam`, `music/boss-fight.mp3` toca em loop com volume 0,25. Cada resposta aceita dispara um impacto (`hit04.wav` no acerto, `hit05.wav` no erro) e um flash verde/vermelho de 0,25 s. A alteração da barra de prova pendente dispara `pop_01.wav`; a de concentração dispara `notify_01.wav`. Os mesmos efeitos valem para as questões da segunda chance. Aceitar/recusar a segunda chance não conta como resposta de prova.

O prefab `computer_exam` expõe `Answer Flash`, `Flash Duration`, `Correct Flash` e `Wrong Flash` no controlador. O filho `AnswerFlash` cobre a tela sem bloquear cliques. Volumes dos efeitos ficam em `sound_effects.asset`. Os impactos WAV são cópias convertidas dos FLAC originais, preservados na pasta.

## Abertura

A cena `00_opening` vem com `Skip Opening` desmarcado no Canvas. `intro.wav` acompanha `intro.mp4`; `opening.wav` acompanha a entrada do título do jogo. O áudio usa um canal da própria apresentação, respeita o volume de `sound_effects.asset` e para ao terminar cada etapa ou ao sair da cena. O vídeo usa os efeitos externos em vez de sua faixa de áudio embutida. A pausa preta inicial continua silenciosa. Voltar ao menu durante uma partida continua pulando a abertura, conforme o fluxo existente.

A integração com o menu atual passa por `OpeningSceneAdapter`: ele aguarda `OpeningController.MainMenuReady` para montar `title_screen`. Assim, o vídeo com `intro.wav` e o título com `opening.wav` terminam antes de o menu novo ser exibido. O retorno de uma partida usa `SkipToMainMenu`, montando o mesmo menu sem repetir a abertura.
