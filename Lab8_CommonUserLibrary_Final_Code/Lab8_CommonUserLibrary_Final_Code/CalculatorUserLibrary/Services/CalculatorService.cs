using System;

namespace CalculatorUserLibrary.Services
{
    /// <summary>
    /// Общий сервис арифметических вычислений.
    /// Может использоваться в нескольких пользовательских приложениях.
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
