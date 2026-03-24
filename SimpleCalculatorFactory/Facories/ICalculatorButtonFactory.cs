using SimpleCalculatorFactory.Buttons;

namespace SimpleCalculatorFactory.Factories
{
    public interface ICalculatorButtonFactory
    {
        CalculatorButton CreateButton(CalculatorButtonType type, string value);
    }
}