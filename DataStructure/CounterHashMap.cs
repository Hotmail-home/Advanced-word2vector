using System;
using System.Collections.Generic;

namespace DataStructure
{
    public class CounterHashMap<K>
    {
        private readonly Dictionary<K, int> _map;

        public CounterHashMap()
        {
            _map = new Dictionary<K, int>();
        }

        public void Put(K key)
        {
            if (_map.ContainsKey(key))
            {
                _map[key]++;
            }
            else
            {
                _map[key] = 1;
            }
        }

        public int this[K key]
        {
            get
            {
                return _map.ContainsKey(key) ? _map[key] : 0;
            }
        }

        public ICollection<K> Keys
        {
            get
            {
                return _map.Keys;
            }
        }

        public int Count
        {
            get
            {
                return _map.Count;
            }
        }

        public bool ContainsKey(K key)
        {
            return _map.ContainsKey(key);
        }

        public int Get(K key)
        {
            return _map.ContainsKey(key) ? _map[key] : 0;
        }

        public void Remove(K key)
        {
            _map.Remove(key);
        }

        public void Clear()
        {
            _map.Clear();
        }
    }
}