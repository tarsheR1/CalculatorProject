using CalculatorProject;

internal class CalculatorInput
{

    public static double NumberInput()
    {
        Console.WriteLine("Введите число:");
        double num;

        while (!double.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Некорректный ввод числа! Введите новое число");
        }

        return num;
    }

    public static string OperationInput(Calculator calculator)
    {
        string operation = Console.ReadLine()?.Trim();

        while (!calculator.IsOperationAvailable(operation))
        {
            operation = Console.ReadLine()?.Trim();
            Console.WriteLine($"Ошибка: Операция недосптна! Введите опреацию из списка доступных\n");
            continue;
        }

        return operation;
    }
}