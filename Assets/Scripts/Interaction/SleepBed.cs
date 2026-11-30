using UnityEngine;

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
            });

            return;
        }

        PerformSleep();
    }

    private void PerformSleep()
    {
        Debug.Log("Игрок засыпает...");
    }
}
