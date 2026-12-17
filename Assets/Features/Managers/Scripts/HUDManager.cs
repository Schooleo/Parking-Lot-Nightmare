using Assets.Features.Managers.Base;
using UnityEngine;

namespace Assets.Features.Managers.Scripts
{
    public class HUDManager : BaseManager<HUDManager>
    {
        [SerializeField] private GameObject _confirmation;

        public bool IsInConfirmation { get; private set; } = false;

        private void Start()
        {
            _confirmation.SetActive(false);
        }

        public void TriggerConfirmation()
        {
            IsInConfirmation = true;
            _confirmation.SetActive(true);
        }

        public void CancelExit()
        {
            IsInConfirmation = false;
            _confirmation.SetActive(false);
        }

        public void ExitLevel() => GameManager.Instance.LoadMainMenu();
    }
}