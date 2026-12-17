using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    public class CarVisuals : MonoBehaviour
    {
        private CarController _car;

        [SerializeField] private SpriteRenderer _carSprite;

        public void Initialize(CarController car)
        {
            _car = car;
        }

        private void Start()
        {
            _carSprite.color = _car.Data.GetColorEnum(_car.Color);
        }
    }
}