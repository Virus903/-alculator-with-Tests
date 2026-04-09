using CalculatorApp;

Console.WriteLine("=== Калькулятор ===\n");

Calculator calc = new Calculator();

Console.WriteLine($"10 + 5 = {calc.Add(10, 5)}");
Console.WriteLine($"10 - 5 = {calc.Subtract(10, 5)}");
Console.WriteLine($"10 * 5 = {calc.Multiply(10, 5)}");
Console.WriteLine($"10 / 5 = {calc.Divide(10, 5)}");

try
{
    Console.WriteLine($"10 / 0 = {calc.Divide(10, 0)}");
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();