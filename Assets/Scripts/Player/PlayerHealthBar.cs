using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerHealthBar : MonoBehaviour
{
    [Header("Sprites")]
    [Tooltip("Arraste o QuadradoPuro.png aqui para preenchimento e fundo")]
    public Sprite fillSprite;

    [Header("Configuração Visual")]
    public Vector3 offset = new Vector3(0f, -1.5f, 0f);
    public Vector2 barSize = new Vector2(1.5f, 0.24f); // Maior e mais grossa para visibilidade máxima
    public Color barColor = Color.green;

    private PlayerHealth playerHealth;
    private Image fillImage;
    private GameObject canvasGo;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Start()
    {
        CreateHealthBar();
    }

    private void CreateHealthBar()
    {
        // 1. Cria o GameObject do Canvas World Space
        canvasGo = new GameObject("HealthBarCanvas");
        canvasGo.transform.SetParent(transform);
        canvasGo.transform.localPosition = offset;
        canvasGo.transform.localRotation = Quaternion.identity;
        canvasGo.transform.localScale = new Vector3(0.01f, 0.01f, 1f); 

        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 10; // Garante renderização por cima do player e inimigos

        // 2. Cria o Fundo Preto (Background) usando o QuadradoPuro
        GameObject bgGo = new GameObject("Background");
        bgGo.transform.SetParent(canvasGo.transform, false);
        Image bgImage = bgGo.AddComponent<Image>();
        bgImage.sprite = fillSprite;
        bgImage.color = new Color(0.05f, 0.05f, 0.05f, 0.95f); // Preto fosco de alto contraste
        RectTransform bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.sizeDelta = barSize * 100f; 

        // 3. Cria a barra de Vida (Fill) usando o QuadradoPuro
        GameObject fillGo = new GameObject("Fill");
        fillGo.transform.SetParent(bgGo.transform, false);
        fillImage = fillGo.AddComponent<Image>();
        fillImage.sprite = fillSprite;
        fillImage.color = barColor;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

        RectTransform fillRect = fillGo.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero; // Expande para preencher a moldura de fundo
        
        // Bordas de 3 pixels para destacar a barra
        fillRect.offsetMin = new Vector2(3f, 3f);
        fillRect.offsetMax = new Vector2(-3f, -3f);
    }

    private void Update()
    {
        if (playerHealth != null && fillImage != null)
        {
            float fillPct = playerHealth.CurrentHealth / playerHealth.MaxHealth;
            fillImage.fillAmount = Mathf.Clamp01(fillPct);

            // Transição clássica de cor: verde -> amarelo -> vermelho
            if (fillPct > 0.5f)
            {
                fillImage.color = Color.green;
            }
            else if (fillPct > 0.2f)
            {
                fillImage.color = Color.yellow;
            }
            else
            {
                fillImage.color = Color.red;
            }
        }
    }
}
