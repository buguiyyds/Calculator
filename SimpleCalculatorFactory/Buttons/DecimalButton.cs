namespace SimpleCalculatorFactory.Buttons
{
    public class DecimalButton : CalculatorButton
    {
        public DecimalButton() : base(".")
        {
        }

        public override string Press() => Label;
    }
}