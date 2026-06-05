using System.Collections;
using UnityEngine;

public class SpearWeapon : WeaponBase
{
    [Header("Efeito de Ataque")]
    public GameObject pierceEffectPrefab;

    [Header("Ajustes do Efeito")]
    public float effectAngleOffset = -45f;

    private Transform currentTarget;
    private float lastAttackTime = 0f;

    protected override bool CanAttack()
    {
        // Usa o alcance atualizado de upgrades (currentRange)
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(playerTransform.position, currentRange, data.enemyLayer);
        float closestDistance = float.MaxValue;
        currentTarget = null;

        foreach (var hit in hitEnemies)
        {
            if (!hit.TryGetComponent<EnemyBase>(out _)) continue;

            float distanceSqr = (playerTransform.position - hit.transform.position).sqrMagnitude;
            if (distanceSqr < closestDistance)
            {
                closestDistance = distanceSqr;
                currentTarget = hit.transform;
            }
        }
        return currentTarget != null;
    }

    protected override void ExecuteAttack()
    {
        if (currentTarget == null) return;

        // --- DEBUG DO COOLDOWN ---
        float timeSinceLastAttack = Time.time - lastAttackTime;
        Debug.Log($"<color=lime>[COOLDOWN CHECK]</color> Tempo desde o último ataque: <color=yellow><b>{timeSinceLastAttack:F2}s</b></color>");
        lastAttackTime = Time.time;

        // 1. Previne erro matemático se o inimigo estiver no pixel exato do jogador (0 de distância)
        Vector3 directionVector = currentTarget.position - playerTransform.position;
        if (directionVector == Vector3.zero) directionVector = Vector3.right;
        Vector3 attackDirection = directionVector.normalized;

        // =========================================================
        // 2. EXECUÇÃO GARANTIDA: O alvo MAIS PRÓXIMO toma dano direto!
        // Não depende da Unity achar o colisor, é dano cirúrgico (usa currentDamage).
        // =========================================================
        if (currentTarget.TryGetComponent<EnemyBase>(out EnemyBase mainTarget))
        {
            mainTarget.TakeDamage(currentDamage);
        }

        // 3. Perfuração: O raio de colisão agora serve só para os inimigos de trás (usa alcance e dano atualizados)
        RaycastHit2D[] hits = Physics2D.CircleCastAll(playerTransform.position, 0.5f, attackDirection, currentRange, data.enemyLayer);
        foreach (var hit in hits)
        {
            // Se for o alvo principal, ignora (para não tomar dano 2 vezes)
            if (hit.transform == currentTarget) continue;

            if (hit.collider.TryGetComponent<EnemyBase>(out EnemyBase enemy))
            {
                enemy.TakeDamage(currentDamage);
            }
        }

        // 4. Efeito Visual estourando no inimigo principal
        if (pierceEffectPrefab != null)
        {
            float attackAngle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
            GameObject effectInstance = Instantiate(pierceEffectPrefab, currentTarget.position, Quaternion.Euler(0, 0, attackAngle + effectAngleOffset));
            StartCoroutine(AttackEffectRoutine(effectInstance));
        }
    }

    private IEnumerator AttackEffectRoutine(GameObject effectObject)
    {
        if (effectObject == null) yield break;
        SpriteRenderer sr = effectObject.GetComponent<SpriteRenderer>();
        if (sr == null) yield break;

        Vector3 originalScale = effectObject.transform.localScale;
        Color originalColor = sr.color;
        float elapsed = 0f;
        float duration = 0.15f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;

            effectObject.transform.localScale = new Vector3(originalScale.x * Mathf.Lerp(1f, 3f, percent), originalScale.y, originalScale.z);
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, Mathf.Lerp(1f, 0f, percent));
            yield return null;
        }
        Destroy(effectObject);
    }
}