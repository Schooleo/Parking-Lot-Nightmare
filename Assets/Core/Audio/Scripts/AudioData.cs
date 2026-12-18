using UnityEngine;

namespace Assets.Core.Audio.Scripts
{
    [CreateAssetMenu(fileName = "Data_Audio", menuName = "Game Data/Audio", order = 2)]
    public class AudioData : ScriptableObject
    {
        [SerializeField] private AudioClip _backgroundMusic;
        [SerializeField] private AudioClip _buttonHover;
        [SerializeField] private AudioClip _buttonClick;
        [SerializeField] private AudioClip _backButton;
        [SerializeField] private AudioClip _carsMoved;
        [SerializeField] private AudioClip _carsMatched;
        [SerializeField] private AudioClip _levelWon;
        [SerializeField] private AudioClip _levelLost;

        [SerializeField, Range(0f, 0.2f)] private float _randomPitchRange = 0.1f;
        public float RandomPitchRange => _randomPitchRange;

        public AudioClip BackgroundMusic => _backgroundMusic;
        public AudioClip ButtonHover => _buttonHover;
        public AudioClip ButtonClick => _buttonClick;
        public AudioClip BackButton => _backButton;
        public AudioClip CarsMoved => _carsMoved;
        public AudioClip CarsMatched => _carsMatched;
        public AudioClip LevelWon => _levelWon;
        public AudioClip LevelLost => _levelLost;
    }
}