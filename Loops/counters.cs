using System;

class Counters
{
    static void Main(string[] args)
    {
        // Numbers that should be displayed: 2,4,6,8,10
        //The Loop should execute 5 times
        //the final value of the counter should be 12
        //the condition should be evaluated 6 times to get to a termination condition
        for (int initial = 2; initial <= 10; initial += 2)
        {
            Console.WriteLine(initial);
        }
    }
}
