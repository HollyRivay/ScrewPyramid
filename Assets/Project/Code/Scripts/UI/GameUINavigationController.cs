using Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class GameUINavigationController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button openPauseScreenButton;
        [SerializeField] private Transform pauseScreen;
        [SerializeField] private Button closePauseScreenButton;

        private void Start()
        {
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openPauseScreenButton,
                pauseScreen, closePauseScreenButton, () => Time.timeScale = 0, () => Time.timeScale = 1);
        }
    }
}