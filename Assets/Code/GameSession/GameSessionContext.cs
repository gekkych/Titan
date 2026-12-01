using System;
using System.Collections.Generic;
using Code.Core;
using Component = UnityEngine.Component;

namespace Code.GameSession
{
    public class GameSessionContext : ILocator
    {
        private readonly Dictionary<Type, object> _context = new();
        public Service Service { get; }

        public GameSessionContext(Service s)
        {
            Service = s;
        }
        
        public void Register<T>(T service) 
        {
            _context.Add(typeof(T), service);
        }

        public T Get<T>() 
        {
            if (_context.TryGetValue(typeof(T), out var service)) return (T)service;
            if (Service.TryGet<T>(out var s)) return s;
            throw new KeyNotFoundException($"No service of type {typeof(T)}");
        }

        public bool TryGet<T>(out T service) 
        {
            if (_context.TryGetValue(typeof(T), out var instance))
            {
                service = (T)instance;
                return true;
            }

            if (Service.TryGet<T>(out var instance2))
            {
                service = instance2;
                return true;
            }  
            service = default;
            return false;
        }
    }
}