using UnityEngine;
using UnityEngine.UI;

public class ExperienceManager : MonoBehaviour
{
    // O Singleton global
    public static ExperienceManager Instance { get; private set; }

    [Header("Interface Visual")]
    public Image xpFillImage;

    [Header("Atributos de XP")]
    public int currentLevel = 1;
    public float currentXP = 0f;
    public float maxXP = 100f;

    [Tooltip("Quanto a meta de XP aumenta por nível (1.2 = 20% mais difícil)")]
    public float xpMultiplierPerLevel = 1.2f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateXPBar();
    }

    // A única forma de ganhar XP agora é chamando essa função (ex: pegando Gemas)
    public void AddXP(float amount)
    {
        currentXP += amount;

        // Usamos 'while' em vez de 'if' para o caso de o jogador pegar 
        // uma gema gigante que encha a barra duas vezes de uma vez só!
        while (currentXP >= maxXP)
        {
            LevelUp();
        }

        UpdateXPBar();
    }

    private void LevelUp()
    {
        currentLevel++;
        currentXP -= maxXP; // Guarda o XP que sobrou para a próxima barra
        maxXP *= xpMultiplierPerLevel; // Aumenta a meta para o próximo nível

        Debug.Log($"<color=cyan>[LEVEL UP]</color> Mecha atingiu o Nível {currentLevel}!");

        if (AudioManagerBridge.Instance != null)
        {
            AudioManagerBridge.Instance.PlayLevelUpTransition(null);
        }

        // A MÁGICA DA CONEXÃO ACONTECE AQUI!
        // Passamos 'false' porque não é mais o início do jogo, queremos misturar armas novas e upgrades.
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.GerarOfertas(false);
        }
        else
        {
            Debug.LogError("UpgradeManager não encontrado na cena!");
        }
    }

    private void UpdateXPBar()
    {
        if (xpFillImage != null)
        {
            xpFillImage.fillAmount = currentXP / maxXP;
        }
    }
}