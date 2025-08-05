namespace BroCodeForLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // For Loops = Repeats a section of code a limited (FINITE amount of times) number of times

            //Remember 3 statements to fill in: defining the loop, statement, and incrementing the index
            /*for (int index = 0; index <= 10; index++)
            {
                Console.WriteLine(index);
            }
            */

            // Example of a for loop that counts down from 10 to 0 with a decrement of 2
            for (int index = 10; index >= 0; index-=2)
            {
                Console.WriteLine(index);
            }

            Console.WriteLine("Happy New Year!");
        }
    }
}
