namespace SimpleCalculatorStructural.Services
{
    /// <summary>
    /// Базовый декоратор сервиса вычислений.
    /// Хранит ссылку на вложенный сервис и передает вызов дальше.
    /// </summary>
    public abstract class CalculationServiceDecorator : ICalculationService
    {
        protected readonly ICalculationService InnerService;

        protected CalculationServiceDecorator(ICalculationService innerService)
        {
            InnerService = innerService;
        }

        public virtual double Calculate(double firstNumber, double secondNumber, string operation)
        {
            return InnerService.Calculate(firstNumber, secondNumber, operation);
        }
    }
}
