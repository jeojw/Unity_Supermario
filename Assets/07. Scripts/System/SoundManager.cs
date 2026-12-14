using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }


    [Header("BGM")]
    [SerializeField]
    private List<SoundInfo> bgmList;
    private Dictionary<SoundDataType.SFX, SoundInfo> BGMDict = new();

    [Header("Effect SFX")]
    [SerializeField]
    private List<SoundInfo> effectSFX;
    private Dictionary<SoundDataType.SFX, SoundInfo> effectDict = new();

    [Header("UI SFX")]
    [SerializeField]
    private List<SoundInfo> uiSFX;
    private Dictionary<SoundDataType.SFX, SoundInfo> uiDict = new();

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

        foreach (SoundInfo sound in bgmList)
        {
            BGMDict.Add(sound.type, sound);
        }

        foreach (SoundInfo sound in effectSFX)
        {
            effectDict.Add(sound.type, sound);
        }

        foreach (SoundInfo sound in uiSFX)
        {
            uiDict.Add(sound.type, sound);
        }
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

    public void SetBGMVolume(float volume)
    {
        foreach (var (type, clip) in BGMDict)
        {
            clip.volume = volume;
        }
    }
    public void SetSFXVolume(float volume)
    {
        foreach(var (type, clip) in effectDict)
        {
            clip.volume = volume;
        }
    }

    public void SetUIVolume(float volume)
    {
        foreach (var (type, clip) in uiDict)
        {
            clip.volume = volume;
        }
    }

    public void PlayBGM(AudioSource _source, SoundDataType.SFX type)
    {
        _source.clip = BGMDict[type].clip;
        _source.volume = BGMDict[type].volume;
        _source.loop = true;
        _source.Play();
    }

    public void StopBGM(AudioSource _source)
    {
        _source.Stop();
    }

    public void PlayEffectSFX(AudioSource _source, SoundDataType.SFX type)
    {

        _source.volume = effectDict[type].volume;
        _source.PlayOneShot(effectDict[type].clip);
    }
}
