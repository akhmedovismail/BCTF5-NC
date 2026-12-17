namespace BCTF5_NC
{
    internal class Exercise1
    {
        public static void Run()
        {
            Console.WriteLine("Numbers from 1 to 100:");

            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("Even numbers:");

            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0)
                    Console.WriteLine(i);
            }

            Console.WriteLine("Odd numbers:");

            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 != 0)
                    Console.WriteLine(i);
            }

            Console.WriteLine("Numbers from 100 to 1:");

            for (int i = 100; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
        }
    }
}
