using Assets.Core.Enums;
using Assets.Features.Car.Scripts;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Features.MatchBar.Scripts
{
    public class MatchBarModel
    {
        private List<CarController> _matchCars;
        private Grid _grid;

        public MatchBarModel(int capacity, Grid grid)
        {
            _matchCars = new()
            {
                Capacity = capacity
            };
            _grid = grid;
        }

        public int BarCount => _matchCars.Count;
        public event Action BarFull;

        public int TryInsertCar(CarController car)
        {
            if (_matchCars.Count >= _matchCars.Capacity || _matchCars.Contains(car))
            {
                BarFull?.Invoke();
                return -1;
            }

            bool hasColor = false;
            int lastColorIdx = -1;
            for (int i = 0; i < _matchCars.Count; i++)
            {
                if (_matchCars[i].Color == car.Color)
                {
                    hasColor = true;
                    lastColorIdx = i;
                }
            }

            if (hasColor == false 
                || lastColorIdx >= _matchCars.Count - 1
                || _matchCars[lastColorIdx + 1] == null)
            {
                _matchCars.Add(car);
                return _matchCars.Count - 1;
            }
            else if (hasColor == true)
            {
                _matchCars.Insert(lastColorIdx + 1, car);
                return lastColorIdx + 1;
            }

            return -1;
        }

        public List<CarController> TryMatch()
        {
            Dictionary<CarColor, int> colorCount = new();
            Dictionary<CarColor, List<CarController>> listCarsByColor = new();

            foreach (CarController car in _matchCars)
            {
                if (colorCount.ContainsKey(car.Color) == false)
                {
                    colorCount.Add(car.Color, 1);
                    listCarsByColor.Add(car.Color, new List<CarController>() { car });
                }
                else
                {
                    colorCount[car.Color]++;
                    listCarsByColor[car.Color].Add(car);
                }
            }

            foreach (KeyValuePair<CarColor, int> count in colorCount)
            {
                if (count.Value >= 3)
                {
                    listCarsByColor[count.Key].ForEach(car => _matchCars.Remove(car));
                    return listCarsByColor[count.Key];
                }
            }

            return null;
        }

        public Dictionary<CarController, Vector3> GetNewCarPositions(int startIdx)
        {
            if (startIdx < 0 || startIdx >= _matchCars.Count) return null;

            Dictionary<CarController, Vector3> newPos = new();
            for (int i = startIdx; i < _matchCars.Count; i++)
            {
                newPos.Add(_matchCars[i], _grid.GetCellCenterWorld(new(i, 0)));
            }

            return newPos;
        }
    }
}