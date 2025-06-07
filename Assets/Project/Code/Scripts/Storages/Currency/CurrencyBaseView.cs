using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace Storages.Currency
{
    public abstract class CurrencyBaseView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI[] amountTexts;

        protected abstract CurrencyBaseData CurrencyBaseData { get; set; }

        private float _amount;
        private float _smoothAmount;
        private float _smoothAmountVel;

        private const float SmoothTime = 0.35f;

        private void Start()
        {
            UpdateData();

            CurrencyBaseData.OnTake += UpdateData;
            CurrencyBaseData.OnSpend += UpdateData;

            _smoothAmount = _amount;

            Update();
        }

        private void Update()
        {
            _smoothAmount = Mathf.SmoothDamp(_smoothAmount, _amount, 
                ref _smoothAmountVel, SmoothTime);
            
            foreach (TextMeshProUGUI amountText in amountTexts)
            {
                amountText.text = Mathf.RoundToInt(_smoothAmount).ToString("0000");
            }
        }

        private void UpdateData(int amount = 0)
        {
            _amount = CurrencyBaseData.Amount;
        }
    }
}