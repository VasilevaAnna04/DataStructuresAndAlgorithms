using System;
using System.Text;

namespace DataStructuresAndAlgorithms
{
    public class SinglyLinkedListNode<K, T> where K : IComparable where T : IComparable
    {
        public K Key { get; }
        public T Value { get; set; }
        public SinglyLinkedListNode<K, T> Next { get; set; }

        public SinglyLinkedListNode(K key, T value)
        {
            Key = key;
            Value = value;
            Next = null;
        }

        public override string ToString() => $"(Key={Key}, Value={Value})";
    }

    public class SinglyLinkedList<K, T> where K : IComparable where T : IComparable
    {
        private SinglyLinkedListNode<K, T> _head;
        private SinglyLinkedListNode<K, T> _tail;
        private int _count;

        public SinglyLinkedListNode<K, T> Head => _head;
        public SinglyLinkedListNode<K, T> Tail => _tail;
        public int Count => _count;

        public SinglyLinkedList()
        {
            _head = _tail = null;
            _count = 0;
        }

        public void AddFirst(K key, T value)
        {
            SinglyLinkedListNode<K, T> newNode = new SinglyLinkedListNode<K, T>(key, value)
            {
                Next = _head
            };

            _head = newNode;

            if (_tail == null)
                _tail = newNode;

            _count++;
        }

        public void AddLast(K key, T value)
        {
            SinglyLinkedListNode<K, T> newNode = new SinglyLinkedListNode<K, T>(key, value);

            if (_head == null)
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

        public bool InsertBefore(K targetKey, K newKey, T newValue)
        {
            if (_head == null)
                return false;

            if (_head.Key.Equals(targetKey))
            {
                AddFirst(newKey, newValue);
                return true;
            }

            SinglyLinkedListNode<K, T> current = _head;
            SinglyLinkedListNode<K, T> previous = null;

            while (current != null && !current.Key.Equals(targetKey))
            {
                previous = current;
                current = current.Next;
            }

            if (current == null)
                return false;

            SinglyLinkedListNode<K, T> newNode = new SinglyLinkedListNode<K, T>(newKey, newValue)
            {
                Next = current
            };

            previous.Next = newNode;
            _count++;
            return true;
        }

        public bool InsertAfter(K targetKey, K newKey, T newValue)
        {
            SinglyLinkedListNode<K, T> current = _head;

            while (current != null && !current.Key.Equals(targetKey))
                current = current.Next;

            if (current == null)
                return false;

            SinglyLinkedListNode<K, T> newNode = new SinglyLinkedListNode<K, T>(newKey, newValue)
            {
                Next = current.Next
            };

            current.Next = newNode;

            if (current == _tail)
                _tail = newNode;

            _count++;
            return true;
        }

        public bool Remove(K key)
        {
            if (_head == null)
                return false;

            if (_head.Key.Equals(key))
            {
                _head = _head.Next;

                if (_head == null)
                    _tail = null;

                _count--;
                return true;
            }

            SinglyLinkedListNode<K, T> current = _head;
            SinglyLinkedListNode<K, T> previous = null;

            while (current != null && !current.Key.Equals(key))
            {
                previous = current;
                current = current.Next;
            }

            if (current == null)
                return false;

            previous.Next = current.Next;

            if (current == _tail)
                _tail = previous;

            _count--;
            return true;
        }

        public SinglyLinkedListNode<K, T> Find(K key)
        {
            SinglyLinkedListNode<K, T> current = _head;

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return current;

                current = current.Next;
            }

            return null;
        }

        public bool ContainsKey(K key) => Find(key) != null;

        public bool ContainsValue(T value)
        {
            SinglyLinkedListNode<K, T> current = _head;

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
            SinglyLinkedListNode<K, T> current = _head;

            while (current != null)
            {
                sb.Append(current.Value).Append(" → ");
                current = current.Next;
            }

            sb.Append("null");
            return sb.ToString();
        }
    }
}