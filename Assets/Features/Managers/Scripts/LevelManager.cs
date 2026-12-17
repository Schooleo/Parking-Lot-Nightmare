using Assets.Features.Board.Scripts;
using Assets.Features.Car.Scripts;
using Assets.Features.Managers.Base;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Features.Managers.Scripts
{
    public class LevelManager : BaseManager<LevelManager>
    {
        [SerializeField] private InputActionReference _exit;

        private BoardModel _boardModel;
        [SerializeField] private BoardView _boardView;

        private Dictionary<Vector3Int, CarController> _cars;

        public override void Initialize()
        {
            base.Initialize();

            _cars = _boardView.Initialize(GameManager.Instance.SelectedLevel);
            _boardModel = new(GameManager.Instance.SelectedLevel, _boardView.Grid);
        }

        private void OnEnable()
        {
            foreach (CarController car in _cars.Values)
            {
                car.Movement.CarMoved += OnCarMoved;
            }

            _boardModel.OnCarMoveable += TriggerCarMoveable;
            _exit.action.performed += OnExitTriggered;
        }

        private void OnDisable()
        {
            foreach (CarController car in _cars.Values)
            {
                car.Movement.CarMoved -= OnCarMoved;
            }

            _boardModel.OnCarMoveable -= TriggerCarMoveable;
            _exit.action.performed -= OnExitTriggered;
        }

        private void Start()
        {
            _boardModel.CalculateDistance();
        }

        private void TriggerCarMoveable(Vector3Int cellPos, List<Vector2> path)
        {
            if (_cars.ContainsKey(cellPos))
            {
                _cars[cellPos].TriggerMoveable(path);
            }
        }

        private void OnCarMoved(Vector3 worldPos)
        {
            Vector3Int cellPos = _boardView.Grid.WorldToCell(worldPos);

            _cars[cellPos].Movement.CarMoved -= OnCarMoved;
            _cars.Remove(cellPos);

            _boardModel.MoveCar(cellPos.x, cellPos.y);
            _boardModel.CalculateDistance();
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