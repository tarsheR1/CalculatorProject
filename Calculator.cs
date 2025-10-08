namespace CalculatorProject
{
    class Calculator
    {
        delegate double MathOperation(double a, double b);

        private Dictionary<string, MathOperation> operations;

        public Calculator()
        {
            operations = new Dictionary<string, MathOperation>
            {
                { "+", (a, b) => a + b },
                { "-", (a, b) => a - b },
                { "*", (a, b) => a * b },
                { "/", Divide },
                { "^", Power },
                { "%", (a, b) => a % b }
            };
        }

        public double Calculate(string operation, double a, double b)
        {
                return operations[operation](a, b);
        }
        
        public bool IsOperationAvailable(string operation)
        {
            if (operations.ContainsKey(operation))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void DisplayAvailableOperations()
        {
            Console.WriteLine("Доступные операции: " + string.Join(", ", operations.Keys));
        }

        // Custom operations
        private double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Деление на ноль!");
            }
            else
            {
                return a / b;
            }
        }

        private double Power(double a, double b) => Math.Pow(a, b);
    }
}
