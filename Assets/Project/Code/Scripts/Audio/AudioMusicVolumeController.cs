using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Audio
{
    public sealed class AudioMusicVolumeController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private AudioSource source;
        
        private AudioData _audioData;

        [Inject]
        private void Construct(AudioData audioData)
        {
            _audioData = audioData;
        }
        
        private void Start()
        {
            float volume = source.volume;
            UpdateVolume(volume);

            _audioData.OnMusicStateChanged += () =>
            {
                UpdateVolume(volume);
            };
        }

        private void UpdateVolume(float initialVolume)
        {
            source.volume = _audioData.MusicIsActive ? initialVolume : 0;
        }
    }
}