using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class PauseManager : MonoBehaviour
{
    [Header("Painéis de UI")]
    public GameObject pauseMenuUI;
    public GameObject opcoesPanelUI;
    public GameObject primeiroBotaoSelecionado;

    [Header("Configurações de Áudio")]
    public Slider sliderVolume;

    [Header("Sprites - Jogador (Alto Contraste)")]
    public SpriteRenderer jogadorSpriteRenderer;
    public Sprite spriteJogadorNormal;
    public Sprite spriteJogadorDaltonico;

    [Header("Sprites - Raios (Alto Contraste)")]
    public Sprite spriteRaioNormal;
    public Sprite spriteRaioDaltonico;

    [Header("Paleta de Cores UI (Acessibilidade)")]
    public Color corFundoNormal = new Color(0f, 0f, 0f, 0.7f);
    public Color corTextoNormal = Color.white;
    public Color corFundoDaltonico = new Color(0.05f, 0.15f, 0.3f, 0.95f);
    public Color corTextoDaltonico = Color.yellow; // Amarelo de alto contraste

    [Header("Elementos de UI para Alterar Paleta")]
    public Image[] imagensUI;                 // Fundo do menu e painéis
    public TextMeshProUGUI[] textosUI;        // Apenas os textos dentro dos botões (Continuar, Opções, Sair)
    public TextMeshProUGUI textoDiaEStatus;   // Texto separado que fica direto sobre o fundo azul

    public static bool isPaused = false;
    public static bool modoDaltonicoAtivo = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                if (opcoesPanelUI != null && opcoesPanelUI.activeSelf)
                {
                    FecharOpcoes();
                }
                else
                {
                    Resume();
                }
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        if (opcoesPanelUI != null) opcoesPanelUI.SetActive(false);
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        if (opcoesPanelUI != null) opcoesPanelUI.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;

        if (primeiroBotaoSelecionado != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(primeiroBotaoSelecionado);
        }
    }

    public void AbrirOpcoes()
    {
        pauseMenuUI.SetActive(false);
        opcoesPanelUI.SetActive(true);
    }

    public void FecharOpcoes()
    {
        opcoesPanelUI.SetActive(false);
        pauseMenuUI.SetActive(true);
    }

    public void AlterarVolume(float valor)
    {
        AudioListener.volume = valor;
    }

    public void VoltarAoMenuPrincipal(string nomeCenaMenu)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMenu);
    }

    // Método disparado pelo Dropdown do Modo Daltônico
    public void AlterarModoDaltonico(int indiceOpcao)
    {
        modoDaltonicoAtivo = (indiceOpcao == 1);

        // 1. Alterna paleta da UI (fundo e textos)
        if (modoDaltonicoAtivo)
        {
            AplicarPaleta(corFundoDaltonico, corTextoDaltonico);
        }
        else
        {
            AplicarPaleta(corFundoNormal, corTextoNormal);
        }

        // 2. Alterna o Sprite do Jogador
        if (jogadorSpriteRenderer != null)
        {
            jogadorSpriteRenderer.sprite = modoDaltonicoAtivo ? spriteJogadorDaltonico : spriteJogadorNormal;
        }

        // 3. Alterna Sprites das Notificações/Raios na tela
        AtualizarRaiosExistentes();
    }

    private void AplicarPaleta(Color corFundo, Color corTexto)
    {
        if (imagensUI != null)
        {
            foreach (Image img in imagensUI)
            {
                if (img != null) img.color = corFundo;
            }
        }

        // Aplica a cor configurada no Inspector para os textos dos botões
        if (textosUI != null)
        {
            foreach (TextMeshProUGUI txt in textosUI)
            {
                if (txt != null) txt.color = corTexto;
            }
        }

        // Mantém o TextoDiaEStatus branco no modo normal e usa a cor de alto contraste no modo daltônico
        if (textoDiaEStatus != null)
        {
            textoDiaEStatus.color = modoDaltonicoAtivo ? corTextoDaltonico : Color.white;
        }
    }

    private void AtualizarRaiosExistentes()
    {
        NotificacaoItem[] notificacoesAtivas = FindObjectsByType<NotificacaoItem>(FindObjectsSortMode.None);
        foreach (NotificacaoItem item in notificacoesAtivas)
        {
            item.AtualizarSprite();
        }
    }
}