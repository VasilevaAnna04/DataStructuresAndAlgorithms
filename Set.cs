using System;
using System.Collections.Generic;

namespace DataStructuresAndAlgorithms
{
    public class ArraySet<T> where T : IComparable
    {
        private T[] _data;
        private int _count;
        private readonly int _capacity;

        public int Count => _count;
        public int Capacity => _capacity;

        public T this[int index]
        {
            get => index >= 0 && index < _count ? _data[index] : default;
        }

        public ArraySet(int capacity)
        {
            _capacity = capacity > 0 ? capacity : 4;
            _data = new T[_capacity];
            _count = 0;
        }

        private int FindIndex(T value)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_data[i].Equals(value))
                    return i;
            }
            return -1;
        }

        public bool Contains(T value) => FindIndex(value) >= 0;

        public void Add(T value)
        {
            if (Contains(value))
                return;

            if (_count < _capacity)
            {
                _data[_count++] = value;
            }
            else
            {
                T[] newArray = new T[_capacity * 2];
                Array.Copy(_data, newArray, _count);
                _data = newArray;
                _data[_count++] = value;
            }
        }

        public bool Remove(T value)
        {
            int index = FindIndex(value);

            if (index >= 0)
            {
                for (int i = index; i < _count - 1; i++)
                    _data[i] = _data[i + 1];

                _data[--_count] = default;
                return true;
            }

            return false;
        }

        public ArraySet<T> Union(ArraySet<T> other)
        {
            ArraySet<T> result = new ArraySet<T>(_count + other._count);

            for (int i = 0; i < _count; i++)
                result.Add(_data[i]);

            for (int i = 0; i < other._count; i++)
                result.Add(other._data[i]);

            return result;
        }

        public ArraySet<T> Intersection(ArraySet<T> other)
        {
            ArraySet<T> result = new ArraySet<T>(Math.Min(_count, other._count));

            for (int i = 0; i < _count; i++)
            {
                if (other.Contains(_data[i]))
                    result.Add(_data[i]);
            }

            return result;
        }

        public ArraySet<T> Difference(ArraySet<T> other)
        {
            ArraySet<T> result = new ArraySet<T>(_count);

            for (int i = 0; i < _count; i++)
            {
                if (!other.Contains(_data[i]))
                    result.Add(_data[i]);
            }

            return result;
        }

        public List<ArraySet<T>> GetSubsets(int size)
        {
            List<ArraySet<T>> result = new List<ArraySet<T>>();
            GenerateSubsets(new ArraySet<T>(size), 0, result, size);
            return result;
        }

        private void GenerateSubsets(ArraySet<T> current, int start, List<ArraySet<T>> result, int size)
        {
            if (current.Count == size)
            {
                result.Add(current);
                return;
            }

            for (int i = start; i < _count; i++)
            {
                ArraySet<T> newSet = new ArraySet<T>(size);

                for (int j = 0; j < current.Count; j++)
                    newSet.Add(current[j]);

                newSet.Add(_data[i]);
                GenerateSubsets(newSet, i + 1, result, size);
            }
        }

        public override string ToString()
        {
            if (_count == 0)
                return "{}";

            string result = "{";

            for (int i = 0; i < _count - 1; i++)
                result += _data[i] + ", ";

            result += _data[_count - 1] + "}";
            return result;
        }

        public static ArraySet<T> operator +(ArraySet<T> a, ArraySet<T> b) => a.Union(b);
        public static ArraySet<T> operator *(ArraySet<T> a, ArraySet<T> b) => a.Intersection(b);
        public static ArraySet<T> operator -(ArraySet<T> a, ArraySet<T> b) => a.Difference(b);
    }
}