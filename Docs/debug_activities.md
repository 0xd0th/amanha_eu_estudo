# Bancada de debug

Abra `Assets/_game/scenes/debug_activities.unity` e pressione **Play**. A interface é montada em execução com PressStart2P. A cena está na lista de Build, sem alterar o ponto de entrada normal do jogo.

## Atividades

Escolha o dia nos botões DIA − / DIA +. Os atalhos iniciam uma sessão de teste com os valores iniciais do balanceamento e pulam os turnos anteriores usando histórico neutro. Não simulam decisões anteriores; repetição e combos começam sem sequência ativa.

- Campus e conversas do dia escolhido.
- Aula/quiz e academia usando o fluxo real, incluindo instruções, resultados e consequências.
- Estudar, encontro, dormir e opção social/vídeo noturno.
- Escolhas da manhã, tarde, noite e próximo evento especial disponível.
- Tutorial e boss/prova.
- Cenas alternativas: quiz, doomscroll e protótipo de procrastinação, abertas de forma independente.

O botão **VOLTAR AO DEBUG** acompanha os testes. Retornar reinicia apenas a sessão de debug.

## Animações e feedback

Os exemplos não alteram os status da sessão:

- Barras subindo, descendo, entrando nos alertas 20%/80% e voltando à faixa segura.
- Resultado com apenas estudo e resultado sem mudança.
- Entrada do diálogo, texto digitado, som de fala e respostas com seta no hover.
- Vídeo noturno com HUD e configurações de fades/escurecimento.
- Fade entre turnos.
- Os seis finais de game over, com texto digitado e áudio. O botão da prévia retorna à bancada.

As prévias usam os mesmos componentes/prefabs do jogo. O resultado usa `MinigameResultView`; o diálogo vem de `dialogue_panel`; o vídeo usa `NightVideoTransition`; os finais usam `MatchEndView`.

## Save e acesso

A sessão de debug usa `debug_save_slot_1.json` (prefixo `debug_` aplicado ao nome configurado), separado do save normal. Sair pelo menu normal restaura o caminho do save normal. O debug só é habilitado no Editor ou em builds de desenvolvimento.

A bancada permite testar o estado no dia selecionado; o avanço é sintético para acesso rápido. Para validar dificuldade e repetição de escolhas, use uma partida completa.

## Verificação

Compilação dos scripts de execução sem erros, referências da nova cena e destinos dos atalhos conferidos. Os estados sintéticos de todos os dias/turnos passam na validação real de retomada do Core. A interface e os atalhos ainda precisam de conferência em Play no Unity.
