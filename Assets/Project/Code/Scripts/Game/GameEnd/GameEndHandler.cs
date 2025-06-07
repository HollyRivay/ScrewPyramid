using Audio;
using Extensions;
using Game.Missed;
using Game.Timer;
using Sirenix.OdinInspector;
using Storages.Level;
using Storages.Statistics;
using UnityEngine;
using Zenject;

namespace Game.GameEnd
{
    public sealed class GameEndHandler : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Transform loseScreen;
        [SerializeField] private Transform winScreen;
        
        [Title("Settings")]
        [SerializeField] private AnimationCurve ballsAmountForWinByLevelIndexCurve;
        
        private MissedBallsData _missedBallsData;
        private RightBallsData _rightBallsData;
        private LevelData _levelData;
        private StatsData _statsData;
        private GameTimerData _gameTimerData;
        private AudioSoundsHolder _audioSoundsHolder;

        private const int AmountForLose = 6;

        private bool GameIsEnded => _isWin || _isLose;
        
        private bool _isWin;
        private bool _isLose;

        [Inject]
        private void Construct(MissedBallsData missedBallsData, 
            RightBallsData rightBallsData, LevelData levelData, 
            StatsData statsData, GameTimerData gameTimerData, AudioSoundsHolder audioSoundsHolder)
        {
            _missedBallsData = missedBallsData;
            _rightBallsData = rightBallsData;
            _levelData = levelData;
            _statsData = statsData;
            _gameTimerData = gameTimerData;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private void Start()
        {
            _missedBallsData.OnChanged += () =>
            {
                if (GameIsEnded)
                    return;
                
                if (_missedBallsData.Amount >= AmountForLose)
                {
                    _isLose = true;
                    Time.timeScale = 0;

                    loseScreen.DoShowScreen();
                    
                    SaveStats();
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.LoseSound);
                }
            };
            _rightBallsData.OnChanged += () =>
            {
                if (GameIsEnded)
                    return;

                if (_rightBallsData.Amount >= ballsAmountForWinByLevelIndexCurve.Evaluate(_levelData.CurrentLevelIndex))
                {
                    _isWin = true;
                    Time.timeScale = 0;

                    winScreen.DoShowScreen();
                    _levelData.SetCurrentLevelIndex(_levelData.CurrentLevelIndex + 1);
                    
                    SaveStats();
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.WinSound);
                }
            };
        }

        private void SaveStats()
        {
            _statsData.SetUnscrewedScrewsAmount(_statsData.Data[StatsData.UnscrewedScrews] + _missedBallsData.Amount * 2);
            _statsData.SetTightenedScrewsAmount(_statsData.Data[StatsData.TightenedScrews] + _rightBallsData.Amount * 2);
            
            float accuracy = Mathf.Clamp01((float)_rightBallsData.Amount / _missedBallsData.Amount);
            _statsData.SetAccuracyFishingAmount(Mathf.RoundToInt(accuracy * 100));
            
            _statsData.SetTotalPlayingTimeAmount(_statsData.Data[StatsData.TotalPlayingTime] + 
                                                 Mathf.RoundToInt(_gameTimerData.Timer));
            _statsData.SetTotalBallsCaughtAmount(_statsData.Data[StatsData.TotalBallsCaught] + _rightBallsData.Amount);
            _statsData.SetWrongCatchesAmount(_statsData.Data[StatsData.WrongCatches] + _missedBallsData.Amount);
        }
    }
}