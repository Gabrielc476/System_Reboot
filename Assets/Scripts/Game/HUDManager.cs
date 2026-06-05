using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("UI do Jogo")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI killText;

    [Header("Painel de Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalTimeText;
    public TextMeshProUGUI finalKillsText;

    private float timeElapsed = 0f;
    private int killCount = 0;
    private bool isGameOver = false;
    private int lastSecond = -1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (timerText == null)
        {
            Transform t = transform.Find("TimerText");
            if (t != null) timerText = t.GetComponent<TextMeshProUGUI>();
        }
        if (killText == null)
        {
            Transform k = transform.Find("KillText");
            if (k != null) killText = k.GetComponent<TextMeshProUGUI>();
        }
        UpdateKillText();
        UpdateTimeText();
        if (gameOverPanel == null) CreateGameOverUI();
        else gameOverPanel.SetActive(false);

        // Se veio do menu principal, inicia o jogo direto no modo selecionado
        if (MainMenuController.MenuNavigation.CameFromMainMenu)
        {
            Time.timeScale = 1f;
            int mode = MainMenuController.MenuNavigation.SelectedMode;

            // Limpa o estado de navegação estática para evitar que persista incorretamente ao reiniciar/parar a execução no Editor
            MainMenuController.MenuNavigation.CameFromMainMenu = false;
            MainMenuController.MenuNavigation.SelectedMode = -1;

            if (mode == 0)
            {
                GameManager.Instance.StartSingleplayer();
            }
            else if (mode == 1)
            {
                GameManager.Instance.StartCoop();
            }
        }
        else
        {
            // Debug no Editor diretamente da SampleScene: mostra menu original
            Time.timeScale = 0f;
            CreateStartMenuUI();
        }
    }

    private void Update()
    {
        if (isGameOver) return;

        // O tempo só passa se o jogo não estiver pausado (menu de pause / upgrades)
        if (Time.timeScale > 0f)
        {
            timeElapsed += Time.deltaTime;
            
            int currentSecond = Mathf.FloorToInt(timeElapsed);
            if (currentSecond != lastSecond)
            {
                lastSecond = currentSecond;
                UpdateTimeText();
            }
        }
    }

    public void RegisterKill()
    {
        if (isGameOver) return;

        killCount++;
        UpdateKillText();
    }

    public void ShowGameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f; // Pausa o jogo ao morrer

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        string playerName = PlayerPrefs.GetString("PlayerName", "PILOTO");

        // Salva pontuação no High Scores
        ScoreManager.SaveScore(playerName, killCount, timeElapsed);

        if (finalTimeText != null)
        {
            finalTimeText.text = $"Tempo Sobrevivido: {FormatTime(timeElapsed)}";
        }

        if (finalKillsText != null)
        {
            finalKillsText.text = $"{playerName.ToUpper()} - Robôs Destruídos: {killCount}";
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Despausa o tempo para a próxima partida
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("[HUDManager] Voltando ao menu principal...");
        Time.timeScale = 1f; // Garante que o jogo volte despausado
        SceneManager.LoadScene(0); // Cena 0 é o MainMenu
    }

    private void UpdateKillText()
    {
        if (killText != null)
        {
            killText.text = $"Kills: {killCount}";
        }
    }

    private void UpdateTimeText()
    {
        if (timerText != null)
        {
            timerText.text = FormatTime(timeElapsed);
        }
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void CreateGameOverUI()
    {
        // 1. Cria o Painel de Game Over
        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(transform, false);
        
        RectTransform panelRect = gameOverPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        panelRect.anchoredPosition = Vector2.zero;

        Image panelImage = gameOverPanel.AddComponent<Image>();
        panelImage.color = new Color(0.03f, 0.03f, 0.03f, 0.92f); // Fundo escuro opaco retro-futurista

        // 2. Título (FALHA NO SISTEMA)
        GameObject titleGo = new GameObject("TitleText");
        titleGo.transform.SetParent(gameOverPanel.transform, false);
        
        TextMeshProUGUI titleText = titleGo.AddComponent<TextMeshProUGUI>();
        titleText.text = "FALHA CRÍTICA NO SISTEMA";
        titleText.fontSize = 44;
        titleText.color = new Color(1f, 0.1f, 0.1f, 1f); // Vermelho neon
        titleText.alignment = TextAlignmentOptions.Center;

        RectTransform titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.7f);
        titleRect.anchorMax = new Vector2(0.5f, 0.7f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.sizeDelta = new Vector2(600, 100);
        titleRect.anchoredPosition = Vector2.zero;

        // 3. Texto de Estatísticas de Tempo
        GameObject finalTimeGo = new GameObject("FinalTimeText");
        finalTimeGo.transform.SetParent(gameOverPanel.transform, false);
        
        finalTimeText = finalTimeGo.AddComponent<TextMeshProUGUI>();
        finalTimeText.fontSize = 24;
        finalTimeText.color = Color.white;
        finalTimeText.alignment = TextAlignmentOptions.Center;

        RectTransform timeRect = finalTimeGo.GetComponent<RectTransform>();
        timeRect.anchorMin = new Vector2(0.5f, 0.55f);
        timeRect.anchorMax = new Vector2(0.5f, 0.55f);
        timeRect.pivot = new Vector2(0.5f, 0.5f);
        timeRect.sizeDelta = new Vector2(500, 50);
        timeRect.anchoredPosition = Vector2.zero;

        // 4. Texto de Estatísticas de Kills
        GameObject finalKillsGo = new GameObject("FinalKillsText");
        finalKillsGo.transform.SetParent(gameOverPanel.transform, false);
        
        finalKillsText = finalKillsGo.AddComponent<TextMeshProUGUI>();
        finalKillsText.fontSize = 24;
        finalKillsText.color = Color.white;
        finalKillsText.alignment = TextAlignmentOptions.Center;

        RectTransform killsRect = finalKillsGo.GetComponent<RectTransform>();
        killsRect.anchorMin = new Vector2(0.5f, 0.48f);
        killsRect.anchorMax = new Vector2(0.5f, 0.48f);
        killsRect.pivot = new Vector2(0.5f, 0.5f);
        killsRect.sizeDelta = new Vector2(500, 50);
        killsRect.anchoredPosition = Vector2.zero;

        // 5. Botão Reiniciar
        GameObject restartBtnGo = new GameObject("RestartButton");
        restartBtnGo.transform.SetParent(gameOverPanel.transform, false);
        
        Image restartImg = restartBtnGo.AddComponent<Image>();
        restartImg.color = new Color(0.1f, 0.7f, 0.1f, 0.85f); // Verde neon suave
        
        Button restartBtn = restartBtnGo.AddComponent<Button>();
        restartBtn.onClick.AddListener(RestartGame);

        RectTransform restartRect = restartBtnGo.GetComponent<RectTransform>();
        restartRect.anchorMin = new Vector2(0.5f, 0.35f);
        restartRect.anchorMax = new Vector2(0.5f, 0.35f);
        restartRect.pivot = new Vector2(0.5f, 0.5f);
        restartRect.sizeDelta = new Vector2(250, 60);
        restartRect.anchoredPosition = new Vector2(-150, 0);

        GameObject restartTxtGo = new GameObject("Text");
        restartTxtGo.transform.SetParent(restartBtnGo.transform, false);
        TextMeshProUGUI restartTxt = restartTxtGo.AddComponent<TextMeshProUGUI>();
        restartTxt.text = "TENTAR DE NOVO";
        restartTxt.fontSize = 20;
        restartTxt.color = Color.black;
        restartTxt.alignment = TextAlignmentOptions.Center;
        
        RectTransform restartTxtRect = restartTxtGo.GetComponent<RectTransform>();
        restartTxtRect.anchorMin = Vector2.zero;
        restartTxtRect.anchorMax = Vector2.one;
        restartTxtRect.sizeDelta = Vector2.zero;

        // 6. Botão Sair
        GameObject quitBtnGo = new GameObject("QuitButton");
        quitBtnGo.transform.SetParent(gameOverPanel.transform, false);
        
        Image quitImg = quitBtnGo.AddComponent<Image>();
        quitImg.color = new Color(0.7f, 0.1f, 0.1f, 0.85f); // Vermelho neon suave
        
        Button quitBtn = quitBtnGo.AddComponent<Button>();
        quitBtn.onClick.AddListener(QuitGame);

        RectTransform quitRect = quitBtnGo.GetComponent<RectTransform>();
        quitRect.anchorMin = new Vector2(0.5f, 0.35f);
        quitRect.anchorMax = new Vector2(0.5f, 0.35f);
        quitRect.pivot = new Vector2(0.5f, 0.5f);
        quitRect.sizeDelta = new Vector2(250, 60);
        quitRect.anchoredPosition = new Vector2(150, 0);

        GameObject quitTxtGo = new GameObject("Text");
        quitTxtGo.transform.SetParent(quitBtnGo.transform, false);
        TextMeshProUGUI quitTxt = quitTxtGo.AddComponent<TextMeshProUGUI>();
        quitTxt.text = "DESISTIR";
        quitTxt.fontSize = 20;
        quitTxt.color = Color.white;
        quitTxt.alignment = TextAlignmentOptions.Center;

        RectTransform quitTxtRect = quitTxtGo.GetComponent<RectTransform>();
        quitTxtRect.anchorMin = Vector2.zero;
        quitTxtRect.anchorMax = Vector2.one;
        quitTxtRect.sizeDelta = Vector2.zero;

        // Esconde o painel ao iniciar
        gameOverPanel.SetActive(false);
    }

    [Header("Menu Inicial")]
    public GameObject startMenuPanel;

    private void CreateStartMenuUI()
    {
        startMenuPanel = new GameObject("StartMenuPanel");
        startMenuPanel.transform.SetParent(transform, false);
        ConfigurePanelRect(startMenuPanel.AddComponent<RectTransform>());
        startMenuPanel.AddComponent<Image>().color = new Color(0.02f, 0.02f, 0.05f, 0.95f);
        CreateTitleText();
        CreateSubtitleText();
        CreateStartButton("SPBtn", "MODO INDIVIDUAL", new Vector2(-155, -50), () => GameManager.Instance.StartSingleplayer());
        CreateStartButton("CoopBtn", "CO-OP LOCAL", new Vector2(155, -50), () => GameManager.Instance.StartCoop());
    }

    private void ConfigurePanelRect(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.sizeDelta = Vector2.zero;
        r.anchoredPosition = Vector2.zero;
    }

    private void CreateTitleText()
    {
        GameObject go = new GameObject("TitleText");
        go.transform.SetParent(startMenuPanel.transform, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = "SYSTEM REBOOT";
        t.fontSize = 54;
        t.color = new Color(0f, 0.8f, 1f, 1f);
        t.alignment = TextAlignmentOptions.Center;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.7f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = new Vector2(600, 100);
        r.anchoredPosition = Vector2.zero;
    }

    private void CreateSubtitleText()
    {
        GameObject go = new GameObject("SubtitleText");
        go.transform.SetParent(startMenuPanel.transform, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = "INICIALIZAR MÓDULO DE COMBATE";
        t.fontSize = 20;
        t.color = new Color(0.7f, 0.7f, 0.8f, 0.8f);
        t.alignment = TextAlignmentOptions.Center;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.6f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = new Vector2(600, 50);
        r.anchoredPosition = Vector2.zero;
    }

    private void CreateStartButton(string name, string label, Vector2 pos, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(startMenuPanel.transform, false);
        go.AddComponent<Image>().color = new Color(0f, 0.4f, 0.8f, 0.75f);
        Button btn = go.AddComponent<Button>();
        btn.onClick.AddListener(action);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.45f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = new Vector2(280, 70);
        r.anchoredPosition = pos;
        CreateButtonText(go.transform, label);
    }

    private void CreateButtonText(Transform parent, string label)
    {
        GameObject txtGo = new GameObject("Text");
        txtGo.transform.SetParent(parent, false);
        TextMeshProUGUI txt = txtGo.AddComponent<TextMeshProUGUI>();
        txt.text = label;
        txt.fontSize = 20;
        txt.color = Color.white;
        txt.alignment = TextAlignmentOptions.Center;
        RectTransform r = txtGo.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.sizeDelta = Vector2.zero;
    }
}
