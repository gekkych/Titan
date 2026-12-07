using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.Entity.Spawner
{
    internal class EntityPool : IDisposable
    {
        private readonly Func<string, GameObject> _prefabs;
        private readonly int _growBy;
        private readonly Dictionary<string, Stack<GameObject>> _free = new();
        private readonly Dictionary<GameObject, string> _typeOf = new();
        private Transform _root;

        public int Count => _free.Values.Sum(a => a.Count);

        public EntityPool(Func<string, GameObject> prefabs, int growBy = 40)
        {
            _prefabs = prefabs;
            _growBy = Mathf.Max(1, growBy);
        }

        private Transform Root
        {
            get
            {
                if (!_root) _root = new GameObject("Pools").transform;
                return _root;
            }
        }

        public GameObject Get(string type)
        {
            if (!_free.TryGetValue(type, out var stack))
            {
                stack = new Stack<GameObject>();
                _free[type] = stack;
            }

            while (stack.Count > 0)
            {
                var go = stack.Pop();
                if (go) return go;
            }

            for (int i = 0; i < _growBy - 1; ++i)
            {
                stack.Push(Create(type));
            }

            return Create(type);
        }

        public void Release(GameObject go)
        {
            if (!go) return;
            if (!_typeOf.TryGetValue(go, out var type))
            {
                UnityEngine.Object.Destroy(go);
                return;
            }
            go.SetActive(false);
            go.transform.SetParent(Root, false);
            _free[type].Push(go);
        }

        private GameObject Create(string type)
        {
            var go = UnityEngine.Object.Instantiate(_prefabs(type), Root);
            go.SetActive(false);
            _typeOf[go] = type;
            return go;
        }
        
        public void Dispose()
        {
            if (_root) UnityEngine.Object.Destroy(_root.gameObject);
            _free.Clear();
            _typeOf.Clear();
        }
    }
}