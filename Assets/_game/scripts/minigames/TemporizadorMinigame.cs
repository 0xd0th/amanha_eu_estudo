using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class TemporizadorMinigame : MonoBehaviour
{
    [Header("Configurações de Tempo")]
    public float tempoTotalSegundos = 30f; // Duração do minigame em segundos
    private float tempoRestante;
    private bool jogoEncerrado = false;

    [Header("Interface (UI)")]
    public TextMeshProUGUI textoTemporizador;

    [Header("O que acontece quando o tempo acaba")]
    public UnityEvent aoAcabarOTempo;

    private void Start()
    {
        tempoRestante = tempoTotalSegundos;
        AtualizarTextoTempo();
    }

    private void Update()
    {
        if (jogoEncerrado) return;

        if (tempoRestante > 0f)
        {
            tempoRestante -= Time.deltaTime;
            AtualizarTextoTempo();
        }
        else
        {
            tempoRestante = 0f;
            jogoEncerrado = true;
            AtualizarTextoTempo();
            FinalizarMinigame();
        }
    }

    private void AtualizarTextoTempo()
    {
        if (textoTemporizador == null) return;

        // Arredonda para cima para mostrar segundos inteiros (ex: 30, 29, 28...)
        int segundos = Mathf.CeilToInt(tempoRestante);
        textoTemporizador.text = $"Tempo: {segundos}s";
    }

    private void FinalizarMinigame()
    {
        Debug.Log("Tempo esgotado! Minigame finalizado.");
        
        // Dispara qualquer função conectada no Inspector (ex: voltar de cena, mostrar tela de vitória, etc.)
        aoAcabarOTempo?.Invoke();
    }
}