using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class BedSleepTrigger : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private MorningReportPanel morningReportPanel;
    [SerializeField] private DefeatScreenPanel defeatScreenPanel;
    [SerializeField] private CanvasGroup fadePanel;
    [SerializeField] private CharacterManager characterManager;
    [SerializeField] private GameConditions gameConditions;
    [SerializeField] private WarningPanel warningPanel;

    [Header("Настройки")]
    [SerializeField] private float fadeDuration = 1f;

    private bool _isSleeping = false;
    private NightReportData _pendingReport;
    private bool _defeatOccurred;
    private bool _victoryOccurred;

    private void Awake()
    {
        if (gameConditions == null)
            gameConditions = FindObjectOfType<GameConditions>();

        if (warningPanel == null)
            warningPanel = FindObjectOfType<WarningPanel>(true);

        Debug.Log("[BedSleepTrigger] Awake: gameConditions=" + (gameConditions != null ? gameConditions.name : "null") +
                  ", warningPanel=" + (warningPanel != null ? warningPanel.name : "null"));
    }

    private void Start()
    {
        SubscribeToCycleEvents();

        if (fadePanel == null)
        {
            Transform fadeChild = transform.Find("FadePAnel");
            if (fadeChild != null)
                fadePanel = fadeChild.GetComponent<CanvasGroup>();

            if (fadePanel == null)
            {
                CanvasGroup[] cgs = GetComponentsInChildren<CanvasGroup>(true);
                foreach (var cg in cgs)
                {
                    if (cg.name.Contains("Fade", System.StringComparison.OrdinalIgnoreCase) ||
                        cg.name.Contains("Панел", System.StringComparison.OrdinalIgnoreCase))
                    {
                        fadePanel = cg;
                        break;
                    }
                }
            }

            if (fadePanel != null)
                Debug.Log("[BedSleepTrigger] FadePanel найден автоматически: " + fadePanel.name);
            else
                Debug.LogWarning("[BedSleepTrigger] FadePanel не найден! Назначьте в инспекторе.");
        }

        if (defeatScreenPanel == null)
        {
            var panels = FindObjectsOfType<DefeatScreenPanel>(true);
            if (panels.Length > 0)
                defeatScreenPanel = panels[0];
        }
    }

    private DefeatScreenPanel ResolveDefeatPanel()
    {
        if (defeatScreenPanel != null)
            return defeatScreenPanel;

        if (DefeatScreenPanel.Instance != null)
            return DefeatScreenPanel.Instance;
        
        var panels = FindObjectsOfType<DefeatScreenPanel>(true);
        if (panels.Length > 0)
        {
            defeatScreenPanel = panels[0];
            return defeatScreenPanel;
        }

        return null;
    }

    private void OnEnable()
    {
        SubscribeToCycleEvents();
    }

    private void OnDisable()
    {
        if (DayCycleManager.Instance != null)
        {
            DayCycleManager.Instance.OnNightComplete -= OnNightComplete;
            DayCycleManager.Instance.OnDefeat -= OnDefeat;
            DayCycleManager.Instance.OnVictory -= OnVictory;
        }
    }

    private void SubscribeToCycleEvents()
    {
        if (DayCycleManager.Instance == null)
            return;

        DayCycleManager.Instance.OnNightComplete -= OnNightComplete;
        DayCycleManager.Instance.OnNightComplete += OnNightComplete;
        DayCycleManager.Instance.OnDefeat -= OnDefeat;
        DayCycleManager.Instance.OnDefeat += OnDefeat;
        DayCycleManager.Instance.OnVictory -= OnVictory;
        DayCycleManager.Instance.OnVictory += OnVictory;
    }

    public void OnSleepButtonClicked()
    {
        Debug.Log("[BedSleepTrigger] OnSleepButtonClicked called");

        if (_isSleeping)
        {
            Debug.LogWarning("[BedSleepTrigger] Уже идёт процесс сна, игнорируем повторный клик.");
            return;
        }

        var dayCycle = DayCycleManager.Instance ?? FindObjectOfType<DayCycleManager>();

        Debug.Log("[BedSleepTrigger] conditions=" + (gameConditions != null ? gameConditions.name : "null") +
                  ", warningPanel=" + (warningPanel != null ? warningPanel.name : "null"));

        bool shouldWarn = false;
        string warningMessage = "";

        if (gameConditions != null && !gameConditions.sleepWarningShownToday)
        {
            bool generatorBroken = gameConditions.generatorIsBroken;
            bool hasNote = gameConditions.hasNoteUnderDoor;

            Debug.Log("[BedSleepTrigger] generatorBroken=" + generatorBroken + ", hasNote=" + hasNote);

            if (generatorBroken || hasNote)
            {
                if (generatorBroken && hasNote)
                    warningMessage = "Генератор сломан, и под дверью записка.\nВы не можете спокойно заснуть.(или проигнорируйте это сообщение)";
                else if (generatorBroken)
                    warningMessage = "Генератор сломан.\nВы не можете спокойно заснуть. (или проигнорируйте это сообщение)";
                else
                    warningMessage = "Под дверью записка.\nВы не можете спокойно заснуть.(или проигнорируйте это сообщение)";

                shouldWarn = true;
            }
        }
        else
        {
            Debug.Log("[BedSleepTrigger] Предупреждение уже показано сегодня или gameConditions null");
        }

        if (shouldWarn)
        {
            if (gameConditions != null)
                gameConditions.sleepWarningShownToday = true;

            if (warningPanel != null && warningPanel.CanShow())
            {
                Debug.Log("[BedSleepTrigger] Показываем окно предупреждения");
                warningPanel.Show(warningMessage);
                return;
            }
            else
            {
                Debug.LogWarning("[BedSleepWarning] WarningPanel не готов к показу, переходим ко сну без окна");
            }
        }

        if (dayCycle == null)
        {
            Debug.LogError("[BedSleepTrigger] DayCycleManager не найден на сцене!");
            return;
        }

        _defeatOccurred = false;
        _victoryOccurred = false;
        Debug.Log("[BedSleepTrigger] Начинаем последовательность сна.");
        StartCoroutine(SleepSequence());
    }

    private IEnumerator SleepSequence()
    {
        _isSleeping = true;
        
        var playerMove = FindObjectOfType<PlayerMove>();
        if (playerMove != null)
        {
            playerMove.enabled = false;
        }

        var interactor = FindObjectOfType<Interactor>();
        if (interactor != null)
        {
            interactor.enabled = false;
        }
        
        if (fadePanel != null)
        {
            fadePanel.blocksRaycasts = true;
            fadePanel.interactable = true;

            float t = 0;
            while (t < fadeDuration)
            {
                t += Time.deltaTime / fadeDuration;
                fadePanel.alpha = Mathf.Lerp(0, 1, t);
                yield return null;
            }
            fadePanel.alpha = 1f;
        }
        else
        {
            Debug.LogWarning("[BedSleepTrigger] FadePanel не назначен! Переход будет мгновенным.");
        }
        
        DayCycleManager.Instance.StartNextDay();

        yield return new WaitForSeconds(0.3f);

        if (_defeatOccurred ||
            (DayCycleManager.Instance != null &&
             DayCycleManager.Instance.IsDefeat()))
        {
            DefeatScreenPanel panel = ResolveDefeatPanel();

            if (panel != null)
            {
                int daysSurvived = DayCycleManager.Instance.CurrentDay - 1;
                int survivorsCount = 0;
                int deathsCount = 0;
                int exiledCount = 0;

                if (characterManager != null)
                {
                    foreach (var c in characterManager.characters)
                    {
                        if (c == null) continue;
                        if (c.isDead) deathsCount++;
                        else if (c.isExiled) exiledCount++;
                        else survivorsCount++;
                    }
                }

                string defeatReason = DayCycleManager.Instance.GetDefeatReason();
                panel.ShowDefeatWithStory(daysSurvived, survivorsCount, deathsCount, exiledCount, defeatReason);
                
                if (fadePanel != null)
                {
                    StartCoroutine(FadeOutRoutine());
                    fadePanel.blocksRaycasts = false;
                    fadePanel.interactable = false;
                }
            }
            else
                Debug.LogError("DefeatScreenPanel не найден.", this);

            yield break;
        }

        if (_victoryOccurred ||
            (DayCycleManager.Instance != null &&
             DayCycleManager.Instance.IsVictory()))
        {
            DefeatScreenPanel panel = ResolveDefeatPanel();

            if (panel != null)
            {
                int daysSurvived = DayCycleManager.Instance.CurrentDay - 1;
                int survivorsCount = 0;
                int deathsCount = 0;
                int exiledCount = 0;

                if (characterManager != null)
                {
                    foreach (var c in characterManager.characters)
                    {
                        if (c == null) continue;
                        if (c.isDead) deathsCount++;
                        else if (c.isExiled) exiledCount++;
                        else survivorsCount++;
                    }
                }

                panel.ShowVictoryWithStory(daysSurvived, survivorsCount, deathsCount, exiledCount);
                
                if (fadePanel != null)
                {
                    StartCoroutine(FadeOutRoutine());
                    fadePanel.blocksRaycasts = false;
                    fadePanel.interactable = false;
                }
            }
            else
                Debug.LogError("DefeatScreenPanel не найден.", this);

            yield break;
        }
        
        if (morningReportPanel != null)
        {
            if (_pendingReport == null)
            {
                Debug.LogWarning("[BedSleepTrigger] Отчёт ночи не получен через событие, собираем данные напрямую.");

                ResourceManager resources = ResourceManager.Instance;
                bool fuelConsumed = false; 
                int tempBefore = resources != null ? resources.TemperatureLevel : 3;
                int tempAfter = resources != null ? resources.TemperatureLevel : 3;

                _pendingReport = new NightReportData
                {
                    completedDay = DayCycleManager.Instance.CurrentDay - 1,
                    newDay = DayCycleManager.Instance.CurrentDay,
                    fuelConsumed = fuelConsumed,
                    generatorWorked = false,
                    temperatureBefore = tempBefore,
                    temperatureAfter = tempAfter
                };
                
                if (characterManager != null)
                {
                    foreach (GeneratedCharacter c in characterManager.characters)
                    {
                        if (c == null || c.isDead || c.isExiled)
                            continue;

                        string foodState = c.daysWithoutFood == 0 ? "сыт" : $"без еды {c.daysWithoutFood} дн.";
                        string waterState = c.daysWithoutWater == 0 ? "напоен" : $"без воды {c.daysWithoutWater} дн.";
                        string healthState = c.health >= 75 ? "здоров" : (c.health >= 35 ? "ранен" : "при смерти");
                        _pendingReport.survivalChanges.Add($"{c.fullName}: {foodState}, {waterState}, {c.health} HP, мораль {c.morale} ({healthState}).");


                    }

                    if (resources != null)
                    {
                        if (fuelConsumed)
                            _pendingReport.resourceChanges.Add("Топлива −1 канистра (обогрев работал).");
                        else
                            _pendingReport.resourceChanges.Add("Топлива не хватило. Обогрев отключён.");

                        _pendingReport.resourceChanges.Add($"Еда на складе: {resources.FoodCans} банок.");
                        _pendingReport.resourceChanges.Add($"Вода на складе: {resources.WaterBottles} бутылок.");
                        _pendingReport.resourceChanges.Add($"Температура: {resources.TemperatureLevel}/3.");
                    }
                }
            }

            var reportPanel = morningReportPanel != null ? morningReportPanel : MorningReportPanel.Instance;
            if (reportPanel != null)
            {
                reportPanel.Show(_pendingReport, OnSummaryContinued);
            }
            else
            {
                Debug.LogError("[BedSleepTrigger] MorningReportPanel не назначен и не найден на сцене!");
                OnSummaryContinued();
            }

            if (fadePanel != null)
            {
                StartCoroutine(FadeOutRoutine());
            }
        }
        else
        {
            Debug.LogError("[BedSleepTrigger] MorningReportPanel не назначен!");
            OnSummaryContinued();
        }
    }

    private void OnNightComplete(NightReportData report)
    {
        _pendingReport = report;
        Debug.Log($"[BedSleepTrigger] Получен отчёт ночи. День: {report.newDay}, Событий: {report.HasAnyEvents}");
    }

    private void OnDefeat()
    {
        _defeatOccurred = true;
    }

    private void OnVictory()
    {
        _victoryOccurred = true;
    }

    private void OnSummaryContinued()
    {
        if (fadePanel != null)
        {
            StartCoroutine(FadeInRoutine());
        }
        else
        {
            FinishSleep();
        }
    }

    private IEnumerator FadeInRoutine()
    {
        float startAlpha = fadePanel != null ? fadePanel.alpha : 1f;
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime / fadeDuration;
            if (fadePanel != null)
                fadePanel.alpha = Mathf.Lerp(startAlpha, 0, t);
            yield return null;
        }
        if (fadePanel != null)
            fadePanel.alpha = 0f;
        FinishSleep();
    }

    private IEnumerator FadeOutRoutine()
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime / fadeDuration;
            if (fadePanel != null)
                fadePanel.alpha = Mathf.Lerp(1, 0, t);
            yield return null;
        }
        if (fadePanel != null)
            fadePanel.alpha = 0f;
    }

    private void FinishSleep()
    {
        morningReportPanel?.Hide();

        var playerMove = FindObjectOfType<PlayerMove>();
        if (playerMove != null)
        {
            playerMove.enabled = true;
        }

        var interactor = FindObjectOfType<Interactor>();
        if (interactor != null)
        {
            interactor.enabled = true;
        }

        if (fadePanel != null)
        {
            fadePanel.blocksRaycasts = false;
            fadePanel.interactable = false;
        }

        _isSleeping = false;
        _pendingReport = null;
    }
    
    [ContextMenu("Force Reset Sleep (экстренный выход из чёрного экрана)")]
    public static void ForceReset()
    {
        var trigger = FindObjectOfType<BedSleepTrigger>();
        if (trigger != null)
        {
            trigger.FinishSleep();
        }
        
        var groups = FindObjectsOfType<CanvasGroup>();
        foreach (var g in groups)
        {
            g.alpha = 0;
            g.blocksRaycasts = false;
            g.interactable = false;
        }
    }
}

