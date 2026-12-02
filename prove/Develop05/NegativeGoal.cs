using System;

public class NegativeGoal : Goal
{
    private int _mistakeCount; // This is an attribute that counts how many times the bad habit has been recorded

    public NegativeGoal(string goalTitle, string notes, int worth) // This is a constructor that creates a new negative goal starting at 0 occurrences
        : base(goalTitle, notes, worth)
    {
        _mistakeCount = 0; // This is a behavior that sets the initial bad-habit count to 0
    }

    public NegativeGoal(string goalTitle, string notes, int worth, int mistakeCount) // This is a constructor that rebuilds a saved negative goal from a file
        : base(goalTitle, notes, worth)
    {
        _mistakeCount = mistakeCount; // This is a behavior that restores the saved bad-habit count
    }

    public override int MarkProgress() // This is a method that records a bad habit occurrence and returns negative points
    {
        _mistakeCount++; // This is a behavior that increments the mistake counter and returns a negative point penalty
        return -GetWorth();
    }

    public override bool CheckDone() // This is a method that checks whether the negative goal is complete
    {
        return false; // This is a behavior that always returns false because avoiding a bad habit is ongoing
    }

    public override string GetStatusText() // This is a method that builds the negative goal display string with a [-] marker and penalty info
    {
        return $"[-] {GetGoalTitle()} ({GetNotes()}) -- Bad habit recorded {_mistakeCount} time(s) (-{GetWorth()} pts each)"; // This is a behavior that returns the formatted bad-habit status text
    }

    public override string FormatForFile() // This is a method that formats the negative goal as a line of text for saving
    {
        return $"NegativeGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}|{_mistakeCount}"; // This is a behavior that builds the save string with all negative goal fields
    }
}
