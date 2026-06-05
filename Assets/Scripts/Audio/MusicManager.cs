using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    public AudioMixer audioMixer; // Para controlar o filtro Low-Pass 
    public AudioSource[] musicStems; // Camadas: 0-Base, 1-Percussão, 2-Lead

    // Aumenta a intensidade conforme o tempo avança
    public void SetIntensity(int level)
    {
        if (musicStems == null) return;

        for (int i = 0; i < musicStems.Length; i++)
        {
            if (musicStems[i] != null)
            {
                musicStems[i].volume = (i <= level) ? 1f : 0f;
            }
        }
    }

    // Ativa som abafado ao pausar para Level Up 
    public void ToggleLevelUpFilter(bool active)
    {
        if (audioMixer == null) return;

        float frequency = active ? 500f : 22000f; // 500Hz abafado, 22kHz limpo
        audioMixer.SetFloat("LowPassFreq", frequency);
    }
}
