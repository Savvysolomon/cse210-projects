/*

Program:            Exercise Tracking

Description:        This program tracks different types of physical 
                    activities (Running, Cycling, Swimming) and displays 
                    summaries for each activity.

Author:             Solomon Umoh

*/


using System; 
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        // create at least one activity of each type
        Running run = new Running("03 Nov 2026", 30, 4.8);
        Cycling cycle = new Cycling("04 Nov 2026", 45, 20.0);
        Swimming swim = new Swimming("05 Nov 2026", 40, 30);

        // add them to the same polymorphic list
        activities.Add(run);
        activities.Add(cycle);
        activities.Add(swim);

        // iterate through the list and display summaries
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
