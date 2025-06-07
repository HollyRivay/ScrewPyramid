using System;
using System.Collections;
using Audio;
using DG.Tweening;
using Game.Basket;
using Game.Missed;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Game.Balls
{
    public sealed class BallColliderHandler : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private BallView ballView;
        
        private ColorsContainer _colorsContainer;
        private MissedBallsData _missedBallsData;
        private RightBallsData _rightBallsData;
        private AudioSoundsHolder _audioSoundsHolder;
        
        private const float DestroyDelay = 20;

        private bool _isDeathAnimationRunning;

        [Inject]
        private void Construct(ColorsContainer colorsContainer, 
            MissedBallsData missedBallsData, RightBallsData rightBallsData, AudioSoundsHolder audioSoundsHolder)
        {
            _colorsContainer = colorsContainer;
            _missedBallsData = missedBallsData;
            _rightBallsData = rightBallsData;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(DestroyDelay);
            
            if (_isDeathAnimationRunning)
                yield break;

            _missedBallsData.Amount++;
            Destroy(gameObject);
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (_isDeathAnimationRunning)
                return;
            
            if (!other.rigidbody || !other.rigidbody.TryGetComponent(out BasketView basketView))
                return;
            
            ColorsContainer.ColorAssociation foundedAssociation = null;
            foreach (ColorsContainer.ColorAssociation association in _colorsContainer.AvailableAssociations)
            {
                if (association.BallSprite == ballView.Sprite)
                {
                    foundedAssociation = association;
                    break;
                }
            }

            if (foundedAssociation == null)
                throw new NullReferenceException($"Association on: {name} not founded. " +
                                                 $"For sprite: {ballView.Sprite.name}");

            if (basketView.Sprite == foundedAssociation.BasketSprite &&
                basketView.GetComponent<BasketSnapController>().IsSnapped)
            {
                _rightBallsData.Amount++;
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.RightSound);
            }
            else
            {
                _missedBallsData.Amount++;
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.WrongSound);
            }

            StartCoroutine(PlayDeathAnimationRoutine());
        }

        private IEnumerator PlayDeathAnimationRoutine()
        {
            _isDeathAnimationRunning = true;

            yield return transform.DOScale(0, 0.15f).WaitForCompletion();
            
            Destroy(gameObject);
        }
    }
}