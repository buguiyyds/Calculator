using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using SimpleCalculatorMVVM.Commands;
using SimpleCalculatorMVVM.Services;

namespace SimpleCalculatorMVVM.ViewModels
{
    /// <summary>
    /// Основная ViewModel калькулятора.
    /// Хранит состояние экрана, формулу и команды пользователя.
    /// </summary>
    public class CalculatorViewModel : BaseViewModel
    {
        private readonly CalculatorEngine _calculatorEngine = new();

        private string _display = "0";
        private string _formulaDisplay = string.Empty;
        private double? _firstNumber;
        private string? _currentOperator;
        private bool _isNewInput;

        public CalculatorViewModel()
        {
            AppendSymbolCommand = new RelayCommand(AppendSymbol);
            SetOperatorCommand = new RelayCommand(SetOperator);
            CalculateCommand = new RelayCommand(_ => CalculateResult());
            ClearCommand = new RelayCommand(_ => ClearAll());
        }

        /// <summary>
        /// Текст основного экрана калькулятора.
        /// </summary>
        public string Display
        {
            get => _display;
            set => SetProperty(ref _display, value);
        }

        /// <summary>
        /// Текст строки формулы над основным экраном.
        /// </summary>
        public string FormulaDisplay
        {
            get => _formulaDisplay;
            set => SetProperty(ref _formulaDisplay, value);
        }

        /// <summary>
        /// Команда добавления цифры или десятичной точки.
        /// </summary>
        public ICommand AppendSymbolCommand { get; }

        /// <summary>
        /// Команда выбора арифметической операции.
        /// </summary>
        public ICommand SetOperatorCommand { get; }

        /// <summary>
        /// Команда вычисления результата.
        /// </summary>
        public ICommand CalculateCommand { get; }

        /// <summary>
        /// Команда очистки состояния калькулятора.
        /// </summary>
        public ICommand ClearCommand { get; }

        /// <summary>
        /// Обрабатывает добавление цифры или десятичной точки.
        /// </summary>
        private void AppendSymbol(object? parameter)
        {
            string? symbol = parameter?.ToString();
            if (string.IsNullOrWhiteSpace(symbol))
            {
                return;
            }

            if (symbol == ".")
            {
                AppendDecimalPoint();
                return;
            }

            AppendDigit(symbol);
        }

        /// <summary>
        /// Добавляет цифру в текущее значение.
        /// </summary>
        private void AppendDigit(string digit)
        {
            if (Display == "0" || _isNewInput)
            {
                Display = digit;
                _isNewInput = false;
            }
            else
            {
                Display += digit;
            }
        }

        /// <summary>
        /// Добавляет десятичную точку, если ее еще нет в текущем числе.
        /// </summary>
        private void AppendDecimalPoint()
        {
            if (_isNewInput)
            {
                Display = "0.";
                _isNewInput = false;
                return;
            }

            if (!Display.Contains("."))
            {
                Display += ".";
            }
        }

        /// <summary>
        /// Сохраняет выбранную операцию и подготавливает ввод следующего числа.
        /// </summary>
        private void SetOperator(object? parameter)
        {
            string? operation = parameter?.ToString();
            if (string.IsNullOrWhiteSpace(operation))
            {
                return;
            }

            if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentValue))
            {
                MessageBox.Show("Некорректное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_firstNumber.HasValue && !_isNewInput && _currentOperator != null)
            {
                try
                {
                    double left = _firstNumber.Value;
                    double result = _calculatorEngine.Calculate(left, currentValue, _currentOperator);

                    FormulaDisplay = $"{left.ToString(CultureInfo.InvariantCulture)} {_currentOperator} {currentValue.ToString(CultureInfo.InvariantCulture)}";
                    Display = result.ToString(CultureInfo.InvariantCulture);
                    _firstNumber = result;
                }
                catch (DivideByZeroException ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    ClearAll();
                    return;
                }
            }
            else
            {
                _firstNumber = currentValue;
            }

            _currentOperator = operation;
            FormulaDisplay = $"{_firstNumber?.ToString(CultureInfo.InvariantCulture)} {_currentOperator}";
            _isNewInput = true;
        }

        /// <summary>
        /// Выполняет итоговое вычисление по сохраненному оператору.
        /// </summary>
        private void CalculateResult()
        {
            if (!_firstNumber.HasValue || string.IsNullOrWhiteSpace(_currentOperator))
            {
                return;
            }

            if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out double secondNumber))
            {
                MessageBox.Show("Некорректное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                double first = _firstNumber.Value;
                double result = _calculatorEngine.Calculate(first, secondNumber, _currentOperator);

                FormulaDisplay = $"{first.ToString(CultureInfo.InvariantCulture)} {_currentOperator} {secondNumber.ToString(CultureInfo.InvariantCulture)} =";
                Display = result.ToString(CultureInfo.InvariantCulture);

                _firstNumber = result;
                _currentOperator = null;
                _isNewInput = true;
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ClearAll();
            }
        }

        /// <summary>
        /// Сбрасывает калькулятор в исходное состояние.
        /// </summary>
        public void ClearAll()
        {
            Display = "0";
            FormulaDisplay = string.Empty;
            _firstNumber = null;
            _currentOperator = null;
            _isNewInput = false;
        }

        /// <summary>
        /// Обрабатывает ввод с клавиатуры.
        /// Вызывается из окна, но вся логика остается во ViewModel.
        /// </summary>
        public void HandleKeyboardInput(Key key, ModifierKeys modifiers)
        {
            if (key >= Key.D0 && key <= Key.D9)
            {
                AppendDigit((key - Key.D0).ToString());
                return;
            }

            if (key >= Key.NumPad0 && key <= Key.NumPad9)
            {
                AppendDigit((key - Key.NumPad0).ToString());
                return;
            }

            switch (key)
            {
                case Key.Add:
                    SetOperator("+");
                    break;

                case Key.Subtract:
                    SetOperator("-");
                    break;

                case Key.Multiply:
                    SetOperator("*");
                    break;

                case Key.Divide:
                    SetOperator("/");
                    break;

                case Key.OemPlus:
                    if ((modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                    {
                        SetOperator("+");
                    }
                    else
                    {
                        CalculateResult();
                    }
                    break;

                case Key.OemMinus:
                    SetOperator("-");
                    break;

                case Key.Oem2:
                    SetOperator("/");
                    break;

                case Key.D8:
                    if ((modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                    {
                        SetOperator("*");
                    }
                    break;

                case Key.Decimal:
                case Key.OemPeriod:
                    AppendDecimalPoint();
                    break;

                case Key.Enter:
                    CalculateResult();
                    break;

                case Key.Escape:
                    ClearAll();
                    break;
            }
        }
    }
}