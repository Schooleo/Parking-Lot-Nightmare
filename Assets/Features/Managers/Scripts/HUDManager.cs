using Assets.Core.Event.Scripts;
using Assets.Features.Managers.Base;
using TMPro;
using UnityEngine;

namespace Assets.Features.Managers.Scripts
{
    public class HUDManager : BaseManager<HUDManager>
    {
        [SerializeField] private GameObject _confirmationScreen;
        [SerializeField] private GameObject _endingScreen;
        [SerializeField] private GameObject _retryButton;
        [SerializeField] private GameObject _nextButton;
        [SerializeField] private TextMeshProUGUI _endingText;

        [SerializeField] private GameEvent _levelWon;
        [SerializeField] private GameEvent _levelLost;

        public bool IsInConfirmation { get; private set; } = false;

        private void OnEnable()
        {
            _levelWon.Raised += OnLevelWon;
            _levelLost.Raised += OnLevelLost;
        }

        private void OnDisable()
        {
            _levelWon.Raised -= OnLevelWon;
            _levelLost.Raised -= OnLevelLost;
        }

        private void Start()
        {
            _confirmationScreen.SetActive(false);
        }

        private void OnLevelWon()
        {
            _endingText.text = "Level Cleared!";
            _endingScreen.SetActive(true);
            _retryButton.SetActive(false);
        }

        private void OnLevelLost()
        {
            _endingText.text = "You Lost!";
            _endingScreen.SetActive(true);
            _nextButton.SetActive(false);
        }

        public void TriggerConfirmation()
        {
            IsInConfirmation = true;
            _confirmationScreen.SetActive(true);
        }

        public void CancelExit()
        {
            IsInConfirmation = false;
            _confirmationScreen.SetActive(false);
        }

        public void RetryLevel() => GameManager.Instance.StartLevel();
        public void NextLevel() => GameManager.Instance.StartNextLevel();
        public void ExitLevel() => GameManager.Instance.LoadMainMenu();
    }
}