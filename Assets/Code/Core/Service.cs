using System;
using System.Collections.Generic;

namespace Code.Core
{
    public class Service : ILocator
    {
        private readonly Dictionary<Type, object> _services = new();

        public void Register<T>(T service)
        {
            _services.Add(typeof(T), service);
        }

        public T Get<T>()
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;
            throw new KeyNotFoundException($"No service of type {typeof(T)}");
        }

        public bool TryGet<T>(out T service)
        {
            if (_services.TryGetValue(typeof(T), out var instance))
            {
                service = (T)instance;
                return true;
            }
            service = default;
            return false;
        }
    }
}