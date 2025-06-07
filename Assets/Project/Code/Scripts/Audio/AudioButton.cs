using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Audio
{
    [RequireComponent(typeof(Button))]
    public sealed class AudioButton : MonoBehaviour
    {
        private AudioSoundsHolder _audioSoundsHolder;

        [Inject]
        private void Construct(AudioSoundsHolder audioSoundsHolder)
        {
            _audioSoundsHolder = audioSoundsHolder;
        }
        
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.UISound);
            });
        }
    }
}