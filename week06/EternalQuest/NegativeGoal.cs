using System;

public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, string points) 
        : base(name, description, points)
    {
    }

    public override void RecordEvent()
    {
        // deduct points when bad habit is recorded
    }

    public override bool IsComplete() => false;

    public override int GetPoints()
    {
        // return negative integer so that GoalManager deducts points
        return -Math.Abs(int.Parse(_points));
    }

    public override string GetDetailsString()
    {
        return $"[!] {_shortName} ({_description}) [Penalty: -{Math.Abs(int.Parse(_points))} pts]";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{_shortName}|{_description}|{_points}";
    }
}
