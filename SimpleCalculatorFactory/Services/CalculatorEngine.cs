using System;

namespace SimpleCalculatorFactory.Services
{
    /// <summary>
    /// Performs basic arithmetic operations for the calculator.
    /// </summary>
    public class CalculatorEngine
    {
        /// <summary>
        /// Calculates a result based on two numbers and the selected operator.
        /// </summary>
        /// <param name="firstNumber">The first operand.</param>
        /// <param name="secondNumber">The second operand.</param>
        /// <param name="operation">The arithmetic operator: +, -, *, /.</param>
        /// <returns>The calculation result.</returns>
        /// <exception cref="DivideByZeroException">Thrown when dividing by zero.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the operator is unknown.</exception>
        public double Calculate(double firstNumber, double secondNumber, string operation)
        {
            return operation switch
            {
                "+" => firstNumber + secondNumber,
                "-" => firstNumber - secondNumber,
                "*" => firstNumber * secondNumber,
                "/" => secondNumber == 0
                    ? throw new DivideByZeroException("Cannot divide by zero.")
                    : firstNumber / secondNumber,
                _ => throw new InvalidOperationException("Unknown operation.")
            };
        }
    }
}