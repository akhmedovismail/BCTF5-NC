namespace BCTF5_NC
{
    internal class Exercise6
    {
        public static void Run()
        {
            try
            {
                Console.Write("Enter first number: ");
                int firstNumber = int.Parse(Console.ReadLine());

                Console.Write("Enter second number: ");
                int secondNumber = int.Parse(Console.ReadLine());

                Console.Write("Enter operation (+, -, *, /): ");
                char operation = char.Parse(Console.ReadLine());

                switch (operation)
                {
                    case '+':
                        Console.WriteLine($"Result: {firstNumber + secondNumber}");
                        break;

                    case '-':
                        Console.WriteLine($"Result: {firstNumber - secondNumber}");
                        break;

                    case '*':
                        Console.WriteLine($"Result: {firstNumber * secondNumber}");
                        break;

                    case '/':
                        Console.WriteLine($"Result: {firstNumber / secondNumber}");
                        break;

                    default:
                        Console.WriteLine("Invalid operation.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input format.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero.");
            }
        }
    }
}