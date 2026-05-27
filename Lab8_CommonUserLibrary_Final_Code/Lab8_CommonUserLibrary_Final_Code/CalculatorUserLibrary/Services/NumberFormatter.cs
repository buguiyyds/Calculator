using System.Globalization;

namespace CalculatorUserLibrary.Services
{
    /// <summary>
    /// Общий форматтер чисел для единообразного вывода результата.
    /// </summary>
    public class NumberFormatter
    {
        private readonly int _decimalPlaces;

        public NumberFormatter(int decimalPlaces)
        {
            if (decimalPlaces < 0)
            {
                decimalPlaces = 0;
            }

            if (decimalPlaces > 6)
            {
                decimalPlaces = 6;
            }

            _decimalPlaces = decimalPlaces;
        }

        public string Format(double value)
        {
            string format = "F" + _decimalPlaces.ToString(CultureInfo.InvariantCulture);
            return value.ToString(format, CultureInfo.InvariantCulture);
        }
    }
}
