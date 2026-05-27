namespace CalculatorUserLibrary.Models
{
    /// <summary>
    /// Общая модель записи истории вычислений.
    /// </summary>
    public class CalculationHistoryItem
    {
        public string Expression { get; set; }
        public string ResultText { get; set; }
    }
}
