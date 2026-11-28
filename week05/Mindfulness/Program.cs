//Mindfullnes program that works on the principle of inheritance with a base class Activity.cs
//and three devived classes the BreathingActivity.cs, ReflectionActivity.cs and ListingActivity.cs

//In addition, I have added a fourth derived class named  GroundingActivity.cs. This class test all 
//the five senses in a human being. The class inherits _name, _description, _duration, 
//DisplayStartingMessage(), DisplayEndingMessage(), ShowCountDown(), and ShowSpinner() directly 
//from Activity.cs

//In addition also, the program now automatically saves the date, time, the activity done and the 
//duration of the activity on a text file.
//The saved information can be viewed through selecting "View saved activities" on the menu.

using System;

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string filePath = "activity_log.txt";
        string choice = "";

        while (choice != "6")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start 5-4-3-2-1 grounding activity");
            Console.WriteLine("  5. View saved activity log");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    break;
                case "2":
                    ReflectionActivity reflection = new ReflectionActivity();
                    reflection.Run();
                    break;
                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    break;
                case "4":
                    GroundingActivity grounding = new GroundingActivity();
                    grounding.Run();
                    break;
                case "5":
                    ViewSavedActivities(filePath);
                    break;
                case "6":
                    Console.WriteLine("\nThank you for using the Mindfulness Program. Goodbye!");
                    break;
                default:
                    Console.WriteLine("\nInvalid choice. Please try again.");
                    System.Threading.Thread.Sleep(1500);
                    break;
            }
        }
    }

    static void ViewSavedActivities(string filePath)
    {
        Console.Clear();
        Console.WriteLine("===================== Saved Mindfulness Activity Log =====================\n");

        if (!File.Exists(filePath))
        {
            Console.WriteLine("No saved activity log found yet. Complete an activity first!");
        }
        else
        {
            string content = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(content))
            {
                Console.WriteLine("The activity log file is currently empty.");
            }
            else
            {
                Console.WriteLine(content);
            }
        }

        Console.WriteLine("\nPress Enter to return to the menu...");
        Console.ReadLine();
    }
}
