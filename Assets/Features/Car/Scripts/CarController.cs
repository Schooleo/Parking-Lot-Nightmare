using Assets.Core.Enums;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    [RequireComponent(typeof(CarMovement), typeof(CarAnimation), typeof(CarSprite))]
    public class CarController : MonoBehaviour
    {
        public Rigidbody2D Rb2D { get; private set; }
        public BoxCollider2D Collider { get; private set; }

        [SerializeField] private Animator _animator;
        public Animator Animator => _animator;

        [SerializeField] private CarDefinition _data;
        public CarDefinition Data => _data;

        private CarColor _color = CarColor.Red;
        public CarColor Color => _color;

        public CarMovement Movement { get; private set; }
        public CarAnimation Animation { get; private set; }
        public CarSprite Sprite { get; private set; }

        public bool Moveable { get; private set; } = false;
        public List<Vector2> PathToExit { get; private set; }

        private void Awake()
        {
            // Base Components
            Rb2D = GetComponent<Rigidbody2D>();
            Collider = GetComponent<BoxCollider2D>();

            // Scripts
            Movement = GetComponent<CarMovement>();
            Animation = GetComponent<CarAnimation>();
            Sprite = GetComponent<CarSprite>();

            // Initialize
            Movement.Initialize(this);
            Animation.Initialize(this);
            Sprite.Initialize(this);
        }

        private void OnEnable()
        {
            Animation.Subscribe();
        }

        private void OnDisable()
        {
            Animation.Unsubscribe();
        }

        public void SetColor(CarColor color)
        {
            if (color != CarColor.None)
            {
                _color = color;
            }
        }

        public void TriggerMoveable(List<Vector2> path)
        {
            if (Moveable == false)
            {
                Moveable = true;
                Animation.TriggerMoveable();
            }
            PathToExit = path;
        }
    }
}