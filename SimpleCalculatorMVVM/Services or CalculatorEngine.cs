using System;

namespace SimpleCalculatorMVVM.Services
{
    /// <summary>
    /// Сервис, выполняющий базовые арифметические операции.
    /// </summary>
    public class CalculatorEngine
    {
        /// <summary>
        /// Выполняет вычисление по двум операндам и знаку операции.
        /// </summary>
        public double Calculate(double firstNumber, double secondNumber, string operation)
        {
            return operation switch
            {
                "+" => firstNumber + secondNumber,
                "-" => firstNumber - secondNumber,
                "*" => firstNumber * secondNumber,
                "/" => secondNumber == 0
                    ? throw new DivideByZeroException("Нельзя делить на ноль.")
                    : firstNumber / secondNumber,
                _ => throw new InvalidOperationException("Неизвестная операция.")
            };
        }
    }
}