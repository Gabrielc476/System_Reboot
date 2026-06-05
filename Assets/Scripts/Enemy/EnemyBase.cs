using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Collider2D))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Dados do Inimigo")]
    public EnemyData data;
    public GameObject xpGemPrefab;

    [Header("Boids - Separação")]
    public float separationRadius = 0.5f;
    public float separationWeight = 1.5f;
    public LayerMask enemyLayer;

    protected float currentHealth;
    protected float currentDamage;
    protected float currentSpeed;
    protected bool isDead = false;

    // O alvo atual da IA
    protected Transform targetPlayer;
    protected Vector3 surroundOffset;

    private IObjectPool<GameObject> myPool;
    private static Collider2D[] neighbors = new Collider2D[10];

    private ContactFilter2D enemyFilter;
    private bool isFilterSetup = false;

    private SpriteRenderer spriteRenderer;
    private Coroutine flashCoroutine;
    private Color originalColor = Color.white;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public virtual void Initialize(float statMultiplier, IObjectPool<GameObject> poolReference)
    {
        myPool = poolReference;
        isDead = false;

        currentHealth = data.baseHealth * statMultiplier;
        currentDamage = data.baseDamage * statMultiplier;
        currentSpeed = data.baseSpeed * Random.Range(0.85f, 1.15f);
        surroundOffset = Random.insideUnitCircle * 2f;

        // Reseta o feedback visual ao tirar da piscina (Pooling safe!)
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    protected virtual void Update()
    {
        UpdateTarget();
        Move();
    }

    protected abstract void Move();

    private void UpdateTarget()
    {
        // Se não houver GameManager ou se todos morreram, o inimigo não tem alvo
        if (GameManager.Instance == null || GameManager.Instance.activePlayers.Count == 0)
        {
            targetPlayer = null;
            return;
        }

        float closestDistance = float.MaxValue;
        Transform closestPlayer = null;

        // Acha o jogador mais perto deste inimigo
        foreach (Transform player in GameManager.Instance.activePlayers)
        {
            float distance = (transform.position - player.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlayer = player;
            }
        }

        targetPlayer = closestPlayer;
    }

    public virtual void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        // Feedback de Hit Flash (piscar em vermelho)
        Flash(Color.red, 0.1f);

        // Feedback de Números de Dano (TextMeshPro flutuante)
        DamageNumberSpawner.Spawn(transform.position, amount);

        if (currentHealth <= 0) Die();
    }

    public void Flash(Color color, float duration)
    {
        if (spriteRenderer == null) return;
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine(color, duration));
    }

    private System.Collections.IEnumerator FlashRoutine(Color color, float duration)
    {
        spriteRenderer.color = color;
        yield return new WaitForSeconds(duration);
        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }

    protected virtual void Die()
    {
        // Garante que só morre uma vez por spawn e evita double de-pooling
        if (isDead) return;
        isDead = true;

        // Incrementa o contador de kills do jogador no HUD
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.RegisterKill();
        }

        // O SISTEMA DE DROP: Cospe a gema na posição atual do monstro
        if (xpGemPrefab != null)
        {
            Instantiate(xpGemPrefab, transform.position, Quaternion.identity);
        }

        // DEVOLVE PARA A PISCINA (Pooling original mantido intacto)
        if (myPool != null) myPool.Release(gameObject);
        else gameObject.SetActive(false);
    }

    protected Vector3 CalculateSeparation()
    {
        if (!isFilterSetup)
        {
            enemyFilter.useLayerMask = true;
            enemyFilter.SetLayerMask(enemyLayer);
            enemyFilter.useTriggers = true;
            isFilterSetup = true;
        }

        Vector3 separationMove = Vector3.zero;
        int count = Physics2D.OverlapCircle(transform.position, separationRadius, enemyFilter, neighbors);
        int validNeighbors = 0;

        for (int i = 0; i < count; i++)
        {
            if (neighbors[i].gameObject != this.gameObject)
            {
                Vector3 directionToNeighbor = transform.position - neighbors[i].transform.position;
                float distance = directionToNeighbor.magnitude;

                if (distance > 0)
                {
                    separationMove += directionToNeighbor.normalized / distance;
                    validNeighbors++;
                }
            }
        }

        if (validNeighbors > 0) separationMove /= validNeighbors;
        return separationMove * separationWeight;
    }

    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent<PlayerController>(out PlayerController player))
            {
                player.TakeDamage(currentDamage);
            }
        }
    }
}