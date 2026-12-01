using System;

public abstract class Goal
{
    private string _goalTitle;
    private string _notes;
    private int _worth;

    public Goal(string goalTitle, string notes, int worth)
    {
        _goalTitle = goalTitle;
        _notes = notes;
        _worth = worth;
    }

    public string GetGoalTitle()
    {
        return _goalTitle;
    }

    public string GetNotes()
    {
        return _notes;
    }

    public int GetWorth()
    {
        return _worth;
    }

    public abstract int MarkProgress();

    public abstract bool CheckDone();

    public virtual string GetStatusText()
    {
        string checkbox = "[ ]";
        if (CheckDone())
        {
            checkbox = "[X]";
        }

        return $"{checkbox} {_goalTitle} ({_notes})";
    }

    public abstract string FormatForFile();
}
