using System.Collections.Generic;
using Sych.ShareAssets.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    [RequireComponent(typeof(Button))]
    public sealed class ShareButton : MonoBehaviour
    {
        private const string ShareUrl = "https://apps.apple.com/us/app/hens-egg-factory/id6745598533";
        
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!Share.IsPlatformSupported)
                    return;
                
                List<string> items = new() { ShareUrl };
                Share.Items(items, CompleteCallback);
                
                return;

                void CompleteCallback(bool success)
                {
                    
                }
            });
        }
    }
}