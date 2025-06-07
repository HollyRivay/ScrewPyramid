using System;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Extensions
{
    public static class UIExtensions
    {
        public static void HandleButtonClickForOpenAndCloseScreen(Button openButton, 
            Transform screen, Button closeButton, Action onOpen = null, Action onClose = null)
        {
            openButton.onClick.AddListener(() =>
            {
                screen.DoShowScreen();
                onOpen?.Invoke();
            });
            closeButton.onClick.AddListener(() =>
            {
                screen.DoHideScreen();
                onClose?.Invoke();
            });
        }
        
        public static void HandleButtonsClickForOpenAndCloseScreen(Button[] openButtons, 
            Transform screen, Button[] closeButtons, Action onOpen = null, Action onClose = null)
        {
            openButtons.ForEach(b => b.onClick.AddListener(() =>
            {
                screen.DoShowScreen();
                onOpen?.Invoke();
            }));
            closeButtons.ForEach(b => b.onClick.AddListener(() =>
            {
                screen.DoHideScreen();
                onClose?.Invoke();
            }));
        }

        public static CanvasGroup Unlock(this CanvasGroup canvasGroup, float alpha = -1)
        {
            if (alpha is >= 0 and <= 1)
                canvasGroup.alpha = alpha;
            
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            return canvasGroup;
        }
        
        public static CanvasGroup Lock(this CanvasGroup canvasGroup, float alpha = -1)
        {
            if (alpha is >= 0 and <= 1)
                canvasGroup.alpha = alpha;
            
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            return canvasGroup;
        }
    }
}