using Assets.Features.Board.Scripts;
using Assets.Features.Level.Scripts;
using Assets.Features.Managers.Base;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Features.Managers.Scripts
{
    public class LevelManager : BaseManager<LevelManager>
    {
        [SerializeField] private InputActionReference _exit;
        [SerializeField] private BoardView _board;

        public override void Initialize()
        {
            base.Initialize();

            _board.Initialize(GameManager.Instance.SelectedLevel);
        }

        private void OnEnable()
        {
            _exit.action.performed += OnExitTriggered;
        }

        private void OnDisable()
        {
            _exit.action.performed -= OnExitTriggered;
        }

        private void OnExitTriggered(InputAction.CallbackContext obj)
        {
            if (HUDManager.Instance == null) return;

            if (HUDManager.Instance.IsInConfirmation)
            {
                HUDManager.Instance.CancelExit();
            }
            else
            {
                HUDManager.Instance.TriggerConfirmation();
            }
        }
    }
}