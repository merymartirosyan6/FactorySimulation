using System;
using System.Collections.Generic;
using System.Text;
using FactorySimulation.Models;

namespace FactorySimulation.Components
{
    public class QualityChecker
    {
        private readonly Random _rand;
        private readonly int _minTicks;
        private readonly int _maxTicks;
        private readonly int _passPercentage;

        private Item _currentItem = null;
        private int _ticksRemaining = 0;

        public int TotalFailed { get; private set; } = 0;
        public bool IsBusy => _currentItem != null;

        public QualityChecker(int minTicks, int maxTicks, int passPercentage, Random rand)
        {
            _minTicks = minTicks;
            _maxTicks = maxTicks;
            _passPercentage = passPercentage;
            _rand = rand;
        }

        public void AssignItem(Item item)
        {
            _currentItem = item;
            _ticksRemaining = _rand.Next(_minTicks, _maxTicks + 1);
        }

        public Item UpdateTick(out bool finished, out bool passed)
        {
            finished = false;
            passed = false;

            if (_currentItem == null) return null;

            _ticksRemaining--;
            if (_ticksRemaining <= 0)
            {
                finished = true;
                passed = _rand.Next(0, 100) < _passPercentage;

                var completedItem = _currentItem;
                if (passed)
                {
                    completedItem.Status = ItemStatus.Passed;
                }
                else
                {
                    completedItem.Status = ItemStatus.Failed;
                    TotalFailed++;
                }

                _currentItem = null;
                return completedItem;
            }

            return null;
        }
    }
}
