using Assets.Core.Enums;
using UnityEngine;

namespace Assets.Features.Car.Scripts
{
    [CreateAssetMenu(fileName = "Data_Car", menuName = "Game Data/Car Data", order = 1)]
    public class CarDefinition : ScriptableObject
    {
        [Header("Car Configurations")]
        [SerializeField] private float _baseSpeed = 10f;
        public float BaseSpeed => _baseSpeed;

        [Header("Car Colors")]
        [SerializeField] private Color _defaultTone = Color.gray;
        [SerializeField] private Color _redTone = Color.red;
        [SerializeField] private Color _blueTone = Color.darkBlue;
        [SerializeField] private Color _greenTone = Color.darkOliveGreen;
        [SerializeField] private Color _yellowTone = Color.softYellow;
        [SerializeField] private Color _purpleTone = Color.rebeccaPurple;

        public Color GetColorEnum(CarColor color)
        {
            return (color) switch
            {
                CarColor.Red => _redTone,
                CarColor.Blue => _blueTone,
                CarColor.Green => _greenTone,
                CarColor.Yellow => _yellowTone,
                CarColor.Purple => _purpleTone,
                _ => _defaultTone
            };
        }
    }
}