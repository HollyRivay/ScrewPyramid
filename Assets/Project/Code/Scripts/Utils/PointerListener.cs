using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Utils
{
    public sealed class PointerListener : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public event Action OnPointerStartClick;
        public event Action OnPointerStopClick;
        
        public void OnPointerDown(PointerEventData eventData)
        {
            OnPointerStartClick?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            OnPointerStopClick?.Invoke();
        }
    }
}