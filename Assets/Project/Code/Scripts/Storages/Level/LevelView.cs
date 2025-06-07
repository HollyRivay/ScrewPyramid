using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using Zenject;

namespace Storages.Level
{
    public sealed class LevelView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI levelNumberText;
        
        private LevelData _levelData;

        [Inject]
        private void Construct(LevelData levelData)
        {
            _levelData = levelData;
        }

        private void Start()
        {
            UpdateView();
            
            _levelData.OnLevelIndexChanged += UpdateView;
        }

        private void UpdateView()
        {
            levelNumberText.text = $"{_levelData.CurrentLevelIndex + 1}";
        }
    }
}