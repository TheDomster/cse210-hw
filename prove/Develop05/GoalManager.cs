using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _items; // This is an attribute that holds all of the user's Goal objects
    private int _pointsBalance; // This is an attribute that keeps track of the user's total score

    public GoalManager() // This is a constructor that sets up an empty goal list and a starting score of 0
    {
        _items = new List<Goal>(); // This is a behavior that initializes the list of goals and the point balance
        _pointsBalance = 0;
    }

    public void RunMenu() // This is a method that displays the main menu and handles user choices in a loop
    {
        string choice = ""; // This is a behavior that stores the user's menu selection

        while (choice != "6") // This is a behavior that repeats the menu until the user chooses to quit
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

            if (choice == "1") // This is a behavior that calls BuildNewGoal when the user picks option 1
            {
                BuildNewGoal();
            }
            else if (choice == "2") // This is a behavior that calls PrintGoalList when the user picks option 2
            {
                PrintGoalList();
            }
            else if (choice == "3") // This is a behavior that calls WriteFile when the user picks option 3
            {
                WriteFile();
            }
            else if (choice == "4") // This is a behavior that calls ReadFile when the user picks option 4
            {
                ReadFile();
            }
            else if (choice == "5") // This is a behavior that calls TrackProgress when the user picks option 5
            {
                TrackProgress();
            }
            else if (choice == "6") // This is a behavior that prints a goodbye message when the user quits
            {
                Console.WriteLine("Goodbye!");
            }
            else // This is a behavior that handles invalid menu choices
            {
                Console.WriteLine("Invalid choice. Please select a number from 1 to 6.");
            }
        }
    }

    public void PrintPoints() // This is a method that displays the user's current score
    {
        Console.WriteLine($"You have {_pointsBalance} points."); // This is a behavior that prints _pointsBalance to the console
    }

    public void DisplayTitles() // This is a method that shows a numbered list of goal names for recording events
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _items.Count; i++) // This is a behavior that loops through _items and prints each goal's title
        {
            Console.WriteLine($"  {i + 1}. {_items[i].GetGoalTitle()}");
        }
    }

    public void PrintGoalList() // This is a method that displays every goal with its checkbox and progress details
    {
        if (_items.Count == 0) // This is a behavior that tells the user if no goals exist yet
        {
            Console.WriteLine("You do not have any goals yet.");
        }
        else
        {
            Console.WriteLine("The goals are:");
            for (int i = 0; i < _items.Count; i++) // This is a behavior that polymorphically calls GetStatusText() on each goal
            {
                Console.WriteLine($"  {i + 1}. {_items[i].GetStatusText()}");
            }
        }
    }

    public void BuildNewGoal() // This is a method that prompts the user for goal details and adds the new goal to _items
    {
        Console.WriteLine("The types of Goals are:"); // This is a behavior that shows the available goal types and reads the user's pick
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit)");
        Console.Write("Which type of goal would you like to create? ");
        string goalType = Console.ReadLine();

        if (goalType != "1" && goalType != "2" && goalType != "3" && goalType != "4") // This is a behavior that rejects an invalid goal type choice
        {
            Console.WriteLine("Invalid goal type.");
        }
        else
        {
            Console.Write("What is the name of your goal? "); // This is a behavior that collects the common name and description for any goal
            string goalTitle = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string notes = Console.ReadLine();

            if (goalType == "4") // This is a behavior that creates and stores a new NegativeGoal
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
                Console.Write("What is the amount of points associated with this goal? "); // This is a behavior that collects the point value for positive goals
                int worth = int.Parse(Console.ReadLine());

                if (goalType == "1") // This is a behavior that creates and stores a new SimpleGoal
                {
                    SimpleGoal simpleGoal = new SimpleGoal(goalTitle, notes, worth);
                    _items.Add(simpleGoal);
                }
                else if (goalType == "2") // This is a behavior that creates and stores a new EternalGoal
                {
                    EternalGoal eternalGoal = new EternalGoal(goalTitle, notes, worth);
                    _items.Add(eternalGoal);
                }
                else if (goalType == "3") // This is a behavior that collects target and bonus values and stores a new ChecklistGoal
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

    public void TrackProgress() // This is a method that lets the user record progress on a goal and updates the score
    {
        if (_items.Count == 0) // This is a behavior that checks if there are any goals to record
        {
            Console.WriteLine("You do not have any goals to record yet.");
        }
        else
        {
            DisplayTitles(); // This is a behavior that lists the goals and asks which one to record
            Console.Write("Which goal did you accomplish (or record)? ");
            int goalNumber = int.Parse(Console.ReadLine());

            if (goalNumber < 1 || goalNumber > _items.Count) // This is a behavior that validates the chosen goal number
            {
                Console.WriteLine("Invalid goal number.");
            }
            else
            {
                Goal chosenItem = _items[goalNumber - 1]; // This is a behavior that polymorphically calls MarkProgress() and updates _pointsBalance
                int pointsChange = chosenItem.MarkProgress();
                _pointsBalance += pointsChange;

                if (pointsChange > 0) // This is a behavior that displays feedback for earned or lost points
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

    public void WriteFile() // This is a method that saves the current score and all goals to a text file
    {
        Console.Write("What is the filename for the goal file? "); // This is a behavior that prompts the user for the save filename
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename)) // This is a behavior that writes the score and each goal's save string to the file
        {
            outputFile.WriteLine(_pointsBalance);

            foreach (Goal item in _items)
            {
                outputFile.WriteLine(item.FormatForFile());
            }
        }

        Console.WriteLine("Goals saved successfully.");
    }

    public void ReadFile() // This is a method that loads a saved score and goals back from a text file
    {
        Console.Write("What is the filename for the goal file? "); // This is a behavior that asks for the filename to load
        string filename = Console.ReadLine();

        if (File.Exists(filename) == false) // This is a behavior that checks whether the file exists before reading it
        {
            Console.WriteLine("File not found.");
        }
        else
        {
            string[] lines = File.ReadAllLines(filename); // This is a behavior that reads all lines from the file
            if (lines.Length == 0)
            {
                Console.WriteLine("The file is empty.");
            }
            else
            {
                _items.Clear(); // This is a behavior that clears existing goals and restores the saved score from line 0
                _pointsBalance = int.Parse(lines[0]);

                for (int i = 1; i < lines.Length; i++) // This is a behavior that parses each saved goal line and recreates the matching derived Goal object
                {
                    string line = lines[i];
                    if (line != "")
                    {
                        string[] typeAndDetails = line.Split(":");
                        string goalType = typeAndDetails[0];
                        string details = typeAndDetails[1];
                        string[] parts = details.Split("|");

                        if (goalType == "SimpleGoal") // This is a behavior that rebuilds a saved SimpleGoal
                        {
                            string goalTitle = parts[0];
                            string notes = parts[1];
                            int worth = int.Parse(parts[2]);
                            bool finished = (parts[3] == "True");
                            _items.Add(new SimpleGoal(goalTitle, notes, worth, finished));
                        }
                        else if (goalType == "EternalGoal") // This is a behavior that rebuilds a saved EternalGoal
                        {
                            string goalTitle = parts[0];
                            string notes = parts[1];
                            int worth = int.Parse(parts[2]);
                            _items.Add(new EternalGoal(goalTitle, notes, worth));
                        }
                        else if (goalType == "ChecklistGoal") // This is a behavior that rebuilds a saved ChecklistGoal
                        {
                            string goalTitle = parts[0];
                            string notes = parts[1];
                            int worth = int.Parse(parts[2]);
                            int extraPoints = int.Parse(parts[3]);
                            int maxCount = int.Parse(parts[4]);
                            int currentCount = int.Parse(parts[5]);
                            _items.Add(new ChecklistGoal(goalTitle, notes, worth, maxCount, extraPoints, currentCount));
                        }
                        else if (goalType == "NegativeGoal") // This is a behavior that rebuilds a saved NegativeGoal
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
