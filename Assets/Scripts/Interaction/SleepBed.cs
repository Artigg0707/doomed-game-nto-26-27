using UnityEngine;

/// <summary>
/// Кровать / зона сна. Проверяет условия перед засыпанием.
/// Если генератор сломан или есть записка под дверью — показывает окно предупреждения.
/// </summary>
public class SleepBed : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private GameConditions conditions;

    public void TrySleep()
    {
        if (conditions == null)
        {
            Debug.LogWarning("[SleepBed] GameConditions не назначен в инспекторе!");
            PerformSleep();
            return;
        }

        bool generatorBroken = conditions.generatorIsBroken;
        bool hasNote = conditions.hasNoteUnderDoor;

        // Если хотя бы одно условие есть — показываем предупреждение и не засыпаем сразу
        if (generatorBroken || hasNote)
        {
            string message;
            if (generatorBroken && hasNote)
                message = "Генератор сломан, и под дверью записка. Вы не можете спокойно заснуть.";
            else if (generatorBroken)
                message = "Генератор сломан. Вы не можете спокойно заснуть.";
            else
                message = "Под дверью записка. Вы не можете спокойно заснуть.";

            WarningPanel.Instance.Show(message, () =>
            {
                // Этот блок выполнится после нажатия кнопки «ОК».
                // Раскомментируйте PerformSleep(), если после предупреждения всё же можно лечь спать:
                // PerformSleep();
            });

            return;
        }

        PerformSleep();
    }

    private void PerformSleep()
    {
        // Здесь ваша логика засыпания: экран загрузки, переход времени, сохранение и т.д.
        Debug.Log("Игрок засыпает...");
    }
}
