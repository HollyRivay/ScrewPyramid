using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Storages.Currency
{
    public abstract class CurrencyBaseAdapter : MonoBehaviour
    {
        [field: Title("Broadcasting On")]
        [field: SerializeField] public UnityEvent OnFailureSpend { get; private set; }
        [field: SerializeField] public UnityEvent OnSuccessSpend { get; private set; }

        protected abstract CurrencyBaseData CurrencyBaseData { get; set; }

        public void Take(int amount)
        {
            CurrencyBaseData.Take(amount);
        }

        public void Take(TextMeshProUGUI amountText)
        {
            Take(int.Parse(amountText.text));
        }

        public void TrySpend(int amount)
        {
            if (CurrencyBaseData.TrySpend(amount))
            {
                OnSuccessSpend.Invoke();
            }
            else
            {
                OnFailureSpend.Invoke();
            }
        }

        public void TrySpend(TextMeshProUGUI amountText)
        {
            TrySpend(int.Parse(amountText.text));
        }
    }
}