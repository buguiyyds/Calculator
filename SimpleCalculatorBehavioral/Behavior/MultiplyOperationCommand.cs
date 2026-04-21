namespace SimpleCalculatorBehavioral.Behavior
{
    /// <summary>
    /// Команда операции умножения.
    /// </summary>
    public class MultiplyOperationCommand : BaseOperationCommand
    {
        public MultiplyOperationCommand(double left, double right) : base(left, right)
        {
        }

        public override string Symbol => "*";

        protected override double PerformOperation()
        {
            return Left * Right;
        }
    }
}