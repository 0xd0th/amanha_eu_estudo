using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MinigameProcrastinacao : MonoBehaviour
{
    [Header("Elementos de UI")]
    public TMP_Text textoInstrucao;
    public TMP_Text textoTempo;
    public TMP_Text textoScore;
    public Slider barraFoco;

    [Header("Objetos do Jogo para Pausar no Fim")]
    public GameObject spawner;
    public MonoBehaviour scriptJogador; // Arraste o PlayerProcrastinacao aqui

    [Header("Configurações do Desafio")]
    public float tempoDuracao = 30f;
    public float vidaFoco = 100f;
    private float vidaAtual;
    private bool jogando = false;

    private void Start()
    {
        IniciarMinigame();
    }

    public void IniciarMinigame()
    {
        vidaAtual = vidaFoco;
        if (spawner != null) spawner.SetActive(true);
        if (scriptJogador != null) scriptJogador.enabled = true;
        StartCoroutine(FluxoMinigame());
    }

    private IEnumerator FluxoMinigame()
    {
        if (textoTempo != null) textoTempo.gameObject.SetActive(false);
        if (textoScore != null) textoScore.gameObject.SetActive(false);

        // 1. Instruções
        if (textoInstrucao != null)
        {
            textoInstrucao.gameObject.SetActive(true);
            textoInstrucao.text = "Desvie das Notificações! Use as Setas (← →) ou A/D";
        }

        yield return new WaitForSeconds(3f);

        if (textoInstrucao != null) textoInstrucao.gameObject.SetActive(false);
        if (textoTempo != null) textoTempo.gameObject.SetActive(true);

        // 2. Loop do Jogo
        jogando = true;
        float tempoRestante = tempoDuracao;

        while (tempoRestante > 0 && jogando)
        {
            tempoRestante -= Time.deltaTime;

            if (textoTempo != null)
                textoTempo.text = $"Tempo: {Mathf.CeilToInt(tempoRestante)}s";

            if (barraFoco != null)
                barraFoco.value = vidaAtual / vidaFoco;

            yield return null;
        }

        FinalizarMinigame();
    }

    public void ReceberDanoDistracao(float dano)
    {
        if (!jogando) return;

        vidaAtual = Mathf.Clamp(vidaAtual - dano, 0f, vidaFoco);
        Debug.Log($"Hit! Foco restante: {vidaAtual}");
    }

    public void FinalizarMinigame()
    {
        jogando = false;

        // Para de gerar novos raios e trava o movimento do jogador
        if (spawner != null) spawner.SetActive(false);
        if (scriptJogador != null) scriptJogador.enabled = false;

        // Remove os raios que ainda estavam caindo na tela
        NotificacaoItem[] raiosRestantes = FindObjectsByType<NotificacaoItem>(FindObjectsSortMode.None);
        foreach (NotificacaoItem raio in raiosRestantes)
        {
            Destroy(raio.gameObject);
        }

        // Esconde o cronômetro e imprime o resultado final na tela e no Console
        if (textoTempo != null) textoTempo.gameObject.SetActive(false);

        float notaNormalizada = Mathf.Clamp01(vidaAtual / vidaFoco);
        string mensagemFinal = $"Fim do Estudo! Foco mantido: {(notaNormalizada * 100):F0}%";

        Debug.Log(mensagemFinal);

        if (textoScore != null)
        {
            textoScore.gameObject.SetActive(true);
            textoScore.text = mensagemFinal;
        }
    }
}