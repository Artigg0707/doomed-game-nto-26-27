using UnityEngine;

/// <summary>
/// Вешается на кнопку NewDay. Перед засыпанием проверяет условия:
/// если генератор сломан или есть записка под дверью — показывает окно предупреждения.
/// После нажатия ОК запускает существующий BedSleepTrigger.OnSleepButtonClicked().
/// </summary>
public class NewDaySleepGate : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Объект Bed, на котором висит BedSleepTrigger")]
    [SerializeField] private BedSleepTrigger sleepTrigger;

    [Tooltip("Объект GameConditions со сцены")]
    [SerializeField] private GameConditions conditions;

    [Tooltip("Объект WarningPanel со сцены")]
    [SerializeField] private WarningPanel warningPanel;

    /// <summary>
    /// Вызывается из события OnClick кнопки NewDay вместо прямого вызова сна.
    /// </summary>
    public void OnNewDayClicked()
    {
        if (sleepTrigger == null)
        {
            Debug.LogWarning("[NewDaySleepGate] BedSleepTrigger не назначен в инспекторе!");
            return;
        }

        if (conditions == null)
        {
            Debug.LogWarning("[NewDaySleepGate] GameConditions не назначен в инспекторе!");
            sleepTrigger.OnSleepButtonClicked();
            return;
        }

        bool generatorBroken = conditions.generatorIsBroken;
        bool hasNote = conditions.hasNoteUnderDoor;

        if (generatorBroken || hasNote)
        {
            string message;
            if (generatorBroken && hasNote)
                message = "Генератор сломан, и под дверью записка.\nВы не можете спокойно заснуть.";
            else if (generatorBroken)
                message = "Генератор сломан.\nВы не можете спокойно заснуть.";
            else
                message = "Под дверью записка.\nВы не можете спокойно заснуть.";

            warningPanel.Show(message, () =>
            {
                // После нажатия кнопки «ОК» — разрешаем спать
                sleepTrigger.OnSleepButtonClicked();
            });
        }
        else
        {
            sleepTrigger.OnSleepButtonClicked();
        }
    }
}
