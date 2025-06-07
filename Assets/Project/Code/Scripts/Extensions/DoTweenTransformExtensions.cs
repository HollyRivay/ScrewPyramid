using DG.Tweening;
using UnityEngine;

namespace Extensions
{
    public static class DoTweenTransformExtensions
    {
        public const float AnimationTime = 0.2f;

        public static Sequence DoShowScreen(this Transform parent, 
            float animationTimeMultiplier = 1, float scaleMultiplier = 1)
        {
            Transform target = null;
            
            foreach (Transform child in parent)
            {
                if (string.Equals(child.name, "Target"))
                    target = child;
            }
            
            if (!target)
            {
                Debug.LogError($"{parent.name} don't have a Target");
                return null;
            }
            
            if (!parent.gameObject.activeSelf)
                target.localScale = Vector3.zero;
            parent.gameObject.SetActive(true);

            if (parent.TryGetComponent(out CanvasGroup canvasGroup))
            {
                parent.DOKill();
                canvasGroup.DOKill();

                canvasGroup.alpha = 0;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
                
                Sequence sequence = DOTween.Sequence();
                sequence.Append(canvasGroup.DOFade(1, AnimationTime * animationTimeMultiplier));
                sequence.Join(target.DOScale(Vector3.one * scaleMultiplier, 
                    AnimationTime * animationTimeMultiplier));
                
                return sequence;
            }

            Debug.LogError($"{parent.name} don't have a CanvasGroup");
            return null;
        }

        public static Sequence DoHideScreen(this Transform parent, float animationTimeMultiplier = 1)
        {
            Transform target = null;
            
            foreach (Transform child in parent)
            {
                if (string.Equals(child.name, "Target"))
                    target = child;
            }

            if (!target)
            {
                Debug.LogError($"{parent.name} don't have a Target");
                return null;
            }
            
            if (parent.TryGetComponent(out CanvasGroup canvasGroup))
            {
                parent.DOKill();
                canvasGroup.DOKill();
                
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
                
                Sequence sequence = DOTween.Sequence();
                sequence.Append(target.DOScale(Vector3.zero, 
                    AnimationTime * animationTimeMultiplier));
                sequence.Join(canvasGroup.DOFade(0, AnimationTime * animationTimeMultiplier));
                
                return sequence;
            }

            Debug.LogError($"{parent.name} don't have a CanvasGroup");
            return null;
        }
    }
}