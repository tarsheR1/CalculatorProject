using CalculatorProject;
using System.Reflection.Emit;

class Program 
{
    static void Main()
    {
        var calculator = new Calculator();

        while (true)
        {
            calculator.DisplayAvailableOperations();

            // Input
            double num1 = CalculatorInput.NumberInput();

            string operation = CalculatorInput.OperationInput(calculator);

            double num2 = CalculatorInput.NumberInput();

            // Calculation and output
            try
            {
                double result = calculator.Calculate(operation, num1, num2);
                Console.WriteLine($"\nРезультат: {result}\n\n\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}\n");
            }

            // Exit
            Console.WriteLine("Для выхода введите - 'q', для продолжения любою клавишу");

            string input = Console.ReadLine();
            if (input?.Trim().ToLower() == "q")
            {
                break;
            }
            Console.WriteLine("\n\n\n");
        }
    }
}