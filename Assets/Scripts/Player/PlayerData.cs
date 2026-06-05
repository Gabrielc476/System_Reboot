using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerData", menuName = "Game Data/Player Data")]
public class PlayerData : ScriptableObject
{
    [Header("Status Principais")]
    public float maxHealth = 100f;
    public float baseMoveSpeed = 5f;

    [Header("Sobrevivência")]
    [Tooltip("Tempo em segundos que o jogador fica invencível após tomar um dano")]
    public float iFrameDuration = 0.5f;
}