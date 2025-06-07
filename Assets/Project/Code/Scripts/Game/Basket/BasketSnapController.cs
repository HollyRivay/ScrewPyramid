using Audio;
using DG.Tweening;
using Extensions;
using Game.Basket.Animations;
using Game.Dot;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Game.Basket
{
    public sealed class BasketSnapController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Title("References")]
        [SerializeField] private Transform leftBolt;
        [SerializeField] private Transform rightBolt;
        [Space]
        [SerializeField] private BasketSnapAnimationController snapAnimationController;
        
        [Title("Settings")]
        [SerializeField] private float distanceThreshold = 100;
        
        public bool IsSnapped => _leftDot && _rightDot;
        
        private GameDot[] _dots;
        private AudioSoundsHolder _audioSoundsHolder;

        private GameDot _leftDot;
        private GameDot _rightDot;

        private Vector3 _initialPos;

        private bool _isMoving;

        [Inject]
        private void Construct(GameDot[] dots, AudioSoundsHolder audioSoundsHolder)
        {
            _dots = dots;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private void Update()
        {
            if (!_isMoving)
                return;

            Touch touch = Input.GetTouch(0);

            transform.position = touch.position;
        }

        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (_leftDot && _rightDot)
            {
                _leftDot.IsOccupied = false;
                _leftDot = null;
                
                _rightDot.IsOccupied = false;
                _rightDot = null;
            }

            if (_initialPos == Vector3.zero)
                _initialPos = transform.position;
            
            snapAnimationController.PlayUnSnapAnimation();
            _audioSoundsHolder.PlaySound(_audioSoundsHolder.PlaceSound);
            
            _isMoving = true;
        }

        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            _isMoving = false;
            
            GameDot leftDot = null;
            float leftBoltMinDistance = Mathf.Infinity;
            
            foreach (GameDot gameDot in _dots)
            {
                float distance = (gameDot.transform.position - leftBolt.transform.position).magnitude;
                if (distance < leftBoltMinDistance && distance <= distanceThreshold && !gameDot.IsOccupied)
                {
                    leftBoltMinDistance = distance;
                    leftDot = gameDot;
                }
            }
            
            GameDot rightDot = null;
            float rightBoltMinDistance = Mathf.Infinity;
            
            foreach (GameDot gameDot in _dots)
            {
                float distance = (gameDot.transform.position - rightBolt.transform.position).magnitude;
                if (distance < rightBoltMinDistance && distance <= distanceThreshold && !gameDot.IsOccupied)
                {
                    rightBoltMinDistance = distance;
                    rightDot = gameDot;
                }
            }
            
            if (!leftDot || !rightDot)
            {
                if (_leftDot)
                {
                    _leftDot.IsOccupied = false;
                }
                _leftDot = null;
                
                if (_rightDot)
                {
                    _rightDot.IsOccupied = false;
                }
                _rightDot = null;
                
                transform.DOKill();
                transform.DOMove(_initialPos, DoTweenTransformExtensions.AnimationTime);
                
                snapAnimationController.PlayUnSnapAnimation();
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.PlaceSound);
            }
            else
            {
                _leftDot = leftDot;
                _rightDot = rightDot;
                _leftDot.IsOccupied = true;
                _rightDot.IsOccupied = true;

                float heightOffset = leftBolt.position.y - transform.position.y - 15;
                transform.position = Vector3.Lerp(_leftDot.transform.position, 
                    _rightDot.transform.position, 0.5f) - Vector3.up * heightOffset;

                snapAnimationController.PlaySnapAnimation();
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.ScrewdriverSound);
            }
        }
    }
}