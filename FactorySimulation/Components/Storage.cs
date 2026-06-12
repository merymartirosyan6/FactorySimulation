using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using FactorySimulation.Models;

namespace FactorySimulation.Components
{
    public class Storage
    {
        private readonly ArrayList[] _inventory = new ArrayList[3];
        public int CapacityPerType { get; init; }

        public Storage(int capacityPerType)
        {
            CapacityPerType = capacityPerType;
            for (int i = 0; i < _inventory.Length; i++)
            {
                _inventory[i] = new ArrayList();
            }
        }

        public int GetCount(ItemType type)
        {
            return _inventory[(int)type].Count;
        }

        public bool TryAddItem(Item item)
        {
            ArrayList targetBay = _inventory[(int)item.Type];
            if (targetBay.Count >= CapacityPerType) return false;

            item.Status = ItemStatus.Stored;
            targetBay.Add(item);
            return true;
        }

        public ArrayList ExtractBatch(ItemType type, int maxCount)
        {
            ArrayList targetBay = _inventory[(int)type];
            int countToMove = Math.Min(maxCount, targetBay.Count);

            ArrayList batch = new ArrayList();
            if (countToMove == 0) return batch;

            for (int i = 0; i < countToMove; i++)
            {
                batch.Add(targetBay[0]);
                targetBay.RemoveAt(0);
            }

            return batch;
        }
    }
}
