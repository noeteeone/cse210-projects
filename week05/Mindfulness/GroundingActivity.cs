using System;
using System.Collections.Generic;

public class GroundingActivity : Activity
{
    private List<(int Count, string Sense, string Instruction)> _steps;

    public GroundingActivity() : base(
        "5-4-3-2-1 Grounding Activity",
        "This activity will help ground you in the present moment by guiding you through your five senses. Move through each sense slowly without rushing.")
    {
        _steps = new List<(int, string, string)>
        {
            (5, "See", "Look around and name five things you can see, noting details like color, shape, or light."),
            (4, "Touch", "Notice four physical sensations you can feel, such as your feet on the floor, fabric on your skin, or air temperature."),
            (3, "Hear", "Listen closely and identify three sounds around you, near or far."),
            (2, "Smell", "Breathe in and notice two scents in your space, or a subtle scent on your hands or clothing."),
            (1, "Taste", "Focus on one taste in your mouth right now, or take a small sip of water or a bite of food.")
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("\nTake a slow breath first before beginning...");
        Console.Write("Breathe in...");
        ShowCountDown(4);
        Console.Write("\nBreathe out...");
        ShowCountDown(5);
        Console.WriteLine("\n");

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        foreach (var step in _steps)
        {
            if (DateTime.Now >= endTime)
            {
                Console.WriteLine("Time is up for this session!");
                break;
            }

            Console.WriteLine($"--- {step.Sense.ToUpper()} ({step.Count} {(step.Count == 1 ? "thing" : "things")}) ---");
            Console.WriteLine($"{step.Instruction}\n");

            for (int i = 1; i <= step.Count; i++)
            {
                if (DateTime.Now >= endTime)
                {
                    Console.WriteLine("\nTime is up for this session!");
                    break;
                }

                Console.Write($"  {i}. ");
                Console.ReadLine();
            }

            if (DateTime.Now < endTime)
            {
                Console.Write("Take a moment to absorb that sensation... ");
                ShowSpinner(3);
                Console.WriteLine("\n");
            }
        }

        DisplayEndingMessage();
    }
}
