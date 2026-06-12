using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using FactorySimulation.Models;

namespace FactorySimulation.Components
{
    public class OrderLine
    {
        private readonly Queue _buffer = new Queue();
        public int Capacity { get; init; }

        public OrderLine(int capacity)
        {
            Capacity = capacity;
        }

        public int Count => _buffer.Count;
        public bool IsFull => _buffer.Count >= Capacity;

        public bool TryEnqueue(Item item)
        {
            if (IsFull) return false;
            _buffer.Enqueue(item);
            return true;
        }

        public bool TryDequeue(out Item item)
        {
            item = null;
            if (_buffer.Count == 0) return false;

            item = (Item)_buffer.Dequeue();
            return true;
        }
    }
}
