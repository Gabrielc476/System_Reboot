using UnityEngine;

public class AudioManagerBridge : MonoBehaviour
{
    // Singleton so any gameplay script can call AudioManagerBridge.Instance
    public static AudioManagerBridge Instance { get; private set; }

    [Header("Weapons - AudioEvents")]
    [SerializeField] private AudioEvent swordAttack;
    [SerializeField] private AudioEvent minigunAttack;
    [SerializeField] private AudioEvent flamethrowerAttack;
    [SerializeField] private AudioEvent sniperAttack;

    [Header("R-7 Feedback - AudioEvents")]
    [SerializeField] private AudioEvent[] r7HitBeeps;      // high-pitch beeps when R-7 hits enemies
    [SerializeField] private AudioEvent[] r7DamageBeeps;   // low/static beeps when R-7 takes damage

    [Header("Pickup & Level Up - AudioEvents")]
    [SerializeField] private AudioEvent xpPickup;
    [SerializeField] private AudioEvent levelUpTransition;

    [Header("Music Bridge")]
    [SerializeField] private MusicManager musicManager;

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
    }

    /// <summary>
    /// Plays the weapon SFX based on the weapon type string.
    /// Expected values: "Espada", "Minigun", "Lanca-fogo", "Sniper".
    /// </summary>
    public void PlayWeaponSound(string weaponType, AudioSource source)
    {
        if (source == null) return;
        if (string.IsNullOrWhiteSpace(weaponType)) return;

        switch (weaponType.Trim().ToLowerInvariant())
        {
            case "espada":
                swordAttack?.Play(source);
                break;
            case "minigun":
                minigunAttack?.Play(source);
                break;
            case "lanca-fogo":
            case "lanca fogo":
            case "lancafogo":
                flamethrowerAttack?.Play(source);
                break;
            case "sniper":
                sniperAttack?.Play(source);
                break;
        }
    }

    /// <summary>
    /// Plays R-7 feedback:
    /// - isTakeDamage = true  -> low/static beeps
    /// - isTakeDamage = false -> high beeps (hit confirmation)
    /// </summary>
    public void PlayR7Feedback(bool isTakeDamage, AudioSource source)
    {
        if (source == null) return;

        AudioEvent[] pool = isTakeDamage ? r7DamageBeeps : r7HitBeeps;
        if (pool == null || pool.Length == 0) return;

        // Pick a random AudioEvent to avoid repetition, then let AudioEvent randomize clip/pitch.
        int index = Random.Range(0, pool.Length);
        pool[index]?.Play(source);
    }

    /// <summary>
    /// Plays the digital chime when XP (Sucata Tecnologica) is collected.
    /// </summary>
    public void PlayXPPickup(AudioSource source)
    {
        if (source == null) return;
        xpPickup?.Play(source);
    }

    /// <summary>
    /// Optional: play a short transition SFX when Level Up opens/closes.
    /// </summary>
    public void PlayLevelUpTransition(AudioSource source)
    {
        if (source == null) return;
        levelUpTransition?.Play(source);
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
