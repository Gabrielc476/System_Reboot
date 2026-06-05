using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq; // Precisamos disso para organizar a lista de inimigos facilmente!

public class SniperWeapon : WeaponBase
{
    [Header("Referências da Sniper")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public SpriteRenderer gunSprite;

    [Header("Atributos de Tiro")]
    public float bulletSpeed = 35f;

    [Tooltip("Quantos inimigos a bala atravessa antes de sumir? (999 = infinito)")]
    public int pierceCount = 999;

    private Transform currentTarget;

    public override void Initialize(WeaponData weaponData, Transform player)
    {
        base.Initialize(weaponData, player);
        StartCoroutine(AimRoutine());
    }

    // A rotina de mira contínua serve para a arma não ficar parada apontando pro nada
    // Ela continua seguindo o inimigo mais próximo visualmente.
    private IEnumerator AimRoutine()
    {
        float targetFindInterval = 0.15f;
        float timer = 0f;

        while (true)
        {
            timer += Time.deltaTime;
            if (timer >= targetFindInterval)
            {
                timer = 0f;
                if (!isAttacking) // Só procura alvo visual se não estiver no meio de um ataque
                {
                    FindClosestEnemy();
                }
            }

            if (currentTarget != null)
            {
                Vector2 aimDir = currentTarget.position - transform.position;
                float aimAngle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;

                transform.rotation = Quaternion.Euler(0, 0, aimAngle);

                if (gunSprite != null)
                {
                    gunSprite.flipY = (aimAngle > 90 || aimAngle < -90);
                }
            }
            yield return null;
        }
    }

    private void FindClosestEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(playerTransform.position, data.range, data.enemyLayer);
        float closestDistance = Mathf.Infinity;
        currentTarget = null;

        foreach (var hit in hits)
        {
            // Opcional: Aqui você pode checar se o inimigo tem vida maior que 0
            float distance = Vector2.Distance(playerTransform.position, hit.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = hit.transform;
            }
        }
    }

    protected override bool CanAttack()
    {
        FindClosestEnemy(); // Garante que temos pelo menos um alvo antes de atirar
        return currentTarget != null;
    }

    protected override void ExecuteAttack()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogError("Sniper: Prefab da bala ou FirePoint faltando!");
            return;
        }

        // Verificamos o valor antes de começar
        Debug.Log($"Sniper disparando! Tiros totais: {currentProjectiles}");

        StartCoroutine(SniperMultiTargetRoutine());
    }

    private IEnumerator SniperMultiTargetRoutine()
    {
        // Usamos currentRange (que vem do WeaponBase)
        Collider2D[] hits = Physics2D.OverlapCircleAll(playerTransform.position, currentRange, data.enemyLayer);

        if (hits.Length == 0)
        {
            Debug.LogWarning("Sniper: Nenhum inimigo encontrado no raio de " + currentRange);
            yield break;
        }

        List<Transform> validEnemies = new List<Transform>();
        foreach (var hit in hits) validEnemies.Add(hit.transform);

        // Organiza por distância
        validEnemies = validEnemies.OrderBy(e => Vector2.Distance(playerTransform.position, e.position)).ToList();

        for (int i = 0; i < currentProjectiles; i++)
        {
            Transform target = validEnemies[i % validEnemies.Count];

            if (target != null)
            {
                Debug.Log($"Disparando tiro {i + 1} no alvo: {target.name}");

                Vector2 aimDir = target.position - firePoint.position;
                float exactAngle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;

                transform.rotation = Quaternion.Euler(0, 0, exactAngle);
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, exactAngle));

                if (bullet.TryGetComponent<BulletProjectile>(out BulletProjectile proj))
                {
                    proj.Setup(currentDamage, exactAngle, bulletSpeed, pierceCount, data.projectileLifetime);
                }
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
}