using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Features.Car.Scripts
{
    public class CarMovement : MonoBehaviour, IPointerDownHandler
    {
        private CarController _car;
        private Rigidbody2D _rb2D;

        private float _moveSpeed = 10f;
        public Vector2 LookDirection { get; private set; } = Vector2.down;

        private bool _isMoving = false;
        private bool _finishedMoving = false;

        private int _currentIdx = 0;
        private List<Vector2> _waypoints;

        public event Action<Vector3> CarMoved;
        public event Action CarFinished;

        public void Initialize(CarController car)
        {
            _car = car;
            _rb2D = _car.Rb2D;
            _moveSpeed = _car.Data.BaseSpeed;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_car.Moveable == false || _isMoving) return;

            CarMoved?.Invoke(transform.position);

            _isMoving = true;
            _waypoints = _car.PathToExit;

            //string path = "Path: ";
            //foreach (Vector2 point in _waypoints)
            //{
            //    path += point.ToString() + " -> ";
            //}
            //path += "END";
            //Debug.Log(path);
        }

        private void FixedUpdate()
        {
            if (_isMoving == false || _finishedMoving) return;

            Vector3 moveDir = GetMoveDirection(_waypoints[_currentIdx]);
            if (moveDir.magnitude <= 0.01f)
            {
                _currentIdx++;
                if (_currentIdx >= _waypoints.Count)
                {
                    CarFinished?.Invoke();
                    _finishedMoving = true;

                    _rb2D.linearVelocity = Vector3.zero;
                    LookDirection = Vector2.down;
                }
            }
            else
            {
                _rb2D.linearVelocity = _moveSpeed * moveDir.normalized;
                LookDirection = moveDir.normalized;
            }
        }

        private Vector3 GetMoveDirection(Vector3 target)
        {
            return Vector3.ClampMagnitude(target - transform.position, 1f);
        }
    }
}