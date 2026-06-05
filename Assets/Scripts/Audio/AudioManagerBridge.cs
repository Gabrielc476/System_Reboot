using UnityEngine;

public class AudioManagerBridge : MonoBehaviour
{
    // Singleton so any gameplay script can call AudioManagerBridge.Instance
    public static AudioManagerBridge Instance { get; private set; }

    [Header("Weapons - AudioEvents")]
    [SerializeField] private AudioEvent swordAttack;
    [SerializeField] private AudioEvent sniperAttack;
    [SerializeField] private AudioEvent pistolAttack;
    [SerializeField] private AudioEvent shotgunAttack;
    [SerializeField] private AudioEvent spearAttack;
    [SerializeField] private AudioEvent flailAttack;

    [Header("R-7 Feedback - AudioEvents")]
    [SerializeField] private AudioEvent[] r7HitBeeps;      // high-pitch beeps when R-7 hits enemies
    [SerializeField] private AudioEvent[] r7DamageBeeps;   // low/static beeps when R-7 takes damage

    [Header("Pickup & Level Up - AudioEvents")]
    [SerializeField] private AudioEvent xpPickup;
    [SerializeField] private AudioEvent levelUpTransition;

    [Header("Music Bridge")]
    [SerializeField] private MusicManager musicManager;

    private AudioSource localSource;

    private void Awake()
    {
        // Enforce a single global instance
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Get or add a local AudioSource for UI/Global sound playbacks
        localSource = GetComponent<AudioSource>();
        if (localSource == null)
        {
            localSource = gameObject.AddComponent<AudioSource>();
        }
    }

    /// <summary>
    /// Plays the weapon SFX based on the weapon type string.
    /// Expected values: "Espada", "Sniper", "Pistola", "Escopeta", "Lança", "Mangual".
    /// </summary>
    public void PlayWeaponSound(string weaponType, AudioSource source = null)
    {
        AudioSource src = source != null ? source : localSource;
        if (src == null) return;
        if (string.IsNullOrWhiteSpace(weaponType)) return;

        switch (weaponType.Trim().ToLowerInvariant())
        {
            case "espada":
            case "sword":
                if (swordAttack != null) swordAttack.Play(src);
                break;
            case "sniper":
                if (sniperAttack != null) sniperAttack.Play(src);
                break;
            case "pistola":
            case "pistol":
            case "revolver":
                if (pistolAttack != null) pistolAttack.Play(src);
                break;
            case "escopeta":
            case "shotgun":
                if (shotgunAttack != null) shotgunAttack.Play(src);
                break;
            case "lança":
            case "lanca":
            case "spear":
                if (spearAttack != null) spearAttack.Play(src);
                break;
            case "mangual":
            case "flail":
                if (flailAttack != null) flailAttack.Play(src);
                break;
        }
    }

    /// <summary>
    /// Plays R-7 feedback:
    /// - isTakeDamage = true  -> low/static beeps
    /// - isTakeDamage = false -> high beeps (hit confirmation)
    /// </summary>
    public void PlayR7Feedback(bool isTakeDamage, AudioSource source = null)
    {
        AudioSource src = source != null ? source : localSource;
        if (src == null) return;

        AudioEvent[] pool = isTakeDamage ? r7DamageBeeps : r7HitBeeps;
        if (pool == null || pool.Length == 0) return;

        // Pick a random AudioEvent to avoid repetition, then let AudioEvent randomize clip/pitch.
        int index = Random.Range(0, pool.Length);
        if (pool[index] != null)
        {
            pool[index].Play(src);
        }
    }

    /// <summary>
    /// Plays the digital chime when XP (Sucata Tecnologica) is collected.
    /// </summary>
    public void PlayXPPickup(AudioSource source = null)
    {
        AudioSource src = source != null ? source : localSource;
        if (src == null) return;
        if (xpPickup != null) xpPickup.Play(src);
    }

    /// <summary>
    /// Optional: play a short transition SFX when Level Up opens/closes.
    /// </summary>
    public void PlayLevelUpTransition(AudioSource source = null)
    {
        AudioSource src = source != null ? source : localSource;
        if (src == null) return;
        if (levelUpTransition != null) levelUpTransition.Play(src);
    }

    /// <summary>
    /// Bridge to MusicManager: enable or disable the low-pass filter
    /// used during the Level Up pause menu.
    /// </summary>
    public void SetLevelUpFilter(bool active)
    {
        if (musicManager == null) return;
        musicManager.ToggleLevelUpFilter(active);
    }
}
