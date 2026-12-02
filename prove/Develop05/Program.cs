// For the Creativity or Stretch Challenge I have added a NegativeGoal class
// to keep track of bad habits and subtract points when those habits are noticed.

using System;

class Program
{
    static void Main(string[] args) // This is a method that starts the Eternal Quest program
    {
        GoalManager manager = new GoalManager(); // This is a behavior that creates the GoalManager object
        manager.RunMenu(); // This is a behavior that starts the main menu loop
    }
}
