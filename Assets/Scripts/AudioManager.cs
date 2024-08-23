using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public Sound[] musicSounds, sfxSounds_1,sfxSounds_2;
    public AudioSource musicSource,musicSource_1, sfxSource_1,sfxSource_2;

    public void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void PlayMusic(string name)
    {
        Sound s = Array.Find(musicSounds, x => x.name == name);
        if (s != null)
        {
            musicSource.clip = s.clip;
            musicSource.Play();
        }
    }
    public void PlaySfx_1(string name)
    {
        Sound s=Array.Find(sfxSounds_1, x => x.name == name);
        if (s != null)
        {
            sfxSource_1.clip=s.clip;
            sfxSource_1.Play();
        }
    }
    public void PlaySfx_2(string name)
    {
        Sound s=Array.Find(sfxSounds_2, x => x.name == name);
        if (s != null)
        {
            sfxSource_2.clip=s.clip;
            sfxSource_2.Play();
        }
    }
    //public void ToggleMusic()
    //{
    //    musicSource.mute=!musicSource.mute;
    //}
    //public void ToggleSfx()
    //{
    //    sfxSource.mute=!sfxSource.mute;
    //}
    //public void MusicVolume(float volume)
    //{
    //    musicSource.volume=volume;
    //}
    //public void SfxVolume(float volume)
    //{
    //    sfxSource.volume=volume;
    //}
}
