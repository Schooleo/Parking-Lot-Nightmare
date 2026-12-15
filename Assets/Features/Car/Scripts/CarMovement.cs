using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    public class CarMovement : MonoBehaviour
    {
        private CarController _car;

        [SerializeField] private float _moveSpeed = 10f;
        public Vector2 LookDirection { get; private set; } = Vector2.down;

        public void Initialize(CarController car)
        {
            _car = car;
        }
    }
}