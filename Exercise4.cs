namespace BCTF5_NC
{
    internal class Exercise4
    {
        public static void Run()
        {
            string correctPassword = "admin123";
            string password = "";

            while (password != correctPassword)
            {
                Console.Write("Enter password: ");
                password = Console.ReadLine();

                if (password != correctPassword)
                {
                    Console.WriteLine("Incorrect password. Try again!");
                }
            }

            Console.WriteLine("Welcome to the system!");
        }
    }
}