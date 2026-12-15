using UnityEngine;

namespace Assets.Features.Managers.Base
{
    public abstract class BaseManager : MonoBehaviour
    {
        public virtual void Initialize() { }
    }

    public abstract class BaseManager<T> : BaseManager where T : BaseManager
    {
        public static T Instance { get; private set; }

        public override void Initialize()
        {
            base.Initialize();

            if (Instance == null)
            {
                Instance = this as T;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}