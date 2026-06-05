using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemObstacle : MonoBehaviour
{
    [Header("Escalonamento")]
    [Tooltip("Multiplicador global para redimensionar os itens do cenário em relação aos mechas")]
    public float scaleMultiplier = 2.5f;

    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _boxCollider;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider = GetComponent<BoxCollider2D>();
        if (_boxCollider == null)
        {
            _boxCollider = gameObject.AddComponent<BoxCollider2D>();
        }
    }

    /// <summary>
    /// Inicializa o item fatiando a textura original e configurando física/estética.
    /// </summary>
    public void Initialize(Texture2D spriteSheet, Rect pixelRect, bool isPhysical, int itemIndex)
    {
        gameObject.SetActive(true);

        // Criar o sprite dinamicamente a partir do sprite sheet
        Sprite itemSprite = Sprite.Create(
            spriteSheet,
            pixelRect,
            new Vector2(0.5f, 0.5f), // Pivô no centro
            100f,                    // Pixels Per Unit (PPU)
            0,
            SpriteMeshType.FullRect
        );

        _spriteRenderer.sprite = itemSprite;
        _spriteRenderer.sortingOrder = -50; // Renderizar acima do piso (-100), mas abaixo dos mechas e efeitos (geralmente 0+)

        // Configurar Colisor
        if (isPhysical)
        {
            _boxCollider.enabled = true;
            _boxCollider.size = itemSprite.bounds.size;
            _boxCollider.offset = Vector2.zero;
        }
        else
        {
            _boxCollider.enabled = false;
        }

        // Variações Estéticas respeitando a perspectiva isométrica
        ApplyAestheticVariations(itemIndex);
    }

    private void ApplyAestheticVariations(int itemIndex)
    {
        // Escala: base ajustada por scaleMultiplier com variação sutil entre 90% e 110%
        float randomScale = Random.Range(0.9f, 1.1f) * scaleMultiplier;
        transform.localScale = new Vector3(randomScale, randomScale, 1f);

        // Rotação: apenas itens redondos/desorganizados podem rotacionar totalmente
        // Caçambas, carros, vans e paletes isométricos não devem rotacionar para não quebrar a perspectiva do cenário.
        float randomRotation = 0f;
        if (itemIndex == 5 || itemIndex == 6 || itemIndex == 8) // Sacos de lixo (pretos/azul) e pneus empilhados
        {
            // Permitir rotação livre
            randomRotation = Random.Range(0f, 360f);
        }
        else
        {
            // Permitir apenas uma inclinação sutil de -5 a +5 graus
            randomRotation = Random.Range(-5f, 5f);
        }
        transform.localRotation = Quaternion.Euler(0f, 0f, randomRotation);

        // Variação sutil de cor/opacidade para riqueza visual
        // Evita cores puras, aplicando apenas uma variação de tom cinza-claro para branco
        float grayTone = Random.Range(0.9f, 1.0f);
        _spriteRenderer.color = new Color(grayTone, grayTone, grayTone, 1f);
    }

    /// <summary>
    /// Desativa o item para que possa ser retornado ao pool.
    /// </summary>
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
