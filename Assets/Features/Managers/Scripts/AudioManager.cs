using Assets.Core.Audio.Scripts;
using Assets.Core.Event.Scripts;
using Assets.Features.Managers.Base;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets.Features.Managers.Scripts
{
    public class AudioManager : BaseManager<AudioManager>
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;

        [Header("Snapshots")]
        [SerializeField] private float _transitionTime = 0.2f;
        [SerializeField] private AudioMixerSnapshot _normalSnapshot;
        [SerializeField] private AudioMixerSnapshot _pausedSnapshot;

        [Header("Audio Data and Events")]
        [SerializeField] private AudioData _data;
        public AudioData Data => _data;

        [Header("Volume Adjustments")]
        [SerializeField] private float _musicVolume = 0.5f;
        [SerializeField] private float _sfxVolume = 0.6f;
        [SerializeField] private float _uiSfxVolume = 0.3f;
        [SerializeField] private float _carMoveVolume = 0.3f;

        [SerializeField] private GameEvent _levelWon;
        [SerializeField] private GameEvent _levelLost;
        [SerializeField] private GameEvent _levelPaused;
        [SerializeField] private GameEvent _menuLoaded;
        [SerializeField] private GameEvent _carMoved;
        [SerializeField] private GameEvent _matchTriggered;

        private bool _isLevelPaused = false;

        public override void Initialize()
        {
            base.Initialize();

            _music.volume = _musicVolume;
            _music.clip = _data.BackgroundMusic;

            _sfx.volume = _sfxVolume;
        }

        private void OnEnable()
        {
            _levelWon.Raised += OnLevelWon;
            _levelLost.Raised += OnLevelLost;
            _levelPaused.Raised += OnLevelPaused;
            _menuLoaded.Raised += OnMenuLoaded;
            _carMoved.Raised += OnCarMoved;
            _matchTriggered.Raised += OnMatchTriggered;
        }

        private void OnDisable()
        {
            _levelWon.Raised -= OnLevelWon;
            _levelLost.Raised -= OnLevelLost;
            _levelPaused.Raised -= OnLevelPaused;
            _menuLoaded.Raised -= OnMenuLoaded;
            _carMoved.Raised -= OnCarMoved;
            _matchTriggered.Raised -= OnMatchTriggered;
        }

        public void PlayUISound(AudioClip clip)
        {
            _sfx.pitch = 1f;
            _sfx.volume = _uiSfxVolume;
            _sfx.PlayOneShot(clip);
            _sfx.volume = _sfxVolume;
        }

        private void OnLevelWon()
        {
            _sfx.pitch = 1f;
            _sfx.PlayOneShot(_data.LevelWon);
        }

        private void OnLevelLost()
        {
            _sfx.pitch = 1f;
            _sfx.PlayOneShot(_data.LevelLost);
        }

        private void OnMenuLoaded()
        {
            _isLevelPaused = false;
            _normalSnapshot.TransitionTo(_transitionTime);
        }

        private void OnLevelPaused()
        {
            _isLevelPaused = !_isLevelPaused;

            if (_isLevelPaused)
            {
                _pausedSnapshot.TransitionTo(_transitionTime);
            }
            else
            {
                _normalSnapshot.TransitionTo(_transitionTime);
            }
        }

        private void OnCarMoved()
        {
            _sfx.pitch = GetRandomPitch(_data.RandomPitchRange);
            _sfx.volume = _carMoveVolume;
            _sfx.PlayOneShot(_data.CarsMoved);
            _sfx.volume = _sfxVolume;
        }

        private void OnMatchTriggered()
        {
            _sfx.pitch = GetRandomPitch(_data.RandomPitchRange);
            _sfx.PlayOneShot(_data.CarsMatched);
        }

        private float GetRandomPitch(float range)
        {
            return Random.Range(1f - range, 1f + range);
        }
    }
}