using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace DataStructuresAndAlgorithms
{
    public class LinkedStack<K, T> : IEnumerable<T> where K : IComparable where T : IComparable
    {
        private class StackNode
        {
            public K Key { get; }
            public T Value { get; }
            public StackNode Next { get; set; }

            public StackNode(K key, T value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private StackNode _top;
        private int _count;
        private readonly int _maxSize;

        public int Count => _count;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == _maxSize;

        public LinkedStack(int maxSize = int.MaxValue)
        {
            _maxSize = maxSize;
            _top = null;
            _count = 0;
        }

        public void Push(K key, T value)
        {
            if (IsFull)
                throw new InvalidOperationException("Stack is full");

            StackNode newNode = new StackNode(key, value)
            {
                Next = _top
            };

            _top = newNode;
            _count++;
        }

        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            T value = _top.Value;
            _top = _top.Next;
            _count--;

            return value;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            return _top.Value;
        }

        public bool Contains(T value)
        {
            StackNode current = _top;

            while (current != null)
            {
                if (current.Value.Equals(value))
                    return true;

                current = current.Next;
            }

            return false;
        }

        public void Clear()
        {
            _top = null;
            _count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            StackNode current = _top;

            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            StackNode current = _top;

            while (current != null)
            {
                sb.Append(current.Value);

                if (current.Next != null)
                {
                    sb.Append(" ");  
                }

                current = current.Next;
            }

            return sb.ToString().Trim();
        }
    }
}