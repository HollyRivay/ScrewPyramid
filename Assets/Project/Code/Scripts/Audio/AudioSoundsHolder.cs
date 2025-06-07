using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Audio
{
    public sealed class AudioSoundsHolder : MonoBehaviour
    {
        [field: Title("References")]
        [field: SerializeField] public AudioClip LoseSound { get; private set; }
        [field: SerializeField] public AudioClip PlaceSound { get; private set; }
        [field: SerializeField] public AudioClip RightSound { get; private set; }
        
        [field: SerializeField] public AudioClip ScrewdriverSound { get; private set; }
        [field: SerializeField] public AudioClip ShotSound { get; private set; } 
        [field: SerializeField] public AudioClip UISound { get; private set; }
        [field: SerializeField] public AudioClip WinSound { get; private set; }
        [field: SerializeField] public AudioClip WrongSound { get; private set; }
        
        private AudioData _audioData;

        [Inject]
        private void Construct(AudioData audioData)
        {
            _audioData = audioData;
        }
        
        public void PlaySound(AudioClip clip, float volume = 1)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main!.transform.position, 
                _audioData.SoundIsActive ? volume : 0);
        }
    }
}