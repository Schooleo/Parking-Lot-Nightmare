using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Features.Car.Scripts
{
    public static class CarAnimHash
    {
        public static readonly int Moveable = Animator.StringToHash("Moveable");
        public static readonly int Moving = Animator.StringToHash("Moving");
        public static readonly int Finished = Animator.StringToHash("Finished");
        public static readonly int LookX = Animator.StringToHash("Look X");
        public static readonly int LookY = Animator.StringToHash("Look Y");
    }

    public class CarAnimation : MonoBehaviour, IPointerDownHandler
    {
        private CarController _car;
        private Animator _anim;

        private bool _isMoving = false;

        public void Initialize(CarController car)
        {
            _car = car;
            _anim = _car.Animator;
        }

        private void Update()
        {
            _anim.SetFloat(CarAnimHash.LookX, _car.Movement.LookDirection.x);
            _anim.SetFloat(CarAnimHash.LookY, _car.Movement.LookDirection.y);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_car.Moveable && _isMoving == false)
            {
                _isMoving = true;
                TriggerMoving();
            }
        }

        public void Subscribe()
        {
            _car.Movement.CarFinished += TriggerFinished;
        }

        public void Unsubscribe()
        {
            _car.Movement.CarFinished -= TriggerFinished;
        }

        public void TriggerMoveable() => _anim.SetTrigger(CarAnimHash.Moveable);
        public void TriggerMoving() => _anim.SetTrigger(CarAnimHash.Moving);
        public void TriggerFinished() => _anim.SetTrigger(CarAnimHash.Finished);
    }
}