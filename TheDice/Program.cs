// See https://aka.ms/new-console-template for more information

using System;

internal class Program
{
    public static void Main(string[] args)
    {
        int throwCount;

        Console.WriteLine("Welcome to the dice throwing simulator!\n");

        Console.WriteLine("How many dice rolls would you like to simulate?");
        throwCount = Convert.ToInt32(Console.ReadLine());

        ThrowDice(throwCount);
    }

    private static void ThrowDice(int n)
    {
        // Create instance of second class initialize array
        DiceRoller roller = new DiceRoller();
        int[] tallies = roller.RollDice(n);
        
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine("Total number of rolls = " + n + ".\n");
        
        // Loop through the array and print counts
        for (int i = 0; i < tallies.Length; i++)
        {
            int diceSum = i + 2; // Convert array index to dice 
            double percentage = ((double)tallies[i] / n) * 100;
            int asteriskCount = (int)Math.Round(percentage);
            
            string asterisks = ToAsterisk(asteriskCount);
            Console.WriteLine(diceSum + ": " + asterisks);
        }
        
        Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
    }
    
    private static string ToAsterisk(int n)
    {
        string allAsters = "";
        for (int i = 0; i < n; i++)
        {
            allAsters += "*";
        }
        return allAsters;
    }
}

// Second class for dice rolling simulation
public class DiceRoller
{
    private Random rnd = new Random();
    
    public int[] RollDice(int numberOfRolls)
    {
        int[] tallies = new int[11]; // Index 0 = sum of 2, Index 1 = sum of 3, ..., Index 10 = sum of 12
        
        for (int i = 0; i < numberOfRolls; i++)
        {
            int dice1 = rnd.Next(1, 7);
            int dice2 = rnd.Next(1, 7);
            int total = dice1 + dice2;
            
            tallies[total - 2]++; // Subtract 2 because array starts at index 0
        }
        
        return tallies; // Return the array to the calling class
    }
}