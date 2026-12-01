// For the Creativity or Stretch Challenge I have added a NegativeGoal class
// to keep track of bad habits and subtract points when those habits are noticed.

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.RunMenu();
    }
}
