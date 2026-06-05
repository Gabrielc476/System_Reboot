using UnityEngine;

public class SwordWeapon : WeaponBase
{
    [Header("Efeito de Ataque (Meia Lua com Colisor)")]
    public GameObject slashEffectPrefab;

    [Header("Ajustes da Espada")]
    public float attackDistanceOffset = 3.2f;
    public float effectAngleOffset = 0f;

    private PlayerInputHandler inputHandler;

    public override void Initialize(WeaponData weaponData, Transform player)
    {
        base.Initialize(weaponData, player);
        inputHandler = playerTransform.GetComponent<PlayerInputHandler>();
    }

    protected override bool CanAttack()
    {
        // 1. A MUDANÇA: Retorna sempre TRUE. 
        // A arma agora ataca religiosamente assim que o cooldown do WeaponBase permitir.
        return true;
    }

    protected override void ExecuteAttack()
    {
        if (inputHandler == null || slashEffectPrefab == null) return;

        // Calcula a escala baseada no alcance atualizado
        float rangeScale = data.range > 0f ? currentRange / data.range : 1f;

        Vector2 facingDirection = inputHandler.LastNonZeroInput;
        // O offset escala com o tamanho da espada para que as pontas da meia-lua não englobem o jogador
        float finalOffset = attackDistanceOffset * rangeScale;
        Vector3 slashPosition = playerTransform.position + (Vector3)(facingDirection * finalOffset);
        float slashAngle = Mathf.Atan2(facingDirection.y, facingDirection.x) * Mathf.Rad2Deg;

        // 2. Instancia a Meia-Lua no mundo
        GameObject slashObject = Instantiate(slashEffectPrefab, slashPosition, Quaternion.Euler(0, 0, slashAngle + effectAngleOffset));

        // Aplica o tamanho do corte baseado no alcance atualizado
        slashObject.transform.localScale *= rangeScale;

        // 3. O SEGREDO: Pega o novo script da Meia-Lua e injeta o dano nela!
        if (slashObject.TryGetComponent<SlashHitbox>(out SlashHitbox hitbox))
        {
            hitbox.SetupDamage(currentDamage);
        }
    }
}