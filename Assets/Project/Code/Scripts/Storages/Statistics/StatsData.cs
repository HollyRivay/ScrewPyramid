using System;
using System.Collections.Generic;
using Extensions;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

namespace Storages.Statistics
{
    [UsedImplicitly]
    public sealed class StatsData
    {
        public event Action OnStatsChanged;
        
        public const string UnscrewedScrews = "UnscrewedScrews";
        public const string TightenedScrews = "TightenedScrews";
        public const string AccuracyFishing = "AccuracyFishing";
        public const string TotalPlayingTime = "TotalPlayingTime";
        public const string TotalBallsCaught = "TotalBallsCaught";
        public const string WrongCatches = "WrongCatches";

        public IReadOnlyDictionary<string, int> Data => _data;
        
        private readonly Dictionary<string, int> _data = new()
        {
            { UnscrewedScrews, 0 },
            { TightenedScrews, 0 },
            { AccuracyFishing, 0 },
            { TotalPlayingTime, 0 },
            { TotalBallsCaught, 0 },
            { WrongCatches, 0 },
        };

        private const string StatsDataPrefsKey = "Stats";

        public StatsData()
        {
            _data = PlayerPrefsExtensions.GetDeserializedSavedValue(StatsDataPrefsKey, _data);
        }

        public void SetUnscrewedScrewsAmount(int amount)
        {
            _data[UnscrewedScrews] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetTightenedScrewsAmount(int amount)
        {
            _data[TightenedScrews] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetAccuracyFishingAmount(int amount)
        {
            _data[AccuracyFishing] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetTotalPlayingTimeAmount(int amount)
        {
            _data[TotalPlayingTime] = amount;
            InvokeChangedEventAndSaveStats();
        }
        
        public void SetTotalBallsCaughtAmount(int amount)
        {
            _data[TotalBallsCaught] = amount;
            InvokeChangedEventAndSaveStats();
        }
        
        public void SetWrongCatchesAmount(int amount)
        {
            _data[WrongCatches] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void ResetData()
        {
            _data[UnscrewedScrews] = 0;
            _data[TightenedScrews] = 0;
            _data[AccuracyFishing] = 0;
            _data[TotalPlayingTime] = 0;
            _data[TotalBallsCaught] = 0;
            _data[WrongCatches] = 0;

            InvokeChangedEventAndSaveStats();
        }

        private void InvokeChangedEventAndSaveStats()
        {
            OnStatsChanged?.Invoke();
            SaveStats();
        }

        private void SaveStats()
        {
            PlayerPrefs.SetString(StatsDataPrefsKey, JsonConvert.SerializeObject(_data));
        }
    }
}