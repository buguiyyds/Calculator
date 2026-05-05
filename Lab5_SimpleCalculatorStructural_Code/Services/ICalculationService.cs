namespace SimpleCalculatorStructural.Services
{
    /// <summary>
    /// Общий интерфейс сервиса вычислений.
    /// </summary>
    public interface ICalculationService
    {
        double Calculate(double firstNumber, double secondNumber, string operation);
    }
}
