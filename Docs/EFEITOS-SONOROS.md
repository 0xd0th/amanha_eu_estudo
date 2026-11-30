# Efeitos sonoros

Os 18 WAVs mono do pacote fornecido estão em `Assets/_game/audio/sfx/jd_sherbert/`, com nomes em snake_case. Foi importada apenas uma versão de cada som, sem duplicar estéreo/HD/MP3. O áudio original foi preservado. Os créditos registram a origem; o pacote local não incluía texto de licença.

A configuração editável está em `Assets/_game/data/Resources/sound_effects.asset`. Cada evento tem um clip, volume e intervalo mínimo entre reproduções. `masterVolume` controla o conjunto e `muted` silencia os efeitos. O volume global via AudioListener continua sendo respeitado.

| Evento | Arquivo | Uso |
| --- | --- | --- |
| click | switch_1.wav | Botões, inclusive navegação por teclado |
| dialogue | footstep_1.wav | Início de fala de personagem |
| correct | coin_2.wav | Resposta correta |
| wrong | damage_2.wav | Resposta incorreta |
| timeout | level_fail_1.wav | Tempo da pergunta esgotado |
| exercise | switch_1.wav | Pressionamento no exercício |
| success | checkpoint_1.wav | Exercício concluído |
| result | level_complete_1.wav | Resultado com pelo menos metade dos acertos |
| failure | level_fail_1.wav | Resultado baixo, falha no treino ou derrota por desequilíbrio |

`SoundEffects` nasce uma vez, persiste entre cenas e usa áudio 2D. O serviço registra botões existentes e verifica novos botões a cada 0,25 s; não modifica a lógica dos cliques. A reprodução usa tempo não escalado e funciona nos menus e na pausa. Os sons não mudam regras, pontuações, escolhas ou duração dos minigames.

Esta cópia foi criada em `integracao-alpha` a partir das branches locais. A versão local de esqueleto-jogo já era ancestral da alpha; o merge não trouxe alterações adicionais. Após a falha inicial de conexão, um fetch remoto foi concluído com sucesso e confirmou que a feature/esqueleto-jogo atual já está integrada (e50daa3). Não houve novas alterações para mesclar.

Validação: arquivos WAV com canal mono e duração positiva, referências de configuração e compilação dos dois novos scripts contra as bibliotecas do Unity. A conferência auditiva final deve ser feita no Editor, abrindo esta cópia do projeto.
