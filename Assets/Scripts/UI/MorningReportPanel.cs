using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MorningReportPanel : MonoBehaviour
{
    private static MorningReportPanel _instance;
    public static MorningReportPanel Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<MorningReportPanel>(true);
                if (_instance == null)
                {
                    Debug.LogError("MorningReportPanel не найден на сцене!");
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    [Header("UI")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Button continueButton;

    [Header("Связанные объекты (назначьте в инспекторе)")]
    [Tooltip("Объект меню кровати (Canvas 'Кровать кнавас'), который нужно скрыть после сводки")]
    [SerializeField] private GameObject bedMenuPanel;
    [Tooltip("Базовая камера игрока (CinemachineCamera), приоритет которой вернуть после сна")]
    [SerializeField] private CinemachineCamera playerCamera;
    [SerializeField] private int playerCameraBasePriority = 10;
    [Header("Настройки комментариев коменданта")]
    [SerializeField] private CommandantCommentSettings commentSettings;

    private Action _onContinue;

    private void Awake()
    {
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueClicked);
    }

    public void Show(NightReportData report, Action onContinue)
    {
        _onContinue = onContinue;
        gameObject.SetActive(true);

        if (titleText != null)
            titleText.text = $"День {report.newDay} — Утренняя сводка";

        if (bodyText != null)
            bodyText.text = BuildReportText(report);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnContinueClicked()
    {
        Hide();

        
        if (bedMenuPanel != null)
            bedMenuPanel.SetActive(false);

        
        if (playerCamera != null)
            playerCamera.Priority = playerCameraBasePriority;

        _onContinue?.Invoke();
        _onContinue = null;
    }

    private string BuildReportText(NightReportData r)
    {
        var sb = new StringBuilder();

        sb.AppendLine("Запасы на складе:");
        if (r.resourceChanges.Count > 0)
        {
            foreach (var m in r.resourceChanges)
                sb.AppendLine("• " + m);
        }
        else
        {
            sb.AppendLine("• Без изменений.");
        }

        sb.AppendLine();

        if (!r.fuelConsumed)
        {
            if (r.generatorBroken)
                sb.AppendLine("<color=#FF0000>Генератор сломан. Будем чинить утром.</color>");
            else if (!r.generatorWasOn)
                sb.AppendLine("<color=#FF0000>Генератор выключен. Бункер остывает.</color>");
            else
                sb.AppendLine("<color=#FF0000>Топлива не хватило. Генератор отключён, бункер замерзает.</color>");
        }

        if (EventManager.Instance != null && EventManager.Instance.HasActiveNote())
            sb.AppendLine("<color=#FF0000>Под дверью записка.</color>");

        if (r.specialEvents.Count > 0)
        {
            sb.AppendLine("Особые события:");
            foreach (var e in r.specialEvents)
                sb.AppendLine("• " + e);
        }

        sb.AppendLine(r.GetSummaryLine());

        sb.AppendLine();
        sb.AppendLine("Заметка коменданта:");
        sb.AppendLine("• " + GetCommandantComment(r));

        sb.AppendLine();

        sb.AppendLine("Состояние жителей:");
        sb.AppendLine();
        var residentLines = FormatResidentLines(r.survivalChanges);
        if (residentLines.Count > 0)
        {
            for (int i = 0; i < residentLines.Count; i++)
            {
                if (i > 0)
                    sb.AppendLine();
                sb.AppendLine("\t• " + residentLines[i]);
            }
        }
        else
        {
            sb.AppendLine("\t• Нет жителей в бункере.");
        }

        foreach (var d in r.deaths)
        {
            sb.AppendLine();
            sb.AppendLine($"\t• {d} не выжил.");
        }

        foreach (var d in r.departures)
        {
            sb.AppendLine();
            sb.AppendLine($"\t• {d} ушёл из бункера, не выдержав происходящего.");
        }

        if (r.expeditionReturns.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("Экспедиции:");
            foreach (var e in r.expeditionReturns)
                sb.AppendLine("• " + e);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Сворачивает строки состояния жителей: основная строка «Имя: …» и все
    /// следующие «-> …» строки объединяются в одну строку на человека,
    /// чтобы в отчёте не было разорванных записей и лишних символов.
    /// </summary>
    private List<string> FormatResidentLines(List<string> survivalChanges)
    {
        var result = new List<string>();
        string currentName = null;
        var currentParts = new List<string>();

        void Flush()
        {
            if (currentName != null)
                result.Add($"{currentName}: {string.Join("; ", currentParts)}");
            currentName = null;
            currentParts = new List<string>();
        }

        foreach (var raw in survivalChanges)
        {
            var line = raw.Trim();
            if (line.Length == 0)
                continue;

            if (line.StartsWith("->"))
            {
                if (currentParts.Count > 0)
                    currentParts.Add(line.TrimStart('-', '>', ' ').Trim().TrimEnd('.'));
                continue;
            }

            if (line.Contains(":"))
            {
                Flush();
                var idx = line.IndexOf(':');
                currentName = line.Substring(0, idx).Trim();
                currentParts.Add(line.Substring(idx + 1).Trim().TrimEnd('.'));
            }
            else
            {
                // Строка без имени — записываем как отдельную запись
                Flush();
                result.Add(line);
            }
        }

        Flush();
        return result;
    }

    private string GetCommandantComment(NightReportData r)
    {
        var hungry = new List<string>();
        var thirsty = new List<string>();
        var injured = new List<string>();
        var dead = new List<string>(r.deaths);
        var departed = new List<string>(r.departures);

        foreach (var line in r.survivalChanges)
        {
            if (line.Contains("без еды"))
            {
                var name = line.Split(':')[0].Trim();
                hungry.Add(name);
            }
            if (line.Contains("без воды"))
            {
                var name = line.Split(':')[0].Trim();
                thirsty.Add(name);
            }
            if (line.Contains("HP,") && line.Contains("ранен"))
            {
                var name = line.Split(':')[0].Trim();
                injured.Add(name);
            }
        }

        if (commentSettings != null)
        {
            if (dead.Count > 0)
                return FormatRandom(commentSettings.deathComments, string.Join(", ", dead), string.Join(", ", dead));

            if (departed.Count > 0)
                return $"После этой ночи {string.Join(", ", departed)} ушёл из бункера. Мораль больше не выдержала.";

            if (hungry.Count >= 2)
                return FormatRandom(commentSettings.hungryComments, hungry[0], string.Join(", ", hungry));

            if (thirsty.Count >= 2)
                return FormatRandom(commentSettings.thirstyComments, thirsty[0], string.Join(", ", thirsty));

            if (injured.Count > 0)
                return FormatRandom(commentSettings.injuredComments, injured[0], string.Join(", ", injured));

            if (hungry.Count == 1 && thirsty.Count == 1)
                return FormatRandom(commentSettings.hungryAndThirstyComments, hungry[0], thirsty[0]);

            if (hungry.Count == 1 || thirsty.Count == 1 || injured.Count == 1)
            {
                var name = hungry.Count > 0 ? hungry[0] : thirsty.Count > 0 ? thirsty[0] : injured[0];
                return FormatRandom(commentSettings.loneComments, name);
            }

            return FormatRandom(commentSettings.calmComments);
        }

        if (dead.Count > 0)
            return $"Вчера ушли {string.Join(", ", dead)}. Остальные выглядят так, будто сами скоро уйдут.";
        if (departed.Count > 0)
            return $"{string.Join(", ", departed)} ушёл из бункера. Иногда человек уходит раньше, чем умирает.";
        if (hungry.Count >= 2)
            return $"Сегодня в бункере взгляды слишком голодные. Лучше не оставлять {hungry[0]} одного с консервами.";
        if (thirsty.Count >= 2)
            return $"Вчерашняя ночь была сухой. {thirsty[0]} уже смотрит на канистру с тоской в глазах.";
        if (injured.Count > 0)
            return $"{injured[0]} хромает и хмурится. Будем надеяться, что до утра доживёт.";
        if (hungry.Count == 1 && thirsty.Count == 1)
            return $"{hungry[0]} голоден, а {thirsty[0]} хочет пить. Двоим было бы легче, но у нас что есть, что есть.";
        if (hungry.Count == 1 || thirsty.Count == 1 || injured.Count == 1)
        {
            var name = hungry.Count > 0 ? hungry[0] : thirsty.Count > 0 ? thirsty[0] : injured[0];
            return $"{name} выглядит так, будто сегодня ночью видел что-то странное в вентиляции.";
        }

        return "Все на месте. Надеюсь, завтра будет не хуже.";
    }

    private string FormatRandom(List<string> templates, params string[] args)
    {
        if (templates == null || templates.Count == 0)
            return "Все на месте. Надеюсь, завтра будет не хуже.";

        var template = templates[UnityEngine.Random.Range(0, templates.Count)];
        var name = args.Length > 0 ? args[0] : "";
        var names = args.Length > 1 ? args[1] : name;

        return template
            .Replace("{name}", name)
            .Replace("{names}", names)
            .Replace("{name1}", name)
            .Replace("{name2}", args.Length > 1 ? args[1] : "");
    }
}
