using Assets.Core.Event.Scripts;
using Assets.Features.Managers.Base;
using UnityEngine;
using Assets.Features.Level.Scripts;
using UnityEngine.SceneManagement;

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

        public LevelDefinition SelectedLevel { get; private set; }

        public bool HasGameStarted { get; private set; } = false;
        public bool IsGamePaused { get; private set; } = false;

        public void UpdateSelectedLevel(LevelDefinition level) => SelectedLevel = level;

        public void StartGame()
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