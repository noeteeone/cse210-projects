using System;
using System.Collections.Generic;
using System.IO;
namespace EternalQuest
{
     // --- ETERNAL GOAL ---
    // Inheritance: Inherits base setup. Repetitive items are tracked forever.
    public class EternalGoal : Goal
    {
        public EternalGoal(string name, string description, int points) : base(name, description, points) { }

        // Polymorphism: Overrides method to continuously award points without changing state.
        public override int RecordEvent()
        {
            return Points;
        }

        public override bool IsComplete() => false;

        public override string GetDetailsString()
        {
            return $"[ ] {ShortName} ({Description}) — Eternal";
        }

        public override string GetStringRepresentation()
        {
            return $"EternalGoal:{ShortName},{Description},{Points}";
        }
    }
}