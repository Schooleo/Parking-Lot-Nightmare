using Assets.Core.Event.Scripts;
using Assets.Features.Managers.Base;
using UnityEngine;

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