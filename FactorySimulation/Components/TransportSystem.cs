using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using FactorySimulation.Models;

namespace FactorySimulation.Components
{
    public class TransportSystem
    {
        public int ArrivalInterval { get; init; }
        public int Capacity { get; init; }

        private readonly ArrayList[] _stock = new ArrayList[3];
        public int StockCapacityPerType { get; init; }

        public TransportSystem(int arrivalInterval, int capacity, int stockCapacityPerType)
        {
            ArrivalInterval = arrivalInterval;
            Capacity = capacity;
            StockCapacityPerType = stockCapacityPerType;

            for (int i = 0; i < _stock.Length; i++)
            {
                _stock[i] = new ArrayList();
            }
        }

        public int GetStockCount(ItemType type)
        {
            return _stock[(int)type].Count;
        }

        public void ExecuteTransport(int currentTick, Storage storage)
        {
            if (currentTick == 0 || currentTick % ArrivalInterval != 0) return;

            int spaceLeft = Capacity;
            Console.WriteLine($"[Tick {currentTick}] Transport Car arrived at warehouse loading bay.");

            for (int i = 0; i < 3; i++)
            {
                if (spaceLeft <= 0) break;

                ItemType type = (ItemType)i;
                int maxAllowedInStock = StockCapacityPerType - _stock[i].Count;
                int takeCount = Math.Min(spaceLeft, maxAllowedInStock);

                if (takeCount <= 0) continue;

                ArrayList batch = storage.ExtractBatch(type, takeCount);
                if (batch.Count > 0)
                {
                    for (int j = 0; j < batch.Count; j++)
                    {
                        Item item = (Item)batch[j];
                        item.Status = ItemStatus.Stocked;
                        _stock[i].Add(item);
                    }
                    spaceLeft -= batch.Count;
                    Console.WriteLine($" -> Loaded and moved {batch.Count} items of category {type} to final Stock.");
                }
            }
        }
    }
}
