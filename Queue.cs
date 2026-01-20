using System;
using System.Text;

namespace DataStructuresAndAlgorithms
{
    public class LinkedQueue<K, T> where K : IComparable where T : IComparable
    {
        private class QueueNode
        {
            public K Key { get; }
            public T Value { get; }
            public QueueNode Next { get; set; }

            public QueueNode(K key, T value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private QueueNode _head;
        private QueueNode _tail;
        private int _count;

        public bool IsEmpty => _count == 0;
        public int Count => _count;
        public T First => !IsEmpty ? _head.Value : throw new InvalidOperationException("Queue is empty");
        public void Enqueue(K key, T value)
        {
            QueueNode newNode = new QueueNode(key, value);

            if (IsEmpty)
            {
                _head = _tail = newNode;
            }
            else
            {
                _tail.Next = newNode;
                _tail = newNode;
            }

            _count++;
        }

        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            T value = _head.Value;
            _head = _head.Next;

            if (_head == null)
                _tail = null;

            _count--;
            return value;
        }

        public bool Contains(T value)
        {
            QueueNode current = _head;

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
            _head = _tail = null;
            _count = 0;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            QueueNode current = _head;

            while (current != null)
            {
                sb.Append(current.Value).Append(" ");
                current = current.Next;
            }

            return sb.ToString().Trim();
        }
    }
}