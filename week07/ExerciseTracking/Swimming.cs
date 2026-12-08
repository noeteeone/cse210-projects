// ==========================================
// DERIVED CLASS: Swimming
// ==========================================
namespace ExerciseTracking
{
    // INHERITANCE: 'Swimming' inherits from 'Activity'.
    public class Swimming : Activity
    {
        // ENCAPSULATION: Specific to Swimming and hidden from external access.
        private int _laps;

        // INHERITANCE: Calls the base class constructor.
        public Swimming(string date, int minutes, int laps)
            : base(date, minutes)
        {
            _laps = laps;
        }

        // POLYMORPHISM (Method Overriding):
        // Provides Swimming-specific math converting 50-meter laps into kilometers.
        public override double GetDistance()
        {
            return _laps * 50.0 / 1000.0;
        }

        public override double GetSpeed()
        {
            return (GetDistance() / Minutes) * 60;
        }

        public override double GetPace()
        {
            return Minutes / GetDistance();
        }
    }
}