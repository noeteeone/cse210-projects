// ==========================================
// MAIN EXECUTION PROGRAM
// ==========================================
using System;
using System.Collections.Generic;
namespace ExerciseTracking
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World! This is the ExerciseTracking Project.");
            // POLYMORPHISM
            // Create a single list holding all activity types
            // A single List<Activity> holds different derived types (Running, Cycling, Swimming)
            // because they all share the 'Activity' base type.
            List<Activity> activities = new List<Activity>
            {
                new Running("03 Nov 2022", 30, 4.8),
                new Cycling("04 Nov 2022", 45, 20.0),
                new Swimming("05 Nov 2022", 40, 30)
            };

            // POLYMORPHISM 
            // Even though each variable is typed as 'Activity', calling GetSummary()
            // automatically executes the right overridden methods for each object's true type.
            foreach (Activity activity in activities)
            {
                Console.WriteLine(activity.GetSummary());
            }
            Console.WriteLine();
            //Console.WriteLine("Press any key to exit...");
            //Console.ReadKey();
        }
    }
}