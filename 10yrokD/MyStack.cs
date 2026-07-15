using System;
using System.Collections.Generic;

namespace GenericsPractical
{
    public class MyStack<T>
    {
        private readonly List<T> _items = new List<T>();

        public int Count => _items.Count;

        public void Push(T item)
        {
            _items.Add(item);
        }

        public T Pop()
        {
            if (_items.Count == 0)
                throw new InvalidOperationException("Стек порожній!");

            T item = _items[_items.Count - 1];
            _items.RemoveAt(_items.Count - 1);
            return item;
        }

        public T Peek()
        {
            if (_items.Count == 0)
                throw new InvalidOperationException("Стек порожній!");

            return _items[_items.Count - 1];
        }
    }
}