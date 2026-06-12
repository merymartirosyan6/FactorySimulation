using System;
using System.Collections.Generic;
using System.Text;

namespace FactorySimulation.Models
{
    public enum ItemType { A = 0, B = 1, C = 2 }
    public enum ItemStatus { Created, Passed, Failed, Stored, Stocked }

    public class Item
    {
        public int Id { get; init; }
        public ItemType Type { get; init; }
        public ItemStatus Status { get; set; }
        public int TimestampCreated { get; init; }

        public Item(int id, ItemType type, int currentTick)
        {
            Id = id;
            Type = type;
            Status = ItemStatus.Created;
            TimestampCreated = currentTick;
        }
    }
}
