using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Audio
{
    public sealed class AudioView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button[] switchSoundStateButtons;
        [SerializeField] private Sprite soundOnSprite;
        [SerializeField] private Sprite soundOffSprite;
        [Space]
        [SerializeField] private Button[] switchMusicStateButtons;
        [SerializeField] private Sprite musicOnSprite;
        [SerializeField] private Sprite musicOffSprite;
        
        private AudioData _audioData;

        private Image[] _soundButtonImages;
        private Image[] _musicButtonImages;

        [Inject]
        private void Construct(AudioData audioData)
        {
            _audioData = audioData;
        }
        
        private void Start()
        {
            int soundButtonsAmount = switchSoundStateButtons.Length;
            int musicButtonsAmount = switchMusicStateButtons.Length;
            
            _soundButtonImages = new Image[soundButtonsAmount];
            _musicButtonImages = new Image[musicButtonsAmount];

            for (int i = 0; i < soundButtonsAmount; i++)
            {
                _soundButtonImages[i] = switchSoundStateButtons[i].GetComponent<Image>();
            }
            
            for (int i = 0; i < musicButtonsAmount; i++)
            {
                _musicButtonImages[i] = switchMusicStateButtons[i].GetComponent<Image>();
            }

            switchSoundStateButtons.ForEach(b => b.onClick.AddListener(() =>
            {
                _audioData.SoundSetActive(!_audioData.SoundIsActive);
            }));
            
            switchMusicStateButtons.ForEach(b => b.onClick.AddListener(() =>
            {
                _audioData.MusicSetActive(!_audioData.MusicIsActive);
            }));
            
            UpdateView();
            
            _audioData.OnSoundStateChanged += UpdateView;
            _audioData.OnMusicStateChanged += UpdateView;
        }

        private void UpdateView()
        {
            _soundButtonImages.ForEach(s => s.sprite = _audioData.SoundIsActive ? soundOnSprite : soundOffSprite);
            _musicButtonImages.ForEach(m => m.sprite = _audioData.MusicIsActive ? musicOnSprite : musicOffSprite);
        }
    }
}