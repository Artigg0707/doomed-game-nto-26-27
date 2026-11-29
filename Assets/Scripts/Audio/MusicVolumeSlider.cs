using DoomedGame.Audio;
using UnityEngine;
using UnityEngine.UI;

public class MusicVolumeSlider : MonoBehaviour
{
    [SerializeField] private Slider slider;

    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        if (slider != null)
        {
            slider.onValueChanged.AddListener(OnValueChanged);
        }
    }

    private void Start()
    {
        ApplyVolume();
    }

    private void OnValueChanged(float value)
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.SetMasterVolume(value);
        }
    }

    private void ApplyVolume()
    {
        if (slider != null && MusicManager.Instance != null)
        {
            slider.value = MusicManager.Instance.masterVolume;
        }
    }
}