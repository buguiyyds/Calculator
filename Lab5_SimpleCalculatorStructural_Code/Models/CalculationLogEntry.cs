namespace SimpleCalculatorStructural.Models
{
    /// <summary>
    /// Элемент истории вычислений.
    /// </summary>
    public class CalculationLogEntry
    {
        public string Expression { get; set; }
        public string ResultText { get; set; }
    }
}
