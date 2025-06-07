using System;
using Extensions;
using JetBrains.Annotations;
using UnityEngine;

namespace Audio
{
    [UsedImplicitly]
    public sealed class AudioData
    {
        public event Action OnSoundStateChanged;
        public event Action OnMusicStateChanged;
        
        public bool SoundIsActive { get; private set; } = true;
        public bool MusicIsActive { get; private set; } = true;

        private const string SoundIsActivePrefsKey = "SoundIsActive";
        private const string MusicIsActivePrefsKey = "MusicIsActive";
        
        public AudioData()
        {
            SoundIsActive = PlayerPrefsExtensions.GetSavedValue(SoundIsActivePrefsKey, SoundIsActive);
            MusicIsActive = PlayerPrefsExtensions.GetSavedValue(MusicIsActivePrefsKey, MusicIsActive);
        }

        public void SoundSetActive(bool state)
        {
            SoundIsActive = state;
            OnSoundStateChanged?.Invoke();
            
            PlayerPrefs.SetInt(SoundIsActivePrefsKey, state ? 1 : 0);
        }

        public void MusicSetActive(bool state)
        {
            MusicIsActive = state;
            OnMusicStateChanged?.Invoke();
            
            PlayerPrefs.SetInt(MusicIsActivePrefsKey, state ? 1 : 0);
        }
    }
}