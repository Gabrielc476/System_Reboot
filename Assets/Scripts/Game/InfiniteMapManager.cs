using System.Collections.Generic;
using UnityEngine;

public class InfiniteMapManager : MonoBehaviour
{
    public static InfiniteMapManager Instance { get; private set; }

    [Header("Prefabs")]
    [Tooltip("Prefab do chunk contendo o script MapChunk e um SpriteRenderer")]
    public MapChunk chunkPrefab;
    [Tooltip("Prefab do item contendo o script ItemObstacle e um SpriteRenderer")]
    public ItemObstacle itemObstaclePrefab;

    [Header("Assets e Texturas")]
    [Tooltip("Sprite do piso (piso.jpeg)")]
    public Sprite floorSprite;
    [Tooltip("Textura do sprite sheet com os itens (lixo sem fundo.png)")]
    public Texture2D itemSpriteSheet;

    [Header("Configurações de Geração")]
    [Tooltip("Tamanho físico do chunk (20x20 unidades é o padrão recomendado)")]
    public float chunkSize = 20.0f;
    [Tooltip("Quantos chunks carregar ao redor do centro dos jogadores (raio 2 = grade de 5x5 chunks)")]
    public int loadRadius = 2;
    [Tooltip("Mínimo de itens de lixo gerados por chunk")]
    public int minItemsPerChunk = 2;
    [Tooltip("Máximo de itens de lixo gerados por chunk")]
    public int maxItemsPerChunk = 5;

    private Dictionary<Vector2Int, MapChunk> _activeChunks = new Dictionary<Vector2Int, MapChunk>();
    private Queue<MapChunk> _chunkPool = new Queue<MapChunk>();
    private Queue<ItemObstacle> _itemPool = new Queue<ItemObstacle>();

    private Rect[] _itemSlices;
    private HashSet<Vector2Int> _requiredCoords = new HashSet<Vector2Int>();
    private List<Vector2Int> _coordsToRemove = new List<Vector2Int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        DefineItemSlices();
    }

    private void Start()
    {
        // Carregamento inicial de chunks no início do jogo ao redor de (0,0)
        UpdateGrid(Vector3.zero);
    }

    private void Update()
    {
        // Calcular o centro dinâmico de todos os jogadores ativos no Co-op
        Vector3 targetPos = GetPlayersCenter();
        UpdateGrid(targetPos);
    }

    /// <summary>
    /// Calcula a média das coordenadas de todos os jogadores ativos.
    /// </summary>
    private Vector3 GetPlayersCenter()
    {
        Vector3 center = Vector3.zero;
        int activeCount = 0;

        if (GameManager.Instance != null && GameManager.Instance.activePlayers != null)
        {
            foreach (Transform player in GameManager.Instance.activePlayers)
            {
                if (player != null && player.gameObject.activeInHierarchy)
                {
                    center += player.position;
                    activeCount++;
                }
            }
        }

        if (activeCount > 0)
        {
            return center / activeCount;
        }

        // Fallback para o Player 1 configurado ou na cena
        if (GameManager.Instance != null && GameManager.Instance.player1Instance != null)
        {
            return GameManager.Instance.player1Instance.position;
        }

        GameObject fallbackPlayer = GameObject.Find("Player");
        if (fallbackPlayer != null)
        {
            return fallbackPlayer.transform.position;
        }

        return Vector3.zero;
    }

    /// <summary>
    /// Gerencia a ativação de chunks próximos e desativação dos distantes.
    /// </summary>
    private void UpdateGrid(Vector3 targetPosition)
    {
        // Determinar em qual coordenada de chunk o centro do alvo se encontra
        int currentX = Mathf.RoundToInt(targetPosition.x / chunkSize);
        int currentY = Mathf.RoundToInt(targetPosition.y / chunkSize);
        Vector2Int currentCoord = new Vector2Int(currentX, currentY);

        _requiredCoords.Clear();

        // Mapear coordenadas que precisam estar carregadas no raio
        for (int x = currentCoord.x - loadRadius; x <= currentCoord.x + loadRadius; x++)
        {
            for (int y = currentCoord.y - loadRadius; y <= currentCoord.y + loadRadius; y++)
            {
                _requiredCoords.Add(new Vector2Int(x, y));
            }
        }

        // Desativar chunks que ficaram muito distantes
        _coordsToRemove.Clear();
        foreach (var activeKvp in _activeChunks)
        {
            if (!_requiredCoords.Contains(activeKvp.Key))
            {
                _coordsToRemove.Add(activeKvp.Key);
            }
        }

        foreach (Vector2Int coord in _coordsToRemove)
        {
            MapChunk chunk = _activeChunks[coord];
            ReturnChunkToPool(chunk);
            _activeChunks.Remove(coord);
        }

        // Ativar ou criar novos chunks que estão próximos
        foreach (Vector2Int coord in _requiredCoords)
        {
            if (!_activeChunks.ContainsKey(coord))
            {
                MapChunk newChunk = GetChunkFromPool();
                newChunk.Initialize(
                    coord, 
                    chunkSize, 
                    floorSprite, 
                    itemSpriteSheet, 
                    _itemSlices, 
                    minItemsPerChunk, 
                    maxItemsPerChunk
                );
                _activeChunks.Add(coord, newChunk);
            }
        }
    }

    /// <summary>
    /// Mapeamento de pixels correspondente a cada um dos 10 itens da imagem lixo sem fundo.png (677x369).
    /// </summary>
    private void DefineItemSlices()
    {
        _itemSlices = new Rect[10];

        // y = 0 representa a base (parte de baixo) na Unity.
        _itemSlices[0] = new Rect(20f, 200f, 200f, 160f);   // Caçamba de lixo
        _itemSlices[1] = new Rect(320f, 230f, 90f, 130f);   // Lixeira em pé
        _itemSlices[2] = new Rect(490f, 230f, 170f, 130f);  // Lixeira deitada
        _itemSlices[3] = new Rect(30f, 90f, 230f, 130f);    // Carro hatch
        _itemSlices[4] = new Rect(400f, 90f, 260f, 160f);   // Van amassada
        _itemSlices[5] = new Rect(20f, 0f, 120f, 90f);      // Sacos pretos
        _itemSlices[6] = new Rect(160f, 10f, 70f, 80f);     // Saco azul
        _itemSlices[7] = new Rect(245f, 0f, 135f, 90f);     // Palete de madeira
        _itemSlices[8] = new Rect(410f, 10f, 80f, 80f);     // Pneus empilhados
        _itemSlices[9] = new Rect(510f, 10f, 150f, 80f);    // Tubos metálicos
    }

    #region Object Pooling

    // --- Pool de Chunks ---
    private MapChunk GetChunkFromPool()
    {
        if (_chunkPool.Count > 0)
        {
            return _chunkPool.Dequeue();
        }
        else
        {
            return Instantiate(chunkPrefab, transform);
        }
    }

    private void ReturnChunkToPool(MapChunk chunk)
    {
        chunk.Clear();
        _chunkPool.Enqueue(chunk);
    }

    // --- Pool de Itens (Obstáculos/Decorações) ---
    public ItemObstacle GetItemFromPool()
    {
        if (_itemPool.Count > 0)
        {
            ItemObstacle item = _itemPool.Dequeue();
            return item;
        }
        else
        {
            return Instantiate(itemObstaclePrefab);
        }
    }

    public void ReturnItemToPool(ItemObstacle item)
    {
        item.Deactivate();
        _itemPool.Enqueue(item);
    }

    #endregion
}
