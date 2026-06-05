using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class SetupAudio : EditorWindow
{
    [MenuItem("Tools/Setup Audio Manager")]
    public static void DoSetup()
    {
        // 1. Ensure directories exist
        string audioEventDir = "Assets/Data/Audio";
        if (!Directory.Exists(audioEventDir))
        {
            Directory.CreateDirectory(audioEventDir);
            AssetDatabase.Refresh();
        }

        // Helper function to create or load an AudioEvent
        AudioEvent CreateOrGetAudioEvent(string name, string[] clipPaths, float volume = 1f)
        {
            string assetPath = $"{audioEventDir}/{name}.asset";
            AudioEvent evt = AssetDatabase.LoadAssetAtPath<AudioEvent>(assetPath);
            if (evt == null)
            {
                evt = ScriptableObject.CreateInstance<AudioEvent>();
                AssetDatabase.CreateAsset(evt, assetPath);
            }

            // Load clips
            List<AudioClip> clips = new List<AudioClip>();
            foreach (var cp in clipPaths)
            {
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(cp);
                if (clip != null)
                {
                    clips.Add(clip);
                }
                else
                {
                    Debug.LogWarning($"Clip not found at: {cp}");
                }
            }
            evt.clips = clips.ToArray();
            evt.volume = volume;
            evt.pitchMin = 0.8f;
            evt.pitchMax = 1.2f;
            EditorUtility.SetDirty(evt);
            return evt;
        }

        // 2. Create/Configure AudioEvents
        AudioEvent xpPickupEvt = CreateOrGetAudioEvent("SFX_XP_Pickup", new string[] {
            "Assets/Audio/SFX_XP_Pickup_1.wav",
            "Assets/Audio/SFX_XP_Pickup_2.wav"
        });

        AudioEvent lvlUpStingerEvt = CreateOrGetAudioEvent("SFX_LevelUp_Stinger", new string[] {
            "Assets/Audio/SFX_LevelUp_Stinger.wav"
        });

        AudioEvent cardDealEvt = CreateOrGetAudioEvent("SFX_Card_Deal", new string[] {
            "Assets/Audio/SFX_Card_Deal.wav"
        });

        AudioEvent cardDrawEvt = CreateOrGetAudioEvent("SFX_Card_Draw", new string[] {
            "Assets/Audio/SFX_Card_Draw.wav"
        });

        AudioEvent uiAcceptEvt = CreateOrGetAudioEvent("SFX_UI_Accept", new string[] {
            "Assets/Audio/SFX_UI_Accept.wav"
        });

        AudioEvent playerDmg1Evt = CreateOrGetAudioEvent("SFX_Player_Damage_1", new string[] {
            "Assets/Audio/SFX_Player_Damage_1.wav"
        });

        AudioEvent playerDmg2Evt = CreateOrGetAudioEvent("SFX_Player_Damage_2", new string[] {
            "Assets/Audio/SFX_Player_Damage_2.wav"
        });

        AudioEvent uiDenyEvt = CreateOrGetAudioEvent("SFX_UI_Deny", new string[] {
            "Assets/Audio/SFX_UI_Deny.wav"
        });

        AudioEvent uiDenyMutedEvt = CreateOrGetAudioEvent("SFX_UI_Deny_Muted", new string[] {
            "Assets/Audio/SFX_UI_Deny_Muted.wav"
        });

        AudioEvent enemyExplodeEvt = CreateOrGetAudioEvent("SFX_Enemy_Explode", new string[] {
            "Assets/Audio/SFX_Enemy_Explode.wav"
        });

        AudioEvent swordSwingEvt = CreateOrGetAudioEvent("SFX_Sword_Swing", new string[] {
            "Assets/Audio/SFX_Sword_Swing.wav"
        });

        AudioEvent swordHitEvt = CreateOrGetAudioEvent("SFX_Sword_Hit", new string[] {
            "Assets/Audio/SFX_Sword_Hit.wav"
        });

        // NOVOS EVENTOS DE ARMA
        AudioEvent pistolShootEvt = CreateOrGetAudioEvent("SFX_Pistol_Shoot", new string[] {
            "Assets/Audio/SFX_Pistol_Shoot.wav"
        }, 0.5f);

        AudioEvent sniperShootEvt = CreateOrGetAudioEvent("SFX_Sniper_Shoot", new string[] {
            "Assets/Audio/SFX_Sniper_Shoot.wav"
        }, 0.5f);

        AudioEvent shotgunShootEvt = CreateOrGetAudioEvent("SFX_Shotgun_Shoot", new string[] {
            "Assets/Audio/SFX_Shotgun_Shoot.wav"
        }, 0.5f);

        AudioEvent spearAttackEvt = CreateOrGetAudioEvent("SFX_Spear_Attack", new string[] {
            "Assets/Audio/SFX_Spear_Attack.wav"
        });

        AudioEvent flailAttackEvt = CreateOrGetAudioEvent("SFX_Flail_Attack", new string[] {
            "Assets/Audio/SFX_Flail_Attack.wav"
        });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 3. Find or create AudioManager GameObject
        GameObject audioManagerGO = GameObject.Find("AudioManager");
        if (audioManagerGO == null)
        {
            audioManagerGO = new GameObject("AudioManager");
            Undo.RegisterCreatedObjectUndo(audioManagerGO, "Create AudioManager");
        }

        // 4. Add/Get components
        var bridge = audioManagerGO.GetComponent<AudioManagerBridge>();
        if (bridge == null)
        {
            bridge = audioManagerGO.AddComponent<AudioManagerBridge>();
        }

        var musicMgr = audioManagerGO.GetComponent<MusicManager>();
        if (musicMgr == null)
        {
            musicMgr = audioManagerGO.AddComponent<MusicManager>();
        }

        // 5. Link using SerializedObject
        SerializedObject bridgeSO = new SerializedObject(bridge);
        bridgeSO.FindProperty("musicManager").objectReferenceValue = musicMgr;
        
        // Link weapons
        bridgeSO.FindProperty("swordAttack").objectReferenceValue = swordSwingEvt;
        bridgeSO.FindProperty("sniperAttack").objectReferenceValue = sniperShootEvt;
        bridgeSO.FindProperty("pistolAttack").objectReferenceValue = pistolShootEvt;
        bridgeSO.FindProperty("shotgunAttack").objectReferenceValue = shotgunShootEvt;
        bridgeSO.FindProperty("spearAttack").objectReferenceValue = spearAttackEvt;
        bridgeSO.FindProperty("flailAttack").objectReferenceValue = flailAttackEvt;
        
        // Link R-7 feedback
        SerializedProperty r7HitBeepsProp = bridgeSO.FindProperty("r7HitBeeps");
        r7HitBeepsProp.ClearArray();
        r7HitBeepsProp.InsertArrayElementAtIndex(0);
        r7HitBeepsProp.GetArrayElementAtIndex(0).objectReferenceValue = swordHitEvt;

        SerializedProperty r7DamageBeepsProp = bridgeSO.FindProperty("r7DamageBeeps");
        r7DamageBeepsProp.ClearArray();
        r7DamageBeepsProp.InsertArrayElementAtIndex(0);
        r7DamageBeepsProp.GetArrayElementAtIndex(0).objectReferenceValue = playerDmg1Evt;
        r7DamageBeepsProp.InsertArrayElementAtIndex(1);
        r7DamageBeepsProp.GetArrayElementAtIndex(1).objectReferenceValue = playerDmg2Evt;

        // Link Pickups & UI
        bridgeSO.FindProperty("xpPickup").objectReferenceValue = xpPickupEvt;
        bridgeSO.FindProperty("levelUpTransition").objectReferenceValue = lvlUpStingerEvt;

        bridgeSO.ApplyModifiedProperties();

        // 6. Mark scene dirty and save
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        
        Debug.Log("AudioManager and AudioEvent assets fully configured and saved successfully!");
    }
}
