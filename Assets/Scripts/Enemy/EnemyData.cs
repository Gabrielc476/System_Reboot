using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Game Data/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identificação")]
    public string enemyName;

    [Header("Status Base")]
    public float baseHealth = 10f;
    public float baseDamage = 5f;
    public float baseSpeed = 3f;

    [Header("Recompensas")]
    public int xpDropAmount = 1;
}