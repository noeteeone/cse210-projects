// ==========================================
// BASE CLASS: Activity
// ==========================================
using System;
using System.Collections.Generic;

namespace ExerciseTracking
{
    // INHERITANCE & POLYMORPHISM (Base Class):
    // Declared 'abstract' because a generic "Activity" cannot exist on its own
    // and cannot calculate distance/speed/pace without knowing the specific type.
    public abstract class Activity
    {
        // ENCAPSULATION:
        // Private fields hide internal data from outside manipulation.
        private string _date;
        private int _minutes;

        public Activity(string date, int minutes)
        {
            _date = date;
            _minutes = minutes;
        }

        // ENCAPSULATION & INHERITANCE:
        // 'protected' exposes _minutes in a read-only way exclusively to derived (child) classes,
        // keeping it hidden from unrelated classes like Program.
        protected int Minutes => _minutes;

        // POLYMORPHISM (Abstract Methods):
        // Declares a contract without implementation. Every derived class MUST provide
        // its own unique calculation for these methods.
        public abstract double GetDistance(); // in km
        public abstract double GetSpeed();    // in kph
        public abstract double GetPace();     // in min per km

        // POLYMORPHISM (Template Method):
        // Calls the overridden GetDistance(), GetSpeed(), and GetPace() methods of whichever
        // specific child object is running at runtime, plus GetType().Name for the class name.
        public virtual string GetSummary()
        {
            return $"{_date} {GetType().Name} ({_minutes} min): " +
            $"Distance {GetDistance():F1} km, " +
            $"Speed: {GetSpeed():F1} kph, " +
            $"Pace: {GetPace():F2} min per km";
        }
    }
}
