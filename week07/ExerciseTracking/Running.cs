// ==========================================
// DERIVED CLASS: Running
// ==========================================
namespace ExerciseTracking
{
    // INHERITANCE:
    // 'Running' inherits shared attributes (_date, _minutes) and GetSummary() from 'Activity'.
    public class Running : Activity
    {
        // ENCAPSULATION: Specific to Running and hidden from external access.
        private double _distance;

        // INHERITANCE: ': base(date, minutes)' passes shared values up to the parent constructor.
        public Running(string date, int minutes, double distance)
            : base(date, minutes)
        {
            _distance = distance;
        }

        // POLYMORPHISM (Method Overriding):
        // Provides Running-specific implementations for the base class's abstract methods.
        public override double GetDistance()
        {
            return _distance;
        }

        public override double GetSpeed()
        {
            return (_distance / Minutes) * 60;
        }

        public override double GetPace()
        {
            return Minutes / _distance;
        }
    }
}