using System;
using System.Globalization;
using UnityEngine;
using Zenject;

namespace Utils
{
    public sealed class RealtimeTimer : ITickable
    {
        public TimeSpan RemainingTime => TimeSpan.FromSeconds(_remainingTime);
        
        public bool IsCompleted { get; private set; }
        
        private readonly string _prefsKey;
        private readonly float _time;

        private float _remainingTime;
        
        public RealtimeTimer(string savePrefsKey, TimeSpan time)
        {
            _prefsKey = savePrefsKey;
            _time = (float)time.TotalSeconds;
            
            Initialize();
        }

        public void Tick()
        {
            if (_remainingTime <= 0)
            {
                IsCompleted = true;
                return;
            }
            
            _remainingTime -= Time.deltaTime;
        }

        public void Restart()
        {
            if (PlayerPrefs.HasKey(_prefsKey))
                PlayerPrefs.DeleteKey(_prefsKey);

            Initialize();
        }

        private void Initialize()
        {
            _remainingTime = _time;

            if (PlayerPrefs.HasKey(_prefsKey))
            {
                DateTime now = DateTime.Parse(DateTime.Now.ToString(CultureInfo.InvariantCulture), 
                    CultureInfo.InvariantCulture);
                DateTime lastEnterGameDate = DateTime.Parse(PlayerPrefs.GetString(_prefsKey), 
                    CultureInfo.InvariantCulture);

                TimeSpan offlineTime = now - lastEnterGameDate;
                _remainingTime -= (float)offlineTime.TotalSeconds;
            }
            else
            {
                PlayerPrefs.SetString(_prefsKey, DateTime.Now.ToString(CultureInfo.InvariantCulture));
            }

            IsCompleted = _remainingTime <= 0;
        }
    }
}