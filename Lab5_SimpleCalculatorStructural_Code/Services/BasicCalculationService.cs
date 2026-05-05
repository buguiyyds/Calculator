using System;

namespace SimpleCalculatorStructural.Services
{
    /// <summary>
    /// Базовый сервис вычислений.
    /// Выполняет только арифметические операции без дополнительного поведения.
    /// </summary>
    public class BasicCalculationService : ICalculationService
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
                    return firstNumber / secondNumber;
                default:
                    throw new InvalidOperationException("Неизвестная операция.");
            }
        }
    }
}
