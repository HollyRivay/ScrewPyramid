using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Storages.Statistics
{
    public sealed class StatsView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI unscrewedScrewsAmountText;
        [SerializeField] private TextMeshProUGUI tightenedScrewsAmountText;
        [SerializeField] private TextMeshProUGUI accuracyFishingAmountText;
        [SerializeField] private TextMeshProUGUI totalPlayingTimeAmountText;
        [SerializeField] private TextMeshProUGUI totalBallsCaughtAmountText;
        [SerializeField] private TextMeshProUGUI wrongCatchesAmountText;
        [Space]
        [SerializeField] private Button resetDataButton;
        
        private StatsData _statsData;

        [Inject]
        private void Construct(StatsData statsData)
        {
            _statsData = statsData;
        }
        
        private void Start()
        {
            _statsData.OnStatsChanged += UpdateView;
            
            UpdateView();
            
            resetDataButton.onClick.AddListener(() =>
            {
                _statsData.ResetData();
                UpdateView();
            });
        }

        private void UpdateView()
        {
            unscrewedScrewsAmountText.text = _statsData.Data[StatsData.UnscrewedScrews].ToString();
            tightenedScrewsAmountText.text = _statsData.Data[StatsData.TightenedScrews].ToString();
            accuracyFishingAmountText.text = $"{_statsData.Data[StatsData.AccuracyFishing]}%";
            
            TimeSpan totalTime = TimeSpan.FromSeconds(_statsData.Data[StatsData.TotalPlayingTime]);
            totalPlayingTimeAmountText.text = $"{(int)totalTime.TotalHours}h{totalTime.Minutes:00}m";
            
            totalBallsCaughtAmountText.text = _statsData.Data[StatsData.TotalBallsCaught].ToString();
            wrongCatchesAmountText.text = _statsData.Data[StatsData.WrongCatches].ToString();
        }
    }
}