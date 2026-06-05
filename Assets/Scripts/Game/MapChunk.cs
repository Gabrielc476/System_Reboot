using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class MapChunk : MonoBehaviour
{
    public Vector2Int Coordinate { get; private set; }

    private SpriteRenderer _floorRenderer;
    private List<ItemObstacle> _spawnedItems = new List<ItemObstacle>();

    private void Awake()
    {
        _floorRenderer = GetComponent<SpriteRenderer>();
        // Garantir que o piso fique renderizado no fundo
        _floorRenderer.sortingOrder = -100;
    }

    /// <summary>
    /// Inicializa o chunk de mapa, posiciona-o e popula com itens aleatórios.
    /// </summary>
    public void Initialize(Vector2Int coordinate, float chunkSize, Sprite floorSprite, Texture2D itemSpriteSheet, Rect[] itemSlices, int minItems, int maxItems)
    {
        Coordinate = coordinate;
        transform.position = new Vector3(coordinate.x * chunkSize, coordinate.y * chunkSize, 0f);
        gameObject.name = $"Chunk_{coordinate.x}_{coordinate.y}";
        gameObject.SetActive(true);

        // Configurar a imagem do piso
        _floorRenderer.sprite = floorSprite;
        _floorRenderer.drawMode = SpriteDrawMode.Tiled;
        _floorRenderer.size = new Vector2(chunkSize, chunkSize);

        // Limpar qualquer item anterior que possa ter sobrado no reaproveitamento do pool
        ClearSpawnedItems();

        // Popular o chunk com itens
        PopulateChunk(chunkSize, itemSpriteSheet, itemSlices, minItems, maxItems);
    }

    private void PopulateChunk(float chunkSize, Texture2D itemSpriteSheet, Rect[] itemSlices, int minItems, int maxItems)
    {
        if (InfiniteMapManager.Instance == null) return;

        int itemCount = Random.Range(minItems, maxItems + 1);
        List<Vector2> localPositions = new List<Vector2>();

        // Margem de segurança para os itens não spawnarem exatamente na borda do chunk
        float margin = 2f;
        float halfSize = chunkSize / 2f;
        float limit = halfSize - margin;

        for (int i = 0; i < itemCount; i++)
        {
            // Tenta achar uma posição livre sem sobreposição por até 10 tentativas
            Vector2 localPos = Vector2.zero;
            bool foundPosition = false;

            for (int attempt = 0; attempt < 10; attempt++)
            {
                float rx = Random.Range(-limit, limit);
                float ry = Random.Range(-limit, limit);
                Vector2 candidatePos = new Vector2(rx, ry);

                // Verificar distância dos outros itens já gerados neste chunk
                bool overlap = false;
                foreach (Vector2 existingPos in localPositions)
                {
                    if (Vector2.Distance(candidatePos, existingPos) < 3.0f) // distância de 3 unidades entre itens
                    {
                        overlap = true;
                        break;
                    }
                }

                if (!overlap)
                {
                    localPos = candidatePos;
                    foundPosition = true;
                    break;
                }
            }

            if (!foundPosition) continue; // Pula este item se não achou espaço

            // Sorteia o item do sprite sheet (índice 0 a 9)
            int itemIndex = Random.Range(0, itemSlices.Length);

            // Determina se o item é físico ou decorativo
            bool isPhysical = DetermineIfPhysical(itemIndex);

            // Resgata um ItemObstacle do pool gerenciado
            ItemObstacle item = InfiniteMapManager.Instance.GetItemFromPool();
            if (item != null)
            {
                item.transform.SetParent(transform);
                item.transform.localPosition = localPos;
                item.Initialize(itemSpriteSheet, itemSlices[itemIndex], isPhysical, itemIndex);
                _spawnedItems.Add(item);
                localPositions.Add(localPos);
            }
        }
    }

    private bool DetermineIfPhysical(int itemIndex)
    {
        // 0: Caçamba, 1: Lixeira em pé, 3: Carro, 4: Van, 9: Tubos metálicos -> Sempre Físicos
        // 5: Sacos pretos, 6: Saco azul, 7: Palete -> Sempre Decorativos (passável)
        // 2: Lixeira deitada, 8: Pneus empilhados -> 50% de chance de cada
        switch (itemIndex)
        {
            case 0:
            case 1:
            case 3:
            case 4:
            case 9:
                return true;
            case 5:
            case 6:
            case 7:
                return false;
            case 2:
            case 8:
                return Random.value > 0.5f;
            default:
                return false;
        }
    }

    /// <summary>
    /// Limpa todos os itens deste chunk e os desativa para retornar ao pool.
    /// </summary>
    public void Clear()
    {
        ClearSpawnedItems();
        gameObject.SetActive(false);
    }

    private void ClearSpawnedItems()
    {
        foreach (ItemObstacle item in _spawnedItems)
        {
            if (item != null && InfiniteMapManager.Instance != null)
            {
                item.transform.SetParent(null);
                InfiniteMapManager.Instance.ReturnItemToPool(item);
            }
        }
        _spawnedItems.Clear();
    }
}
