using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using SimpleCalculatorBehavioral.Behavior;
using SimpleCalculatorBehavioral.Commands;
using SimpleCalculatorBehavioral.Models;

namespace SimpleCalculatorBehavioral.ViewModels
{
    /// <summary>
    /// Основная ViewModel калькулятора.
    /// Содержит состояние экрана, историю и команды пользовательского интерфейса.
    /// </summary>
    public class CalculatorViewModel : BaseViewModel
    {
        private readonly OperationCommandInvoker _invoker = new OperationCommandInvoker();

        private string _display = "0";
        private string _formulaDisplay = string.Empty;
        private double? _firstNumber;
        private string _currentOperator;
        private bool _isNewInput;

        public CalculatorViewModel()
        {
            HistoryItems = new ObservableCollection<OperationHistoryItem>();

            AppendSymbolCommand = new RelayCommand(AppendSymbol);
            SetOperatorCommand = new RelayCommand(SetOperator);
            CalculateCommand = new RelayCommand(delegate (object _) { CalculateResult(); });
            ClearCommand = new RelayCommand(delegate (object _) { ClearAll(); });
            UndoCommand = new RelayCommand(
                delegate (object _) { UndoLastOperation(); },
                delegate (object _) { return HistoryItems.Count > 0; });
        }

        /// <summary>
        /// Текст основного поля калькулятора.
        /// </summary>
        public string Display
        {
            get { return _display; }
            set { SetProperty(ref _display, value); }
        }

        /// <summary>
        /// Строка формулы над основным экраном.
        /// </summary>
        public string FormulaDisplay
        {
            get { return _formulaDisplay; }
            set { SetProperty(ref _formulaDisplay, value); }
        }

        /// <summary>
        /// История вычислений.
        /// </summary>
        public ObservableCollection<OperationHistoryItem> HistoryItems { get; private set; }

        public ICommand AppendSymbolCommand { get; private set; }
        public ICommand SetOperatorCommand { get; private set; }
        public ICommand CalculateCommand { get; private set; }
        public ICommand ClearCommand { get; private set; }
        public ICommand UndoCommand { get; private set; }

        private void AppendSymbol(object parameter)
        {
            string symbol = parameter == null ? null : parameter.ToString();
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

        private void SetOperator(object parameter)
        {
            string operation = parameter == null ? null : parameter.ToString();
            if (string.IsNullOrWhiteSpace(operation))
            {
                return;
            }

            double currentValue;
            if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out currentValue))
            {
                MessageBox.Show("Некорректное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_firstNumber.HasValue && !_isNewInput && !string.IsNullOrWhiteSpace(_currentOperator))
            {
                ExecuteAndStore(_firstNumber.Value, currentValue, _currentOperator);

                double resultValue;
                if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out resultValue))
                {
                    return;
                }

                _firstNumber = resultValue;
            }
            else
            {
                _firstNumber = currentValue;
            }

            _currentOperator = operation;
            FormulaDisplay = string.Format(
                CultureInfo.InvariantCulture,
                "{0} {1}",
                _firstNumber.HasValue ? _firstNumber.Value.ToString(CultureInfo.InvariantCulture) : "",
                _currentOperator);

            _isNewInput = true;
        }

        private void CalculateResult()
        {
            if (!_firstNumber.HasValue || string.IsNullOrWhiteSpace(_currentOperator))
            {
                return;
            }

            double secondNumber;
            if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out secondNumber))
            {
                MessageBox.Show("Некорректное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ExecuteAndStore(_firstNumber.Value, secondNumber, _currentOperator);

            double resultValue;
            if (double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out resultValue))
            {
                _firstNumber = resultValue;
                _currentOperator = null;
                _isNewInput = true;
            }
        }

        private void ExecuteAndStore(double left, double right, string operation)
        {
            try
            {
                ICalculatorOperationCommand command = CreateOperationCommand(left, right, operation);
                double result = _invoker.ExecuteCommand(command);

                FormulaDisplay = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1} {2} =",
                    left,
                    operation,
                    right);

                Display = result.ToString(CultureInfo.InvariantCulture);

                HistoryItems.Add(new OperationHistoryItem
                {
                    Expression = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0} {1} {2}",
                        left,
                        operation,
                        right),
                    ResultText = result.ToString(CultureInfo.InvariantCulture)
                });

                CommandManager.InvalidateRequerySuggested();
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

        private ICalculatorOperationCommand CreateOperationCommand(double left, double right, string operation)
        {
            switch (operation)
            {
                case "+":
                    return new AddOperationCommand(left, right);
                case "-":
                    return new SubtractOperationCommand(left, right);
                case "*":
                    return new MultiplyOperationCommand(left, right);
                case "/":
                    return new DivideOperationCommand(left, right);
                default:
                    throw new InvalidOperationException("Неизвестная операция.");
            }
        }

        private void UndoLastOperation()
        {
            ICalculatorOperationCommand command = _invoker.UndoLastCommand();
            if (command == null)
            {
                return;
            }

            double previousValue = command.Undo();
            Display = previousValue.ToString(CultureInfo.InvariantCulture);
            FormulaDisplay = "Отмена: " + command.GetDescription();

            if (HistoryItems.Count > 0)
            {
                HistoryItems.RemoveAt(HistoryItems.Count - 1);
            }

            _firstNumber = previousValue;
            _currentOperator = null;
            _isNewInput = true;

            CommandManager.InvalidateRequerySuggested();
        }

        public void ClearAll()
        {
            Display = "0";
            FormulaDisplay = string.Empty;
            _firstNumber = null;
            _currentOperator = null;
            _isNewInput = false;
            HistoryItems.Clear();
            _invoker.ClearHistory();

            CommandManager.InvalidateRequerySuggested();
        }

        /// <summary>
        /// Обрабатывает ввод с клавиатуры.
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

            if ((modifiers & ModifierKeys.Control) == ModifierKeys.Control && key == Key.Z)
            {
                UndoLastOperation();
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