using Assets.Core.Enums;
using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CarMovement), typeof(CarAnimation), typeof(CarVisuals))]
    public class CarController : MonoBehaviour
    {
        public Rigidbody2D Rb2D { get; private set; }

        [SerializeField] private Animator _animator;
        public Animator Animator => _animator;

        [SerializeField] private CarDefinition _data;
        public CarDefinition Data => _data;

        private CarColor _color = CarColor.Red;
        public CarColor Color => _color;

        public CarMovement Movement { get; private set; }
        public CarAnimation Animation { get; private set; }
        public CarVisuals Visuals { get; private set; }

        private void Awake()
        {
            // Base Components
            Rb2D = GetComponent<Rigidbody2D>();

            // Scripts
            Movement = GetComponent<CarMovement>();
            Animation = GetComponent<CarAnimation>();
            Visuals = GetComponent<CarVisuals>();

            // Initialize
            Movement.Initialize(this);
            Animation.Initialize(this);
            Visuals.Initialize(this);
        }

        public void SetColor(CarColor color)
        {
            if (color != CarColor.None)
            {
                _color = color;
            }
        }
    }
}