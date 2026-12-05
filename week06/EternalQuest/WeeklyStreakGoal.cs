using System;
using System.Collections.Generic;
using System.IO;
namespace EternalQuest
{
    // --- WEEKLY STREAK GOAL ---
    // Encapsulation: Manages its own internal tracking variables (_weeklyCount, _doublePointsRemaining).
    public class WeeklyStreakGoal : Goal
    {
        private int _weeklyCount;
        private int _doublePointsRemaining;

        public WeeklyStreakGoal(string name, string description, int points) : base(name, description, points)
        {
            _weeklyCount = 0;
            _doublePointsRemaining = 0;
        }

        public WeeklyStreakGoal(string name, string description, int points, int weeklyCount, int doublePointsRemaining) : base(name, description, points)
        {
            _weeklyCount = weeklyCount;
            _doublePointsRemaining = doublePointsRemaining;
        }

        // Polymorphism: Overrides RecordEvent to apply double point buffs if activated from last week.
        public override int RecordEvent()
        {
            _weeklyCount++;
            
            if (_doublePointsRemaining > 0)
            {
                _doublePointsRemaining--;
                return Points * 2;
            }
            return Points;
        }

        public override bool IsComplete() => false;

        // Polymorphism: Overrides base routine to run checks for bonuses or half-point penalties.
        public override int EndCurrentWeek()
        {
            int adjustment = 0;

            if (_weeklyCount >= 5)
            {
                _doublePointsRemaining = 3;
                Console.WriteLine($"\n[Streak Bonus!] '{ShortName}' was completed {_weeklyCount} times this week! Your next 3 completions next week will yield double points.");
            }
            else if (_weeklyCount < 3)
            {
                adjustment = -(Points / 2);
                Console.WriteLine($"\n[Streak Penalty!] '{ShortName}' was only completed {_weeklyCount} times this week (Minimum is 3). Penalty applied: {adjustment} points.");
            }
            else
            {
                Console.WriteLine($"\n[Safe!] '{ShortName}' was completed {_weeklyCount} times. Minimum target met.");
            }

            _weeklyCount = 0; // Reset tracking metric for the up-coming week frame
            return adjustment;
        }

        public override string GetDetailsString()
        {
            string bonusText = _doublePointsRemaining > 0 ? $" [Bonus Active: {_doublePointsRemaining} left]" : "";
            return $"[ ] {ShortName} ({Description}) — Done {_weeklyCount} times this week. (Req: 3+ to avoid penalty, 5 for bonus){bonusText}";
        }

        public override string GetStringRepresentation()
        {
            return $"WeeklyStreakGoal:{ShortName},{Description},{Points},{_weeklyCount},{_doublePointsRemaining}";
        }
    }
}