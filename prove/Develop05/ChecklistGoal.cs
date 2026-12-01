using System;

public class ChecklistGoal : Goal
{
    private int _currentCount;
    private int _maxCount;
    private int _extraPoints;

    public ChecklistGoal(string goalTitle, string notes, int worth, int maxCount, int extraPoints)
        : base(goalTitle, notes, worth)
    {
        _currentCount = 0;
        _maxCount = maxCount;
        _extraPoints = extraPoints;
    }

    public ChecklistGoal(string goalTitle, string notes, int worth, int maxCount, int extraPoints, int currentCount)
        : base(goalTitle, notes, worth)
    {
        _currentCount = currentCount;
        _maxCount = maxCount;
        _extraPoints = extraPoints;
    }

    public override int MarkProgress()
    {
        if (CheckDone())
        {
            Console.WriteLine("This checklist goal has already been completed.");
            return 0;
        }

        _currentCount++;

        if (_currentCount == _maxCount)
        {
            Console.WriteLine($"Bonus achieved! You earned an extra {_extraPoints} points!");
            return GetWorth() + _extraPoints;
        }

        return GetWorth();
    }

    public override bool CheckDone()
    {
        return _currentCount >= _maxCount;
    }

    public override string GetStatusText()
    {
        string checkbox = "[ ]";
        if (CheckDone())
        {
            checkbox = "[X]";
        }

        return $"{checkbox} {GetGoalTitle()} ({GetNotes()}) -- Currently completed: {_currentCount}/{_maxCount}";
    }

    public override string FormatForFile()
    {
        return $"ChecklistGoal:{GetGoalTitle()}|{GetNotes()}|{GetWorth()}|{_extraPoints}|{_maxCount}|{_currentCount}";
    }
}
