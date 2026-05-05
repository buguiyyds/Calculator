using System;

namespace SimpleCalculatorStructural.Services
{
    /// <summary>
    /// Декоратор проверки корректности данных.
    /// Добавляет защиту от деления на ноль и пустого оператора.
    /// </summary>
    public class ValidationCalculationDecorator : CalculationServiceDecorator
    {
        public ValidationCalculationDecorator(ICalculationService innerService)
            : base(innerService)
        {
        }

        public override double Calculate(double firstNumber, double secondNumber, string operation)
        {
            if (string.IsNullOrWhiteSpace(operation))
            {
                throw new InvalidOperationException("Операция не выбрана.");
            }

            if (operation == "/" && secondNumber == 0)
            {
                throw new DivideByZeroException("Нельзя делить на ноль.");
            }

            return base.Calculate(firstNumber, secondNumber, operation);
        }
    }
}
