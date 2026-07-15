using System;
using System.Collections.Generic;

namespace GenericsPractical
{
    public class MyQueue<T>
    {
        private readonly Queue<T> _items = new Queue<T>();

        public int Count => _items.Count;

        public void Enqueue(T item)
        {
            _items.Enqueue(item);
        }

        public T Dequeue()
        {
            if (_items.Count == 0)
                throw new InvalidOperationException("Черга порожня!");

            return _items.Dequeue();
        }

        public T Peek()
        {
            if (_items.Count == 0)
                throw new InvalidOperationException("Черга порожня!");

            return _items.Peek();
        }
    }
}