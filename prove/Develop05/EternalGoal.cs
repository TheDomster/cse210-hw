using System;

public class EternalGoal : Goal
{
    public EternalGoal(string goalTitle, string notes, int worth) // This is a constructor that sends the eternal goal info to the Goal base class
        : base(goalTitle, notes, worth)
    {
    }

    public override int MarkProgress() // This is a method that records an eternal goal event and awards its points
    {
        return GetWorth(); // This is a behavior that returns the goal's points every time it is recorded
    }

    public override bool CheckDone() // This is a method that checks whether the eternal goal is complete
    {
        return false; // This is a behavior that always returns false because eternal goals never end
    }

    public override string FormatForFile() // This is a method that formats the eternal goal as a line of text for saving
    {
        return $"EternalGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}"; // This is a behavior that builds the save string with all eternal goal fields
    }
}
