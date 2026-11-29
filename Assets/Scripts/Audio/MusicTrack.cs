using UnityEngine;

namespace DoomedGame.Audio
{
    [CreateAssetMenu(
        menuName = "Doomed Game/Audio/Music Track",
        order = 1)]
    public class MusicTrack : ScriptableObject
    {
        [Tooltip("Аудиофайл трека (.mp3, .wav, .ogg и т.д.)")]
        public AudioClip clip;

        [Tooltip("Название для отладки и отображения в UI")]
        public string trackName = "New Track";

        [Tooltip("Категория, с которой ассоциируется трек (используется MusicManager для автоподбора)")]
        public MusicCategory category = MusicCategory.Ambient;

        [Range(0f, 1f)]
        [Tooltip("Громкость трека (0 — тихо, 1 — максимально)")]
        public float volume = 0.5f;

        [Tooltip("Зацикливать ли трек")]
        public bool loop = true;

        [Range(0f, 10f)]
        [Tooltip("Длительность плавного перехода (кроссфейд) при смене трека, секунд")]
        public float fadeDuration = 1.5f;

        [Tooltip("Играть ли трек как можно дольше (не прерывать другими того же уровня приоритета)")]
        public bool persistent = false;
    }
    
    public enum MusicCategory
    {
        Menu,         
        Ambient,      
        Night,        
        Tense,        
        Victory,       
        Defeat,       
    }
}
