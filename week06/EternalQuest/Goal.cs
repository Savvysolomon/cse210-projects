using System;

public abstract class Goal
{
    protected string _shortName;
    protected string _description;
    protected string _points;

    public Goal(string name, string description, string points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName() => _shortName;
    public virtual int GetPoints() => int.Parse(_points);

    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string statusCheckbox = IsComplete() ? "[X]" : "[ ]";
        return $"{statusCheckbox} {_shortName} ({_description})";
    }
}
