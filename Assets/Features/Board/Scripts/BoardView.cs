using Assets.Core.Enums;
using Assets.Features.Car.Scripts;
using Assets.Features.Level.Scripts;
using Assets.Features.Managers.Scripts;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Features.Board.Scripts
{
    [RequireComponent(typeof(Grid))]
    public class BoardView : MonoBehaviour
    {
        private Grid _grid;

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

        public void Initialize(LevelDefinition level)
        {
            _grid = GetComponent<Grid>();

            SetBoardSize(level.Width, level.Height);
            for (int y = 0; y < _boardSize.y; y++)
            {
                for (int x = 0; x < _boardSize.x; x++)
                {
                    CellDefinition cell = level.GetCell(x, y);

                    if (cell == null || cell.CellType == CellType.None) continue;
                    if (cell.CellType == CellType.Car)
                    {
                        SpawnCar(new(x, y), cell.CarColor);
                    }
                    else
                    {
                        SpawnWall(new(x, y));
                    }
                }
            }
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

        private void SpawnCar(Vector3Int cellPos, CarColor color)
        {
            CarController car = Instantiate(
                _carPrefab,
                _grid.GetCellCenterWorld(cellPos),
                Quaternion.identity,
                _carsRoot
            ).GetComponent<CarController>();

            car.SetColor(color);
        }

        private void SpawnWall(Vector3Int cellPos)
        {
            Instantiate(
                _wallPrefab,
                _grid.GetCellCenterWorld(cellPos),
                Quaternion.identity,
                _wallsRoot
            );
        }
    }
}