using Assets.Core.Enums;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Features.Board.Scripts
{
    [RequireComponent(typeof(Grid))]
    public class BoardView : MonoBehaviour
    {
        private Grid _grid;
        public Vector2 BoardSize { get; private set; }

        [SerializeField] private Vector2 _offsetPos;

        [SerializeField] private Transform _carsRoot;
        [SerializeField] private GameObject _carPrefab;

        [SerializeField] private Transform _wallsRoot;
        [SerializeField] private GameObject _wallPrefab;

        private void Awake()
        {
            _grid = GetComponent<Grid>();
        }

        private void Start()
        {
            SetBoardSize(new(5, 5));

            SpawnBoardObject(_carPrefab, new(1, 2), _carsRoot);
            SpawnBoardObject(_carPrefab, new(2, 2), _carsRoot);
            SpawnBoardObject(_carPrefab, new(3, 2), _carsRoot);

            SpawnBoardBorders();
        }

        public void SetBoardSize(Vector2 size)
        {
            BoardSize = size;

            transform.position = new(
                -BoardSize.x / 2f + _offsetPos.x,
                -BoardSize.y / 2f + _offsetPos.y,
                0f
            );
        }

        private void SpawnGridObjects(CellType objType, List<Vector3Int> cells, Transform root)
        {
            GameObject prefab = GetPrefabFromType(objType);
            foreach (Vector3Int cell in cells)
            {
                SpawnBoardObject(prefab, cell, root);
            }
        }

        private void SpawnBoardBorders()
        {
            // Left Walls
            for (int i = 0; i < BoardSize.y; i++)
            {
                SpawnBoardObject(_wallPrefab, new(0, i), _wallsRoot);
            }

            // Right Walls
            for (int i = 0; i < BoardSize.y; i++)
            {
                SpawnBoardObject(_wallPrefab, new((int)(BoardSize.x - 1), i), _wallsRoot);
            }

            // Back Walls
            for (int i = 1; i < BoardSize.x - 1; i++)
            {
                SpawnBoardObject(_wallPrefab, new(i, (int)(BoardSize.y - 1)), _wallsRoot);
            }
        }

        private GameObject GetPrefabFromType(CellType type)
        {
            return type switch
            {
                CellType.Car => _carPrefab,
                CellType.Wall => _wallPrefab,
                _ => null,
            };
        }

        private void SpawnBoardObject(GameObject prefab, Vector3Int cellPos, Transform root)
        {
            if (cellPos.x < 0 || cellPos.x >= BoardSize.x
                || cellPos.y < 0 || cellPos.y >= BoardSize.y)
            {
                Debug.LogWarning("[BoardView] Out of index spawning! Object: " + prefab.name + "; Pos: " + cellPos);
                return;
            }

            Instantiate(
                prefab,
                _grid.GetCellCenterWorld(cellPos),
                Quaternion.identity,
                root
            );
        }
    }
}