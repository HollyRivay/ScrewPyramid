using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.Missed
{
    public sealed class MissedBallsView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI missedBallsAmountText;
        
        private MissedBallsData _missedBallsData;

        [Inject]
        private void Construct(MissedBallsData missedBallsData)
        {
            _missedBallsData = missedBallsData;
        }

        private void Start()
        {
            _missedBallsData.OnChanged += () =>
            {
                missedBallsAmountText.text = _missedBallsData.Amount.ToString();
            };
        }
    }
}