using System;
using System.Collections.Generic;
using System.Text;
using FactorySimulation.Components;
using FactorySimulation.Models;

namespace FactorySimulation.Engine
{
    public class SimulationEngine
    {
        private int _currentTick = 0;
        private int _nextId = 100;

        private readonly int[] _productionTargets = new int[] { 35, 18, 12 };
        private readonly int[] _productionIntervals = new int[] { 1, 2, 3 };
        private readonly int[] _producedCounts = new int[] { 0, 0, 0 };

        private readonly OrderLine _orderLine;
        private readonly QualityChecker _checker;
        private readonly Storage _storage;
        private readonly TransportSystem _transport;

        public SimulationEngine()
        {
            var rand = new Random(42);
            _orderLine = new OrderLine(5);
            _checker = new QualityChecker(1, 3, 80, rand);
            _storage = new Storage(50);
            _transport = new TransportSystem(4, 6, 200);
        }

        public void Run()
        {
            Console.WriteLine("=== Starting Factory Production Simulation ===");

            while (IsProductionIncomplete() || _orderLine.Count > 0 || _checker.IsBusy || IntermediaryStorageHasItems())
            {
                RunProductionStep();
                RunQualityCheckingStep();
                RunTransportStep();

                _currentTick++;
            }

            PrintResults();
        }

        private bool IsProductionIncomplete()
        {
            return _producedCounts[0] < _productionTargets[0] ||
                   _producedCounts[1] < _productionTargets[1] ||
                   _producedCounts[2] < _productionTargets[2];
        }

        private bool IntermediaryStorageHasItems()
        {
            return _storage.GetCount(ItemType.A) > 0 ||
                   _storage.GetCount(ItemType.B) > 0 ||
                   _storage.GetCount(ItemType.C) > 0;
        }

        private void RunProductionStep()
        {
            for (int i = 0; i < 3; i++)
            {
                ItemType type = (ItemType)i;
                if (_producedCounts[i] < _productionTargets[i])
                {
                    if (_currentTick % _productionIntervals[i] == 0)
                    {
                        if (!_orderLine.IsFull)
                        {
                            Item newItem = new Item(_nextId++, type, _currentTick);
                            _orderLine.TryEnqueue(newItem);
                            _producedCounts[i]++;
                            Console.WriteLine($"[Tick {_currentTick}] Machine {type} produced Item #{newItem.Id}");
                        }
                        else
                        {
                            Console.WriteLine($"[Tick {_currentTick}] Order Line Full! Machine {type} execution stalled.");
                        }
                    }
                }
            }
        }

        private void RunQualityCheckingStep()
        {
            if (!_checker.IsBusy && _orderLine.TryDequeue(out var nextItem))
            {
                _checker.AssignItem(nextItem);
            }

            Item evaluatedItem = _checker.UpdateTick(out bool finished, out bool passed);
            if (finished && evaluatedItem != null)
            {
                if (passed)
                {
                    bool stored = _storage.TryAddItem(evaluatedItem);
                    if (stored)
                    {
                        Console.WriteLine($"[Tick {_currentTick}] Item #{evaluatedItem.Id} ({evaluatedItem.Type}) passed and placed in Storage.");
                    }
                }
                else
                {
                    Console.WriteLine($"[Tick {_currentTick}] Item #{evaluatedItem.Id} ({evaluatedItem.Type}) failed inspection and was discarded.");
                }
            }
        }

        private void RunTransportStep()
        {
            _transport.ExecuteTransport(_currentTick, _storage);
        }

        private void PrintResults()
        {
            Console.WriteLine("\n============================================================");
            Console.WriteLine("               SIMULATION EXECUTION METRICS                 ");
            Console.WriteLine("============================================================");
            Console.WriteLine($" Total Operational Lifetime  : {_currentTick} Ticks");
            Console.WriteLine($" Discarded Faulty Components : {_checker.TotalFailed} Items");
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine(" Inventory Stock Distribution Summary:");
            Console.WriteLine($"   - Category Type A Stock    : {_transport.GetStockCount(ItemType.A)} Units");
            Console.WriteLine($"   - Category Type B Stock    : {_transport.GetStockCount(ItemType.B)} Units");
            Console.WriteLine($"   - Category Type C Stock    : {_transport.GetStockCount(ItemType.C)} Units");
            Console.WriteLine("============================================================\n");
        }
    }
}
