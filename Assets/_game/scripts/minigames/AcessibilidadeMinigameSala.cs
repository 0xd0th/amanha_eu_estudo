using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AcessibilidadeMinigameSala : MonoBehaviour
{
    [Header("Configuração de Persistência")]
    [Tooltip("Use exatamente a mesma chave do seu PauseManager (ex: ModoDaltonico ou AltoContraste)")]
    public string chavePlayerPrefs = "ModoDaltonico";

    [Header("Cenário da Sala de Aula (SpriteRenderer ou UI Image)")]
    public SpriteRenderer cenarioSpriteRenderer; // Use se o fundo for um objeto 2D na cena
    public Image cenarioUIImage;                 // Use se o fundo estiver dentro de um Canvas
    public Sprite spritePadrao;
    public Sprite spriteDaltonico;

    [Header("Elementos Extras (Rótulos A1, A2, Ícones)")]
    [Tooltip("Objetos que só devem aparecer no modo daltônico (ex: textos A1, A2, bordas extras)")]
    public GameObject[] elementosApenasDaltonico;

    [Header("Ajuste de Cores de Interação (Opcional)")]
    public Graphic[] elementosUI;
    public Color corPadrao = Color.white;
    public Color corDaltonico = new Color(0f, 0.85f, 0.9f, 1f); // Turquesa de alto contraste

    private void Start()
    {
        AtualizarModoDaltonico();
    }

    // Você pode chamar este método diretamente pelo botão/Toggle do PauseManager
    public void AtualizarModoDaltonico()
    {
        bool ativo = PlayerPrefs.GetInt(chavePlayerPrefs, 0) == 1;

        // 1. Troca o sprite do cenário (Sala de Aula)
        if (cenarioSpriteRenderer != null)
            cenarioSpriteRenderer.sprite = ativo ? spriteDaltonico : spritePadrao;

        if (cenarioUIImage != null)
            cenarioUIImage.sprite = ativo ? spriteDaltonico : spritePadrao;

        // 2. Ativa ou desativa rótulos e símbolos extras (como A1, A2, B1, B2)
        if (elementosApenasDaltonico != null)
        {
            foreach (GameObject obj in elementosApenasDaltonico)
            {
                if (obj != null) obj.SetActive(ativo);
            }
        }

        // 3. Ajusta cores de botões/elementos de UI se houver
        if (elementosUI != null)
        {
            foreach (Graphic item in elementosUI)
            {
                if (item != null) item.color = ativo ? corDaltonico : corPadrao;
            }
        }
    }
}