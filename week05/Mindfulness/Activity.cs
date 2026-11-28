using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;
    protected DateTime _dateCompleted;

    private const string LogFilePath = "activity_log.txt";

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n");
        Console.WriteLine($"{_description}\n");
        Console.Write("How long, in seconds, would you like for your session? ");

        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a valid positive number of seconds: ");
        }

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(4);
    }

    public void DisplayEndingMessage()
    {
        _dateCompleted = DateTime.Now;
        SaveLogEntry();

        Console.WriteLine("\nWell done!!");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_name}.");
        Console.WriteLine("(Session automatically saved to activity_log.txt)");
        ShowSpinner(4);
    }

    private void SaveLogEntry()
    {
        bool fileExists = File.Exists(LogFilePath) && new FileInfo(LogFilePath).Length > 0;

        using (StreamWriter writer = new StreamWriter(LogFilePath, append: true))
        {
            if (!fileExists)
            {
                writer.WriteLine($"{"Date",-14} {"Time",-12} {"Activity",-32} {"Duration",-15}");
                writer.WriteLine(new string('-', 73));
            }

            string dateStr = _dateCompleted.ToString("yyyy-MM-dd");
            string timeStr = _dateCompleted.ToString("HH:mm:ss");
            string durationStr = $"{_duration} seconds";

            writer.WriteLine($"{dateStr,-14} {timeStr,-12} {_name,-32} {durationStr,-15}");
        }
    }

    public void ShowSpinner(int seconds)
    {
        List<string> animationStrings = new List<string> { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int i = 0;

        while (DateTime.Now < endTime)
        {
            string s = animationStrings[i];
            Console.Write(s);
            Thread.Sleep(250);
            Console.Write("\b \b");

            i++;
            if (i >= animationStrings.Count)
            {
                i = 0;
            }
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            string backspace = new string('\b', i.ToString().Length);
            string spaces = new string(' ', i.ToString().Length);
            Console.Write($"{backspace}{spaces}{backspace}");
        }
    }
}

