class BreakContinue
{
    static void Main(string[] args)
    {
        for (int i = 0; i <= 15; i++)
        {
            if (i > 11)
            {
                break;
            }

            if (i % 3 != 0)
            {
                Console.WriteLine(i);
                continue;
            }

        }
    }
}