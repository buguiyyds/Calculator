namespace SimpleCalculatorFactory.Buttons
{
    public class DigitButton : CalculatorButton
    {
        public DigitButton(string digit) : base(digit)
        {
        }

        public override string Press() => Label;
    }
}