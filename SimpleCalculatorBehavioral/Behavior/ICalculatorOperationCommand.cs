namespace SimpleCalculatorBehavioral.Behavior
{
    /// <summary>
    /// Интерфейс команды арифметической операции.
    /// Каждая команда умеет выполнять операцию и отменять её результат.
    /// </summary>
    public interface ICalculatorOperationCommand
    {
        double Left { get; }
        double Right { get; }
        string Symbol { get; }
        double Result { get; }

        double Execute();
        double Undo();
        string GetDescription();
    }
}