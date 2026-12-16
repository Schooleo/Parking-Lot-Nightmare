using Assets.Core.Event.Scripts;
using Assets.Features.Managers.Base;
using UnityEngine;
using Assets.Features.Level.Scripts;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Assets.Features.Managers.Scripts
{
    public class GameManager : BaseManager<GameManager>
    {
        [SerializeField] private GameEvent _levelStarted;
        [SerializeField] private GameEvent _levelPaused;
        [SerializeField] private GameEvent _levelWon;

        public LevelDefinition SelectedLevel { get; private set; }

        public void OnSelectLevel()
        {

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