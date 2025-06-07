using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utils
{
    [RequireComponent(typeof(Button))]
    public sealed class ButtonScaleAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Title("References")]
        [SerializeField] private Button button;

        private Vector3 _initialScale;
        private Vector3 _scaleVelocity;

        private float _multiplier = 1;

        private const float SmoothTime = 0.05f;
        private const float DownMultiplier = 1.08f;

        private void OnValidate()
        {
            if (!button)
                TryGetComponent(out button);
        }

        private void Start()
        {
            _initialScale = transform.localScale;
            button.transition = Selectable.Transition.None;
        }
        
        private void Update()
        {
            Vector3 scale = _initialScale * _multiplier;
            
            transform.localScale = Vector3.SmoothDamp(transform.localScale, scale, 
                ref _scaleVelocity, SmoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
        }

        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            _multiplier = DownMultiplier;
        }

        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            _multiplier = 1;
        }
    }
}