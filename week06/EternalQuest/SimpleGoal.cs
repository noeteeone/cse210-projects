using System;
using System.Collections.Generic;
using System.IO;
namespace EternalQuest
{
// --- SIMPLE GOAL ---
    // Inheritance: Inherits name, description, and base points from Goal.
    public class SimpleGoal : Goal
    {
        private bool _isComplete;

        public SimpleGoal(string name, string description, int points) : base(name, description, points)
        {
            _isComplete = false;
        }

        public SimpleGoal(string name, string description, int points, bool isComplete) : base(name, description, points)
        {
            _isComplete = isComplete;
        }

        // Polymorphism: Overrides base behavior to flag completion and return flat points.
        public override int RecordEvent()
        {
            if (!_isComplete)
            {
                _isComplete = true;
                return Points;
            }
            return 0;
        }

        public override bool IsComplete() => _isComplete;

        public override string GetDetailsString()
        {
            string statusSymbol = _isComplete ? "X" : " ";
            return $"[{statusSymbol}] {ShortName} ({Description})";
        }

        public override string GetStringRepresentation()
        {
            return $"SimpleGoal:{ShortName},{Description},{Points},{_isComplete}";
        }
    }
}