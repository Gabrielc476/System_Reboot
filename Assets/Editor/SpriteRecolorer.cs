using UnityEngine;
using UnityEditor;
using System.IO;

public class SpriteRecolorer : EditorWindow
{
    [MenuItem("Tools/Recolor Player 2")]
    public static void RecolorPlayer2()
    {
        string sourcePath = "Assets/Sprites/Principal/robo_principal.png";
        string destPath = "Assets/Sprites/Principal/robo_principal_P2.png";

        Texture2D originalTex = AssetDatabase.LoadAssetAtPath<Texture2D>(sourcePath);
        if (originalTex == null)
        {
            // Fallback to Robô principal.png (with Unicode character) if the copy wasn't updated
            sourcePath = "Assets/Sprites/Principal/Robô principal.png";
            originalTex = AssetDatabase.LoadAssetAtPath<Texture2D>(sourcePath);
        }

        if (originalTex == null)
        {
            Debug.LogError("Sprite do jogador não encontrado em Assets/Sprites/Principal/robo_principal.png ou Robô principal.png");
            EditorUtility.DisplayDialog("Erro", "Sprite do jogador original não encontrado em Assets/Sprites/Principal!", "OK");
            return;
        }

        // 1. Make the source texture temporarily readable
        TextureImporter importer = AssetImporter.GetAtPath(sourcePath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("Falha ao carregar o TextureImporter do sprite original.");
            return;
        }

        bool originalReadable = importer.isReadable;
        bool originalAlphaIsTransparency = importer.alphaIsTransparency;

        if (!originalReadable)
        {
            importer.isReadable = true;
            AssetDatabase.ImportAsset(sourcePath, ImportAssetOptions.ForceUpdate);
            originalTex = AssetDatabase.LoadAssetAtPath<Texture2D>(sourcePath);
        }

        // 2. Create the copy texture
        Texture2D newTex = new Texture2D(originalTex.width, originalTex.height, TextureFormat.RGBA32, false);
        Color[] pixels = originalTex.GetPixels();
        Color[] newPixels = new Color[pixels.Length];

        // 3. Shift Hue to create Player 2 colors (e.g., Green/Purple theme instead of Blue/Orange)
        // We shift the hue by 150 degrees (approx 0.42 in 0-1 scale) to transform blue elements into green
        float hueShift = 0.42f; 

        for (int i = 0; i < pixels.Length; i++)
        {
            Color c = pixels[i];
            if (c.a > 0.01f) // Only shift non-transparent pixels
            {
                Color.RGBToHSV(c, out float h, out float s, out float v);
                
                // Shift Hue
                h = (h + hueShift) % 1.0f;
                
                Color shiftedColor = Color.HSVToRGB(h, s, v);
                shiftedColor.a = c.a; // Maintain original transparency
                newPixels[i] = shiftedColor;
            }
            else
            {
                newPixels[i] = Color.clear;
            }
        }

        newTex.SetPixels(newPixels);
        newTex.Apply();

        // 4. Save to PNG
        byte[] bytes = newTex.EncodeToPNG();
        File.WriteAllBytes(destPath, bytes);
        DestroyImmediate(newTex);

        // 5. Restore original texture settings if we modified them
        if (!originalReadable)
        {
            importer.isReadable = originalReadable;
            AssetDatabase.ImportAsset(sourcePath, ImportAssetOptions.ForceUpdate);
        }

        // 6. Configure the Player 2 texture settings to match the original
        TextureImporter destImporter = AssetImporter.GetAtPath(destPath) as TextureImporter;
        if (destImporter != null)
        {
            destImporter.textureType = importer.textureType;
            destImporter.spriteImportMode = importer.spriteImportMode;
            destImporter.spritePixelsPerUnit = importer.spritePixelsPerUnit;
            destImporter.alphaIsTransparency = importer.alphaIsTransparency;
            destImporter.filterMode = importer.filterMode;
            destImporter.textureCompression = importer.textureCompression;
            destImporter.isReadable = false;
            destImporter.SaveAndReimport();
        }

        AssetDatabase.Refresh();
        Debug.Log($"<color=lime><b>[Recolorer]</b></color> Sprite recolorido com sucesso e salvo em: {destPath}");
        EditorUtility.DisplayDialog("Sucesso", "Sprite do Jogador 2 criado com sucesso!\nSalvo em: " + destPath, "OK");
    }

