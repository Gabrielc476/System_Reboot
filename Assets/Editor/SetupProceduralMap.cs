using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using System.IO;

public class SetupProceduralMap : EditorWindow
{
    [MenuItem("Tools/Setup Procedural Map")]
    public static void DoSetup()
    {
        Debug.Log("[SetupProceduralMap] Abrindo a cena principal...");
        string scenePath = "Assets/Scenes/SampleScene.unity";
        if (System.IO.File.Exists(scenePath))
        {
            EditorSceneManager.OpenScene(scenePath);
        }

        Debug.Log("[SetupProceduralMap] Iniciando configuração do Mapa Procedural...");

        // 1. Caminhos dos Sprites e Ajustes de Importação
        string cenarioDir = "Assets/Sprites/Cenario";
        if (!Directory.Exists(cenarioDir))
        {
            Directory.CreateDirectory(cenarioDir);
            AssetDatabase.Refresh();
        }

        string pisoPath = $"{cenarioDir}/piso.jpeg";
        string lixoPath = $"{cenarioDir}/lixo sem fundo.png";

        // Configurar Piso como Sprite, Repeat
        TextureImporter pisoImporter = AssetImporter.GetAtPath(pisoPath) as TextureImporter;
        if (pisoImporter != null)
        {
            bool needsReimport = false;
            if (pisoImporter.textureType != TextureImporterType.Sprite)
            {
                pisoImporter.textureType = TextureImporterType.Sprite;
                needsReimport = true;
            }
            if (pisoImporter.wrapMode != TextureWrapMode.Repeat)
            {
                pisoImporter.wrapMode = TextureWrapMode.Repeat;
                needsReimport = true;
            }
            if (needsReimport)
            {
                pisoImporter.SaveAndReimport();
                Debug.Log("[SetupProceduralMap] Importador do Piso configurado como Sprite e Repetição.");
            }
        }
        else
        {
            Debug.LogWarning($"[SetupProceduralMap] Piso não encontrado em: {pisoPath}");
        }

        // Configurar Lixo como Texture2D padrão
        TextureImporter lixoImporter = AssetImporter.GetAtPath(lixoPath) as TextureImporter;
        if (lixoImporter != null)
        {
            bool needsReimport = false;
            if (lixoImporter.textureType != TextureImporterType.Default)
            {
                lixoImporter.textureType = TextureImporterType.Default;
                needsReimport = true;
            }
            if (!lixoImporter.isReadable)
            {
                lixoImporter.isReadable = true;
                needsReimport = true;
            }
            if (needsReimport)
            {
                lixoImporter.SaveAndReimport();
                Debug.Log("[SetupProceduralMap] Importador de Lixo configurado como Texture2D padrão e legível.");
            }
        }
        else
        {
            Debug.LogWarning($"[SetupProceduralMap] Lixo não encontrado em: {lixoPath}");
        }

        AssetDatabase.Refresh();

        // 2. Garantir Diretório de Prefabs
        string prefabsDir = "Assets/Prefabs/Game";
        if (!Directory.Exists(prefabsDir))
        {
            Directory.CreateDirectory(prefabsDir);
            AssetDatabase.Refresh();
        }

        // 3. Criar ou Obter Prefab MapChunk
        string mapChunkPrefabPath = $"{prefabsDir}/MapChunk.prefab";
        MapChunk mapChunkPrefab = AssetDatabase.LoadAssetAtPath<MapChunk>(mapChunkPrefabPath);
        if (mapChunkPrefab == null)
        {
            GameObject tempGo = new GameObject("MapChunk");
            tempGo.AddComponent<SpriteRenderer>();
            tempGo.AddComponent<MapChunk>();

            GameObject prefabGo = PrefabUtility.SaveAsPrefabAsset(tempGo, mapChunkPrefabPath);
            DestroyImmediate(tempGo);
            mapChunkPrefab = prefabGo.GetComponent<MapChunk>();
            Debug.Log("[SetupProceduralMap] Prefab MapChunk criado com sucesso!");
        }

        // 4. Criar ou Obter Prefab ItemObstacle
        string itemObstaclePrefabPath = $"{prefabsDir}/ItemObstacle.prefab";
        ItemObstacle itemObstaclePrefab = AssetDatabase.LoadAssetAtPath<ItemObstacle>(itemObstaclePrefabPath);
        if (itemObstaclePrefab == null)
        {
            GameObject tempGo = new GameObject("ItemObstacle");
            tempGo.AddComponent<SpriteRenderer>();
            tempGo.AddComponent<ItemObstacle>();

            GameObject prefabGo = PrefabUtility.SaveAsPrefabAsset(tempGo, itemObstaclePrefabPath);
            DestroyImmediate(tempGo);
            itemObstaclePrefab = prefabGo.GetComponent<ItemObstacle>();
            Debug.Log("[SetupProceduralMap] Prefab ItemObstacle criado com sucesso!");
        }

        // 5. Instanciar/Configurar Manager no Cenário
        GameObject mapManagerGo = GameObject.Find("InfiniteMapManager");
        if (mapManagerGo == null)
        {
            mapManagerGo = new GameObject("InfiniteMapManager");
            Undo.RegisterCreatedObjectUndo(mapManagerGo, "Create InfiniteMapManager");
            Debug.Log("[SetupProceduralMap] Objeto InfiniteMapManager criado na cena.");
        }

        InfiniteMapManager mapManager = mapManagerGo.GetComponent<InfiniteMapManager>();
        if (mapManager == null)
        {
            mapManager = mapManagerGo.AddComponent<InfiniteMapManager>();
        }

        // Carregar assets de referência
        Sprite floorSpriteAsset = AssetDatabase.LoadAssetAtPath<Sprite>(pisoPath);
        Texture2D lixoTextureAsset = AssetDatabase.LoadAssetAtPath<Texture2D>(lixoPath);

        // Linkar propriedades via SerializedObject
        SerializedObject managerSO = new SerializedObject(mapManager);
        managerSO.FindProperty("chunkPrefab").objectReferenceValue = mapChunkPrefab;
        managerSO.FindProperty("itemObstaclePrefab").objectReferenceValue = itemObstaclePrefab;
        managerSO.FindProperty("floorSprite").objectReferenceValue = floorSpriteAsset;
        managerSO.FindProperty("itemSpriteSheet").objectReferenceValue = lixoTextureAsset;
        managerSO.FindProperty("chunkSize").floatValue = 20f;
        managerSO.FindProperty("loadRadius").intValue = 2;
        managerSO.FindProperty("minItemsPerChunk").intValue = 2;
        managerSO.FindProperty("maxItemsPerChunk").intValue = 5;

        managerSO.ApplyModifiedProperties();
        Debug.Log("[SetupProceduralMap] Referências vinculadas ao InfiniteMapManager.");

        // 6. Salvar Alterações na Cena
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());

        Debug.Log("[SetupProceduralMap] Configuração Concluída e Cena Salva!");
    }
}
