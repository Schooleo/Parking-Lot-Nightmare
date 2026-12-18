using Assets.Core.Event.Scripts;
using Assets.Features.Board.Scripts;
using Assets.Features.Car.Scripts;
using Assets.Features.Level.Scripts;
using Assets.Features.Managers.Base;
using Assets.Features.MatchBar.Scripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Features.Managers.Scripts
{
    public class LevelManager : BaseManager<LevelManager>
    {
        [SerializeField] private InputActionReference _exit;
        [SerializeField] private GameEvent _carMoved;
        [SerializeField] private GameEvent _matchTriggered;
        [SerializeField] private GameEvent _levelWon;
        [SerializeField] private GameEvent _levelLost;
        [SerializeField] private GameEvent _levelPaused;

        private LevelDefinition _level;

        private BoardModel _boardModel;
        [SerializeField] private BoardView _boardView;

        private MatchBarModel _matchBarModel;
        [SerializeField] private MatchBarView _matchBarView;

        private Dictionary<Vector3Int, CarController> _boardCars;

        private bool _matchStarted = false;
        private bool _matchSynced = false;
        private List<CarController> _matchingCars;

        public override void Initialize()
        {
            base.Initialize();

            _level = GameManager.Instance.SelectedLevel;

            _boardCars = _boardView.Initialize(_level);
            _boardModel = new(_level, _boardView.Grid);

            _matchBarView.Initialize(_level.BarCapacity);
            _matchBarModel = new(_level.BarCapacity, _matchBarView.Grid);
        }

        private void OnEnable()
        {
            foreach (CarController car in _boardCars.Values)
            {
                car.CarTryMoved += OnCarMoved;
            }

            _boardModel.CarMoveable += TriggerCarMoveable;
            _matchBarModel.BarFull += OnMatchBarFull;
            _matchTriggered.Raised += OnMatchTriggered;
            _exit.action.performed += OnExitTriggered;
        }

        private void OnDisable()
        {
            foreach (CarController car in _boardCars.Values)
            {
                car.CarTryMoved -= OnCarMoved;
            }

            _boardModel.CarMoveable -= TriggerCarMoveable;
            _matchBarModel.BarFull -= OnMatchBarFull;
            _matchTriggered.Raised -= OnMatchTriggered;
            _exit.action.performed -= OnExitTriggered;
        }

        private void Start()
        {
            _boardModel.CalculateDistance();
        }

        private void Update()
        {
            if (_matchStarted)
            {
                _matchSynced = AreCarsSynced(_matchingCars);
            }
        }

        private void TriggerCarMoveable(Vector3Int cellPos, List<Vector2> path)
        {
            if (_boardCars.ContainsKey(cellPos))
            {
                _boardCars[cellPos].TriggerMoveable(path);
            }
        }

        private void OnCarMoved(Vector3 worldPos)
        {
            Vector3Int cellPos = _boardView.Grid.WorldToCell(worldPos);

            int idx = _matchBarModel.TryInsertCar(_boardCars[cellPos]);

            if (idx < 0)
            {
                return;
            }

            Vector3 matchEnd = _matchBarView.Grid.GetCellCenterWorld(new(idx, 0)) + _matchBarView.CarOffset;
            _boardCars[cellPos].TriggerMoving(matchEnd);
            _carMoved.Raise();

            if (idx != _matchBarModel.BarCount - 1)
            {
                HandleShiftFrom(idx + 1);
            }

            _boardCars[cellPos].CarTryMoved -= OnCarMoved;
            _boardCars.Remove(cellPos);

            _boardModel.MoveCar(cellPos.x, cellPos.y);
            _boardModel.CalculateDistance();

            List<CarController> matchedCars = _matchBarModel.TryMatch();
            if (matchedCars != null)
            {
                StartCoroutine(MatchSyncCoroutine(matchedCars));
            }
            else if (_matchBarModel.BarCount == _level.BarCapacity)
            {
                _levelLost.Raise();
            }
        }

        private IEnumerator MatchSyncCoroutine(List<CarController> matchedCars)
        {
            yield return new WaitUntil(() => _matchStarted == false);

            _matchStarted = true;
            _matchSynced = false;
            _matchingCars = matchedCars;

            yield return new WaitUntil(() => _matchSynced);

            foreach (CarController car in matchedCars)
            {
                if (car != null) car.TriggerMatched();
            }

            _matchStarted = false;
            _matchSynced = false;
            _matchingCars.Clear();

            _matchTriggered.Raise();
        }

        private bool AreCarsSynced(List<CarController> matchedCars)
        {
            foreach (CarController car in matchedCars)
            {
                if (car.ShouldMove) return false;
            }
            return true;
        }

        private void HandleShiftFrom(int startIdx)
        {
            Dictionary<CarController, Vector3> carShiftPos = _matchBarModel.GetNewCarPositions(startIdx);

            if (carShiftPos != null)
            {
                foreach (CarController car in carShiftPos.Keys)
                {
                    car.TriggerShift(carShiftPos[car] + _matchBarView.CarOffset);
                }
            }
        }

        private void OnMatchBarFull()
        {
            _levelLost.Raise();
        }

        private void OnMatchTriggered()
        {
            if (_matchBarModel.BarCount > 0)
            {
                HandleShiftFrom(0);
            }
            else if (_boardCars.Count == 0)
            {
                _levelWon.Raise();
            }
        }

        private void OnExitTriggered(InputAction.CallbackContext obj)
        {
            if (HUDManager.Instance == null) return;

            _levelPaused.Raise();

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