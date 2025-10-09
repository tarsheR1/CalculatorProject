using CalculatorProject;

internal class CalculatorInput
{

    public static double NumberInput()
    {
        Console.WriteLine("\nВведите число:");
        double num;

        while (!double.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Некорректный ввод числа! Введите новое число");
        }

        return num;
    }

    public static string OperationInput(Calculator calculator)
    {
        Console.WriteLine("\nВведите операцию");
        string operation = Console.ReadLine()?.Trim();

        while (!calculator.IsOperationAvailable(operation))
        {
            Console.WriteLine($"Ошибка: Операция недосптна! Введите опреацию из списка доступных");
            operation = Console.ReadLine()?.Trim();
            continue;
        }

        return operation;
    }
}