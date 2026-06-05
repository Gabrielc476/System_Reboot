using UnityEngine;
using System.Collections.Generic; // Necessário para o HashSet

public class BulletProjectile : MonoBehaviour
{
    private float damage;
    private float speed;
    private int pierceAmount; // Quantos inimigos a bala ainda pode atravessar

    [Header("Configurações")]
    public float lifetime = 3f;

    // A Lista Negra: Impede que a mesma bala dê dano duas vezes no mesmo monstro
    private HashSet<Collider2D> alreadyHitEnemies = new HashSet<Collider2D>();

    // O TRUQUE SÊNIOR: 'pierce = 1' é o valor padrão. 
    // Como a Pistola não manda esse valor, ela assume 1 (não perfura).
    public void Setup(float dmg, float angle, float spd, int pierce = 1, float lifetimeOverride = 0f)
    {
        damage = dmg;
        speed = spd;
        pierceAmount = pierce;

        float finalLifetime = lifetimeOverride > 0f ? lifetimeOverride : lifetime;
        Destroy(gameObject, finalLifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) return;

        // Bateu na parede? A parede é dura, destrói a bala na hora.
        if (collision.gameObject.tag == "Wall" || collision.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
        {
            Destroy(gameObject);
            return;
        }

        // Bateu em um inimigo novo?
        if (collision.TryGetComponent<EnemyBase>(out EnemyBase enemy))
        {
            // Se já tomou dano dessa bala, ignora
            if (alreadyHitEnemies.Contains(collision)) return;

            // Dá o dano e coloca na lista negra
            enemy.TakeDamage(damage);
            alreadyHitEnemies.Add(collision);

            // Gasta 1 ponto de "Perfuração"
            pierceAmount--;

            // Se a bala ficou "cega" (gastou toda a perfuração), ela some
            if (pierceAmount <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}