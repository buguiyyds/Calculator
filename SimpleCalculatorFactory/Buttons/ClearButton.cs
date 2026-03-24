namespace SimpleCalculatorFactory.Buttons
{
    public class ClearButton : CalculatorButton
    {
        public ClearButton() : base("C")
        {
        }

        public override string Press() => Label;
    }
}