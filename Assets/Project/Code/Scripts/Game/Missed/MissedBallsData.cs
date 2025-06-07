using System;
using JetBrains.Annotations;

namespace Game.Missed
{
    [UsedImplicitly]
    public sealed class MissedBallsData
    {
        public event Action OnChanged;

        public int Amount
        {
            get => _amount;
            set
            {
                _amount = value;
                OnChanged?.Invoke();
            }
        }

        private int _amount;
    }
}