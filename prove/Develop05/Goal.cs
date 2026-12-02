using System;

public abstract class Goal
{
    private string _goalTitle; // This is an attribute that stores the name of the goal
    private string _notes; // This is an attribute that stores the short description of the goal
    private int _worth; // This is an attribute that stores the point value of the goal

    public Goal(string goalTitle, string notes, int worth) // This is a constructor that sets up the shared base goal info
    {
        _goalTitle = goalTitle; // This is a behavior that initializes the goal attributes
        _notes = notes;
        _worth = worth;
    }

    public string GetGoalTitle() // This is a method that returns the goal's title
    {
        return _goalTitle; // This is a behavior that gets _goalTitle
    }

    public string GetNotes() // This is a method that returns the goal's description
    {
        return _notes; // This is a behavior that gets _notes
    }

    public int GetWorth() // This is a method that returns the goal's point value
    {
        return _worth; // This is a behavior that gets _worth
    }

    public abstract int MarkProgress(); // This is an abstract method that each derived class overrides to record progress and return points

    public abstract bool CheckDone(); // This is an abstract method that each derived class overrides to report if the goal is complete

    public virtual string GetStatusText() // This is a virtual method that builds the default display string for a goal
    {
        string checkbox = "[ ]"; // This is a behavior that checks if the goal is done and picks the matching checkbox
        if (CheckDone())
        {
            checkbox = "[X]";
        }

        return $"{checkbox} {_goalTitle} ({_notes})"; // This is a behavior that returns the formatted goal status text
    }

    public abstract string FormatForFile(); // This is an abstract method that each derived class overrides to format its data for saving to a file
}
