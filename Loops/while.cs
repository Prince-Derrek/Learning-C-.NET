using System;

class WhileLoop
{
    static void Main(string[] args)
    {
        int total = 0;
        int userInput = 0;
        while (userInput != -1)
        {
            Console.WriteLine("Please enter a number:");
            string actualInput = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(actualInput))
            {
                throw new InvalidOperationException("Invalid input. Number expected");
            }

            userInput = Convert.ToInt32(actualInput);

            total += userInput;
        }

        Console.WriteLine($"The total of the input numbers is: {total + 1}");
    }
}