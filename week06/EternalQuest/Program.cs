//Eternal Quest is a goal tracking application that allows the user to create and manage 
//different types of goals, it traces the user's progress and awards points based on the 
//completion of these goals. The application has includes simple goals, eternal goals and 
//checklist goals.

//In addition, i included the weekly streak goal, which tracks the user's progress over a 
//week and award points for consistency.
using System;
using System.Collections.Generic;
using System.IO;
namespace EternalQuest
{
    //--- Program Class ---
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World! This is the EternalQuest Project.");
            GoalManager manager = new GoalManager();
            manager.Start();
        }
    }

}
