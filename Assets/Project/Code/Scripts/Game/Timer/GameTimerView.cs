using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Timer
{
    public sealed class GameTimerView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI timeAmountText;
        
        private GameTimerData _gameTimerData;

        [Inject]
        private void Construct(GameTimerData gameTimerData)
        {
            _gameTimerData = gameTimerData;
        }

        private void Update()
        {
            TimeSpan totalTime = TimeSpan.FromSeconds(_gameTimerData.Timer);
            timeAmountText.text = $"{(int)totalTime.TotalMinutes}:{totalTime.Seconds:00}";
        }
    }
}