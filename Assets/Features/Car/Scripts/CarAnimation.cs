using System;
using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    public static class CarAnimHash
    {
        public static readonly int Moveable = Animator.StringToHash("Moveable");
        public static readonly int Moving = Animator.StringToHash("Moving");
        public static readonly int Finished = Animator.StringToHash("Finished");
        public static readonly int Matched = Animator.StringToHash("Matched");

        public static readonly int LookX = Animator.StringToHash("Look X");
        public static readonly int LookY = Animator.StringToHash("Look Y");
    }

    public class CarAnimation : MonoBehaviour
    {
        private CarController _car;
        private Animator _anim;

        private bool _isMatching = false;

        public event Action MatchFinished;

        public void Initialize(CarController car)
        {
            _car = car;
            _anim = _car.Animator;
        }

        private void Update()
        {
            if (_car.ShouldMove == false 
                && _anim.GetCurrentAnimatorStateInfo(0).IsName("Moving"))
            {
                TriggerFinished();
            }

            if (_isMatching && _anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
            {
                _isMatching = false;
                MatchFinished?.Invoke();
                return;
            }

            _anim.SetFloat(CarAnimHash.LookX, _car.Movement.LookDirection.x);
            _anim.SetFloat(CarAnimHash.LookY, _car.Movement.LookDirection.y);
        }

        public void Subscribe()
        {
            _car.CarMoveable += TriggerMoveable;
            _car.CarMoving += TriggerMoving;
            _car.Movement.CarReachedBar += TriggerFinished;
            _car.Movement.CarFinishedShift += TriggerFinished;
        }

        public void Unsubscribe()
        {
            _car.CarMoveable -= TriggerMoveable;
            _car.CarMoving -= TriggerMoving;
            _car.Movement.CarReachedBar -= TriggerFinished;
            _car.Movement.CarFinishedShift -= TriggerFinished;
        }

        public void TriggerMoveable() => _anim.SetTrigger(CarAnimHash.Moveable);
        public void TriggerMoving() => _anim.SetTrigger(CarAnimHash.Moving);
        public void TriggerFinished() => _anim.SetTrigger(CarAnimHash.Finished);
        public void TriggerMatched() 
        {
            _isMatching = true;
            _anim.SetTrigger(CarAnimHash.Matched);
        }
    }
}