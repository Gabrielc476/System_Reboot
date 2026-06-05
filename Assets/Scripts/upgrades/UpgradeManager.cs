using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class UpgradeManager : MonoBehaviour
{
    // O Singleton para a nossa UI achar esse script facilmente depois
    public static UpgradeManager Instance { get; private set; }

    [Header("Configurações do Jogador")]
    public int maxWeapons = 3;

    [Header("O Baralho (Arraste os arquivos UpgradeCard)")]
    public List<UpgradeCard> cartasDeArma;
    public List<UpgradeCard> cartasDeUpgrade;

    [Header("Interface Visual (UI)")]
    public GameObject painelDeUpgrades;
    public UpgradeCardUI[] cartasUI; // Tamanho 3

    private Queue<PlayerController> playerQueue = new Queue<PlayerController>();
    private PlayerController targetPlayer;
    private bool currentSomenteArmas;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartInitialUpgrade()
    {
        playerQueue.Clear();
        foreach (var player in GameManager.Instance.activePlayers)
        {
            if (player.TryGetComponent<PlayerController>(out PlayerController pc))
                playerQueue.Enqueue(pc);
        }
        ProcessNextPlayerUpgrade(true);
    }

    public void GerarOfertas(bool somenteArmas = false)
    {
        playerQueue.Clear();
        foreach (var player in GameManager.Instance.activePlayers)
        {
            if (player.TryGetComponent<PlayerController>(out PlayerController pc))
                playerQueue.Enqueue(pc);
        }
        ProcessNextPlayerUpgrade(somenteArmas);
    }

    private void ProcessNextPlayerUpgrade(bool somenteArmas)
    {
        currentSomenteArmas = somenteArmas;
        if (playerQueue.Count > 0)
        {
            targetPlayer = playerQueue.Dequeue();
            GerarOfertasForTarget(somenteArmas);
        }
        else
        {
            painelDeUpgrades.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    private void GerarOfertasForTarget(bool somenteArmas)
    {
        List<UpgradeCard> candidatos = new List<UpgradeCard>();
        WeaponManager wm = targetPlayer.GetComponentInChildren<WeaponManager>();
        int activeCount = wm != null ? wm.GetActiveWeapons().Count : 0;
        if (somenteArmas || activeCount < maxWeapons)
        {
            candidatos.AddRange(cartasDeArma.Where(c => wm == null || !wm.HasWeapon(c.weaponData.weaponName)));
        }
        if (!somenteArmas && wm != null)
        {
            candidatos.AddRange(cartasDeUpgrade.Where(card => card.isWeaponUpgrade && 
                (card.targetWeapon == null || wm.HasWeapon(card.targetWeapon.weaponName))));
        }
        List<UpgradeCard> escolhas = candidatos.OrderBy(x => Random.value).Take(3).ToList();
        MostrarNaTela(escolhas);
        UpdateUpgradePanelHeader();
    }

    private void UpdateUpgradePanelHeader()
    {
        if (targetPlayer == null || painelDeUpgrades == null) return;
        TextMeshProUGUI[] texts = painelDeUpgrades.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (var t in texts)
        {
            if (t.name.Contains("Title") || t.name.Contains("Header") || t.name.Contains("Upgrades"))
            {
                t.text = $"UPGRADE - JOGADOR {targetPlayer.playerIndex + 1}";
                break;
            }
        }
    }

    private void MostrarNaTela(List<UpgradeCard> escolhas)
    {
        Time.timeScale = 0f;
        painelDeUpgrades.SetActive(true);
        for (int i = 0; i < cartasUI.Length; i++)
        {
            if (i < escolhas.Count)
            {
                cartasUI[i].gameObject.SetActive(true);
                Rarity r = escolhas[i].isWeaponUnlock ? Rarity.Comum : ObterRaridadePonderada();
                cartasUI[i].ConfigurarCarta(escolhas[i], r);
            }
            else cartasUI[i].gameObject.SetActive(false);
        }
    }

    private Rarity ObterRaridadePonderada()
    {
        float rand = Random.value;
        if (rand < 0.60f) return Rarity.Comum;
        if (rand < 0.85f) return Rarity.Raro;
        if (rand < 0.97f) return Rarity.Epico;
        return Rarity.Lendario;
    }

    public void AplicarEscolha(UpgradeCard escolhida, Rarity raridade)
    {
        WeaponManager wm = targetPlayer.GetComponentInChildren<WeaponManager>();
        if (wm != null)
        {
            if (escolhida.isWeaponUnlock)
            {
                wm.AddWeapon(escolhida.weaponPrefab, escolhida.weaponData);
            }
            else if (escolhida.isWeaponUpgrade)
            {
                List<StatBoost> boosts = escolhida.GerarBoosts(raridade);
                string targetWeaponName = escolhida.targetWeapon != null ? escolhida.targetWeapon.weaponName : null;
                wm.UpgradeWeapon(targetWeaponName, boosts);
            }
        }
        ProcessNextPlayerUpgrade(currentSomenteArmas);
    }
}