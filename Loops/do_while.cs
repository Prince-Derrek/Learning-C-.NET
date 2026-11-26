class DoWhileLoop
{
    static void Main(string[] args)
    {
        string continuance;
        do
        {
            Console.WriteLine(
                @"Trial Menu:
                    1. View Account Balance
                    2. View Transaction History
                    3. Exit");

            string option = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(option))
            {
                throw new InvalidOperationException("Invalid Input. Please try again");
            }

            Console.WriteLine($"The option picked is: {option}");

            Console.WriteLine("Would you like to pick another option? (y for Yes, n for No)");
            continuance = Console.ReadLine().ToLower();
            if (string.IsNullOrWhiteSpace(continuance))
            {
                throw new InvalidOperationException("Invalid Input. Please try again");
            }

        } while (continuance == "y");
    }
}