class Accumulator
{
    static void Main(string[] args)
    {
        int[] transactions = { 100, 250, 150, 300, 200 };
        int total = 0;

        for (int i = 0; i < transactions.Length; i++)
        {
            total += transactions[i];
        }

        Console.WriteLine($"The total of the transactions is: {total}");
    }
}