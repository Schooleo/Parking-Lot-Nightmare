using System.Collections.Generic;
using UnityEngine;

namespace Assets.Features.Managers.Base
{
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private List<BaseManager> _managers;
        [SerializeField] private bool _shouldPersist = false;

        private void Awake()
        {
            foreach (BaseManager manager in _managers)
            {
                if (manager != null)
                {
                    manager.Initialize();
                }
            }

            if (_shouldPersist)
            {
                DontDestroyOnLoad(gameObject);
            }

            enabled = false;
        }
    }
}