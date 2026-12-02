using System;

public class SimpleGoal : Goal
{
    private bool _finished; // This is an attribute that tracks whether the simple goal has been completed

    public SimpleGoal(string goalTitle, string notes, int worth) // This is a constructor that creates a new incomplete simple goal
        : base(goalTitle, notes, worth)
    {
        _finished = false; // This is a behavior that starts the goal as not finished
    }

    public SimpleGoal(string goalTitle, string notes, int worth, bool finished) // This is a constructor that rebuilds a saved simple goal from a file
        : base(goalTitle, notes, worth)
    {
        _finished = finished; // This is a behavior that restores the saved completion status
    }

    public override int MarkProgress() // This is a method that records completing the simple goal and returns the earned points
    {
        if (_finished) // This is a behavior that prevents earning points more than once on a finished goal
        {
            Console.WriteLine("This goal has already been completed.");
            return 0;
        }

        _finished = true; // This is a behavior that marks the goal complete and awards its points
        return GetWorth();
    }

    public override bool CheckDone() // This is a method that checks whether the simple goal is complete
    {
        return _finished; // This is a behavior that returns _finished
    }

    public override string FormatForFile() // This is a method that formats the simple goal as a line of text for saving
    {
        return $"SimpleGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}|{_finished}"; // This is a behavior that builds the save string with all simple goal fields
    }
}
