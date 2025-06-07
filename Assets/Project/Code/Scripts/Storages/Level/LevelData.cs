using System;
using Extensions;
using JetBrains.Annotations;
using UnityEngine;

namespace Storages.Level
{
    [UsedImplicitly]
    public sealed class LevelData
    {
        public event Action OnLevelIndexChanged;

        public int CurrentLevelIndex { get; private set; }
        public int SelectedLevelIndex { get; private set; }

        private const int MaxLevels = 50;
        
        private const string CurrentLevelIndexPrefsKey = "CurrentLevelIndex";
        private const string SelectedLevelIndexPrefsKey = "SelectedLevelIndex";

        public LevelData()
        {
            CurrentLevelIndex = PlayerPrefsExtensions.GetSavedValue(CurrentLevelIndexPrefsKey, CurrentLevelIndex);
            SelectedLevelIndex = PlayerPrefsExtensions.GetSavedValue(SelectedLevelIndexPrefsKey, SelectedLevelIndex);
        }

        public void SetCurrentLevelIndex(int levelIndex)
        {
            CurrentLevelIndex = Mathf.Clamp(levelIndex, 0, MaxLevels - 1);
            OnLevelIndexChanged?.Invoke();
            
            PlayerPrefs.SetInt(CurrentLevelIndexPrefsKey, CurrentLevelIndex);
        }
        
        public void SetSelectedLevelIndex(int levelIndex)
        {
            SelectedLevelIndex = Mathf.Clamp(levelIndex, 0, MaxLevels - 1);
            OnLevelIndexChanged?.Invoke();
            
            PlayerPrefs.SetInt(SelectedLevelIndexPrefsKey, SelectedLevelIndex);
        }
    }
}