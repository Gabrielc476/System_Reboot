using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Game Data/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Info")]
    public string weaponName;
    public Color gizmoColor = Color.white;

    [Header("Status de Combate")]
    public float damage = 10f;
    public float cooldown = 1.5f;
    public float range = 3f;

    // ADICIONE ESTA LINHA:
    [Tooltip("Quantos tiros/golpes a arma dá de uma vez")]
    public int baseProjectiles = 1;

    [Tooltip("Tempo que a hitbox (área de dano) fica ativa na tela")]
    public float attackDuration = 0.2f;

    [Header("Configurações Extras")]
    [Tooltip("Tempo de vida do projétil em segundos")]
    public float projectileLifetime = 3f;
    public LayerMask enemyLayer;
}