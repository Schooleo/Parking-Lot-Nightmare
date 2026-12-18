using Assets.Core.Enums;
using UnityEngine;

namespace Assets.Features.Level.Scripts
{
    [CreateAssetMenu(fileName = "Cell_Type", menuName = "Level/Cell Definition", order = 1)]
    public class CellDefinition : ScriptableObject
    {
        [SerializeField] private CellType _cellType;
        public CellType CellType => _cellType;

        [SerializeField] private CarColor _carColor;
        public CarColor CarColor => _carColor;

        [SerializeField] private Sprite _sprite;
        public Sprite Sprite => _sprite;
    }
}