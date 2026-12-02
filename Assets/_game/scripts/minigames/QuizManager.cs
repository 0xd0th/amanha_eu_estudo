
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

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
    [Header("Feedback da resposta")]
    [SerializeField, Min(0.1f)] private float answerFeedbackSeconds = 0.75f;
    [SerializeField] private Color correctAnswerColor = new Color32(65, 220, 100, 255);
    [SerializeField] private Color wrongAnswerColor = new Color32(255, 75, 75, 255);
    [Header("Cronômetro único da rodada")]
    [SerializeField, Min(0)] private float correctTimeBonus = 2f;
    [SerializeField, Min(0)] private float wrongTimePenalty = 3f;
    private AmanhaEuEstudo.Core.QuizRoundTimer roundTimer;
    private bool roundFinished;

    [Header("Piadas de encerramento (sorteadas por desempenho)")]
    [SerializeField, Min(0)] private float finalFeedbackSeconds = 2.5f;
    [SerializeField] private string[] highScoreJokes =
    {
        "O professor pediu seu currículo. Era só uma aula.",
        "Você estudou tanto que o PDF pediu férias.",
        "O gabarito conferiu as respostas com você.",
        "Pode guardar a cola. Hoje ela ficou desempregada."
    };
    [SerializeField] private string[] mediumScoreJokes =
    {
        "Metade conhecimento, metade fé. Método científico?",
        "O diploma vem. Talvez em suaves prestações.",
        "Seu cérebro abriu algumas abas. Outras travaram.",
        "Você e a matéria estão se conhecendo melhor."
    };
    [SerializeField] private string[] lowScoreJokes =
    {
        "Você marcou presença. O conhecimento faltou.",
        "O chute foi forte. A direção, nem tanto.",
        "Amanhã eu estudo. Hoje foi pesquisa de campo.",
        "O conteúdo entrou por um ouvido e pediu transferência."
    };
    private TMP_Text[] answerLabels;
    private Color[] originalLabelColors;

    private int perguntaAtual = 0;
    private int pontuacao = 0;

    private bool perguntaRespondida = false;

    private Button[] botoes;
    private bool configuredForLesson;
    private float initialRoundSeconds = 30f;
    [Header("Banco e prévia da rodada")]
    [SerializeField] private AmanhaEuEstudo.Core.EventCatalog questionBank;
    [SerializeField] private AmanhaEuEstudo.Core.BalanceConfig quizBalance;
    [SerializeField, Range(0, 100)] private int previewStudy = 30;
    [SerializeField, Min(0)] private int previewDebt;
    public float InitialRoundSeconds => initialRoundSeconds;
    public float RemainingSeconds => roundTimer != null ? roundTimer.RemainingSeconds : 0;
    public int QuestionCount => perguntas != null ? perguntas.Count : 0;

    // Called before Start: a round owns copied questions and its time limit.
    public void ConfigureRound(AmanhaEuEstudo.Core.QuizRound round)
    {
        if (botoes != null) throw new System.InvalidOperationException("Configure the quiz before Start.");
        if (round == null || round.Questions == null || round.Questions.Length == 0 || round.InitialSeconds <= 0)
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
        initialRoundSeconds = round.InitialSeconds;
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

        answerLabels = new TMP_Text[botoes.Length];
        originalLabelColors = new Color[botoes.Length];
        for (int i = 0; i < botoes.Length; i++)
        {
            answerLabels[i] = botoes[i].GetComponentInChildren<TMP_Text>(true);
            originalLabelColors[i] = answerLabels[i].color;
            int indice = i;

            botoes[i].onClick.AddListener(
                () => VerificarResposta(indice)
            );
        }

        if (timeFill != null)
        {
            timeFill.type = Image.Type.Filled;
            timeFill.fillMethod = Image.FillMethod.Horizontal;
            timeFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            timeFill.preserveAspect = false;
        }
        roundTimer = new AmanhaEuEstudo.Core.QuizRoundTimer(initialRoundSeconds);
        RefreshTimer();
        ExibirPergunta();
    }

    private void Update()
    {
        // Pause only during answer feedback and when the game itself is paused.
        if (roundFinished || perguntaRespondida || roundTimer == null) return;
        roundTimer.Tick(Time.deltaTime);
        RefreshTimer();
        if (roundTimer.IsExpired)
        {
            AmanhaEuEstudo.Gameplay.SoundEffects.Play("timeout");
            FinalizarQuiz();
        }
    }

    private void RefreshTimer()
    {
        if(timer!=null)timer.text=Mathf.CeilToInt(RemainingSeconds).ToString();
        if(timeFill!=null)timeFill.fillAmount=roundTimer!=null?roundTimer.Fill:0;
    }

    private void ExibirPergunta()
    {
        if (perguntaAtual >= perguntas.Count)
        {
            FinalizarQuiz();
            return;
        }

        perguntaRespondida = false;
        RefreshTimer();

        PerguntaQuiz atual = perguntas[perguntaAtual];

        pergunta.text =
            $"{perguntaAtual + 1}/{perguntas.Count}\n\n" +
            atual.enunciado;

        for (int i = 0; i < botoes.Length; i++)
        {
            botoes[i].gameObject.SetActive(i < atual.alternativas.Length);
            if (i >= atual.alternativas.Length) continue;
            TMP_Text texto =
                botoes[i].GetComponentInChildren<TMP_Text>();

            texto.text = atual.alternativas[i];
            texto.color = originalLabelColors[i];

            botoes[i].interactable = true;
        }
    }

    private void VerificarResposta(int alternativa)
    {
        if (perguntaRespondida || roundFinished || roundTimer == null || roundTimer.IsExpired)
            return;

        perguntaRespondida = true;

        PerguntaQuiz atual = perguntas[perguntaAtual];

        if (alternativa == atual.respostaCorreta)
        {
            pontuacao++;
            roundTimer.Adjust(Mathf.Max(0, correctTimeBonus));
            AmanhaEuEstudo.Gameplay.SoundEffects.Play("correct");
            Debug.Log("Resposta correta!");
        }
        else
        {
            roundTimer.Adjust(-Mathf.Max(0, wrongTimePenalty));
            AmanhaEuEstudo.Gameplay.SoundEffects.Play("wrong");
            Debug.Log("Resposta incorreta!");
        }

        // Keep this question visible and locked so repeated clicks cannot skip questions.
        foreach (var button in botoes) button.interactable = false;
        answerLabels[alternativa].color = alternativa == atual.respostaCorreta
            ? correctAnswerColor : wrongAnswerColor;
        RefreshTimer();
        float adjustment = alternativa == atual.respostaCorreta ? Mathf.Max(0,correctTimeBonus) : -Mathf.Max(0,wrongTimePenalty);
        string delta = adjustment >= 0 ? $"+{adjustment:0.#}" : $"{adjustment:0.#}";
        pergunta.text += roundTimer.IsExpired ? "\n\nTempo esgotado!" : $"\n\n{delta}s no cronômetro";
        StartCoroutine(AdvanceAfterFeedback());
    }

    private IEnumerator AdvanceAfterFeedback()
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, answerFeedbackSeconds));
        if (roundFinished) yield break;
        if (roundTimer.IsExpired) FinalizarQuiz();
        else ProximaPergunta();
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
        if (roundFinished) return;
        roundFinished = true;
        perguntaRespondida = true;
        AmanhaEuEstudo.Gameplay.EnvironmentAmbienceBootstrap.PlayAfterLesson(gameObject.scene);

        pergunta.text =
            PickFinalJoke() + "\n\n" +
            $"Pontuacao: {pontuacao}/{perguntas.Count}";

        timer.text = "";
        if (timeFill != null) timeFill.fillAmount = 0f;

        foreach (Button botao in botoes)
        {
            botao.gameObject.SetActive(false);
        }

        Debug.Log($"Pontuacao final: {pontuacao}");
        StartCoroutine(CompleteAfterFinalFeedback());
    }

    private string PickFinalJoke()
    {
        float score = perguntas.Count > 0 ? pontuacao / (float)perguntas.Count : 0;
        var jokes = score >= 0.8f ? highScoreJokes : score >= 0.5f ? mediumScoreJokes : lowScoreJokes;
        if (jokes == null || jokes.Length == 0) return "Amanhã eu estudo. Hoje foi pesquisa de campo.";
        string joke = jokes[Random.Range(0, jokes.Length)];
        return string.IsNullOrWhiteSpace(joke) ? "O conteúdo pediu uma segunda chance." : joke;
    }

    private IEnumerator CompleteAfterFinalFeedback()
    {
        // Leave enough time to read the joke before the shared results overlay opens.
        yield return new WaitForSeconds(Mathf.Max(0, finalFeedbackSeconds));
        OnQuizCompleted?.Invoke(pontuacao, perguntas.Count);
    }
}
