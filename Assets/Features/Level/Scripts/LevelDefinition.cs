using UnityEngine;

namespace Assets.Features.Level.Scripts
{
    [CreateAssetMenu(fileName = "Level_NN", menuName = "Level/Level Definition", order = 0)]
    public class LevelDefinition : ScriptableObject
    {
        [SerializeField] private int _index = 0;
        public int Index => _index;

        [SerializeField] private int _width = 0;
        public int Width => _width;

        [SerializeField] private int _height = 0;
        public int Height => _height;

        [SerializeField] private int _barCapacity = 3;
        public int BarCapacity => _barCapacity;

        [SerializeField] private CellDefinition[] _cells = new CellDefinition[0];

        public CellDefinition GetCell(int x, int y)
        {
            return _cells[y * _width + x];
        }
    }
}