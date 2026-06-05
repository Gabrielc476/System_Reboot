using System.Collections;
using UnityEngine;

public class PistolWeapon : WeaponBase
{
    [Header("Referências da Arma")]
    public GameObject bulletPrefab;
    [Tooltip("A ponta do cano de onde a bala sai")]
    public Transform firePoint;
    [Tooltip("O Sprite do revólver para virarmos de cabeça pra cima")]
    public SpriteRenderer gunSprite;

    [Header("Atributos de Tiro")]
    public float bulletSpeed = 15f;
    [Tooltip("O coice da arma. 0 é um laser perfeito. 15 espalha os tiros.")]
    public float maxRecoilAngle = 10f;

    private PlayerInputHandler inputHandler;

    public override void Initialize(WeaponData weaponData, Transform player)
    {
        base.Initialize(weaponData, player);
        inputHandler = playerTransform.GetComponent<PlayerInputHandler>();

        // Inicia a rotina de mira independente
        StartCoroutine(AimRoutine());
    }

    private IEnumerator AimRoutine()
    {
        while (true)
        {
            if (inputHandler != null)
            {
                Vector2 aimDir = inputHandler.LastNonZeroInput;
                float aimAngle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;

                // A MUDANÇA: Rotacionamos o próprio objeto da arma!
                // Como o seu WeaponManager já cuida da posição (X, Y), nós só alteramos a Rotação (Z).
                transform.rotation = Quaternion.Euler(0, 0, aimAngle);

                // Continua impedindo a arma de ficar de cabeça para baixo
                if (gunSprite != null)
                {
                    gunSprite.flipY = (aimAngle > 90 || aimAngle < -90);
                }
            }
            yield return null;
        }
    }

    protected override bool CanAttack()
    {
        return true;
    }

    protected override void ExecuteAttack()
    {
        if (bulletPrefab == null || firePoint == null) return;

        // Em vez de atirar de uma vez, iniciamos a rajada
        StartCoroutine(BurstFireRoutine());
    }

    private Transform FindClosestEnemy()
    {
        if (data == null) return null;
        float searchRadius = Mathf.Max(currentRange, 8f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, searchRadius, data.enemyLayer);
        float closestDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (var hit in hits)
        {
            float distance = Vector2.Distance(transform.position, hit.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = hit.transform;
            }
        }
        return closest;
    }

    private IEnumerator BurstFireRoutine()
    {
        Vector2 baseDir = inputHandler.LastNonZeroInput;
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;

        // Encontra o inimigo mais próximo para aplicar o peso no coice (atração do tiro)
        Transform closestEnemy = FindClosestEnemy();

        // O LOOP: Atira 'currentProjectiles' vezes com um mini atraso entre eles
        for (int i = 0; i < currentProjectiles; i++)
        {
            float recoil = Random.Range(-maxRecoilAngle, maxRecoilAngle);
            float bias = 0f;

            if (closestEnemy != null)
            {
                Vector2 toEnemy = closestEnemy.position - firePoint.position;
                float enemyAngle = Mathf.Atan2(toEnemy.y, toEnemy.x) * Mathf.Rad2Deg;
                float angleDiff = Mathf.DeltaAngle(baseAngle, enemyAngle);

                // Peso no coice: puxa o espalhamento até 50% na direção do inimigo mais próximo
                bias = Mathf.Clamp(angleDiff, -maxRecoilAngle, maxRecoilAngle) * 0.5f;
            }

            float finalAngle = baseAngle + recoil + bias;

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, finalAngle));
            if (bullet.TryGetComponent<BulletProjectile>(out BulletProjectile proj))
            {
                proj.Setup(currentDamage, finalAngle, bulletSpeed, 1, data.projectileLifetime);
            }

            // Atraso super rápido (0.1s) entre os tiros da rajada
            if (i < currentProjectiles - 1) yield return new WaitForSeconds(0.1f);
        }
    }
}