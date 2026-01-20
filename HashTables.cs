using System;
using System.Collections.Generic;
using System.Linq;

namespace DataStructuresAndAlgorithms
{
    public class HashItem<K, T>
    {
        public K Key { get; set; }
        public T Value { get; set; }

        public HashItem(K key, T value)
        {
            Key = key;
            Value = value;
        }

        public HashItem()
        {
            Key = default;
            Value = default;
        }

        public override string ToString() => $"(Key={Key}, Value={Value})";
    }

    public class ChainedHashTable<K, T> where K : IComparable where T : IComparable
    {
        private List<HashItem<K, T>>[] _buckets;
        public int Size { get; private set; }
        public int Count { get; private set; }

        public ChainedHashTable(int size)
        {
            Size = size;
            _buckets = new List<HashItem<K, T>>[size];

            for (int i = 0; i < size; i++)
                _buckets[i] = new List<HashItem<K, T>>();

            Count = 0;
        }

        private int GetIndex(K key) => Math.Abs(key.GetHashCode()) % Size;

        public void Add(K key, T value)
        {
            int index = GetIndex(key);

            foreach (HashItem<K, T> item in _buckets[index])
            {
                if (key.CompareTo(item.Key) == 0)
                {
                    item.Value = value;
                    return;
                }
            }

            _buckets[index].Add(new HashItem<K, T>(key, value));
            Count++;
        }

        public bool Remove(K key)
        {
            int index = GetIndex(key);
            var item = _buckets[index].FirstOrDefault(i => i.Key.CompareTo(key) == 0);

            if (item != null)
            {
                _buckets[index].Remove(item);
                Count--;
                return true;
            }

            return false;
        }

        public HashItem<K, T> Find(K key)
        {
            int index = GetIndex(key);
            return _buckets[index].FirstOrDefault(item => item.Key.CompareTo(key) == 0);
        }

        public HashItem<K, T>[] ToArray()
        {
            List<HashItem<K, T>> items = new List<HashItem<K, T>>();

            foreach (var bucket in _buckets)
                items.AddRange(bucket);

            return items.ToArray();
        }

        public void Resize(int newSize)
        {
            var oldItems = ToArray();
            Size = newSize;

            _buckets = new List<HashItem<K, T>>[newSize];

            for (int i = 0; i < newSize; i++)
                _buckets[i] = new List<HashItem<K, T>>();

            Count = 0;

            foreach (var item in oldItems)
                Add(item.Key, item.Value);
        }

        public void Clear()
        {
            for (int i = 0; i < Size; i++)
                _buckets[i].Clear();

            Count = 0;
        }
    }

    public class OpenAddressingHashTable<K, T> where K : IComparable where T : IComparable
    {
        private HashItem<K, T>[] _table;
        public int Size { get; private set; }
        public int Count { get; private set; }

        public OpenAddressingHashTable(int size)
        {
            Size = size;
            _table = new HashItem<K, T>[size];
            Count = 0;
        }

        private int GetIndex(K key) => Math.Abs(key.GetHashCode()) % Size;

        private int FindIndex(K key)
        {
            int startIndex = GetIndex(key);

            for (int i = startIndex; i < Size; i++)
            {
                if (_table[i] == null || _table[i].Key.CompareTo(default(K)) == 0)
                    return -1;

                if (_table[i].Key.CompareTo(key) == 0)
                    return i;
            }

            for (int i = 0; i < startIndex; i++)
            {
                if (_table[i] == null || _table[i].Key.CompareTo(default(K)) == 0)
                    return -1;

                if (_table[i].Key.CompareTo(key) == 0)
                    return i;
            }

            return -1;
        }

        public void Add(K key, T value)
        {
            if (Count == Size)
                Resize(Size * 2);

            int existingIndex = FindIndex(key);

            if (existingIndex != -1)
            {
                _table[existingIndex].Value = value;
                return;
            }

            int index = GetIndex(key);

            if (_table[index] == null || _table[index].Key.CompareTo(default(K)) == 0)
            {
                _table[index] = new HashItem<K, T>(key, value);
                Count++;
                return;
            }

            for (int i = index + 1; i < Size; i++)
            {
                if (_table[i] == null || _table[i].Key.CompareTo(default(K)) == 0)
                {
                    _table[i] = new HashItem<K, T>(key, value);
                    Count++;
                    return;
                }
            }

            for (int i = 0; i < index; i++)
            {
                if (_table[i] == null || _table[i].Key.CompareTo(default(K)) == 0)
                {
                    _table[i] = new HashItem<K, T>(key, value);
                    Count++;
                    return;
                }
            }
        }

        public bool Remove(K key)
        {
            int index = FindIndex(key);

            if (index == -1)
                return false;

            _table[index] = null;
            Count--;
            RehashFrom(index);

            return true;
        }

        public HashItem<K, T> Find(K key)
        {
            int index = FindIndex(key);
            return index != -1 ? _table[index] : null;
        }

        public HashItem<K, T>[] ToArray()
        {
            List<HashItem<K, T>> items = new List<HashItem<K, T>>();

            foreach (var item in _table)
            {
                if (item != null)
                    items.Add(item);
            }

            return items.ToArray();
        }

        public void Resize(int newSize)
        {
            var oldItems = ToArray();
            _table = new HashItem<K, T>[newSize];
            Size = newSize;
            Count = 0;

            foreach (var item in oldItems)
                Add(item.Key, item.Value);
        }

        private void RehashFrom(int startIndex)
        {
            int nextIndex = (startIndex + 1) % Size;

            while (_table[nextIndex] != null)
            {
                var item = _table[nextIndex];
                _table[nextIndex] = null;
                Count--;
                Add(item.Key, item.Value);
                nextIndex = (nextIndex + 1) % Size;
            }
        }

        public void Clear()
        {
            for (int i = 0; i < Size; i++)
                _table[i] = null;

            Count = 0;
        }
    }
}