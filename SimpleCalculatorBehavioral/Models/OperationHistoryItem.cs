namespace SimpleCalculatorBehavioral.Models
{
    /// <summary>
    /// Элемент истории вычислений.
    /// </summary>
    public class OperationHistoryItem
    {
        public string Expression { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
    }
}