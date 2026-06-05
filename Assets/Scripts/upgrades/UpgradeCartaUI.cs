using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCardUI : MonoBehaviour
{
    [Header("Componentes Visuais (Arraste do seu botão)")]
    public Image backgroundImage; // O componente Image do próprio botão
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI rarityText;
    public Button cardButton; // O componente Button do próprio botão

    [Header("Sprites de Fundo por Raridade")]
    public Sprite commonCardSprite;
    public Sprite rareCardSprite;
    public Sprite epicCardSprite;
    public Sprite legendaryCardSprite;
    public Sprite weaponUnlockCardSprite;

    private UpgradeCard currentCard;
    private Rarity currentRarity;

    public void ConfigurarCarta(UpgradeCard carta, Rarity raridade)
    {
        currentCard = carta;
        currentRarity = raridade;

        // Ajusta o layout dos componentes de forma programática para evitar bugs de esticamento ou sobreposição
        AjustarLayout();

        // Força cores legíveis no texto
        nameText.text = carta.cardName.Trim();
        nameText.color = Color.white;
        
        descriptionText.color = new Color(0.9f, 0.9f, 0.9f); // Cinza esbranquiçado legível

        if (carta.icon != null)
        {
            iconImage.sprite = carta.icon;
            
            // Se o sprite for vertical (mais alto do que largo), rotaciona diagonalmente a 45 graus
            // para preencher melhor a área do ícone e parecer muito mais imponente (estilo clássico RPG)
            if (carta.icon.rect.height > carta.icon.rect.width)
            {
                iconImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            }
            else
            {
                iconImage.rectTransform.localRotation = Quaternion.identity;
            }
        }

        // Configura o tipo do Image para Sliced para suportar 9-slicing
        backgroundImage.type = Image.Type.Sliced;
        backgroundImage.color = Color.white; // Reseta o tint para mostrar o sprite original

        if (carta.isWeaponUnlock)
        {
            rarityText.text = "NOVA ARMA";
            rarityText.color = new Color(0f, 1f, 0.5f); // Ciano/Verde neon chamativo
            backgroundImage.sprite = weaponUnlockCardSprite != null ? weaponUnlockCardSprite : commonCardSprite;
            descriptionText.text = carta.description.Trim();
        }
        else
        {
            rarityText.text = raridade.ToString().ToUpper();
            ConfigurarVisualRaridade(raridade);

            // Monta o texto mostrando exatamente os status que o jogador vai ganhar!
            string statusText = carta.description + "\n";
            var boosts = carta.GerarBoosts(raridade);
            foreach (var b in boosts)
            {
                if (b.tipo == StatType.Cooldown)
                {
                    statusText += $"<color=#00FF00>-{b.valor:0.##}s {b.tipo}</color>\n";
                }
                else
                {
                    statusText += $"<color=#00FF00>+{b.valor:0.##} {b.tipo}</color>\n";
                }
            }
            descriptionText.text = statusText.Trim();
        }

        // Limpa cliques antigos e avisa o Manager quando esta carta for clicada
        cardButton.onClick.RemoveAllListeners();
        cardButton.onClick.AddListener(OnCardClicked);
    }

    private void AjustarLayout()
    {
        // 1. Garante que o Background preenche a carta inteira
        if (backgroundImage != null)
        {
            RectTransform bgRect = backgroundImage.rectTransform;
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.pivot = new Vector2(0.5f, 0.5f);
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
        }

        // Garante que o componente Image do próprio GameObject do Botão fique transparente,
        // evitando que o quadrado branco padrão do Unity apareça por trás e bugue a transparência da carta
        if (cardButton != null)
        {
            UnityEngine.UI.Image btnImg = cardButton.GetComponent<UnityEngine.UI.Image>();
            if (btnImg != null)
            {
                btnImg.color = Color.clear;
            }
        }

        // 2. Alinha o Nome (Título) no topo (afastado das bordas)
        if (nameText != null)
        {
            RectTransform nameRect = nameText.rectTransform;
            nameRect.anchorMin = new Vector2(0.5f, 1f);
            nameRect.anchorMax = new Vector2(0.5f, 1f);
            nameRect.pivot = new Vector2(0.5f, 1f);
            nameRect.sizeDelta = new Vector2(340f, 65f);
            nameRect.anchoredPosition = new Vector2(0f, -65f); // Empurrado para baixo (fora da borda superior)
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.fontSize = 34f;
        }

        // 3. Alinha a Raridade logo abaixo do Nome
        if (rarityText != null)
        {
            RectTransform rarityRect = rarityText.rectTransform;
            rarityRect.anchorMin = new Vector2(0.5f, 1f);
            rarityRect.anchorMax = new Vector2(0.5f, 1f);
            rarityRect.pivot = new Vector2(0.5f, 1f);
            rarityRect.sizeDelta = new Vector2(340f, 35f);
            rarityRect.anchoredPosition = new Vector2(0f, -130f); // Afastado para baixo do Nome
            rarityText.alignment = TextAlignmentOptions.Center;
            rarityText.fontSize = 22f;
        }

        // 4. Alinha o ícone no meio (maior e com proporção preservada)
        if (iconImage != null)
        {
            iconImage.preserveAspect = true;
            RectTransform iconRect = iconImage.rectTransform;
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(220f, 130f); // Área maior para valorizar a arte da arma
            iconRect.anchoredPosition = new Vector2(0f, 20f); // Centralizado verticalmente na metade superior
        }

        // 5. Alinha a descrição (Stats/Efeito) na base (fora da borda inferior)
        if (descriptionText != null)
        {
            RectTransform descRect = descriptionText.rectTransform;
            descRect.anchorMin = new Vector2(0.5f, 0f);
            descRect.anchorMax = new Vector2(0.5f, 0f);
            descRect.pivot = new Vector2(0.5f, 0f);
            descRect.sizeDelta = new Vector2(340f, 150f);
            descRect.anchoredPosition = new Vector2(0f, 75f); // Centralizado no meio da metade inferior
            descriptionText.alignment = TextAlignmentOptions.Center; // Centraliza vertical e horizontalmente para um visual muito mais equilibrado
            descriptionText.fontSize = 22f;
        }
    }

    private void ConfigurarVisualRaridade(Rarity raridade)
    {
        switch (raridade)
        {
            case Rarity.Comum: 
                backgroundImage.sprite = commonCardSprite; 
                rarityText.color = Color.white; 
                break;
            case Rarity.Raro: 
                backgroundImage.sprite = rareCardSprite; 
                rarityText.color = new Color(0.2f, 0.6f, 1f); // Azul neon
                break; 
            case Rarity.Epico: 
                backgroundImage.sprite = epicCardSprite; 
                rarityText.color = new Color(0.85f, 0.3f, 1f); // Roxo neon
                break; 
            case Rarity.Lendario: 
                backgroundImage.sprite = legendaryCardSprite; 
                rarityText.color = new Color(1f, 0.8f, 0f); // Dourado neon
                break;
        }
    }

    private void OnCardClicked()
    {
        // Ao clicar, mandamos a carta e a raridade pro Manager aplicar no jogo!
        UpgradeManager.Instance.AplicarEscolha(currentCard, currentRarity);
    }
}