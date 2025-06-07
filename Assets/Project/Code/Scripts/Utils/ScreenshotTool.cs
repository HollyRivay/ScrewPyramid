using Sirenix.OdinInspector;
using UnityEngine;

namespace Utils
{
    public sealed class ScreenshotTool : MonoBehaviour
    {
        [Button]
        private void TakeScreenshot()
        {
            ScreenCapture.CaptureScreenshot("C:/Users/Holly/Desktop/Screenshot.png");
        }
    }
}