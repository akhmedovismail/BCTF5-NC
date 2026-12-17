namespace BCTF5_NC
{
    internal class Exercise2
    {
        public static void Run()
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }

            Console.WriteLine($"Sum: {sum}");
        }
    }
}