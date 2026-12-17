namespace BCTF5_NC
{
    internal class Exercise9
    {
        public static void Run()
        {
            Console.Write("Enter maximum number: ");
            int maxNumber = int.Parse(Console.ReadLine());

            for (int i = 1; i <= maxNumber; i++)
            {
                for (int j = 1; j <= maxNumber; j++)
                {
                    Console.Write($"{i * j,4}");
                }

                Console.WriteLine();
            }
        }
    }
}