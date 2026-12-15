namespace SelectionStatementExercise
{
    public class Program
    {
        static void Main(string[] args)
        {
            var r = 42;
            int userInput = 1;
            while (userInput != 0 )
            {
                Console.WriteLine("Enter your number; enter 0 to quit:");
                userInput = int.Parse(Console.ReadLine()!);
                if (userInput==r)
                {
                    Console.WriteLine("Correcto!!");
                    break;
                }
                else if (userInput != 0)
                {
                    if (userInput < r)
                    {
                        Console.WriteLine("Your number was low!");
                    }
                    else
                    {
                        Console.WriteLine("Your number was high!");
                    }
                    Console.WriteLine("Try again!");
                }
            }

        }
    }
}
