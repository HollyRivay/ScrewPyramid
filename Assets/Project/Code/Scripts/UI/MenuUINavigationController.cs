using Extensions;
using Sirenix.OdinInspector;
using Storages.Level;
using Storages.Statistics;
using UnityEngine;
using UnityEngine.UI;
using Utils;
using Zenject;

namespace UI
{
    public sealed class MenuUINavigationController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button openSettingsScreenButton;
        [SerializeField] private Transform settingsScreen;
        [SerializeField] private Button closeSettingsScreenButton;
        [Space]
        [SerializeField] private Button openStatsScreenButton;
        [SerializeField] private Transform statsScreen;
        [SerializeField] private Button closeStatsScreenButton;
        [Space]
        [SerializeField] private Button settingsResetProgressButton;
        [SerializeField] private Button statsResetProgressButton;
        [Space]
        [SerializeField] private Button playButton;
        [Space]
        [SerializeField] private Button openPrivacyPolicyButton;
        [SerializeField] private Transform privacyPolicy;
        [SerializeField] private Button closePrivacyPolicyButton;
        [Space]
        [SerializeField] private Button openTermsOfUseButton;
        [SerializeField] private Transform termsOfUse;
        [SerializeField] private Button closeTermsOfUseButton;

        private SceneLoader _sceneLoader;
        private LevelData _levelData;
        private StatsData _statsData;

        [Inject]
        private void Construct(SceneLoader sceneLoader, LevelData levelData, StatsData statsData)
        {
            _sceneLoader = sceneLoader;
            _levelData = levelData;
            _statsData = statsData;
        }

        private void Start()
        {
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openSettingsScreenButton, 
                settingsScreen, closeSettingsScreenButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openStatsScreenButton, 
                statsScreen, closeStatsScreenButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openPrivacyPolicyButton, 
                privacyPolicy, closePrivacyPolicyButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openTermsOfUseButton, 
                termsOfUse, closeTermsOfUseButton);
            
            settingsResetProgressButton.onClick.AddListener(() =>
            {
                _levelData.SetCurrentLevelIndex(0);
                _levelData.SetSelectedLevelIndex(0);
                
                _statsData.ResetData();
            });
            
            statsResetProgressButton.onClick.AddListener(() =>
            {
                _statsData.ResetData();
            });
            
            playButton.onClick.AddListener(() =>
            {
                _sceneLoader.LoadScene("Game");
            });
        }
    }
}