using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerData data;
    private PlayerInputHandler input;

    // Estados para o Animator ler no futuro
    public bool IsMoving => input.MoveInput.magnitude > 0.1f;
    public bool IsDashing { get; private set; } = false;

    // INJEÇÃO DE DEPENDÊNCIA: O Orquestrador chama isso no início
    public void Initialize(PlayerData playerData, PlayerInputHandler inputHandler)
    {
        data = playerData;
        input = inputHandler;

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void FixedUpdate()
    {
        // Se estiver no meio de um Dash, a física de andar normal é ignorada
        if (IsDashing) return;

        HandleMovement();
    }

    private void HandleMovement()
    {
        // Usando o seu rb.linearVelocity moderno!
        rb.linearVelocity = input.MoveInput * data.baseMoveSpeed;
    }

    // --- ESCALABILIDADE: PREPARAÇÃO PARA O DASH ---
    public void ExecuteDash(Vector2 direction, float dashForce, float dashDuration)
    {
        if (!IsDashing && direction != Vector2.zero)
        {
            StartCoroutine(DashRoutine(direction, dashForce, dashDuration));
        }
    }

    private IEnumerator DashRoutine(Vector2 direction, float dashForce, float dashDuration)
    {
        IsDashing = true;

        // Aplica a força do dash
        rb.linearVelocity = direction.normalized * dashForce;

        // TODO: Chamar evento para tocar Partículas de Poeira / Rastro (Trail Renderer)

        yield return new WaitForSeconds(dashDuration);

        IsDashing = false;
    }
}