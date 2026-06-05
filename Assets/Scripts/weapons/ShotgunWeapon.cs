using System.Collections;
using UnityEngine;

public class ShotgunWeapon : WeaponBase
{
    [Header("Referências da Arma")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public SpriteRenderer gunSprite;

    [Header("Atributos da Shotgun")]
    public float bulletSpeed = 20f;

    [Tooltip("Quantos projéteis a shotgun atira por vez?")]
    public int pelletCount = 5;

    [Tooltip("O ângulo total do cone de tiro (ex: 45 graus)")]
    public float spreadAngle = 45f;

    [Tooltip("Atraso em segundos para sincronizar o tiro com o som de recarga")]
    public float shootDelay = 0.6f;

    private PlayerInputHandler inputHandler;

    public override void Initialize(WeaponData weaponData, Transform player)
    {
        base.Initialize(weaponData, player);
        inputHandler = playerTransform.GetComponent<PlayerInputHandler>();

        // Se o ScriptableObject da shotgun veio com 1 projétil (padrão),
        // usamos o pelletCount definido no componente da shotgun para o leque de tiros.
        if (currentProjectiles <= 1)
        {
            currentProjectiles = pelletCount;
        }

        // Usa o mesmo motor de mira da Pistola!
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

                transform.rotation = Quaternion.Euler(0, 0, aimAngle);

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
        StartCoroutine(SpawnPelletsDelayed());
    }

    private IEnumerator SpawnPelletsDelayed()
    {
        if (shootDelay > 0f)
        {
            yield return new WaitForSeconds(shootDelay);
        }

        if (bulletPrefab == null || firePoint == null) yield break;

        Vector2 baseDir = inputHandler.LastNonZeroInput;
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;

        // Usa o currentProjectiles que foi atualizado pelo Upgrade!
        float startAngle = baseAngle - (spreadAngle / 2f);
        float angleStep = currentProjectiles > 1 ? spreadAngle / (currentProjectiles - 1) : 0f;

        // O LOOP DO CONE
        for (int i = 0; i < currentProjectiles; i++)
        {
            float pelletAngle = startAngle + (angleStep * i);
            float randomJitter = Random.Range(-2f, 2f);
            float finalAngle = pelletAngle + randomJitter;

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, finalAngle));

            if (bullet.TryGetComponent<BulletProjectile>(out BulletProjectile proj))
            {
                proj.Setup(currentDamage, finalAngle, bulletSpeed, 1, data.projectileLifetime);
            }
        }
    }
}