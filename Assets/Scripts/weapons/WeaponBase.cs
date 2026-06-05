using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. O PACOTE DE STATUS (Definimos aqui o idioma universal dos upgrades)
public enum StatType { Dano, Cooldown, Area, Projeteis }

[System.Serializable]
public struct StatBoost
{
    public StatType tipo;
    public float valor;
}

// 2. A CLASSE MÃE DAS ARMAS
public abstract class WeaponBase : MonoBehaviour
{
    [Header("Referência de Dados")]
    public WeaponData data;
    protected Transform playerTransform;

    [Header("Memória Local (Status Atuais)")]
    // VARIÁVEIS LOCAIS (Para não corrompermos o seu ScriptableObject original)
    public float currentDamage;
    public float currentCooldown;
    public float currentRange;
    public int currentProjectiles; // A nossa nova variável de quantidade de tiros!

    protected float cooldownTimer;
    protected bool isAttacking = false;

    protected AudioSource audioSource;

    // Inicializa a arma quando o WeaponManager acopla ela no Mecha
    public virtual void Initialize(WeaponData weaponData, Transform player)
    {
        data = weaponData;
        playerTransform = player;

        // Copia os valores base do arquivo para a memória local da arma
        currentDamage = data.damage;
        currentCooldown = data.cooldown;
        currentRange = data.range;
        currentProjectiles = data.baseProjectiles; // Puxa os tiros base!

        cooldownTimer = currentCooldown;

        // Inicializa o AudioSource para tocar o som de ataque
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    protected virtual void Update()
    {
        if (data == null || playerTransform == null) return;

        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer <= 0f && CanAttack())
        {
            StartCoroutine(AttackRoutine());
            cooldownTimer = currentCooldown; // Usa o cooldown local, que pode ter sido reduzido pelo upgrade!
        }
    }

    // Funções que as armas filhas (Pistola, Escopeta, Espada) são obrigadas a criar
    protected abstract bool CanAttack();
    protected abstract void ExecuteAttack();

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        if (AudioManagerBridge.Instance != null && audioSource != null && data != null)
        {
            AudioManagerBridge.Instance.PlayWeaponSound(data.weaponName, audioSource);
        }

        ExecuteAttack(); // Dispara o golpe/tiro
        yield return new WaitForSeconds(data.attackDuration); // Tempo que a Hitbox fica viva
        isAttacking = false;
    }

    // ==========================================
    // A CAIXA DE CORREIO DOS UPGRADES
    // ==========================================
    public virtual void AplicarUpgrades(List<StatBoost> boosts)
    {
        foreach (var boost in boosts)
        {
            switch (boost.tipo)
            {
                case StatType.Dano:
                    currentDamage += boost.valor;
                    break;

                case StatType.Cooldown:
                    // Limite mínimo de 0.1s para a arma não travar o jogo atirando infinito
                    currentCooldown = Mathf.Max(0.1f, currentCooldown - boost.valor);
                    break;

                case StatType.Area:
                    currentRange += boost.valor;
                    break;

                case StatType.Projeteis:
                    // Como a variável é Inteira (int) e o boost é Float (float), nós arredondamos!
                    currentProjectiles += Mathf.RoundToInt(boost.valor);
                    break;
            }
        }

        Debug.Log($"<color=orange>[ARMA UPADA]</color> {data.weaponName} | Dano: {currentDamage} | CD: {currentCooldown} | Tiros: {currentProjectiles}");
    }

    // Desenha a arma orbitando o jogador no Editor
    protected virtual void OnDrawGizmos()
    {
        if (data == null) return;

        // Desenha a arma como um pequeno cubo colorido flutuando
        Gizmos.color = data.gizmoColor;
        Gizmos.DrawCube(transform.position, Vector3.one * 0.4f);
    }
}