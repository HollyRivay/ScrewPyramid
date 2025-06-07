using System;
using UnityEngine;

namespace Storages.Currency
{
    public abstract class CurrencyBaseData
    {
        public event Action<int> OnTake;
        public event Action<int> OnSpend;
        
        public int Amount { get; protected set; }

        protected abstract string PrefsKey { get; }

        protected CurrencyBaseData()
        {
            OnBeforeInitialized();
            
            if (PlayerPrefs.HasKey(PrefsKey))
                Amount = PlayerPrefs.GetInt(PrefsKey);
            else
                Save();
        }

        public void Take(int amount)
        {
            Amount += amount;
            OnTake?.Invoke(amount);

            Save();
        }

        public bool TrySpend(int amount)
        {
            if (Amount < amount)
                return false;
            
            Amount -= amount;
            OnSpend?.Invoke(amount);
            
            Save();
            return true;
        }

        protected virtual void OnBeforeInitialized()
        {
            
        }

        private void Save()
        {
            PlayerPrefs.SetInt(PrefsKey, Amount);
        }
    }
}