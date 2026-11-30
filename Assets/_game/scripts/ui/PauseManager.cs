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
    public Color corTextoDaltonico = Color.yellow;

    [Header("Elementos de UI para Alterar Paleta")]
    public Image[] imagensUI;
    public TextMeshProUGUI[] textosUI;
    public TextMeshProUGUI textoDiaEStatus;

    public static bool isPaused = false;
    public static bool modoDaltonicoAtivo = false;

    private void Start()
    {
        modoDaltonicoAtivo = PlayerPrefs.GetInt("ModoDaltonico", modoDaltonicoAtivo ? 1 : 0) == 1;
        AplicarEstadoDaltonico();
    }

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
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        if (opcoesPanelUI != null) opcoesPanelUI.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;

        if (primeiroBotaoSelecionado != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(primeiroBotaoSelecionado);
        }
    }

    public void AbrirOpcoes()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (opcoesPanelUI != null) opcoesPanelUI.SetActive(true);
    }

    public void FecharOpcoes()
    {
        if (opcoesPanelUI != null) opcoesPanelUI.SetActive(false);
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
    }

    public void AlterarVolume(float valor)
    {
        AudioListener.volume = valor;
    }

    public void VoltarAoMenuPrincipal(string nomeCenaMenu)
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(nomeCenaMenu);
    }

    // Para Toggle (Boolean) -> Dynamic bool
    public void AlterarModoDaltonicoToggle(bool ativo)
    {
        modoDaltonicoAtivo = ativo;
        PlayerPrefs.SetInt("ModoDaltonico", ativo ? 1 : 0);
        PlayerPrefs.Save();
        AplicarEstadoDaltonico();
    }

    // Para Dropdown (Int) -> Dynamic int
    public void AlterarModoDaltonico(int indiceOpcao)
    {
        AlterarModoDaltonicoToggle(indiceOpcao == 1);
    }

    private void AplicarEstadoDaltonico()
    {
        if (modoDaltonicoAtivo)
        {
            AplicarPaleta(corFundoDaltonico, corTextoDaltonico);
        }
        else
        {
            AplicarPaleta(corFundoNormal, corTextoNormal);
        }

        if (jogadorSpriteRenderer != null)
        {
            jogadorSpriteRenderer.sprite = modoDaltonicoAtivo ? spriteJogadorDaltonico : spriteJogadorNormal;
        }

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

        if (textosUI != null)
        {
            foreach (TextMeshProUGUI txt in textosUI)
            {
                if (txt != null) txt.color = corTexto;
            }
        }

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