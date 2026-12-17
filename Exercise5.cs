namespace BCTF5_NC
{
    internal class Exercise5
    {
        public static void Run()
        {
            int secretNumber = 25;
            int guess;

            do
            {
                Console.Write("Guess the number: ");
                guess = Convert.ToInt32(Console.ReadLine());

                if (guess > secretNumber)
                {
                    Console.WriteLine("Too high!");
                }
                else if (guess < secretNumber)
                {
                    Console.WriteLine("Too low!");
                }
                else
                {
                    Console.WriteLine("Correct!");
                }

            } while (guess != secretNumber);
        }
    }
}