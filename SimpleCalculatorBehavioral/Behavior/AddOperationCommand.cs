namespace SimpleCalculatorBehavioral.Behavior
{
    /// <summary>
    /// Команда операции сложения.
    /// </summary>
    public class AddOperationCommand : BaseOperationCommand
    {
        public AddOperationCommand(double left, double right) : base(left, right)
        {
        }

        public override string Symbol => "+";

        protected override double PerformOperation()
        {
            return Left + Right;
        }
    }
}