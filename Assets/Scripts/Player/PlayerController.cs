using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerController : MonoBehaviour
{
    [Header("Configurações do Jogador")]
    public PlayerData playerData;
    public SpriteRenderer playerSprite;

    [Header("Co-op Config")]
    public int playerIndex = 0;
    public Sprite player2Sprite;

    private PlayerInputHandler inputHandler;
    private PlayerMovement movement;
    private PlayerHealth health;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();

        if (playerData != null && playerSprite != null)
        {
            movement.Initialize(playerData, inputHandler);
            health.Initialize(playerData, playerSprite);
        }
    }

    private void OnEnable()
    {
        // Se anuncia para o mundo ao nascer
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterPlayer(transform);
            return;
        }
        Debug.Log("Game manager não foi encontrado");
    }

    private void OnDisable()
    {
        // Se remove do mundo ao morrer (ou ser desativado)
        if (GameManager.Instance != null) GameManager.Instance.UnregisterPlayer(transform);
    }

    private void Start()
    {
        if (playerIndex == 1 && player2Sprite != null)
        {
            playerSprite.sprite = player2Sprite;
        }
        if (CameraTargetManager.Instance != null)
        {
            CameraTargetManager.Instance.AddPlayer(transform, 1f, 2f);
        }
    }

    private void Update()
    {
        if (inputHandler.ConsumeDash())
            movement.ExecuteDash(inputHandler.MoveInput, 15f, 0.2f);
    }

    private void OnDestroy()
    {
        if (CameraTargetManager.Instance != null)
            CameraTargetManager.Instance.RemovePlayer(transform);
    }

    public void TakeDamage(float amount)
    {
        health.TakeDamage(amount);
    }
}