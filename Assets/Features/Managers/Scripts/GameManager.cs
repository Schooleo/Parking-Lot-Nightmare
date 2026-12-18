using Assets.Core.Event.Scripts;
using Assets.Features.Managers.Base;
using UnityEngine;
using Assets.Features.Level.Scripts;
using UnityEngine.SceneManagement;
using System.Collections.Generic;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Assets.Features.Managers.Scripts
{
    public class GameManager : BaseManager<GameManager>
    {
        [SerializeField] private int _mainMenuIdx = 0;
        [SerializeField] private int _gameLevelIdx = 1;

        [SerializeField] private GameEvent _levelStarted;
        [SerializeField] private GameEvent _levelPaused;
        [SerializeField] private GameEvent _levelWon;
        [SerializeField] private GameEvent _menuLoaded;

        [SerializeField] private List<LevelDefinition> _levels;
        public List<LevelDefinition> Levels => _levels;
        public LevelDefinition SelectedLevel { get; private set; }
        public int SelectedIdx { get; private set; } = -1;

        public bool HasGameStarted { get; private set; } = false;
        public bool IsGamePaused { get; private set; } = false;

        public override void Initialize()
        {
            base.Initialize();

            if (_levels.Count > 0 && SelectedIdx < 0)
            {
                SelectedIdx = 0;
                SelectedLevel = _levels[0];
            }
        }

        public void UpdateSelectedLevel(int idx)
        {
            SelectedIdx = idx;
            SelectedLevel = _levels[idx];
        }

        public void StartLevel()
        {
            _levelStarted.Raise();
            SceneManager.LoadScene(_gameLevelIdx, LoadSceneMode.Single);
        }

        public void PauseGame()
        {
            _levelPaused.Raise();
            IsGamePaused = !IsGamePaused;

            if (IsGamePaused)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }

        public void StartNextLevel()
        {
            SelectedIdx = (SelectedIdx + 1) % _levels.Count;
            SelectedLevel = _levels[SelectedIdx];
            StartLevel();
        }

        public void LoadMainMenu()
        {
            _menuLoaded.Raise();
            SceneManager.LoadScene(_mainMenuIdx, LoadSceneMode.Single);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}