using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("BGM")]
    [SerializeField]
    private List<SoundInfo> bgmList;

    [Header("Effect SFX")]
    [SerializeField]
    private List<SoundInfo> effectSFX;

    [Header("UI SFX")]
    [SerializeField]
    private List<SoundInfo> uiSFX;

    private float _backgroundVolume;
    private float _sfxVolume;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _backgroundVolume = 0.8f;
        _sfxVolume = 0.8f;
    }

    public void SetBGVolume(float _volume)
    {
        if (_backgroundVolume < 0.0f)
        {
            _backgroundVolume = 0.0f;
        }
        if (_backgroundVolume > 1.0f)
        {
            _backgroundVolume = 1.0f;
        }

        _backgroundVolume = _volume;
    }

    public void SetSfxVolume(float _volume)
    {
        if (_sfxVolume < 0.0f)
        {
            _sfxVolume = 0.0f;
        }
        if (_sfxVolume > 1.0f)
        {
            _sfxVolume = 1.0f;
        }

        _sfxVolume = _volume;
    }
}
