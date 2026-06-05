using UnityEngine;

[CreateAssetMenu(fileName = "NovoAudioEvent", menuName = "Audio/AudioEvent")]
public class AudioEvent : ScriptableObject
{
    public AudioClip[] clips; // Variações do mesmo som para evitar fadiga
    public float volume = 1f;
    [Range(0f, 2f)] public float pitchMin = 0.8f;
    [Range(0f, 2f)] public float pitchMax = 1.2f;

    public void Play(AudioSource source)
    {
        if (clips == null || clips.Length == 0) return;

        source.clip = clips[Random.Range(0, clips.Length)];
        source.volume = volume;
        source.pitch = Random.Range(pitchMin, pitchMax); // Variação de pitch definida no GDD
        source.Play();
    }
}
