using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("Interface")]
    public GameObject pauseMenuPanel;

    // Variável estática para que qualquer arma ou inimigo saiba se o jogo está pausado
    public static bool isPaused = false;

    private void Start()
    {
        // Garante que o jogo comece rodando normal e sem o menu na tela
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    // Função que o Input System vai chamar
    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // A MÁGICA: Congela a matrix!
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f; // Descongela a matrix!
        isPaused = false;
    }

    public void QuitGame()
    {
        Debug.Log("<color=red>[SISTEMA]</color> Fechando o jogo...");
        // Application.Quit() não funciona dentro do Editor da Unity, só no jogo "buildado"
        Application.Quit();
    }
}