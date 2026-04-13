using System;
using System.Collections.Generic;

namespace Game.Domain.Units
{
    public class UnitRegistry
    {
        private readonly Dictionary<int, PlacedUnit> _units = new();
        private int _nextId;

        public event Action<PlacedUnit> UnitAdded;
        public event Action<PlacedUnit> UnitRemoved;

        public IReadOnlyDictionary<int, PlacedUnit> Units => _units;

        public PlacedUnit Register(UnitStats stats, int cellX, int cellY)
        {
            var unit = new PlacedUnit(_nextId, stats, cellX, cellY);
            _units[_nextId] = unit;
            _nextId++;
            UnitAdded?.Invoke(unit);
            return unit;
        }

        public void Unregister(int id)
        {
            if (_units.TryGetValue(id, out var unit))
            {
                _units.Remove(id);
                UnitRemoved?.Invoke(unit);
            }
        }

        public PlacedUnit GetAt(int cellX, int cellY)
        {
            foreach (var pair in _units)
            {
                if (pair.Value.CellX == cellX && pair.Value.CellY == cellY)
                    return pair.Value;
            }

            return null;
        }

        public PlacedUnit Get(int id)
        {
            _units.TryGetValue(id, out var unit);
            return unit;
        }

        public List<PlacedUnit> GetAll()
        {
            return new List<PlacedUnit>(_units.Values);
        }
    }
}