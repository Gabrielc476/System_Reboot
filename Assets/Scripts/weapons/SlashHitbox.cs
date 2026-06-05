using UnityEngine;
using System.Collections.Generic;

public class SlashHitbox : MonoBehaviour
{
    private float damageToDeal;

    // Essa lista impede que a espada dê dano 60 vezes por segundo no mesmo inimigo 
    // enquanto a meia-lua estiver atravessando ele.
    private HashSet<Collider2D> alreadyHitEnemies = new HashSet<Collider2D>();

    // Recebe o dano que a SwordWeapon mandou
    public void SetupDamage(float damageAmount)
    {
        damageToDeal = damageAmount;
    }

    // A Mágica da Física da Unity: Quando outro colisor entrar na meia-lua...
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se a gente já bateu nesse inimigo neste mesmo golpe, ignora ele
        if (alreadyHitEnemies.Contains(collision)) return;

        // Se for realmente um inimigo, aplica o dano!
        if (collision.TryGetComponent<EnemyBase>(out EnemyBase enemy))
        {
            enemy.TakeDamage(damageToDeal);
            alreadyHitEnemies.Add(collision); // Coloca na 'lista negra' desse ataque
            Debug.Log($"<color=lime>[HITBOX]</color> Meia-lua fatiou: {collision.gameObject.name}!");
        }
    }
}