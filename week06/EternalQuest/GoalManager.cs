using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("===== Menu Options: =====");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("..................................");
                    Console.WriteLine("Keep up the great work on your Eternal Quest!");
                    Console.WriteLine("..................................");
                    break;
                default:
                    Console.WriteLine("..................................");
                    Console.WriteLine("Invalid option. Please try again.");
                    Console.WriteLine("..................................");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 1000) + 1;
        string rank = level switch
        {
            1 => "Novice Seeker",
            2 => "Apprentice Adventurer",
            3 => "Quest Knight",
            4 => "Grand Champion",
            _ => "Eternal Master"
        };

        Console.WriteLine($"\nYou have {_score} points. | Level {level}: {rank}\n");
    }

    public void ListGoalNames()
{
    if (_goals.Count == 0)
    {
        Console.WriteLine("..................................");
        Console.WriteLine("No goals have been created yet.");
        Console.WriteLine("..................................");
        return;
    }

    Console.WriteLine("..................................");
    Console.WriteLine("The goals are:");
    for (int i = 0; i < _goals.Count; i++)
    {
        Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
    }
    Console.WriteLine("..................................");
}
public void ListGoalDetails()
{
    if (_goals.Count == 0)
    {
        Console.WriteLine("..................................");
        Console.WriteLine("No goals have been created yet.");
        Console.WriteLine("..................................");
        return;
    }

    Console.WriteLine("..................................");
    Console.WriteLine("The goals are:");
    for (int i = 0; i < _goals.Count; i++)
    {
        Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
    }
    Console.WriteLine("..................................");
}

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit Penalty)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        string points = Console.ReadLine();

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (type == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("..................................");
            Console.WriteLine("No goals available to record.");
            Console.WriteLine("..................................");
            return;
            
        }

        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < _goals.Count)
        {
            Goal selectedGoal = _goals[index];

            if (selectedGoal is SimpleGoal && selectedGoal.IsComplete())
            {
                Console.WriteLine("..................................");
                Console.WriteLine("This simple goal has already been completed!");
                Console.WriteLine("..................................");
                return;
            }

            selectedGoal.RecordEvent();
            int pointsEarned = selectedGoal.GetPoints();
            _score += pointsEarned;

            if (pointsEarned >= 0)
            {
                Console.WriteLine("..................................");
                Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
                Console.WriteLine("..................................");
            }
            else
            {
                Console.WriteLine("..................................");
                Console.WriteLine($"Oh no! You lost {Math.Abs(pointsEarned)} points.");
                Console.WriteLine("..................................");
            }
            Console.WriteLine($"You now have {_score} points.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("..................................");
        Console.WriteLine("Goals saved successfully!");
        Console.WriteLine("..................................");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("..................................");
            Console.WriteLine("File not found.");
            Console.WriteLine("..................................");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] typeAndData = lines[i].Split(':');
            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split('|');

            if (goalType == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(parts[0], parts[1], parts[2], bool.Parse(parts[3])));
            }
            else if (goalType == "EternalGoal")
            {
                _goals.Add(new EternalGoal(parts[0], parts[1], parts[2]));
            }
            else if (goalType == "ChecklistGoal")
            {
                _goals.Add(new ChecklistGoal(parts[0], parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5])));
            }
            else if (goalType == "NegativeGoal")
            {
                _goals.Add(new NegativeGoal(parts[0], parts[1], parts[2]));
            }
        }
        Console.WriteLine("..................................");
        Console.WriteLine("Goals loaded successfully!");
        Console.WriteLine("..................................");
    }
}
