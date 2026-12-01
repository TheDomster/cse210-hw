using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _items;
    private int _pointsBalance;

    public GoalManager()
    {
        _items = new List<Goal>();
        _pointsBalance = 0;
    }

    public void RunMenu()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            PrintPoints();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BuildNewGoal();
            }
            else if (choice == "2")
            {
                PrintGoalList();
            }
            else if (choice == "3")
            {
                WriteFile();
            }
            else if (choice == "4")
            {
                ReadFile();
            }
            else if (choice == "5")
            {
                TrackProgress();
            }
            else if (choice == "6")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select a number from 1 to 6.");
            }
        }
    }

    public void PrintPoints()
    {
        Console.WriteLine($"You have {_pointsBalance} points.");
    }

    public void DisplayTitles()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _items.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_items[i].GetGoalTitle()}");
        }
    }

    public void PrintGoalList()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
        }
        else
        {
            Console.WriteLine("The goals are:");
            for (int i = 0; i < _items.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {_items[i].GetStatusText()}");
            }
        }
    }

    public void BuildNewGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit)");
        Console.Write("Which type of goal would you like to create? ");
        string goalType = Console.ReadLine();

        if (goalType != "1" && goalType != "2" && goalType != "3" && goalType != "4")
        {
            Console.WriteLine("Invalid goal type.");
        }
        else
        {
            Console.Write("What is the name of your goal? ");
            string goalTitle = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string notes = Console.ReadLine();

            if (goalType == "4")
            {
                Console.Write("How many points should you lose each time this bad habit occurs? ");
                int worth = int.Parse(Console.ReadLine());
                if (worth < 0)
                {
                    worth = -worth;
                }
                NegativeGoal negativeGoal = new NegativeGoal(goalTitle, notes, worth);
                _items.Add(negativeGoal);
            }
            else
            {
                Console.Write("What is the amount of points associated with this goal? ");
                int worth = int.Parse(Console.ReadLine());

                if (goalType == "1")
                {
                    SimpleGoal simpleGoal = new SimpleGoal(goalTitle, notes, worth);
                    _items.Add(simpleGoal);
                }
                else if (goalType == "2")
                {
                    EternalGoal eternalGoal = new EternalGoal(goalTitle, notes, worth);
                    _items.Add(eternalGoal);
                }
                else if (goalType == "3")
                {
                    Console.Write("How many times does this goal need to be accomplished for a bonus? ");
                    int maxCount = int.Parse(Console.ReadLine());

                    Console.Write("What is the bonus for accomplishing it that many times? ");
                    int extraPoints = int.Parse(Console.ReadLine());

                    ChecklistGoal checklistGoal = new ChecklistGoal(goalTitle, notes, worth, maxCount, extraPoints);
                    _items.Add(checklistGoal);
                }
            }
        }
    }

    public void TrackProgress()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("You do not have any goals to record yet.");
        }
        else
        {
            DisplayTitles();
            Console.Write("Which goal did you accomplish (or record)? ");
            int goalNumber = int.Parse(Console.ReadLine());

            if (goalNumber < 1 || goalNumber > _items.Count)
            {
                Console.WriteLine("Invalid goal number.");
            }
            else
            {
                Goal chosenItem = _items[goalNumber - 1];
                int pointsChange = chosenItem.MarkProgress();
                _pointsBalance += pointsChange;

                if (pointsChange > 0)
                {
                    Console.WriteLine($"Congratulations! You have earned {pointsChange} points!");
                }
                else if (pointsChange < 0)
                {
                    Console.WriteLine($"Oh no! You lost {-pointsChange} points for this bad habit. Keep working to overcome it!");
                }

                Console.WriteLine($"You now have {_pointsBalance} points.");
            }
        }
    }

    public void WriteFile()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_pointsBalance);

            foreach (Goal item in _items)
            {
                outputFile.WriteLine(item.FormatForFile());
            }
        }

        Console.WriteLine("Goals saved successfully.");
    }

    public void ReadFile()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (File.Exists(filename) == false)
        {
            Console.WriteLine("File not found.");
        }
        else
        {
            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0)
            {
                Console.WriteLine("The file is empty.");
            }
            else
            {
                _items.Clear();
                _pointsBalance = int.Parse(lines[0]);

                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (line != "")
                    {
                        string[] typeAndDetails = line.Split(":");
                        string goalType = typeAndDetails[0];
                        string details = typeAndDetails[1];
                        string[] parts = details.Split("|");

                        if (goalType == "SimpleGoal")
                        {
                            string goalTitle = parts[0];
                            string notes = parts[1];
                            int worth = int.Parse(parts[2]);
                            bool finished = (parts[3] == "True");
                            _items.Add(new SimpleGoal(goalTitle, notes, worth, finished));
                        }
                        else if (goalType == "EternalGoal")
                        {
                            string goalTitle = parts[0];
                            string notes = parts[1];
                            int worth = int.Parse(parts[2]);
                            _items.Add(new EternalGoal(goalTitle, notes, worth));
                        }
                        else if (goalType == "ChecklistGoal")
                        {
                            string goalTitle = parts[0];
                            string notes = parts[1];
                            int worth = int.Parse(parts[2]);
                            int extraPoints = int.Parse(parts[3]);
                            int maxCount = int.Parse(parts[4]);
                            int currentCount = int.Parse(parts[5]);
                            _items.Add(new ChecklistGoal(goalTitle, notes, worth, maxCount, extraPoints, currentCount));
                        }
                        else if (goalType == "NegativeGoal")
                        {
                            string goalTitle = parts[0];
                            string notes = parts[1];
                            int worth = int.Parse(parts[2]);
                            int mistakeCount = int.Parse(parts[3]);
                            _items.Add(new NegativeGoal(goalTitle, notes, worth, mistakeCount));
                        }
                    }
                }

                Console.WriteLine("Goals loaded successfully.");
            }
        }
    }
}
