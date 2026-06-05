using System.Collections.Generic;
using UnityEngine;

public enum Rarity { Comum, Raro, Epico, Lendario }

[CreateAssetMenu(fileName = "NovaCarta", menuName = "Sistema/Carta de Upgrade")]
public class UpgradeCard : ScriptableObject
{
    [Header("Identidade da Carta")]
    public string cardName;
    public Sprite icon;
    [TextArea] public string description;

    [Header("Se for Desbloqueio de Arma...")]
    public bool isWeaponUnlock;
    public GameObject weaponPrefab;
    public WeaponData weaponData; // O seu WeaponData original vai aqui!

    [Header("Se for Upgrade de Status...")]
    public bool isWeaponUpgrade;
    public WeaponData targetWeapon; // Qual arma isso melhora? (Deixe vazio para melhorar todas no futuro)
    public List<StatType> statusQuePodeMelhorar;

    // Função que calcula a força do upgrade baseada na raridade rolada
    public List<StatBoost> GerarBoosts(Rarity raridade)
    {
        List<StatBoost> boosts = new List<StatBoost>();
        if (!isWeaponUpgrade || statusQuePodeMelhorar.Count == 0) return boosts;

        // Lendário dá 3 buffs diferentes, Épico dá 2, resto dá 1
        int qtdBuffs = raridade == Rarity.Lendario ? 3 : (raridade == Rarity.Epico ? 2 : 1);

        for (int i = 0; i < qtdBuffs; i++)
        {
            StatType sorteado = statusQuePodeMelhorar[Random.Range(0, statusQuePodeMelhorar.Count)];

            // O multiplicador de força
            float multi = raridade == Rarity.Lendario ? 3f : (raridade == Rarity.Raro ? 1.5f : 1f);

            float valor = 0f;
            switch (sorteado)
            {
                case StatType.Cooldown:
                    // Reduz cooldown (ex: Comum -0.08s, Raro -0.12s, Épico -0.08s (x2), Lendário -0.24s (x3))
                    valor = 0.08f * multi;
                    break;
                case StatType.Dano:
                    // Aumenta dano (ex: Comum +4, Raro +6, Épico +4 (x2), Lendário +12 (x3))
                    valor = 4f * multi;
                    break;
                case StatType.Area:
                    // Aumenta área/alcance (ex: Comum +0.3, Raro +0.45, Épico +0.3 (x2), Lendário +0.9 (x3))
                    valor = 0.3f * multi;
                    break;
                case StatType.Projeteis:
                    // Projéteis extras balanceados (ex: Comum/Raro/Épico +1, Lendário +2)
                    valor = raridade == Rarity.Lendario ? 2f : 1f;
                    break;
            }

            boosts.Add(new StatBoost { tipo = sorteado, valor = valor });
        }
        return boosts;
    }
}