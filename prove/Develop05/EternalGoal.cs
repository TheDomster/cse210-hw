using System;

public class EternalGoal : Goal
{
    public EternalGoal(string goalTitle, string notes, int worth)
        : base(goalTitle, notes, worth)
    {
    }

    public override int MarkProgress()
    {
        return GetWorth();
    }

    public override bool CheckDone()
    {
        return false;
    }

    public override string FormatForFile()
    {
        return $"EternalGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}";
    }
}
