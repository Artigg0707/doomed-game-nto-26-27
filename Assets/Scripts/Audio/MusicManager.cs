using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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


        private AudioSource sourceA;
        private AudioSource sourceB;
        private bool activeA = true;

        private MusicTrack currentTrack;
        private float currentVolume;
        private bool isFading;


        private MusicCategory requestedCategory = MusicCategory.Ambient;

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

        public void PlayCategory(MusicCategory category)
        {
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
        }

        public void SetMuted(bool muted)
        {
            if (sourceA != null) sourceA.mute = muted;
            if (sourceB != null) sourceB.mute = muted;
        }


        private MusicTrack FindTrack(MusicCategory category)
        {
            foreach (var t in musicTracks)
            {
                if (t != null && t.category == category && t.clip != null)
                    return t;
            }
            return null;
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
            PlayCategory(MusicCategory.Defeat);
        }

        public void OnMenuOpened()
        {
            PlayCategory(MusicCategory.Menu);
        }
    }
}
