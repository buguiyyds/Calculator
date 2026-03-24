namespace SimpleCalculatorFactory.Buttons
{
    public class OperatorButton : CalculatorButton
    {
        public OperatorButton(string operation) : base(operation)
        {
        }

        public override string Press() => Label;
    }
}