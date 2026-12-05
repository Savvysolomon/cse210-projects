using System;

/*
Program:    Eternal Quest - Goal Tracking Application

Description: A console application that allows users to create, track, and manage different types of goals. 
             Users can create simple, eternal, checklist, and negative goals, record events, and save/load their progress.
             The application features dynamic leveling and rank system based on user's accumulated points.
 
Author:     Solomon Umoh


 * Exceeding Requirements:
            1. I added a dynamic player level and rank title system in GoalManager.DisplayPlayerInfo() 
            that levels up the user every 1,000 points from novice seeker to eternal master.
            2. I added a 4th goal type called negativeGoal that inherits from Goal and overrides GetPoints() 
            and GetDetailsString() to deduct points when a user records bad habit.
            3. I used a pipe '|' delimiter for serializing so commas in goal descriptions don't break file loading.
 */

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
