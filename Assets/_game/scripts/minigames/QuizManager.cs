
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [Header("Elementos da Interface")]
    [SerializeField] private TMP_Text pergunta;
    [SerializeField] private TMP_Text timer;
    [SerializeField] private Image timeFill;

    [SerializeField] private Button opcao1;
    [SerializeField] private Button opcao2;
    [SerializeField] private Button opcao3;
    [SerializeField] private Button opcao4;

    [Header("Configuração do Quiz")]
    [SerializeField] private List<PerguntaQuiz> perguntas;

    private int perguntaAtual = 0;
    private int pontuacao = 0;

    private float tempoRestante = 30f;
    private bool perguntaRespondida = false;

    private Button[] botoes;
    private bool configuredForLesson;
    private float secondsPerQuestion = 30f;
    [Header("Banco e prévia da rodada")]
    [SerializeField] private AmanhaEuEstudo.Core.EventCatalog questionBank;
    [SerializeField] private AmanhaEuEstudo.Core.BalanceConfig quizBalance;
    [SerializeField, Range(0, 100)] private int previewStudy = 30;
    [SerializeField, Min(0)] private int previewDebt;
    public float SecondsPerQuestion => secondsPerQuestion;
    public int QuestionCount => perguntas != null ? perguntas.Count : 0;

    // Called before Start: a round owns copied questions and its time limit.
    public void ConfigureRound(AmanhaEuEstudo.Core.QuizRound round)
    {
        if (botoes != null) throw new System.InvalidOperationException("Configure the quiz before Start.");
        if (round == null || round.Questions == null || round.Questions.Length == 0 || round.SecondsPerQuestion <= 0)
            throw new System.ArgumentException("Invalid quiz round.");
        var configured = new List<PerguntaQuiz>();
        foreach (var q in round.Questions)
        {
            if (q == null || q.options == null || q.options.Length < 3 || q.options.Length > 4
                || q.correct < 0 || q.correct >= q.options.Length)
                throw new System.ArgumentException("Invalid quiz question.");
            configured.Add(new PerguntaQuiz { enunciado = q.prompt, alternativas = (string[])q.options.Clone(), respostaCorreta = q.correct });
        }
        perguntas = configured;
        secondsPerQuestion = round.SecondsPerQuestion;
        configuredForLesson = true;
    }

    public event System.Action<int, int> OnQuizCompleted; // (acertos, total), lido pelo fluxo do jogo

    [System.Serializable]
    public class PerguntaQuiz
    {
        public string enunciado;
        public string[] alternativas = new string[4];

        [Range(0, 3)]
        public int respostaCorreta;
    }

    private void Start()
    {
        if (!configuredForLesson)
        {
            if (questionBank == null || quizBalance == null)
            {
                Debug.LogError("Configure o banco e o balanceamento do quiz no Inspector.", this);
                enabled = false;
                return;
            }
            var rules = quizBalance.rules.quiz ?? new AmanhaEuEstudo.Core.QuizRoundRules();
            ConfigureRound(rules.Draw(questionBank.data.questions, previewStudy, previewDebt, new System.Random()));
        }

        botoes = new Button[]
        {
            opcao1,
            opcao2,
            opcao3,
            opcao4
        };

        for (int i = 0; i < botoes.Length; i++)
        {
            int indice = i;

            botoes[i].onClick.AddListener(
                () => VerificarResposta(indice)
            );
        }

        ExibirPergunta();
    }

    private void Update()
    {
        if (perguntaRespondida || perguntaAtual >= perguntas.Count)
            return;

        tempoRestante -= Time.deltaTime;

        timer.text = Mathf.CeilToInt(tempoRestante).ToString();
        if (timeFill != null) timeFill.fillAmount = Mathf.Clamp01(tempoRestante / secondsPerQuestion);

        if (tempoRestante <= 0)
        {
            tempoRestante = 0;
            perguntaRespondida = true;

            AmanhaEuEstudo.Gameplay.SoundEffects.Play("timeout");
            Debug.Log("Tempo esgotado!");

            ProximaPergunta();
        }
    }

    private void ExibirPergunta()
    {
        if (perguntaAtual >= perguntas.Count)
        {
            FinalizarQuiz();
            return;
        }

        perguntaRespondida = false;
        tempoRestante = secondsPerQuestion;

        timer.text = Mathf.CeilToInt(secondsPerQuestion).ToString();
        if (timeFill != null) timeFill.fillAmount = 1f;

        PerguntaQuiz atual = perguntas[perguntaAtual];

        pergunta.text =
            $"Pergunta {perguntaAtual + 1}/{perguntas.Count}\n\n" +
            atual.enunciado;

        for (int i = 0; i < botoes.Length; i++)
        {
            botoes[i].gameObject.SetActive(i < atual.alternativas.Length);
            if (i >= atual.alternativas.Length) continue;
            TMP_Text texto =
                botoes[i].GetComponentInChildren<TMP_Text>();

            texto.text = atual.alternativas[i];

            botoes[i].interactable = true;
        }
    }

    private void VerificarResposta(int alternativa)
    {
        if (perguntaRespondida)
            return;

        perguntaRespondida = true;

        PerguntaQuiz atual = perguntas[perguntaAtual];

        if (alternativa == atual.respostaCorreta)
        {
            pontuacao++;
            AmanhaEuEstudo.Gameplay.SoundEffects.Play("correct");
            Debug.Log("Resposta correta!");
        }
        else
        {
            AmanhaEuEstudo.Gameplay.SoundEffects.Play("wrong");
            Debug.Log("Resposta incorreta!");
        }

        ProximaPergunta();
    }

    private void ProximaPergunta()
    {
        foreach (Button botao in botoes)
        {
            botao.interactable = false;
        }

        perguntaAtual++;

        ExibirPergunta();
    }

    private void FinalizarQuiz()
    {
        perguntaRespondida = true;

        pergunta.text =
            "Quiz finalizado!\n\n" +
            $"Pontuacao: {pontuacao}/{perguntas.Count}";

        timer.text = "";
        if (timeFill != null) timeFill.fillAmount = 0f;

        foreach (Button botao in botoes)
        {
            botao.gameObject.SetActive(false);
        }

        Debug.Log($"Pontuacao final: {pontuacao}");
        OnQuizCompleted?.Invoke(pontuacao, perguntas.Count);
    }
}
