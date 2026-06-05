using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }

    // NOVA VARIÁVEL: Guarda a última direção válida (padrão é para a direita)
    public Vector2 LastNonZeroInput { get; private set; } = Vector2.right;

    public bool DashTriggered { get; private set; }

    private PauseManager pauseManager;

    private PlayerControls controls;

    private void Awake()
    {
        pauseManager = FindFirstObjectByType<PauseManager>();
        
        // If not initialized yet, initialize with default devices
        if (controls == null)
        {
            InitializeInput(null);
        }
    }

    public void InitializeInputForKeyboardAndMouse()
    {
        if (controls != null) controls.Player.Disable();
        controls = new PlayerControls();
        var devices = new System.Collections.Generic.List<InputDevice>();
        if (Keyboard.current != null) devices.Add(Keyboard.current);
        if (Mouse.current != null) devices.Add(Mouse.current);
        controls.devices = devices.ToArray();
        BindActions();
        controls.Player.Enable();
        Debug.Log("[PlayerInputHandler] Keyboard and Mouse input initialized.");
    }

    public void InitializeInput(InputDevice device)
    {
        if (controls != null)
        {
            controls.Player.Disable();
        }

        controls = new PlayerControls();

        if (device != null)
        {
            controls.devices = new InputDevice[] { device };
            Debug.Log($"[PlayerInputHandler] Input bound to device: {device.name}");
        }
        else
        {
            Debug.Log("[PlayerInputHandler] Input bound to all default devices.");
        }

        BindActions();
        controls.Player.Enable();
    }

    private void BindActions()
    {
        // Movimento
        controls.Player.Move.performed += ctx =>
        {
            MoveInput = ctx.ReadValue<Vector2>();

            // O SEGREDO: Se o jogador não soltou o controle (MoveInput não é zero)
            // Nós salvamos essa direção para a espada saber para onde cortar!
            if (MoveInput != Vector2.zero)
            {
                LastNonZeroInput = MoveInput.normalized;
            }
        };

        controls.Player.Move.canceled += ctx => MoveInput = Vector2.zero;

        controls.Player.Pause.performed += ctx =>
        {
            if (pauseManager != null)
            {
                pauseManager.TogglePause();
            }
        };
    }

    private void OnEnable()
    {
        if (controls != null) controls.Player.Enable();
    }

    private void OnDisable()
    {
        if (controls != null) controls.Player.Disable();
    }

    public bool ConsumeDash()
    {
        if (DashTriggered)
        {
            DashTriggered = false;
            return true;
        }
        return false;
    }
}