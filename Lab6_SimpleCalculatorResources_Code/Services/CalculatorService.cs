using System;

namespace SimpleCalculatorResources.Services
{
    /// <summary>
    /// Сервис вычислений калькулятора.
    /// Выполняет базовые арифметические операции.
    /// </summary>
    public class CalculatorService
    {
        public double Calculate(double firstNumber, double secondNumber, string operation)
        {
            switch (operation)
            {
                case "+":
                    return firstNumber + secondNumber;
                case "-":
                    return firstNumber - secondNumber;
                case "*":
                    return firstNumber * secondNumber;
                case "/":
                    if (secondNumber == 0)
                    {
                        throw new DivideByZeroException("Нельзя делить на ноль.");
                    }
                    return firstNumber / secondNumber;
                default:
                    throw new InvalidOperationException("Неизвестная операция.");
            }
        }
    }
}
