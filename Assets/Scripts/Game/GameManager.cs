using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // --- SINGLETON BLINDADO ---
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            // Se o Player ou Spawner tentar acessar o GameManager antes do Awake dele rodar, 
            // ele procura a si mesmo na cena automaticamente (nova API da Unity 6).
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GameManager>();
            }
            return _instance;
        }
    }

    [Header("Registro Global")]
    public List<Transform> activePlayers = new List<Transform>();

    [Header("Co-op Config")]
    public GameObject playerPrefab;
    public Transform player1Instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        if (activePlayers == null)
        {
            activePlayers = new List<Transform>();
        }
    }

    private void Start()
    {
        if (player1Instance == null)
        {
            GameObject pGo = GameObject.Find("Player");
            if (pGo != null) player1Instance = pGo.transform;
        }
    }

    public void StartSingleplayer()
    {
        CleanStartUI();
        if (player1Instance != null)
        {
            player1Instance.GetComponent<PlayerInputHandler>().InitializeInput(null);
        }
        UpgradeManager.Instance.StartInitialUpgrade();
    }

    public void StartCoop()
    {
        CleanStartUI();
        if (player1Instance != null)
        {
            player1Instance.GetComponent<PlayerInputHandler>().InitializeInputForKeyboardAndMouse();
        }
        SpawnPlayer2();
        UpgradeManager.Instance.StartInitialUpgrade();
    }

    private void CleanStartUI()
    {
        if (HUDManager.Instance != null && HUDManager.Instance.startMenuPanel != null)
        {
            HUDManager.Instance.startMenuPanel.SetActive(false);
        }
    }

    private void SpawnPlayer2()
    {
        if (playerPrefab == null || player1Instance == null) return;
        Vector3 spawnPos = player1Instance.position + Vector3.right * 2.5f;
        GameObject p2 = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        PlayerController p2Controller = p2.GetComponent<PlayerController>();
        if (p2Controller != null)
        {
            p2Controller.playerIndex = 1;
        }
        PlayerInputHandler p2Input = p2.GetComponent<PlayerInputHandler>();
        if (p2Input != null && UnityEngine.InputSystem.Gamepad.all.Count > 0)
        {
            p2Input.InitializeInput(UnityEngine.InputSystem.Gamepad.all[0]);
        }
    }

    public void RegisterPlayer(Transform player)
    {
        if (player != null && !activePlayers.Contains(player))
        {
            activePlayers.Add(player);
            Debug.Log($"[GameManager] Player registrado! Total: {activePlayers.Count}");
        }
    }

    public void UnregisterPlayer(Transform player)
    {
        if (player != null && activePlayers.Contains(player))
        {
            activePlayers.Remove(player);
            Debug.Log($"[GameManager] Player removido. Restante: {activePlayers.Count}");
        }
    }
}