using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, string points, int target, int bonus) 
        : base(name, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    // overloaded constructor - used when loading saved goals from file
    public ChecklistGoal(string name, string description, string points, int bonus, int target, int amountCompleted) 
        : base(name, description, points)
    {
        _bonus = bonus;
        _target = target;
        _amountCompleted = amountCompleted;
    }

    public override void RecordEvent()
    {
        _amountCompleted++;
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override int GetPoints()
    {
        int basePoints = int.Parse(_points);
        // award bonus if event reached exact target
        return (_amountCompleted == _target) ? basePoints + _bonus : basePoints;
    }

    public override string GetDetailsString()
    {
        string statusCheckbox = IsComplete() ? "[X]" : "[ ]";
        return $"{statusCheckbox} {_shortName} ({_description}) -- Currently completed: {_amountCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{_shortName}|{_description}|{_points}|{_bonus}|{_target}|{_amountCompleted}";
    }
}
