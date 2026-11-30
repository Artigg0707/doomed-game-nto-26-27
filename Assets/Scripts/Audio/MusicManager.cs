using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DoomedGame.Audio
{

    public class MusicManager : MonoBehaviour
    {
        public static MusicManager Instance { get; private set; }

        [Header("Плейлист")]
        [Tooltip("Все треки, которые может играть менеджер. "
                 + "Добавляйте новые ассеты Music Track — код не меняется.")]
        [SerializeField] private List<MusicTrack> musicTracks = new List<MusicTrack>();

        [Header("Настройки")]
        [Tooltip("Начинать воспроизведение при старте")]
        [SerializeField] private bool playOnAwake = true;
        [Tooltip("Категория по умолчанию, если не задано другое")]
        [SerializeField] private MusicCategory defaultCategory = MusicCategory.Ambient;
        [Range(0f, 1f)]
        [Tooltip("Общая громкость всей музыки (0 — тихо, 1 — максимум)")]
        public float masterVolume = 0.7f;

        [Header("Гул бункера")]
        [Tooltip("Звук гула бункера (ループ на игровой сцене)")]
        [SerializeField] private AudioClip bunkerHumClip;
        [Range(0f, 1f)]
        [Tooltip("Громкость гула бункера")]
        [SerializeField] private float bunkerHumVolume = 0.5f;


        private AudioSource sourceA;
        private AudioSource sourceB;
        private AudioSource bunkerHumSource;
        private bool activeA = true;

        private MusicTrack currentTrack;
        private float currentVolume;
        private bool isFading;

        private MusicCategory requestedCategory = MusicCategory.Ambient;
        private bool isGameplay = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            EnsureSources();

        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SubscribeToGameEvents();
            if (isGameplay)
            {
                PlayBunkerHum();
                PlayCategory(MusicCategory.Ambient);
            }
        }

        private void Start()
        {
            SubscribeToGameEvents();

            if (playOnAwake)
            {
                PlayCategory(requestedCategory);
            }
        }

        private void EnsureSources()
        {
            if (sourceA == null)
                sourceA = gameObject.AddComponent<AudioSource>();
            if (sourceB == null)
                sourceB = gameObject.AddComponent<AudioSource>();

            sourceA.playOnAwake = false;
            sourceB.playOnAwake = false;
            sourceA.loop = false;
            sourceB.loop = false;

            if (bunkerHumSource == null)
                bunkerHumSource = gameObject.AddComponent<AudioSource>();
            bunkerHumSource.playOnAwake = false;
            bunkerHumSource.loop = true;
        }

        private void SubscribeToGameEvents()
        {

            if (DayCycleManager.Instance != null)
            {
                DayCycleManager.Instance.OnDayChanged   += _ => OnDayStarted();
                DayCycleManager.Instance.OnNightComplete += _ => OnNightStarted();
                DayCycleManager.Instance.OnDefeat       += OnDefeat;
                DayCycleManager.Instance.OnVictory      += OnVictory;
            }

        }

        /// <summary> Вызывается при переходе в игровую сцену — запускает гул бункера и музыку. </summary>
        public void OnGameplayStart()
        {
            isGameplay = true;
            PlayBunkerHum();
            PlayCategory(MusicCategory.Ambient);
        }

        /// <summary> Вызывается при возврате в главное меню — останавливает музыку и гул. </summary>
        public void OnReturnToMenu()
        {
            isGameplay = false;
            StopBunkerHum();
            Stop();
        }

        public void PlayBunkerHum()
        {
            if (bunkerHumClip == null)
            {
                Debug.LogWarning("[MusicManager] Bunker Hum Clip не назначен в инспекторе MusicManager");
                return;
            }
            bunkerHumSource.clip = bunkerHumClip;
            bunkerHumSource.volume = bunkerHumVolume * masterVolume;
            bunkerHumSource.Play();
        }

        public void StopBunkerHum()
        {
            bunkerHumSource.Stop();
            bunkerHumSource.clip = null;
        }

        public void PlayCategory(MusicCategory category)
        {
            // На игровой сцене играем любую музыку, в меню — только Menu
            if (!isGameplay && category != MusicCategory.Menu)
                return;

            requestedCategory = category;
            var track = FindTrack(category);
            if (track != null)
                PlayTrack(track);
            else
                Debug.LogWarning($"[MusicManager] Нет трека категории {category}");
        }

        public void PlayTrack(MusicTrack track)
        {
            if (track == null || track.clip == null)
            {
                Debug.LogWarning("[MusicManager] Попытка играть пустой трек");
                return;
            }

            currentTrack = track;
            currentVolume = track.volume;

            if (IsSameTrackPlaying(track) && track.persistent)
                return;

            CrossfadeTo(track);
        }

        public void Stop(float fadeSeconds = 1f)
        {
            if (!isFading)
                StartCoroutine(FadeOutCoroutine(fadeSeconds));
        }

        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            ApplyMasterVolume();
            if (bunkerHumSource != null && bunkerHumSource.isPlaying)
                bunkerHumSource.volume = bunkerHumVolume * masterVolume;
        }

        public void SetMuted(bool muted)
        {
            if (sourceA != null) sourceA.mute = muted;
            if (sourceB != null) sourceB.mute = muted;
            if (bunkerHumSource != null) bunkerHumSource.mute = muted;
        }


        private MusicTrack FindTrack(MusicCategory category)
        {
            var candidates = new List<MusicTrack>();
            foreach (var t in musicTracks)
            {
                if (t != null && t.category == category && t.clip != null)
                    candidates.Add(t);
            }
            if (candidates.Count == 0) return null;
            // Случайный трек из категории — чтобы музыка не repeats по кругу одинаково
            return candidates[UnityEngine.Random.Range(0, candidates.Count)];
        }

        private bool IsSameTrackPlaying(MusicTrack track)
        {
            AudioSource src = activeA ? sourceA : sourceB;
            return src != null && src.clip == track.clip && src.isPlaying;
        }

        private void CrossfadeTo(MusicTrack newTrack)
        {
            AudioSource from = activeA ? sourceA : sourceB;
            AudioSource to = activeA ? sourceB : sourceA;

            float fade = Mathf.Max(0f, newTrack.fadeDuration);


            to.clip = newTrack.clip;
            to.loop = newTrack.loop;
            to.volume = 0f;
            to.Play();


            if (from.isPlaying && from.clip != null)
            {
                StartCoroutine(CrossfadeCoroutine(from, to, fade));
            }
            else
            {

                StartCoroutine(FadeInCoroutine(to, fade));
            }

            activeA = !activeA;
        }

        private IEnumerator CrossfadeCoroutine(AudioSource from, AudioSource to, float duration)
        {
            isFading = true;
            float elapsed = 0f;
            float fromStart = from.volume;
            float toTarget = currentVolume * masterVolume;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;

                from.volume = Mathf.Lerp(fromStart, 0f, t) * masterVolume;
                to.volume = Mathf.Lerp(0f, toTarget, t);

                yield return null;
            }

            from.Stop();
            from.volume = 0f;
            to.volume = toTarget;
            isFading = false;
        }

        private IEnumerator FadeInCoroutine(AudioSource to, float duration)
        {
            isFading = true;
            float elapsed = 0f;
            float target = currentVolume * masterVolume;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                to.volume = Mathf.Lerp(0f, target, t);
                yield return null;
            }

            to.volume = target;
            isFading = false;
        }

        private IEnumerator FadeOutCoroutine(float duration)
        {
            isFading = true;
            AudioSource src = activeA ? sourceA : sourceB;
            float start = src.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                src.volume = Mathf.Lerp(start, 0f, t);
                yield return null;
            }

            src.Stop();
            src.volume = 0f;
            currentTrack = null;
            isFading = false;
        }

        private void ApplyMasterVolume()
        {
            if (currentTrack == null) return;

            float baseVol = currentTrack.volume * masterVolume;
            AudioSource active = activeA ? sourceA : sourceB;
            if (active != null && active.isPlaying)
                active.volume = baseVol;

            AudioSource inactive = activeA ? sourceB : sourceA;
            if (inactive != null && inactive.isPlaying)
                inactive.volume = baseVol;
        }

        public void OnDayStarted()
        {
            PlayCategory(MusicCategory.Ambient);
        }

        public void OnNightStarted()
        {
            PlayCategory(MusicCategory.Night);
        }

        public void OnVictory()
        {
            PlayCategory(MusicCategory.Victory);
        }

        public void OnDefeat()
        {
            // При поражении выключаем музыку полностью, но гул бункера остаётся
            Stop();
        }

        public void OnMenuOpened()
        {
            PlayCategory(MusicCategory.Menu);
        }
    }
}

