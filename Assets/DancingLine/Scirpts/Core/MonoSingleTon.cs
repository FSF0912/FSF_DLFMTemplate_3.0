using UnityEngine;

namespace DancingLine.Core
{
    public class MonoSingleTon<T> : MonoBehaviour where T : MonoSingleTon<T>
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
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