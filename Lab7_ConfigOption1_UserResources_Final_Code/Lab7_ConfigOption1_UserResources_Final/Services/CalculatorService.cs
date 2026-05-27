using System;

namespace SimpleCalculatorConfigOption1.Services
{
    /// <summary>
    /// Сервис вычислений калькулятора.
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
