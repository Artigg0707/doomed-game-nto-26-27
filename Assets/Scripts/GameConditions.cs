using UnityEngine;

public class GameConditions : MonoBehaviour
{
    public static GameConditions Instance { get; private set; }

    [Header("Условия сна")]
    [Tooltip("Сломан ли генератор")]
    public bool generatorIsBroken = false;

    [Tooltip("Есть ли записка под дверью")]
    public bool hasNoteUnderDoor = false;

    void Awake()
    {
        Instance = this;
    }
}
