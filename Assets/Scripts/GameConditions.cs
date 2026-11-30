using UnityEngine;

public class GameConditions : MonoBehaviour
{
    public static GameConditions Instance { get; private set; }

    [Header("Условия сна")]
    public bool generatorIsBroken = false;
    public bool hasNoteUnderDoor = false;
    public bool sleepWarningShownToday = false;

    void Awake()
    {
        Instance = this;
    }
}
