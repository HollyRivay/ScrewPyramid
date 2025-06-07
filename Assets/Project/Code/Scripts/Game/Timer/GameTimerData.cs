using JetBrains.Annotations;
using UnityEngine;
using Zenject;

namespace Game.Timer
{
    [UsedImplicitly]
    public sealed class GameTimerData : ITickable
    {
        public float Timer { get; private set; }
        
        void ITickable.Tick()
        {
            Timer += Time.deltaTime;
        }
    }
}