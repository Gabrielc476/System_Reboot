using UnityEngine;
using TMPro;

public class XPGem : MonoBehaviour
{
    [Tooltip("Quantidade de XP que o Mecha ganha ao pegar esta gema")]
    public float xpAmount = 10f;

    [Header("Magnetismo / Atração")]
    [Tooltip("Raio de detecção a partir do qual a gema é atraída pelo jogador")]
    public float pullRadius = 3f;
    [Tooltip("Velocidade inicial de atração")]
    public float basePullSpeed = 2f;
    [Tooltip("Velocidade máxima de atração")]
    public float maxPullSpeed = 12f;
    [Tooltip("Taxa de aceleração do movimento de atração")]
    public float acceleration = 8f;

    private Transform targetPlayer;
    private float currentPullSpeed;

    private void Update()
    {
        // Se o jogo estiver pausado ou não houver jogadores ativos, nada a fazer
        if (Time.timeScale <= 0f || GameManager.Instance == null || GameManager.Instance.activePlayers.Count == 0) return;

        // Se já temos um alvo sendo perseguido, move em direção a ele
        if (targetPlayer != null)
        {
            PullTowardsTarget();
            return;
        }

        // Procura o jogador mais próximo dentro do raio de magnetismo
        float closestSqrDistance = pullRadius * pullRadius;
        Transform closestPlayer = null;

        foreach (Transform player in GameManager.Instance.activePlayers)
        {
            // Ignora jogadores desativados (mortos)
            if (player == null || !player.gameObject.activeInHierarchy) continue;

            float sqrDistance = (transform.position - player.position).sqrMagnitude;
            if (sqrDistance < closestSqrDistance)
            {
                closestSqrDistance = sqrDistance;
                closestPlayer = player;
            }
        }

        if (closestPlayer != null)
        {
            targetPlayer = closestPlayer;
            currentPullSpeed = basePullSpeed;
        }
    }

    private void PullTowardsTarget()
    {
        // Se o jogador-alvo for desativado/destruído, cancela a perseguição
        if (targetPlayer == null || !targetPlayer.gameObject.activeInHierarchy)
        {
            targetPlayer = null;
            return;
        }

        Vector3 direction = (targetPlayer.position - transform.position).normalized;

        // Aceleração progressiva para sensação de "sabor" (juice/pop)
        currentPullSpeed = Mathf.Min(currentPullSpeed + acceleration * Time.deltaTime, maxPullSpeed);

        // Movimentação em direção ao jogador
        transform.position += direction * currentPullSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Confirma se quem encostou na gema foi realmente o jogador
        if (collision.CompareTag("Player"))
        {
            Debug.Log($"<color=yellow>[GEMA]</color> Fui tocada por: {collision.gameObject.name} (Tag: {collision.tag})");
            // Usa o Singleton para mandar o XP sem precisar de FindObjectOfType (Ultra rápido!)
            if (ExperienceManager.Instance != null)
            {
                ExperienceManager.Instance.AddXP(xpAmount);
                if (AudioManagerBridge.Instance != null)
                {
                    AudioManagerBridge.Instance.PlayXPPickup(collision.GetComponent<AudioSource>());
                }
            }
            else
            {
                Debug.LogWarning("<color=yellow>[AVISO]</color> ExperienceManager não encontrado na cena!");
            }

            // A gema cumpriu seu propósito. Pode ser destruída.
            Destroy(gameObject);
        }
    }
}

public class DamageNumber : MonoBehaviour
{
    private TextMeshPro tmpText;
    private float floatSpeed = 1.5f;
    private float fadeSpeed = 2f;
    private float lifetime = 0.8f;
    private Color textColor;
    private Vector3 randomOffset;

    public void Setup(float damageAmount, Color color)
    {
        tmpText = GetComponent<TextMeshPro>();
        if (tmpText == null)
        {
            tmpText = gameObject.AddComponent<TextMeshPro>();
        }

        // Configurações básicas de renderização do TMP em World Space
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.fontSize = 4f;
        
        // Renderizar por cima de inimigos e cenários
        tmpText.sortingOrder = 100;
        
        // Garante que o texto exiba o valor arredondado do dano
        tmpText.text = Mathf.RoundToInt(damageAmount).ToString();
        
        // Aplica variação de escala para dar um efeito "pop" orgânico
        float randomScale = Random.Range(0.85f, 1.15f);
        transform.localScale = new Vector3(randomScale, randomScale, 1f);

        textColor = color;
        tmpText.color = textColor;

        // Variação suave lateral para dar efeito de dispersão
        randomOffset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(0.2f, 0.5f), 0f);
        
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Se o jogo estiver pausado, congela a animação
        if (Time.timeScale <= 0f) return;

        // Movimento de subida e dispersão lateral
        transform.position += (Vector3.up * floatSpeed + randomOffset) * Time.deltaTime;
        
        // Desacelera a dispersão lateral gradualmente
        randomOffset = Vector3.Lerp(randomOffset, Vector3.zero, Time.deltaTime * 5f);

        // Desbota a opacidade (fade-out)
        textColor.a -= fadeSpeed * Time.deltaTime;
        if (tmpText != null)
        {
            tmpText.color = textColor;
        }
    }
}

public static class DamageNumberSpawner
{
    public static void Spawn(Vector3 position, float damageAmount)
    {
        // Instancia o novo GameObject para o texto de dano
        GameObject go = new GameObject("DamageNumber");
        go.transform.position = position + new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(0.1f, 0.3f), 0f);
        
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        
        // Associa a fonte padrão se configurada no projeto
        if (TMP_Settings.defaultFontAsset != null)
        {
            tmp.font = TMP_Settings.defaultFontAsset;
        }
        
        DamageNumber dn = go.AddComponent<DamageNumber>();
        
        // Amarelo vibrante/alaranjado para excelente legibilidade e contraste
        Color damageColor = new Color(1f, 0.8f, 0.2f);
        dn.Setup(damageAmount, damageColor);
    }
}