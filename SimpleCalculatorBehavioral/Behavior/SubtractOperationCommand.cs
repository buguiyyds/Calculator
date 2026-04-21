namespace SimpleCalculatorBehavioral.Behavior
{
    /// <summary>
    /// Команда операции вычитания.
    /// </summary>
    public class SubtractOperationCommand : BaseOperationCommand
    {
        public SubtractOperationCommand(double left, double right) : base(left, right)
        {
        }

        public override string Symbol => "-";

        protected override double PerformOperation()
        {
            return Left - Right;
        }
    }
}