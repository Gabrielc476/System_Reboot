using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Configurações Brotato")]
    public float radius = 1.2f;

    // Agora usamos o weaponName corretamente para achar a arma
    private Dictionary<string, WeaponBase> activeWeapons = new Dictionary<string, WeaponBase>();
    private List<Transform> weaponTransforms = new List<Transform>();

    private void Awake()
    {
        // No longer a singleton instance
    }

    public bool HasWeapon(string weaponName) => activeWeapons.ContainsKey(weaponName);
    public Dictionary<string, WeaponBase> GetActiveWeapons() => activeWeapons;

    // RETORNA UM BOOL: Isso ajuda o Inventário a saber se conseguiu equipar
    public bool AddWeapon(GameObject weaponPrefab, WeaponData data)
    {
        if (activeWeapons.ContainsKey(data.weaponName)) return false; // Já tem essa arma

        GameObject newWeapon = Instantiate(weaponPrefab, transform);

        if (newWeapon.TryGetComponent<WeaponBase>(out WeaponBase weaponScript))
        {
            weaponScript.Initialize(data, transform.parent);
            activeWeapons.Add(data.weaponName, weaponScript);
            weaponTransforms.Add(newWeapon.transform);
        }

        RepositionWeapons();
        return true;
    }

    // APLICA O UPGRADE NA ARMA CERTA OU EM TODAS SE FOR GLOBAL
    public void UpgradeWeapon(string weaponName, List<StatBoost> boosts)
    {
        if (string.IsNullOrEmpty(weaponName))
        {
            foreach (var weapon in activeWeapons.Values)
            {
                weapon.AplicarUpgrades(boosts);
            }
        }
        else if (activeWeapons.ContainsKey(weaponName))
        {
            activeWeapons[weaponName].AplicarUpgrades(boosts);
        }
    }

    private void RepositionWeapons()
    {
        for (int i = 0; i < weaponTransforms.Count; i++)
        {
            float angle = i * (360f / weaponTransforms.Count);
            float rad = angle * Mathf.Deg2Rad;
            Vector3 targetLocalPos = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * radius;

            weaponTransforms[i].localPosition = targetLocalPos;
            weaponTransforms[i].localRotation = Quaternion.identity;
        }
    }
}