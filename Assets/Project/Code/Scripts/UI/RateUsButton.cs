using UnityEngine;
using UnityEngine.iOS;
using UnityEngine.UI;

namespace UI
{
    [RequireComponent(typeof(Button))]
    public sealed class RateUsButton : MonoBehaviour
    {
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                Device.RequestStoreReview();
            });
        }
    }
}