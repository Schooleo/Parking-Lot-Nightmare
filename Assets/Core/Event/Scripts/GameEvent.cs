using System;
using UnityEngine;

namespace Assets.Core.Event.Scripts
{
    [CreateAssetMenu(fileName = "EV_GameEvent", menuName = "Game Data/Game Event", order = 0)]
    public class GameEvent : ScriptableObject
    {
        public event Action Raised;

        public void Raise()
        {
            Raised?.Invoke();
        }
    }
}