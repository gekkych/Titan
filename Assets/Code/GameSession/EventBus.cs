using System;
using System.Collections.Generic;

namespace Code.GameSession
{
    public class EventBus
    {
        private readonly Dictionary<Type, Delegate> _events = new();

        public void Subscribe<T>(Action<T> callback)
        {
            var type = typeof(T);

            if (_events.TryGetValue(type, out var ex))
            {
                _events[type] = Delegate.Combine(ex, callback);
            }
            else
            {
                _events[type] = callback;
            }
        }

        public void Unsubscribe<T>(Action<T> callback)
        {
            var type = typeof(T);
            
            if (!_events.TryGetValue(type, out var ex)) return;
            var updated = Delegate.Remove(ex, callback);
            
            if (updated == null) _events.Remove(type);
            else _events[type] = updated;
        }
        
        public void Emit<T>(T data)
        {
            var type = typeof(T);

            if (_events.TryGetValue(type, out var ex))
            {
                (ex as Action<T>)?.Invoke(data);
                UnityEngine.Debug.Log("Emitted: " + data);
            }
        }
    }
}