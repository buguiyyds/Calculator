using System;
using SimpleCalculatorFactory.Buttons;

namespace SimpleCalculatorFactory.Factories
{
    public class CalculatorButtonFactory : ICalculatorButtonFactory
    {
        public CalculatorButton CreateButton(CalculatorButtonType type, string value)
        {
            return type switch
            {
                CalculatorButtonType.Digit => new DigitButton(value),
                CalculatorButtonType.Operator => new OperatorButton(value),
                CalculatorButtonType.Equals => new EqualsButton(),
                CalculatorButtonType.Clear => new ClearButton(),
                CalculatorButtonType.Decimal => new DecimalButton(),
                _ => throw new ArgumentException("Unknown button type.")
            };
        }
    }
}