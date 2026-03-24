namespace SimpleCalculatorFactory.Buttons
{
    public abstract class CalculatorButton
    {
        public string Label { get; }

        protected CalculatorButton(string label)
        {
            Label = label;
        }

        public abstract string Press();
    }
}