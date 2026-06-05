using UnityEngine;

public class SlashEffect : MonoBehaviour
{
    [Tooltip("Tempo exato que a animação leva para tocar (Ex: 0.3s)")]
    public float lifetime = 0.3f;

    void Start()
    {
        // A espada invoca o efeito, ele toca a animação e depois se mata para limpar a memória!
        Destroy(gameObject, lifetime);
    }
}