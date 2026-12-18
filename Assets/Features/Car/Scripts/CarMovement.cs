using System;
using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    public class CarMovement : MonoBehaviour
    {
        private CarController _car;
        private Rigidbody2D _rb2D;

        private float _moveSpeed = 10f;
        public Vector2 LookDirection { get; private set; } = Vector2.down;

        private int _currentIdx = 0;
        [SerializeField, Range(0f, 0.5f)] private float _reachDifference = 0.1f;

        public event Action CarReachedBar;
        public event Action CarFinishedShift;

        public void Initialize(CarController car)
        {
            _car = car;
            _rb2D = _car.Rb2D;
            _moveSpeed = _car.Data.BaseSpeed;
        }

        private void FixedUpdate()
        {
            if (_car.ShouldMove == false) return;

            Vector3 moveDir = Vector3.zero;
            if (_car.ReachedBar == false)
            {
                moveDir = GetMoveDirection(_car.PathToExit[_currentIdx]);
                if (moveDir.magnitude <= _reachDifference)
                {
                    _currentIdx++;

                    if (_currentIdx >= _car.PathToExit.Count)
                    {
                        FinishMoving(CarReachedBar);
                    }
                }
            }
            else if (_car.ShouldShift)
            {
                moveDir = GetMoveDirection(_car.ShiftDest);
                if (moveDir.magnitude <= _reachDifference)
                {   
                    FinishMoving(CarFinishedShift);
                }
            }

            if (moveDir.magnitude > _reachDifference)
            {
                _rb2D.linearVelocity = _moveSpeed * moveDir.normalized;
                LookDirection = moveDir.normalized;
            }
        }

        private Vector3 GetMoveDirection(Vector3 target)
        {
            return Vector3.ClampMagnitude(target - transform.position, 1f);
        }

        private void FinishMoving(Action carEvent)
        {
            carEvent?.Invoke();

            _rb2D.linearVelocity = Vector3.zero;
            LookDirection = Vector2.down;
        }
    }
}