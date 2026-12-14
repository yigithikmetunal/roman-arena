using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace RomanArena
{
    /// <summary>
    /// Builds and manages the complete Turkish Roman-themed UI:
    /// Main Menu, In-Game HUD (Health, Dash, Wave, Score/Combo, Mute), Pause Menu, and Game Over.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private Font uiFont;

        // Panels
        private GameObject mainMenuPanel;
        private GameObject hudPanel;
        private GameObject pausePanel;
        private GameObject gameOverPanel;

        // Main Menu refs
        private Text menuBestText;

        // HUD refs
        private Image healthFill;
        private Text healthText;
        private Image dashFill;
        private Text waveText;
        private Text remainingText;
        private Text scoreText;
        private Text comboText;
        private Text highScoreHudText;
        private Text muteBtnText;
        private Text announcementText;
        private Coroutine announcementRoutine;

        // Game Over refs
        private Text goScoreText;
        private Text goWaveText;
        private Text goKillsText;
        private Text goRecordBadge;

        // Roman Color Palette
        private static readonly Color Gold = new Color(0.88f, 0.70f, 0.26f, 1f);
        private static readonly Color Crimson = new Color(0.62f, 0.13f, 0.12f, 1f);
        private static readonly Color CrimsonHover = new Color(0.76f, 0.18f, 0.16f, 1f);
        private static readonly Color PanelBg = new Color(0.10f, 0.08f, 0.07f, 0.88f);
        private static readonly Color HudCardBg = new Color(0.10f, 0.08f, 0.07f, 0.72f);
        private static readonly Color Ivory = new Color(0.96f, 0.92f, 0.84f, 1f);

        public void Initialize()
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 24);
            }

            BuildCanvasAndPanels();
            SubscribeEvents();
            RefreshState(GameManager.Instance != null ? GameManager.Instance.State : GameState.MainMenu);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= RefreshState;
                GameManager.Instance.OnScoreChanged -= HandleScoreChanged;
                GameManager.Instance.OnWaveStatusChanged -= HandleWaveChanged;
                GameManager.Instance.OnAnnouncement -= ShowAnnouncement;

                if (GameManager.Instance.Player != null)
                {
                    GameManager.Instance.Player.OnHealthChanged -= HandleHealthChanged;
                    GameManager.Instance.Player.OnDashCooldownChanged -= HandleDashChanged;
                }
            }
        }

        private void SubscribeEvents()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            gm.OnStateChanged += RefreshState;
            gm.OnScoreChanged += HandleScoreChanged;
            gm.OnWaveStatusChanged += HandleWaveChanged;
            gm.OnAnnouncement += ShowAnnouncement;

            if (gm.Player != null)
            {
                gm.Player.OnHealthChanged += HandleHealthChanged;
                gm.Player.OnDashCooldownChanged += HandleDashChanged;
                HandleHealthChanged(gm.Player.CurrentHealth, gm.Player.maxHealth);
                HandleDashChanged(1f);
            }

            HandleScoreChanged(gm.Score, gm.HighScore, 1);
        }

        private void BuildCanvasAndPanels()
        {
            var canvasObj = new GameObject("RomanArenaCanvas");
            canvasObj.transform.SetParent(transform, false);

            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            BuildHud(canvasObj.transform);
            BuildMainMenu(canvasObj.transform);
            BuildPauseMenu(canvasObj.transform);
            BuildGameOverMenu(canvasObj.transform);
        }

        private void BuildHud(Transform parent)
        {
            hudPanel = CreateFullRect("HUD", parent);

            // Top-Left: Health & Dash Card
            var leftCard = CreatePanel("HealthCard", hudPanel.transform, HudCardBg,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(30f, -26f), new Vector2(390f, 128f));

            CreateLabel("HpTitle", leftCard.transform, "CAN", 20, Gold, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(18f, -12f), new Vector2(120f, 28f));

            healthText = CreateLabel("HpValue", leftCard.transform, "100 / 100", 20, Ivory, TextAnchor.MiddleRight,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-18f, -12f), new Vector2(160f, 28f));

            var hpBarBg = CreatePanel("HpBg", leftCard.transform, new Color(0.22f, 0.14f, 0.14f, 1f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(18f, -44f), new Vector2(354f, 26f));

            var hpFillObj = CreatePanel("HpFill", hpBarBg.transform, new Color(0.84f, 0.18f, 0.18f, 1f),
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f),
                Vector2.zero, Vector2.zero);
            healthFill = hpFillObj.GetComponent<Image>();
            healthFill.sprite = ProceduralSprites.SolidSquareSprite;
            healthFill.type = Image.Type.Filled;
            healthFill.fillMethod = Image.FillMethod.Horizontal;
            healthFill.fillOrigin = 0;

            CreateLabel("DashTitle", leftCard.transform, "KAÇINMA [SPACE / SAĞ TIK]", 16, new Color(0.86f, 0.82f, 0.72f), TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(18f, -78f), new Vector2(350f, 22f));

            var dashBg = CreatePanel("DashBg", leftCard.transform, new Color(0.18f, 0.18f, 0.22f, 1f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(18f, -102f), new Vector2(354f, 14f));

            var dashFillObj = CreatePanel("DashFill", dashBg.transform, Gold,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f),
                Vector2.zero, Vector2.zero);
            dashFill = dashFillObj.GetComponent<Image>();
            dashFill.sprite = ProceduralSprites.SolidSquareSprite;
            dashFill.type = Image.Type.Filled;
            dashFill.fillMethod = Image.FillMethod.Horizontal;
            dashFill.fillOrigin = 0;

            // Top-Center: Wave Card
            var waveCard = CreatePanel("WaveCard", hudPanel.transform, HudCardBg,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -26f), new Vector2(320f, 92f));

            waveText = CreateLabel("WaveLabel", waveCard.transform, "DALGA 1", 32, Gold, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -10f), new Vector2(300f, 42f));

            remainingText = CreateLabel("RemainingLabel", waveCard.transform, "Kalan Gladyatör: 0", 20, Ivory, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 12f), new Vector2(300f, 30f));

            // Top-Right: Score & Mute Card
            var rightCard = CreatePanel("ScoreCard", hudPanel.transform, HudCardBg,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -26f), new Vector2(360f, 128f));

            scoreText = CreateLabel("ScoreLabel", rightCard.transform, "SKOR: 0", 30, Ivory, TextAnchor.MiddleRight,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-18f, -12f), new Vector2(320f, 38f));

            comboText = CreateLabel("ComboLabel", rightCard.transform, "", 22, Gold, TextAnchor.MiddleRight,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-18f, -50f), new Vector2(320f, 30f));

            highScoreHudText = CreateLabel("HighScoreHud", rightCard.transform, "REKOR: 0", 18, new Color(0.80f, 0.76f, 0.66f), TextAnchor.MiddleRight,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-18f, 14f), new Vector2(180f, 26f));

            var muteBtn = CreateButton("MuteBtn", rightCard.transform, "SES: AÇIK [M]", 16,
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(14f, 12f), new Vector2(145f, 32f),
                new Color(0.24f, 0.20f, 0.17f, 1f), new Color(0.34f, 0.28f, 0.23f, 1f),
                () =>
                {
                    AudioManager.Instance?.ToggleMute();
                    UpdateMuteLabel();
                });
            muteBtnText = muteBtn.GetComponentInChildren<Text>();

            // Center-Top Wave Announcement Banner
            announcementText = CreateLabel("Announcement", hudPanel.transform, "", 48, Gold, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 210f), new Vector2(1100f, 80f));
            announcementText.gameObject.SetActive(false);
        }

        private void BuildMainMenu(Transform parent)
        {
            mainMenuPanel = CreateFullRect("MainMenu", parent);
            var dim = mainMenuPanel.AddComponent<Image>();
            dim.color = new Color(0.05f, 0.04f, 0.03f, 0.72f);

            var card = CreatePanel("MenuCard", mainMenuPanel.transform, PanelBg,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(780f, 640f));

            CreateLabel("Title", card.transform, "ROMAN ARENA", 74, Gold, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -48f), new Vector2(720f, 90f));

            CreateLabel("Subtitle", card.transform, "KOLEZYUM OKÇU HAYATTA KALMA ARENASI", 22, Ivory, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -138f), new Vector2(720f, 34f));

            menuBestText = CreateLabel("MenuBest", card.transform, "En Yüksek Skor: 0  |  En İyi Dalga: 0", 22, new Color(0.95f, 0.84f, 0.50f), TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -184f), new Vector2(700f, 36f));

            CreateButton("PlayButton", card.transform, "ARENAYA GİR (OYNA)", 30,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 35f), new Vector2(390f, 76f),
                Crimson, CrimsonHover,
                () =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    GameManager.Instance?.StartNewGame();
                });

            CreateButton("QuitButton", card.transform, "ÇIKIŞ", 24,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -56f), new Vector2(260f, 56f),
                new Color(0.24f, 0.20f, 0.18f, 1f), new Color(0.35f, 0.29f, 0.25f, 1f),
                () => GameManager.Instance?.QuitGame());

            string controlsInfo =
                "KONTROLLER\n" +
                "WASD / Yön Tuşları: Hareket   •   Fare: Nişan Al\n" +
                "Sol Tık (Basılı Tut): Şarjlı Ok (Tam şarj kalkan deler!)\n" +
                "Space / Sağ Tık: Kaçınma (Dash)   •   ESC: Duraklat   •   M: Ses";

            CreateLabel("ControlsHelp", card.transform, controlsInfo, 19, new Color(0.84f, 0.80f, 0.72f), TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 34f), new Vector2(720f, 130f));
        }

        private void BuildPauseMenu(Transform parent)
        {
            pausePanel = CreateFullRect("PauseMenu", parent);
            var dim = pausePanel.AddComponent<Image>();
            dim.color = new Color(0.04f, 0.03f, 0.03f, 0.72f);

            var card = CreatePanel("PauseCard", pausePanel.transform, PanelBg,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(520f, 420f));

            CreateLabel("PauseTitle", card.transform, "DURAKLATILDI", 48, Gold, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -38f), new Vector2(460f, 64f));

            CreateButton("ResumeBtn", card.transform, "DEVAM ET", 26,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 44f), new Vector2(320f, 64f),
                Crimson, CrimsonHover,
                () => GameManager.Instance?.SetPaused(false));

            CreateButton("RestartPauseBtn", card.transform, "YENİDEN BAŞLAT", 24,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -36f), new Vector2(320f, 58f),
                new Color(0.28f, 0.22f, 0.18f, 1f), new Color(0.40f, 0.31f, 0.25f, 1f),
                () =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    GameManager.Instance?.StartNewGame();
                });

            CreateButton("MainMenuPauseBtn", card.transform, "ANA MENÜ", 24,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -110f), new Vector2(320f, 58f),
                new Color(0.20f, 0.17f, 0.15f, 1f), new Color(0.30f, 0.25f, 0.22f, 1f),
                () =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    GameManager.Instance?.ReturnToMainMenu();
                });
        }

        private void BuildGameOverMenu(Transform parent)
        {
            gameOverPanel = CreateFullRect("GameOverMenu", parent);
            var dim = gameOverPanel.AddComponent<Image>();
            dim.color = new Color(0.10f, 0.02f, 0.02f, 0.78f);

            var card = CreatePanel("GameOverCard", gameOverPanel.transform, PanelBg,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(640f, 540f));

            CreateLabel("GoTitle", card.transform, "ARENADA DÜŞTÜN!", 52, new Color(0.95f, 0.26f, 0.22f), TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -40f), new Vector2(580f, 70f));

            goRecordBadge = CreateLabel("RecordBadge", card.transform, "★ YENİ REKOR! ★", 28, Gold, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -112f), new Vector2(460f, 40f));

            goScoreText = CreateLabel("GoScore", card.transform, "Skor: 0", 30, Ivory, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -168f), new Vector2(520f, 42f));

            goWaveText = CreateLabel("GoWave", card.transform, "Ulaşılan Dalga: 1", 26, Ivory, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -216f), new Vector2(520f, 38f));

            goKillsText = CreateLabel("GoKills", card.transform, "Yenilen Gladyatör: 0", 26, Ivory, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -262f), new Vector2(520f, 38f));

            CreateButton("RetryBtn", card.transform, "TEKRAR OYNA", 28,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 118f), new Vector2(340f, 68f),
                Crimson, CrimsonHover,
                () =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    GameManager.Instance?.StartNewGame();
                });

            CreateButton("GoMenuBtn", card.transform, "ANA MENÜ", 24,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 40f), new Vector2(260f, 56f),
                new Color(0.22f, 0.18f, 0.16f, 1f), new Color(0.32f, 0.27f, 0.23f, 1f),
                () =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    GameManager.Instance?.ReturnToMainMenu();
                });
        }

        private void RefreshState(GameState state)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(state == GameState.MainMenu);
            if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing || state == GameState.Paused);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);

            var gm = GameManager.Instance;
            if (gm == null) return;

            if (state == GameState.MainMenu && menuBestText != null)
            {
                menuBestText.text = $"En Yüksek Skor: {gm.HighScore}   |   En İyi Dalga: {gm.BestWave}";
            }

            if (state == GameState.GameOver)
            {
                if (goScoreText != null) goScoreText.text = $"Final Skor: {gm.Score}  (Rekor: {gm.HighScore})";
                if (goWaveText != null) goWaveText.text = $"Ulaşılan Dalga: {gm.CurrentWave}";
                if (goKillsText != null) goKillsText.text = $"Yenilen Gladyatör: {gm.EnemiesDefeated}";
                if (goRecordBadge != null) goRecordBadge.gameObject.SetActive(gm.IsNewRecord && gm.Score > 0);
            }

            UpdateMuteLabel();
        }

        private void HandleHealthChanged(int current, int max)
        {
            float pct = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;
            if (healthFill != null) healthFill.fillAmount = pct;
            if (healthText != null) healthText.text = $"{current} / {max}";
        }

        private void HandleDashChanged(float normalized)
        {
            if (dashFill != null)
            {
                dashFill.fillAmount = Mathf.Clamp01(normalized);
                dashFill.color = normalized >= 0.99f ? Gold : new Color(0.55f, 0.48f, 0.30f, 1f);
            }
        }

        private void HandleScoreChanged(int score, int highScore, int comboMult)
        {
            if (scoreText != null) scoreText.text = $"SKOR: {score}";
            if (highScoreHudText != null) highScoreHudText.text = $"REKOR: {highScore}";
            if (comboText != null) comboText.text = comboMult > 1 ? $"KOMBO x{comboMult}" : "";
        }

        private void HandleWaveChanged(int wave, int remaining)
        {
            if (waveText != null) waveText.text = $"DALGA {wave}";
            if (remainingText != null) remainingText.text = $"Kalan Gladyatör: {remaining}";
        }

        private void UpdateMuteLabel()
        {
            if (muteBtnText == null || AudioManager.Instance == null) return;
            muteBtnText.text = AudioManager.Instance.IsMuted ? "SES: KAPALI [M]" : "SES: AÇIK [M]";
        }

        private void ShowAnnouncement(string message, Color color)
        {
            if (announcementText == null) return;
            if (announcementRoutine != null) StopCoroutine(announcementRoutine);
            announcementRoutine = StartCoroutine(AnnouncementCoroutine(message, color));
        }

        private IEnumerator AnnouncementCoroutine(string message, Color color)
        {
            announcementText.gameObject.SetActive(true);
            announcementText.text = message;
            announcementText.color = color;

            yield return new WaitForSeconds(1.8f);

            float fade = 0.55f;
            float elapsed = 0f;
            while (elapsed < fade)
            {
                elapsed += Time.deltaTime;
                float a = 1f - (elapsed / fade);
                announcementText.color = new Color(color.r, color.g, color.b, a);
                yield return null;
            }

            announcementText.gameObject.SetActive(false);
            announcementRoutine = null;
        }

        private GameObject CreateFullRect(string name, Transform parent)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return obj;
        }

        private GameObject CreatePanel(string name, Transform parent, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            var img = obj.AddComponent<Image>();
            img.color = color;
            return obj;
        }

        private Text CreateLabel(string name, Transform parent, string text, int fontSize, Color color, TextAnchor align,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            var t = obj.AddComponent<Text>();
            t.font = uiFont;
            t.text = text;
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.alignment = align;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;

            var outline = obj.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.72f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            return t;
        }

        private Button CreateButton(string name, Transform parent, string label, int fontSize,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta,
            Color normalColor, Color highlightColor, UnityEngine.Events.UnityAction onClick)
        {
            var obj = CreatePanel(name, parent, normalColor, anchorMin, anchorMax, pivot, anchoredPos, sizeDelta);
            var btn = obj.AddComponent<Button>();

            ColorBlock colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.18f, 1.12f, 1.05f, 1f);
            colors.pressedColor = new Color(0.82f, 0.78f, 0.72f, 1f);
            colors.selectedColor = Color.white;
            btn.colors = colors;
            btn.targetGraphic = obj.GetComponent<Image>();

            // Subtle gold border frame
            var outline = obj.AddComponent<Outline>();
            outline.effectColor = Gold;
            outline.effectDistance = new Vector2(2f, -2f);

            btn.onClick.AddListener(onClick);

            CreateLabel("Label", obj.transform, label, fontSize, Ivory, TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            return btn;
        }
    }
}
