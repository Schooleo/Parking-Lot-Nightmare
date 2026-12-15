using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    public static class CarAnimHash
    {
        public static readonly int Moveable = Animator.StringToHash("Moveable");
        public static readonly int LookX = Animator.StringToHash("Look X");
        public static readonly int LookY = Animator.StringToHash("Look Y");
    }

    public class CarAnimation : MonoBehaviour
    {
        private CarController _car;
        private Animator _anim;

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
    }
}