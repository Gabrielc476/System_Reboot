using System.Collections;
using UnityEngine;

public class KamikazeEnemy : EnemyBase
{
    public float touchDistance = 0.5f;
    public float explosionRadius = 1.5f;
    public float fuseTime = 0.5f;
    public LayerMask damageableLayers;

    private bool isFuseLit = false;
    private bool isExploding = false;

    public override void Initialize(float statMultiplier, UnityEngine.Pool.IObjectPool<GameObject> poolReference)
    {
        base.Initialize(statMultiplier, poolReference);
        isFuseLit = false;
        isExploding = false;
    }

    protected override void Move()
    {
        if (targetPlayer == null || isFuseLit) return;

        Vector3 pursuitDirection = (targetPlayer.position - transform.position).normalized;
        Vector3 separationDirection = CalculateSeparation();

        Vector3 finalDirection = (pursuitDirection + separationDirection).normalized;
        transform.position += finalDirection * currentSpeed * Time.deltaTime;

        if (finalDirection.x != 0) transform.localScale = new Vector3(Mathf.Sign(finalDirection.x), 1, 1);

        if (Vector3.Distance(transform.position, targetPlayer.position) <= touchDistance)
        {
            StartCoroutine(IgniteFuse());
        }
    }

    private IEnumerator IgniteFuse()
    {
        isFuseLit = true;
        yield return new WaitForSeconds(fuseTime);
        TriggerExplosion();
    }

    protected override void Die()
    {
        if (!isExploding) TriggerExplosion();
    }

    private void TriggerExplosion()
    {
        if (isExploding) return;
        isExploding = true;

        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(transform.position, explosionRadius, damageableLayers);

        foreach (Collider2D hit in hitObjects)
        {
            if (hit.CompareTag("Player") && hit.TryGetComponent<PlayerController>(out PlayerController player))
            {
                player.TakeDamage(currentDamage);
            }
            else if (hit.TryGetComponent<EnemyBase>(out EnemyBase hitEnemy) && hitEnemy.gameObject != this.gameObject)
            {
                hitEnemy.TakeDamage(currentDamage);
            }
        }

        base.Die();
    }
}