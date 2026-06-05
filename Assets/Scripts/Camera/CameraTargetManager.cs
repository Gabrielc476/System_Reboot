using UnityEngine;
using Unity.Cinemachine; // Nas versões mais novas da Unity 6. (Se der erro, tente apenas 'using Cinemachine;')

[RequireComponent(typeof(CinemachineTargetGroup))]
public class CameraTargetManager : MonoBehaviour
{
    // Padrão Singleton simples para os jogadores se registrarem sem precisarem caçar a câmera
    public static CameraTargetManager Instance { get; private set; }

    private CinemachineTargetGroup targetGroup;

    private void Awake()
    {
        // Configuração do Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        targetGroup = GetComponent<CinemachineTargetGroup>();
    }

    // O Player chama isso quando nasce
    public void AddPlayer(Transform playerTransform, float weight = 1f, float radius = 2f)
    {
        if (targetGroup == null) return;

        targetGroup.AddMember(playerTransform, weight, radius);
        Debug.Log($"Jogador {playerTransform.name} adicionado à câmera Co-op.");
    }

    // O Player chama isso se morrer ou sair da partida
    public void RemovePlayer(Transform playerTransform)
    {
        if (targetGroup == null) return;

        targetGroup.RemoveMember(playerTransform);
        Debug.Log($"Jogador {playerTransform.name} removido da câmera Co-op.");
    }
}