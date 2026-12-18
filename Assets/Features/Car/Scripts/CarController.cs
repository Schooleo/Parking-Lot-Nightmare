using Assets.Core.Enums;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Features.Car.Scripts
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    [RequireComponent(typeof(CarMovement), typeof(CarAnimation), typeof(CarSprite))]
    public class CarController : MonoBehaviour, IPointerDownHandler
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
        public bool ShouldMove { get; private set; } = false;
        public bool ReachedBar { get; private set; } = false;
        public bool ShouldShift { get; private set; } = false;

        public List<Vector2> PathToExit { get; private set; }
        public Vector2 ShiftDest { get; private set; } = Vector2.zero;

        public event Action CarMoveable;
        public event Action<Vector3> CarTryMoved;
        public event Action CarMoving;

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
            Animation.MatchFinished += OnMatchAnimFinished;
            Movement.CarReachedBar += OnCarReachedBar;
            Movement.CarFinishedShift += OnCarFinishedShift;
        }

        private void OnDisable()
        {
            Animation.Unsubscribe();
            Animation.MatchFinished -= OnMatchAnimFinished;
            Movement.CarReachedBar -= OnCarReachedBar;
            Movement.CarFinishedShift -= OnCarFinishedShift;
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
                CarMoveable?.Invoke();
                Moveable = true;
                Animation.TriggerMoveable();
            }
            PathToExit = path;
        }

        public void TriggerMoving(Vector2 endPos)
        {
            CarMoving?.Invoke();
            PathToExit.Add(endPos);
            ShouldMove = true;
            ReachedBar = false;
        }

        public void TriggerShift(Vector2 dest)
        {
            CarMoving?.Invoke();
            ShiftDest = dest;
            ShouldMove = true;
            ShouldShift = true;
        }

        public void TriggerMatched() => Animation.TriggerMatched();

        private void OnCarReachedBar()
        {
            Moveable = false;
            ShouldMove = false;
            ReachedBar = true;
        }

        private void OnCarFinishedShift()
        {
            ShouldMove = false;
            ShouldShift = false;
        }

        private void OnMatchAnimFinished()
        {
            gameObject.SetActive(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (Moveable == false) return;
            CarTryMoved?.Invoke(transform.position);
        }
    }
}