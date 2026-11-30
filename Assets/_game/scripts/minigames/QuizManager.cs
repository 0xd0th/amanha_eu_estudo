
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [Header("Elementos da Interface")]
    [SerializeField] private TMP_Text pergunta;
    [SerializeField] private TMP_Text timer;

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

    // Called by the scene bridge before Start. Standalone previews keep their old sample questions.
    public void ConfigureLesson(System.Collections.Generic.IReadOnlyList<AmanhaEuEstudo.Core.QuizQuestion> source)
    {
        if (botoes != null) throw new System.InvalidOperationException("Configure the lesson before Start.");
        if (source == null || source.Count != 2) throw new System.ArgumentException("A lesson needs two questions.");
        var configured = new List<PerguntaQuiz>();
        foreach (var q in source)
        {
            if (q == null || q.options == null || q.options.Length < 3 || q.options.Length > 4
                || q.correct < 0 || q.correct >= q.options.Length)
                throw new System.ArgumentException("Invalid lesson question.");
            configured.Add(new PerguntaQuiz {enunciado=q.prompt, alternativas=(string[])q.options.Clone(), respostaCorreta=q.correct});
        }
        perguntas = configured;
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
        if (!configuredForLesson) perguntas = new List<PerguntaQuiz>
        {
            new PerguntaQuiz
            {
                enunciado = "Qual estrutura de dados segue o principio LIFO?",
                alternativas = new string[]
                {
                    "Fila (Queue)",
                    "Pilha (Stack)",
                    "Lista (List)",
                    "Arvore (Tree)"
                },
                respostaCorreta = 1
            },

            new PerguntaQuiz
            {
                enunciado = "Qual componente executa instrucoes de um programa?",
                alternativas = new string[]
                {
                    "Memoria RAM",
                    "Disco rigido",
                    "Processador (CPU)",
                    "Placa de video"
                },
                respostaCorreta = 2
            },

            new PerguntaQuiz
            {
                enunciado = "Qual protocolo atribui enderecos IP automaticamente?",
                alternativas = new string[]
                {
                    "DNS",
                    "HTTP",
                    "FTP",
                    "DHCP"
                },
                respostaCorreta = 3
            }
        };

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

        if (tempoRestante <= 0)
        {
            tempoRestante = 0;
            perguntaRespondida = true;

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
        tempoRestante = 30f;

        timer.text = "30";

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
            Debug.Log("Resposta correta!");
        }
        else
        {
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

        foreach (Button botao in botoes)
        {
            botao.gameObject.SetActive(false);
        }

        Debug.Log($"Pontuacao final: {pontuacao}");
        OnQuizCompleted?.Invoke(pontuacao, perguntas.Count);
    }
}
