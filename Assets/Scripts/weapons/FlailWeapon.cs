using UnityEngine;

public class FlailWeapon : WeaponBase
{
    [Header("Efeito do Mangual (Prefab animado)")]
    public GameObject mangualEffectPrefab;

    protected override bool CanAttack()
    {
        // Como você definiu, ele atua puramente no cooldown, igual a espada nova.
        // Bateu o tempo, ele gira a corrente!
        return true;
    }

    protected override void ExecuteAttack()
    {
        if (mangualEffectPrefab == null)
        {
            Debug.LogWarning("<color=red>[MANGUAL]</color> Faltou colocar o Prefab do efeito no Inspector!");
            return;
        }

        // 1. Instancia o Mangual exatamente na posição do Jogador
        GameObject mangualObject = Instantiate(mangualEffectPrefab, playerTransform.position, Quaternion.identity);

        // Aplica o tamanho do Mangual baseado no alcance atualizado
        float rangeScale = data.range > 0f ? currentRange / data.range : 1f;
        mangualObject.transform.localScale *= rangeScale;

        // 2. O SEGREDO DO GIRO: Colamos o Mangual no jogador! 
        // Assim, se o Mecha andar enquanto a animação do giro acontece, a corrente vai junto com ele varrendo o mapa.
        mangualObject.transform.SetParent(playerTransform);

        // 3. Reutilizamos a nossa Hitbox blindada!
        if (mangualObject.TryGetComponent<SlashHitbox>(out SlashHitbox hitbox))
        {
            hitbox.SetupDamage(currentDamage);
            Debug.Log($"<color=cyan>[MANGUAL]</color> Ataque giratório iniciado! Dano: {currentDamage}");
        }
    }
}