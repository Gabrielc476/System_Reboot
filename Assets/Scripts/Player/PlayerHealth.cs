using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private PlayerData data;
    private SpriteRenderer spriteRenderer;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => data != null ? data.maxHealth : 100f;
    public bool IsInvincible { get; private set; } = false;

    private AudioSource audioSource;

    // Método de Injeção de Dependência chamado pelo Orquestrador
    public void Initialize(PlayerData playerData, SpriteRenderer renderer)
    {
        data = playerData;
        spriteRenderer = renderer;
        CurrentHealth = data.maxHealth;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void TakeDamage(float amount)
    {
        // Se já está piscando (invencível) ou morto, ignora o dano
        if (IsInvincible || CurrentHealth <= 0) return;

        CurrentHealth -= amount;
        Debug.Log($"<color=orange>Player tomou {amount} de dano! Vida restante: {CurrentHealth}/{data.maxHealth}</color>");

        if (AudioManagerBridge.Instance != null && audioSource != null)
        {
            AudioManagerBridge.Instance.PlayR7Feedback(true, audioSource);
        }

        if (CurrentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(IFrameRoutine());
        }
    }

    private IEnumerator IFrameRoutine()
    {
        IsInvincible = true;

        // Guarda a cor original para não bugar o sprite depois
        Color originalColor = spriteRenderer.color;
        Color damageColor = Color.red;

        float elapsed = 0f;
        float blinkInterval = 0.1f; // Velocidade da piscada

        // Faz o personagem piscar em vermelho enquanto o tempo de I-Frame durar
        while (elapsed < data.iFrameDuration)
        {
            spriteRenderer.color = spriteRenderer.color == originalColor ? damageColor : originalColor;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // Garante que a cor volte ao normal no final
        spriteRenderer.color = originalColor;
        IsInvincible = false;
    }

    private void Die()
    {
        Debug.Log("<color=red>GAME OVER! O jogador foi destruído.</color>");

        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.ShowGameOver();
        }

        // Em um jogo Co-op, nós desativamos o jogador em vez de Destruir (Destroy), 
        // para que ele possa ser revivido por um amigo depois!
        gameObject.SetActive(false);
    }
}