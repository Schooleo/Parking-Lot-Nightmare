using Assets.Core.Enums;
using Assets.Features.Car.Scripts;
using Assets.Features.Level.Scripts;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Features.Board.Scripts
{
    [RequireComponent(typeof(Grid))]
    public class BoardView : MonoBehaviour
    {
        private Grid _grid;
        public Grid Grid => _grid;

        private Vector2 _boardSize;
        public Vector2 BoardSize => _boardSize;

        [SerializeField] private Vector2 _offsetPos;
        [SerializeField] private Vector2 _borderWidth = new(0.6f, 0.4f);
        [SerializeField] private Vector2 _borderOffset = new(0f, 0.185f);

        [SerializeField] private SpriteRenderer _boardBorder;
        [SerializeField] private SpriteRenderer _boardBG;

        [SerializeField] private Transform _carsRoot;
        [SerializeField] private GameObject _carPrefab;

        [SerializeField] private Transform _wallsRoot;
        [SerializeField] private GameObject _wallPrefab;

        public Dictionary<Vector3Int, CarController> Initialize(LevelDefinition level)
        {
            _grid = GetComponent<Grid>();
            Dictionary<Vector3Int, CarController> carsDict = new();

            SetBoardSize(level.Width, level.Height);
            for (int y = 0; y < _boardSize.y; y++)
            {
                for (int x = 0; x < _boardSize.x; x++)
                {
                    CellDefinition cell = level.GetCell(x, y);

                    if (cell == null || cell.CellType == CellType.None) continue;
                    if (cell.CellType == CellType.Car)
                    {
                        carsDict.Add(new(x, y), SpawnCar(new(x, y), cell.CarColor));
                    }
                    else
                    {
                        SpawnWall(new(x, y));
                    }
                }
            }

            return carsDict;
        }

        public void SetBoardSize(int width, int height)
        {
            _boardSize = new(width, height);

            transform.position = new(
                -BoardSize.x / 2f + _offsetPos.x,
                -BoardSize.y / 2f + _offsetPos.y,
                0f
            );

            _boardBG.transform.localPosition = -_borderOffset;
            _boardBorder.transform.position = _offsetPos + _borderOffset;

            _boardBG.size = BoardSize;
            _boardBorder.size = BoardSize + _borderWidth;
        }

        private CarController SpawnCar(Vector3Int cellPos, CarColor color)
        {
            Vector3 worldPos = _grid.GetCellCenterWorld(cellPos);
            worldPos.z = 0f;

            CarController car = Instantiate(
                _carPrefab,
                worldPos,
                Quaternion.identity,
                _carsRoot
            ).GetComponent<CarController>();

            car.SetColor(color);
            car.gameObject.name = "Car_" + new Vector2Int(cellPos.x, cellPos.y).ToString();

            return car;
        }

        private void SpawnWall(Vector3Int cellPos)
        {
            Vector3 worldPos = _grid.GetCellCenterWorld(cellPos);
            worldPos.z = 0f;

            Instantiate(
                _wallPrefab,
                worldPos,
                Quaternion.identity,
                _wallsRoot
            ).name = "Wall_" + ((Vector2Int)cellPos).ToString();
        }
    }
}