// ==========================================
// DERIVED CLASS: Cycling
// ==========================================
namespace ExerciseTracking
{
    // INHERITANCE: 'Cycling' inherits from 'Activity'.
    public class Cycling : Activity
    {
        // ENCAPSULATION: Specific to Cycling and hidden from external access.
        private double _speed;

        // INHERITANCE: Calls the base class constructor.
        public Cycling(string date, int minutes, double speed)
            : base(date, minutes)
        {
            _speed = speed;
        }

        // POLYMORPHISM (Method Overriding):
        // Provides Cycling-specific math for distance, speed, and pace.
        public override double GetDistance()
        {
            return (_speed * Minutes) / 60;
        }

        public override double GetSpeed()
        {
            return _speed;
        }

        public override double GetPace()
        {
            return 60 / _speed;
        }
    }
}