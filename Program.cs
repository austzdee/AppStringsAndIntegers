using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {

        // create a List of intergers

        List<int> nums = new List<int> { 100, 250, 300, 40, 50 };

        // Ask the user for a number to divide each number in the list
        Console.WriteLine("Enter a number to divide each number in the list");
        string input = Console.ReadLine();

        // Try to parse the input to an integer
        if (int.TryParse(input, out int divisor))
        {
            // Loop through the list and divide each number by the user's input
            try
            {
                foreach (int num in nums)
                {
                    int result = num / divisor;
                    Console.WriteLine($"{num} divided by {divisor} is {result}");
                }
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer.");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();

    }
}