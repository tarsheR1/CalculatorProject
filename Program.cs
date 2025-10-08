using CalculatorProject;

class Program
{
    static void Main()
    {
        var calculator = new Calculator();

        while (true)
        {
            calculator.DisplayAvailableOperations();
         
            // Input
            Console.WriteLine("Введите первое число:");
            if(!double.TryParse(Console.ReadLine(), out double num1))
            {
                Console.WriteLine("Некорректный ввод числа!");
                continue;
            }

            Console.WriteLine("Введите операцию");
            string operation = Console.ReadLine()?.Trim();

            if (!calculator.IsOperationAvailable(operation))
            {
                Console.WriteLine($"Ошибка: Операция недосптна!\n");
                continue;
            }

            Console.WriteLine("Введите второе число:");
            if (!double.TryParse(Console.ReadLine(), out double num2))
            {
                Console.WriteLine("Некорректный ввод числа!");
                continue;
            }

            // Calculation and output
            try
            {
                double result = calculator.Calculate(operation, num1, num2);
                Console.WriteLine($"Результат: {result}\n");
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
        }
    }
}