using System;

public class ChecklistGoal : Goal
{
    private int _currentCount; // This is an attribute that tracks how many times the checklist goal has been completed so far
    private int _maxCount; // This is an attribute that stores how many completions are needed to finish the goal
    private int _extraPoints; // This is an attribute that stores the bonus points awarded when the target count is reached

    public ChecklistGoal(string goalTitle, string notes, int worth, int maxCount, int extraPoints) // This is a constructor that creates a new checklist goal starting at 0 completions
        : base(goalTitle, notes, worth)
    {
        _currentCount = 0; // This is a behavior that initializes the checklist progress and bonus attributes
        _maxCount = maxCount;
        _extraPoints = extraPoints;
    }

    public ChecklistGoal(string goalTitle, string notes, int worth, int maxCount, int extraPoints, int currentCount) // This is a constructor that rebuilds a saved checklist goal from a file
        : base(goalTitle, notes, worth)
    {
        _currentCount = currentCount; // This is a behavior that restores the saved progress, target, and bonus attributes
        _maxCount = maxCount;
        _extraPoints = extraPoints;
    }

    public override int MarkProgress() // This is a method that records one step of the checklist goal and awards regular or bonus points
    {
        if (CheckDone()) // This is a behavior that stops awarding points if the checklist goal is already finished
        {
            Console.WriteLine("This checklist goal has already been completed.");
            return 0;
        }

        _currentCount++; // This is a behavior that increases the completed count by 1

        if (_currentCount == _maxCount) // This is a behavior that awards the regular points plus the bonus on the final completion
        {
            Console.WriteLine($"Bonus achieved! You earned an extra {_extraPoints} points!");
            return GetWorth() + _extraPoints;
        }

        return GetWorth(); // This is a behavior that returns the regular point value for an in-progress step
    }

    public override bool CheckDone() // This is a method that checks if the checklist goal has reached its target count
    {
        return _currentCount >= _maxCount; // This is a behavior that compares _currentCount against _maxCount
    }

    public override string GetStatusText() // This is a method that builds the checklist goal display string with its completion counter
    {
        string checkbox = "[ ]"; // This is a behavior that picks the checkbox symbol based on completion status
        if (CheckDone())
        {
            checkbox = "[X]";
        }

        return $"{checkbox} {GetGoalTitle()} ({GetNotes()}) -- Currently completed: {_currentCount}/{_maxCount}"; // This is a behavior that returns the formatted checklist status text
    }

    public override string FormatForFile() // This is a method that formats the checklist goal as a line of text for saving
    {
        return $"ChecklistGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}|{_extraPoints}|{_maxCount}|{_currentCount}"; // This is a behavior that builds the save string with all checklist goal fields
    }
}
