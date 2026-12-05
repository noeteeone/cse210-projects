using System;
using System.Collections.Generic;
using System.IO;
namespace EternalQuest
{
    // --- BASE GOAL CLASS ---
    // Abstraction: Contains shared properties and behaviors for all goals.
    public abstract class Goal
    {
        // Encapsulation: Private member variables protect the internal state of the base class.
        private string _shortName;
        private string _description;
        private int _points;

        public Goal(string name, string description, int points)
        {
            _shortName = name;
            _description = description;
            _points = points;
        }

        // Public getters to safely access private fields from outside classes.
        public string ShortName => _shortName;
        public string Description => _description;
        public int Points => _points;

        // Polymorphism: Abstract methods that every derived subclass must implement uniquely.
        public abstract int RecordEvent();
        public abstract bool IsComplete();
        public abstract string GetDetailsString();
        public abstract string GetStringRepresentation();
        
        // Polymorphism: Virtual method allowing specific goals to handle weekly state transitions.
        public virtual int EndCurrentWeek()
        {
            return 0;
        }
    }
}