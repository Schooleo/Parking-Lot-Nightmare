using Assets.Core.Enums;
using Assets.Features.Level.Scripts;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Features.Board.Scripts
{
    public struct Cell
    {
        public CellDefinition definition;
        public bool moveable;
    }

    public class BoardModel
    {
        private int _width;
        private int _height;
        private Grid _grid;

        private Cell[] _cells;
        private int[] _distanceField;

        public event Action<Vector3Int, List<Vector2>> OnCarMoveable;

        public BoardModel(LevelDefinition level, Grid grid)
        {
            _width = level.Width;
            _height = level.Height;
            _grid = grid;

            _cells = new Cell[_width * _height];
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    _cells[y * _width + x] = new Cell()
                    {
                        definition = level.GetCell(x, y),
                        moveable = false
                    };
                }
            }

            _distanceField = new int[_width * _height];
            Array.Fill(_distanceField, -1);
        }

        public void CalculateDistance()
        {
            Queue<Vector3Int> frontier = new();
            List<Vector3Int> explored = new();
            List<Vector3Int> moveableCars = new();

            for (int x = 0; x < _width; x++)
            {
                if (_cells[x].definition == null)
                {
                    frontier.Enqueue(new(x, 0));
                    _distanceField[x] = 0;
                }
                else if (_cells[x].definition.CellType == CellType.Car)
                {
                    moveableCars.Add(new(x, 0));
                }

                explored.Add(new(x, 0));
            }

            while (frontier.Count > 0)
            {
                Vector3Int cell = frontier.Dequeue();
                int distance = _distanceField[cell.y * _width + cell.x];

                List<Vector3Int> neighbors = GetValidNeighbors(cell.x, cell.y, explored);
                foreach (Vector3Int neighbor in neighbors)
                {
                    CellDefinition def = _cells[neighbor.y  * _width + neighbor.x].definition;
                    if (def == null)
                    {
                        _distanceField[neighbor.y * _width + neighbor.x] = distance + 1;

                        frontier.Enqueue(neighbor);
                        explored.Add(new(neighbor.x, neighbor.y));
                    }
                    else if (def.CellType == CellType.Car)
                    {
                        moveableCars.Add(new(neighbor.x, neighbor.y));
                    }
                }
            }

            foreach (Vector3Int carPos in moveableCars)
            {
                _cells[carPos.y * _width + carPos.x].moveable = true;
                OnCarMoveable?.Invoke(
                    carPos, FindPathToExit(carPos)
                );
            }
        }

        private void PrintDistanceField()
        {
            for (int y = _height - 1; y >= 0; y--)
            {
                string row = y.ToString() + ": ";
                for (int x = 0; x < _width; x++)
                {
                    row += _distanceField[y * _width + x].ToString();
                    row += x == _width - 1 ? "" : ", ";
                }
                Debug.Log(row);
            }
        }

        private List<Vector3Int> GetValidNeighbors(int x, int y, List<Vector3Int> explored)
        {
            List<Vector3Int> neighbors = new();

            if (IsInBounds(x + 1, y) && explored.Contains(new(x + 1, y)) == false) 
            {
                neighbors.Add(new(x + 1, y));
            }

            if (IsInBounds(x - 1, y) && explored.Contains(new(x - 1, y)) == false)
            {
                neighbors.Add(new(x - 1, y));
            }

            if (IsInBounds(x, y + 1) && explored.Contains(new(x, y + 1)) == false)
            {
                neighbors.Add(new(x, y + 1));
            }

            if (IsInBounds(x, y - 1) && explored.Contains(new(x, y - 1)) == false)
            {
                neighbors.Add(new(x, y - 1));
            }

            return neighbors;
        }

        private List<Vector3Int> GetValidNeighbors(int x, int y)
        {
            List<Vector3Int> neighbors = new();

            if (IsInBounds(x + 1, y))
            {
                neighbors.Add(new(x + 1, y));
            }

            if (IsInBounds(x - 1, y))
            {
                neighbors.Add(new(x - 1, y));
            }

            if (IsInBounds(x, y + 1))
            {
                neighbors.Add(new(x, y + 1));
            }

            if (IsInBounds(x, y - 1))
            {
                neighbors.Add(new(x, y - 1));
            }

            return neighbors;
        }

        private bool IsInBounds(int x, int y)
        {
            return x >= 0 && x < _width && y >= 0 && y < _height;
        }

        public bool MoveCar(int x, int y)
        {
            if (IsCarMoveable(x, y) == false) return false;

            _cells[y * _width + x].definition = null;
            _cells[y * _width + x].moveable = false;

            return true;
        }

        private bool IsCarMoveable(int x, int y)
        {
            if (IsInBounds(x, y) && _cells[y * _width + x].definition 
                && _cells[y * _width + x].definition.CellType == CellType.Car)
            {
                return _cells[y * _width + x].moveable;
            }
            return false;
        }

        private List<Vector2> FindPathToExit(Vector3Int carPos)
        {
            Vector3Int currentPos = carPos;
            List<Vector2> path = new();

            do
            {
                Vector3Int? next = GetLowestCostNeighbor(currentPos.x, currentPos.y);
                if (next != null)
                {
                    currentPos = new(next.Value.x, next.Value.y);
                    path.Add(_grid.GetCellCenterWorld(next.Value));
                }
            }
            while (_distanceField[currentPos.y * _width + currentPos.x] > 0) ;

            path.Add(_grid.GetCellCenterWorld(currentPos + Vector3Int.down));

            return path;
        }

        private Vector3Int? GetLowestCostNeighbor(int x, int y)
        {
            if (y == 0) return null;

            List<Vector3Int> neighbors = GetValidNeighbors(x, y);

            Vector3Int? res = null;
            float minDist = Mathf.Infinity;

            foreach (Vector3Int neighbor in neighbors)
            {
                int dist = _distanceField[neighbor.y * _width + neighbor.x];
                if (dist >= 0 && dist < minDist)
                {
                    res = neighbor;
                    minDist = dist;
                }
            }

            return res;
        }
    }
}