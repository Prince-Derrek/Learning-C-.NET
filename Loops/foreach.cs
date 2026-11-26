class ForEachLoop
{
    static void Main(string[] args)
    {
        //create a list of employees || List<T> T stands for type ie datatype of the elements
        var employees = new List<string>
        {
          "Alice",
          "Brian",
          "Caroline",
          "David",
          "Esther"
        };

        foreach (string employee in employees)
        {
            Console.WriteLine(employee);
            Console.WriteLine($"{employee} has been processed");
        }
    }
}