    [MenuItem("Tools/Create Player Prefab")]
    public static void CreatePlayerPrefab()
    {
        GameObject playerGo = GameObject.Find("Player");
        if (playerGo == null)
        {
            Debug.LogError("GameObject 'Player' não encontrado na cena!");
            EditorUtility.DisplayDialog("Erro", "Objeto 'Player' não encontrado na cena para criar o prefab!", "OK");
            return;
        }

        // Assign P2 Sprite to the PlayerController component
        PlayerController pc = playerGo.GetComponent<PlayerController>();
        if (pc != null)
        {
            Sprite p2Sprite = null;
            var assets = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Principal/robo_principal_P2.png");
            foreach (var asset in assets)
            {
                if (asset is Sprite s) { p2Sprite = s; break; }
            }
            pc.player2Sprite = p2Sprite;
            EditorUtility.SetDirty(playerGo);
        }

        string folderPath = "Assets/Prefabs/Game";
        if (!System.IO.Directory.Exists(folderPath))
        {
            System.IO.Directory.CreateDirectory(folderPath);
        }

        string prefabPath = folderPath + "/Player.prefab";
        
        // Save the GameObject as a prefab and connect it
        GameObject prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(playerGo, prefabPath, InteractionMode.UserAction);
        
        if (prefab != null)
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.playerPrefab = prefab;
                gm.player1Instance = playerGo.transform;
                EditorUtility.SetDirty(gm);
            }
            Debug.Log($"<color=lime><b>[Prefab Creator]</b></color> Prefab criado com sucesso em: {prefabPath}");
            EditorUtility.DisplayDialog("Sucesso", "Prefab do Jogador criado com sucesso em: " + prefabPath, "OK");
        }
        else
        {
            Debug.LogError("Falha ao criar o prefab do Player.");
        }
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Fix Player Prefab")]
    public static void FixPlayerPrefab()
    {
        string prefabPath = "Assets/Prefabs/Game/Player.prefab";
        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(prefabPath);
        if (prefabRoot == null)
        {
            Debug.LogError("Player.prefab não encontrado em " + prefabPath);
            return;
        }

        PolygonCollider2D poly = prefabRoot.GetComponent<PolygonCollider2D>();
        if (poly != null)
        {
            DestroyImmediate(poly, true);
            Debug.Log("PolygonCollider2D antigo removido.");
        }

        CapsuleCollider2D capsule = prefabRoot.GetComponent<CapsuleCollider2D>();
        if (capsule == null)
        {
            capsule = prefabRoot.AddComponent<CapsuleCollider2D>();
            Debug.Log("CapsuleCollider2D adicionado.");
        }

        capsule.size = new Vector2(1.2f, 2.2f);
        capsule.direction = CapsuleDirection2D.Vertical;
        capsule.offset = new Vector2(0f, 0f);

        PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
        PrefabUtility.UnloadPrefabContents(prefabRoot);
        
        Debug.Log("<color=lime><b>[Prefab Fixer]</b></color> Prefab do Player updated with CapsuleCollider2D.");
        EditorUtility.DisplayDialog("Sucesso", "Física e colisores do Prefab Player corrigidos!", "OK");
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Setup Card Sprites")]
    public static void SetupCardSprites()
    {
        // 1. Find all card UIs in the scene (including inactive ones)
        UpgradeCardUI[] cardUIs = Resources.FindObjectsOfTypeAll<UpgradeCardUI>();
        if (cardUIs == null || cardUIs.Length == 0)
        {
            Debug.LogError("[Card Setup] Nenhum componente UpgradeCardUI encontrado na cena!");
            EditorUtility.DisplayDialog("Erro", "Nenhum componente UpgradeCardUI encontrado na cena!", "OK");
            return;
        }

        // 2. Load the 5 sprites
        Sprite common = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/card_common.png");
        Sprite rare = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/card_rare.png");
        Sprite epic = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/card_epic.png");
        Sprite legendary = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/card_legendary.png");
        Sprite unlock = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/card_unlock.png");

        if (common == null || rare == null || epic == null || legendary == null || unlock == null)
        {
            Debug.LogError($"[Card Setup] Falha ao carregar um ou mais sprites! Comum: {common != null}, Rara: {rare != null}, Épica: {epic != null}, Lendária: {legendary != null}, Desbloqueio: {unlock != null}");
            EditorUtility.DisplayDialog("Erro", "Falha ao carregar um ou mais sprites da pasta Assets/Sprites/UI/!", "OK");
            return;
        }

        // 3. Assign the sprites to each card UI component
        int count = 0;
        foreach (var ui in cardUIs)
        {
            // Skip prefabs (we only want scene instances)
            if (PrefabUtility.IsPartOfPrefabAsset(ui)) continue;

            ui.commonCardSprite = common;
            ui.rareCardSprite = rare;
            ui.epicCardSprite = epic;
            ui.legendaryCardSprite = legendary;
            ui.weaponUnlockCardSprite = unlock;

            EditorUtility.SetDirty(ui);
            count++;
        }

        // 4. Save changes
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log($"<color=lime><b>[Card Setup]</b></color> Configurados {count} cards com os novos sprites de raridades e salvos na cena.");
        EditorUtility.DisplayDialog("Sucesso", $"Sprites dos {count} cards configurados com sucesso na cena!", "OK");
    }
}
