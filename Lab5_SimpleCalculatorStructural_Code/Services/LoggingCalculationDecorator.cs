using System;
using System.Globalization;
using SimpleCalculatorStructural.Models;

namespace SimpleCalculatorStructural.Services
{
    /// <summary>
    /// Декоратор журналирования вычислений.
    /// После выполнения операции передает запись в историю.
    /// </summary>
    public class LoggingCalculationDecorator : CalculationServiceDecorator
    {
        private readonly Action<CalculationLogEntry> _historyCallback;

        public LoggingCalculationDecorator(ICalculationService innerService, Action<CalculationLogEntry> historyCallback)
            : base(innerService)
        {
            _historyCallback = historyCallback;
        }

        public override double Calculate(double firstNumber, double secondNumber, string operation)
        {
            double result = base.Calculate(firstNumber, secondNumber, operation);

            if (_historyCallback != null)
            {
                _historyCallback(new CalculationLogEntry
                {
                    Expression = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0} {1} {2}",
                        firstNumber,
                        operation,
                        secondNumber),
                    ResultText = result.ToString(CultureInfo.InvariantCulture)
                });
            }

            return result;
        }
    }
}
