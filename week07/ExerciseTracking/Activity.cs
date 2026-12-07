using System;


public abstract class Activity
{
    private string _date;
    private int _minutes;

    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    // protected getter - derived classes can use _minutes for calculations
    // while keeping the member variable strictly private.
    protected int GetMinutes()
    {
        return _minutes;
    }

    // abstract methods declared here, implemented in derived classes
    public abstract double GetDistance(); // in km 
    public abstract double GetSpeed(); // in kph
    public abstract double GetPace(); // in min per km

    public virtual string GetSummary()
    {
        // GetType().Name dynamically gets class name ("running", "cycling", "swimming")
        return  $"{_date} {GetType().Name} ({_minutes} min): " +
                $"Distance {GetDistance():0.0} km, " +
                $"Speed {GetSpeed():0.0} kph, " +
                $"Pace: {GetPace():0.00} min per km";
    }

}