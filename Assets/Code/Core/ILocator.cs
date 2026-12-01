using UnityEngine;

namespace Code.Core
{
    public interface ILocator
    {
        public void Register<T>(T service);
        public T Get<T>();
        public bool TryGet<T>(out T service);
    }
}