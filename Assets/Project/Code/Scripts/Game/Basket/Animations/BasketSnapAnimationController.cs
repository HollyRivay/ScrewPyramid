using System.Collections;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Basket.Animations
{
    public sealed class BasketSnapAnimationController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Image leftBoltImage;
        [SerializeField] private Image rightBoltImage;

        private Coroutine _animationRoutine;
        
        private Screwdriver _screwdriver;
        
        private const float BoltFadeDuration = 0.25f;
        
        private const float ScrewFadeTime = 0.25f;
        private const float ScrewMoveTime = 0.25f;
        
        private const float ScrewDelay = 0.15f;

        [Inject]
        private void Construct(Screwdriver screwdriver)
        {
            _screwdriver = screwdriver;
        }

        private void Start()
        {
            leftBoltImage.color = Color.white * new Color(1, 1, 1,0);
            rightBoltImage.color = Color.white * new Color(1, 1, 1,0);
        }

        public void PlaySnapAnimation()
        {
            if (_animationRoutine != null)
                StopCoroutine(_animationRoutine);

            _animationRoutine = StartCoroutine(PlayAnimationRoutine());
        }
        
        public void PlayUnSnapAnimation()
        {
            leftBoltImage.DOKill();
            leftBoltImage.DOFade(0, BoltFadeDuration);
            
            rightBoltImage.DOKill();
            rightBoltImage.DOFade(0, BoltFadeDuration);

            _screwdriver.DOKill();
            _screwdriver.Image.DOKill();

            _screwdriver.Image.DOFade(0, ScrewFadeTime);
        }

        private IEnumerator PlayAnimationRoutine()
        {
            _screwdriver.Image.DOKill();
            
            leftBoltImage.DOKill();
            leftBoltImage.gameObject.SetActive(true);
            
            rightBoltImage.DOKill();
            rightBoltImage.gameObject.SetActive(true);
            
            _screwdriver.Image.DOFade(1, ScrewFadeTime);
            
            yield return _screwdriver.transform.DOMove(rightBoltImage.transform.position, 
                ScrewMoveTime).WaitForCompletion();
            
            rightBoltImage.DOFade(1, BoltFadeDuration);
            
            yield return new WaitForSeconds(ScrewDelay);
            
            yield return _screwdriver.transform.DOMove(leftBoltImage.transform.position, 
                ScrewMoveTime).WaitForCompletion();
            
            leftBoltImage.DOFade(1, BoltFadeDuration);
            
            yield return new WaitForSeconds(ScrewDelay);

            yield return _screwdriver.Image.DOFade(0, ScrewFadeTime).WaitForCompletion();

            _animationRoutine = null;
        }
    }
}