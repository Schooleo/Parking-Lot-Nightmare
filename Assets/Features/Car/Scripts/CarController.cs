using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CarMovement), typeof(CarAnimation))]
    public class CarController : MonoBehaviour
    {
        public Rigidbody2D Rb2D { get; private set; }

        [SerializeField] private Animator _animator;
        public Animator Animator => _animator;

        public CarMovement Movement { get; private set; }
        public CarAnimation Animation { get; private set; }


        private void Awake()
        {
            // Base Components
            Rb2D = GetComponent<Rigidbody2D>();

            // Scripts
            Movement = GetComponent<CarMovement>();
            Animation = GetComponent<CarAnimation>();

            // Initialize
            Movement.Initialize(this);
            Animation.Initialize(this);
        }

    }
}