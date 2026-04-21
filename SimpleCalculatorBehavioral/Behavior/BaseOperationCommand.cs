using System.Globalization;

namespace SimpleCalculatorBehavioral.Behavior
{
    /// <summary>
    /// Базовый класс арифметической команды.
    /// Хранит операнды и результат выполнения.
    /// </summary>
    public abstract class BaseOperationCommand : ICalculatorOperationCommand
    {
        protected BaseOperationCommand(double left, double right)
        {
            Left = left;
            Right = right;
        }

        public double Left { get; }
        public double Right { get; }
        public abstract string Symbol { get; }
        public double Result { get; protected set; }

        public double Execute()
        {
            Result = PerformOperation();
            return Result;
        }

        public double Undo()
        {
            return Left;
        }

        public string GetDescription()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} {1} {2} = {3}",
                Left,
                Symbol,
                Right,
                Result);
        }

        protected abstract double PerformOperation();
    }
}