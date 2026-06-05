using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject mainPanel;
    public GameObject modeSelectionPanel;
    public GameObject scoresPanel;

    [Header("Controle de Nome e Modo")]
    public TMP_InputField nameInputField;
    public Button playSoloButton;
    public Button playCoopButton;
    public Button backFromModeButton;

    [Header("Controles Principais")]
    public Button entrarButton;
    public Button scoresButton;
    public Button sairButton;

    [Header("Painel de Scores")]
    public TextMeshProUGUI scoresText;
    public Button backFromScoresButton;

    private GameObject scoresContainer;

    private void Start()
    {
        // Forçar cursor visível e liberado (Unity 6 pode prender o cursor ao voltar do jogo)
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // Configurar painéis iniciais
        if (mainPanel != null) mainPanel.SetActive(true);
        if (modeSelectionPanel != null) modeSelectionPanel.SetActive(false);
        if (scoresPanel != null) scoresPanel.SetActive(false);

        // Atribuir listeners
        if (entrarButton != null) entrarButton.onClick.AddListener(ShowModeSelection);
        if (scoresButton != null) scoresButton.onClick.AddListener(ShowScores);
        if (sairButton != null) sairButton.onClick.AddListener(QuitGame);

        if (backFromModeButton != null) backFromModeButton.onClick.AddListener(CloseModeSelection);
        if (backFromScoresButton != null) backFromScoresButton.onClick.AddListener(CloseScores);

        if (playSoloButton != null) playSoloButton.onClick.AddListener(StartGameSolo);
        if (playCoopButton != null) playCoopButton.onClick.AddListener(StartGameCoop);

        // Preencher nome padrão caso já tenha jogado antes
        if (nameInputField != null)
        {
            nameInputField.text = PlayerPrefs.GetString("PlayerName", "PILOTO");
        }
    }

    private void ShowModeSelection()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (modeSelectionPanel != null) modeSelectionPanel.SetActive(true);
    }

    private void CloseModeSelection()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (modeSelectionPanel != null) modeSelectionPanel.SetActive(false);
    }

    private void ShowScores()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (scoresPanel != null) scoresPanel.SetActive(true);

        PopulateScores();
    }

    private void CloseScores()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (scoresPanel != null) scoresPanel.SetActive(false);
    }

    private void PopulateScores()
    {
        if (scoresText == null) return;

        // Desativar o texto original de scores pois vamos usar a estrutura de objetos
        scoresText.gameObject.SetActive(false);

        // Se já existir um container anterior, vamos destruí-lo para recriar limpo
        if (scoresContainer != null)
        {
            Destroy(scoresContainer);
        }

        // Criar o container de scores
        scoresContainer = new GameObject("ScoresContainer");
        scoresContainer.transform.SetParent(scoresText.transform.parent, false);

        // Configurar o tamanho e posição do container para caber perfeitamente na tela CRT
        RectTransform dest = scoresContainer.AddComponent<RectTransform>();
        dest.anchorMin = new Vector2(0.5f, 0.5f);
        dest.anchorMax = new Vector2(0.5f, 0.5f);
        dest.pivot = new Vector2(0.5f, 0.5f);
        dest.sizeDelta = new Vector2(500f, 400f); // Limitado a 500px para caber na moldura do CRT
        dest.anchoredPosition = new Vector2(0f, -81f); // Centralizado horizontalmente (Pos X = 0)

        List<ScoreEntry> scores = ScoreManager.GetHighScores();

        // Se não tiver scores, cria uma mensagem amigável no centro
        if (scores.Count == 0)
        {
            GameObject emptyGo = new GameObject("EmptyMessage");
            emptyGo.transform.SetParent(scoresContainer.transform, false);
            RectTransform emptyRect = emptyGo.AddComponent<RectTransform>();
            emptyRect.anchorMin = Vector2.zero;
            emptyRect.anchorMax = Vector2.one;
            emptyRect.sizeDelta = Vector2.zero;

            TextMeshProUGUI emptyText = emptyGo.AddComponent<TextMeshProUGUI>();
            emptyText.text = "\nNENHUM REGISTRO DE COMBATE ENCONTRADO.\n\nSEJA O PRIMEIRO PILOTO A SOBREVIVER!";
            emptyText.fontSize = 22;
            emptyText.color = new Color(0.5f, 0.5f, 0.6f, 1f);
            emptyText.alignment = TextAlignmentOptions.Center;
            emptyText.font = scoresText.font;
            return;
        }

        float yPos = 0f;
        float rowHeight = 30f;
        float rowSpacing = 6f;

        // 1. Criar o Cabeçalho
        GameObject header = CreateRow("HeaderRow", yPos, rowHeight);
        Color headerColor = new Color(0f, 0.8f, 1f, 1f); // Ciano neon
        CreateTextColumn(header, "POS", 0.0f, 0.08f, headerColor, TextAlignmentOptions.Left, true);
        CreateTextColumn(header, "PILOTO", 0.08f, 0.40f, headerColor, TextAlignmentOptions.Left, true);
        CreateTextColumn(header, "KILLS", 0.40f, 0.52f, headerColor, TextAlignmentOptions.Center, true);
        CreateTextColumn(header, "SOBREVIVÊNCIA", 0.52f, 0.78f, headerColor, TextAlignmentOptions.Center, true);
        CreateTextColumn(header, "DATA", 0.78f, 1.0f, headerColor, TextAlignmentOptions.Right, true);

        yPos += rowHeight + 4f;

        // 2. Criar a Linha Divisória
        GameObject separator = new GameObject("HeaderSeparator");
        separator.transform.SetParent(scoresContainer.transform, false);
        RectTransform sepRect = separator.AddComponent<RectTransform>();
        sepRect.anchorMin = new Vector2(0f, 1f);
        sepRect.anchorMax = new Vector2(1f, 1f);
        sepRect.pivot = new Vector2(0.5f, 1f);
        sepRect.sizeDelta = new Vector2(0f, 2f);
        sepRect.anchoredPosition = new Vector2(0f, -yPos);

        Image sepImg = separator.AddComponent<Image>();
        sepImg.color = new Color(0.2f, 0.4f, 0.6f, 0.4f); // Azul translúcido

        yPos += 8f;

        // 3. Preencher os dados
        for (int i = 0; i < scores.Count; i++)
        {
            ScoreEntry score = scores[i];
            string posStr = (i + 1).ToString("D2");
            
            // Permitir até 16 caracteres agora que as colunas são perfeitamente isoladas!
            string pilotName = score.playerName;
            if (pilotName.Length > 16) pilotName = pilotName.Substring(0, 16) + "...";

            string killsStr = score.kills.ToString();
            string timeStr = FormatTime(score.timeLived);
            string dateStr = score.date;

            // Determinar a cor da linha
            Color rowColor = Color.white;
            if (i == 0) rowColor = new Color(1f, 0.8f, 0f, 1f);       // Ouro
            else if (i == 1) rowColor = new Color(0.8f, 0.8f, 0.8f, 1f); // Prata
            else if (i == 2) rowColor = new Color(0.8f, 0.5f, 0.3f, 1f); // Bronze
            else if (i >= 5) rowColor = new Color(0.5f, 0.5f, 0.6f, 1f); // Escurecido

            GameObject row = CreateRow($"ScoreRow_{i}", yPos, rowHeight);
            CreateTextColumn(row, posStr, 0.0f, 0.08f, rowColor, TextAlignmentOptions.Left, false);
            CreateTextColumn(row, pilotName, 0.08f, 0.40f, rowColor, TextAlignmentOptions.Left, false);
            CreateTextColumn(row, killsStr, 0.40f, 0.52f, rowColor, TextAlignmentOptions.Center, false);
            CreateTextColumn(row, timeStr, 0.52f, 0.78f, rowColor, TextAlignmentOptions.Center, false);
            CreateTextColumn(row, dateStr, 0.78f, 1.0f, rowColor, TextAlignmentOptions.Right, false);

            yPos += rowHeight + rowSpacing;
        }
    }

    private GameObject CreateRow(string name, float yPos, float rowHeight)
    {
        GameObject rowGo = new GameObject(name);
        rowGo.transform.SetParent(scoresContainer.transform, false);

        RectTransform r = rowGo.AddComponent<RectTransform>();
        r.anchorMin = new Vector2(0f, 1f);
        r.anchorMax = new Vector2(1f, 1f);
        r.pivot = new Vector2(0.5f, 1f);
        r.sizeDelta = new Vector2(0f, rowHeight);
        r.anchoredPosition = new Vector2(0f, -yPos);

        return rowGo;
    }

    private void CreateTextColumn(GameObject row, string text, float minX, float maxX, Color color, TextAlignmentOptions alignment, bool isHeader)
    {
        GameObject colGo = new GameObject("Column");
        colGo.transform.SetParent(row.transform, false);

        RectTransform r = colGo.AddComponent<RectTransform>();
        r.anchorMin = new Vector2(minX, 0f);
        r.anchorMax = new Vector2(maxX, 1f);
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = colGo.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = isHeader ? 16 : 15; // Font sizes optimized for the 500px CRT width
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.enableWordWrapping = false; // Prevent any line wrapping
        if (scoresText != null)
        {
            tmp.font = scoresText.font;
        }
        tmp.fontStyle = isHeader ? FontStyles.Bold : FontStyles.Normal;
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void StartGameSolo()
    {
        string name = nameInputField != null ? nameInputField.text.Trim() : "PILOTO";
        if (string.IsNullOrEmpty(name)) name = "PILOTO";

        PlayerPrefs.SetString("PlayerName", name);
        PlayerPrefs.SetInt("StartGameMode", 0); // 0 = Singleplayer
        PlayerPrefs.Save();

        MenuNavigation.CameFromMainMenu = true;
        MenuNavigation.SelectedMode = 0;

        Debug.Log($"[MainMenu] Iniciando Modo Solo com piloto: {name}");
        SceneManager.LoadScene(1); // Carrega a cena de gameplay
    }

    private void StartGameCoop()
    {
        string name = nameInputField != null ? nameInputField.text.Trim() : "PILOTO";
        if (string.IsNullOrEmpty(name)) name = "PILOTO";

        PlayerPrefs.SetString("PlayerName", name);
        PlayerPrefs.SetInt("StartGameMode", 1); // 1 = Co-op
        PlayerPrefs.Save();

        MenuNavigation.CameFromMainMenu = true;
        MenuNavigation.SelectedMode = 1;

        Debug.Log($"[MainMenu] Iniciando Modo Co-op com piloto: {name}");
        SceneManager.LoadScene(1); // Carrega a cena de gameplay
    }

    private void QuitGame()
    {
        Debug.Log("[MainMenu] Fechando aplicação...");
        Application.Quit();
    }

    public static class MenuNavigation
    {
        public static bool CameFromMainMenu = false;
        public static int SelectedMode = -1; // 0 = Solo, 1 = Co-op
    }
}
