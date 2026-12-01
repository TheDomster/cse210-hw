using System;

public class NegativeGoal : Goal
{
    private int _mistakeCount;

    public NegativeGoal(string goalTitle, string notes, int worth)
        : base(goalTitle, notes, worth)
    {
        _mistakeCount = 0;
    }

    public NegativeGoal(string goalTitle, string notes, int worth, int mistakeCount)
        : base(goalTitle, notes, worth)
    {
        _mistakeCount = mistakeCount;
    }

    public override int MarkProgress()
    {
        _mistakeCount++;
        return -GetWorth();
    }

    public override bool CheckDone()
    {
        return false;
    }

    public override string GetStatusText()
    {
        return $"[-] {GetGoalTitle()} ({GetNotes()}) -- Bad habit recorded {_mistakeCount} time(s) (-{GetWorth()} pts each)";
    }

    public override string FormatForFile()
    {
        return $"NegativeGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}|{_mistakeCount}";
    }
}
