using System;
using UnityEngine;

[Serializable]
public class SoundInfo
{
    public string soundName;
    public AudioClip clip;

    [Range(0f, 1f)]
    public float volume = 1f;
}
