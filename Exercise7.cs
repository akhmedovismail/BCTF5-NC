namespace BCTF5_NC
{
    internal class Exercise7
    {
        public static void Run()
        {
            int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };

            int sum = 0;
            int max = numbers[0];
            int min = numbers[0];
            int evenCount = 0;

            foreach (int number in numbers)
            {
                sum += number;

                if (number > max)
                {
                    max = number;
                }

                if (number < min)
                {
                    min = number;
                }

                if (number % 2 == 0)
                {
                    evenCount++;
                }
            }

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Maximum: {max}");
            Console.WriteLine($"Minimum: {min}");
            Console.WriteLine($"Even numbers count: {evenCount}");
        }
    }
}