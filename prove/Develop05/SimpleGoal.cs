using System;

public class SimpleGoal : Goal
{
    private bool _finished;

    public SimpleGoal(string goalTitle, string notes, int worth)
        : base(goalTitle, notes, worth)
    {
        _finished = false;
    }

    public SimpleGoal(string goalTitle, string notes, int worth, bool finished)
        : base(goalTitle, notes, worth)
    {
        _finished = finished;
    }

    public override int MarkProgress()
    {
        if (_finished)
        {
            Console.WriteLine("This goal has already been completed.");
            return 0;
        }

        _finished = true;
        return GetWorth();
    }

    public override bool CheckDone()
    {
        return _finished;
    }

    public override string FormatForFile()
    {
        return $"SimpleGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}|{_finished}";
    }
}
