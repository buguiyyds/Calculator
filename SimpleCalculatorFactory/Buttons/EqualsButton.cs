namespace SimpleCalculatorFactory.Buttons
{
    public class EqualsButton : CalculatorButton
    {
        public EqualsButton() : base("=")
        {
        }

        public override string Press() => Label;
    }
}