using System;

namespace SimpleCalculatorBehavioral.Behavior
{
    /// <summary>
    /// Команда операции деления.
    /// </summary>
    public class DivideOperationCommand : BaseOperationCommand
    {
        public DivideOperationCommand(double left, double right) : base(left, right)
        {
        }

        public override string Symbol => "/";

        protected override double PerformOperation()
        {
            if (Right == 0)
            {
                throw new DivideByZeroException("Нельзя делить на ноль.");
            }

            return Left / Right;
        }
    }
}