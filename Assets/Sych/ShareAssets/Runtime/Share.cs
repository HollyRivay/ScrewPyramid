using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sych.ShareAssets.Runtime.Tools;
using UnityEngine;
using static Sych.ShareAssets.Runtime.Constants;

namespace Sych.ShareAssets.Runtime
{
    public static class Share
    {
        private static readonly IShareBridge Bridge;
        
        /// <summary>
        /// Returns true if the current platform supports sharing.
        /// </summary>
        public static bool IsPlatformSupported { get; }

        static Share()
        {
            switch (Application.isEditor)
            {
                case false when Application.platform == RuntimePlatform.IPhonePlayer && ReflectionUtils.TryToCreateInstance<IShareBridge>(IOSBridgeType, IOSAssembly, out var iosBridge):
                    IsPlatformSupported = true;
                    Bridge = iosBridge;
                    break;
                case false when Application.platform == RuntimePlatform.Android && ReflectionUtils.TryToCreateInstance<IShareBridge>(AndroidBridgeType, AndroidAssembly, out var androidBridge):
                    IsPlatformSupported = true;
                    Bridge = androidBridge;
                    break;
                default:
                    IsPlatformSupported = false;
                    Bridge = new NullShareBridge();
                    break;
            }
        }
        
        /// <summary>
        /// Asynchronous version of Items(), returns a bool indicating whether the share action was completed.
        /// </summary>
        /// <param name="items">A list of items to share. Items can be plain text, URLs, images, videos, audio files, or any file path.</param>
        /// <remarks>You can mix different types of content (text, files, URLs) in a single sharing operation. However, support for mixed content depends on the target application.
        /// Some apps may only accept specific types of shared content (e.g., only text or only files).
        /// </remarks>
        public static async Task<bool> ItemsAsync(List<string> items)
        {
            var tcs = new TaskCompletionSource<bool>();
            Items(items, success => tcs.SetResult(success));
            return await tcs.Task;
        }

        /// <summary>
        /// Shares the provided list of items.
        /// The callback returns true if the share window was successfully opened, or false if an error occurred.
        /// </summary>
        /// <param name="items">A list of items to share. Items can be plain text, URLs, images, videos, audio files, or any file path.</param>
        /// <param name="completeCallback">Callback invoked with a bool indicating the completion status of the share operation.</param>
        /// <remarks>You can mix different types of content (text, files, URLs) in a single sharing operation. However, support for mixed content depends on the target application.
        /// Some apps may only accept specific types of shared content (e.g., only text or only files).
        /// </remarks>
        public static void Items(List<string> items, Action<bool> completeCallback) => Bridge.ShareItems(items, completeCallback);
    }
}