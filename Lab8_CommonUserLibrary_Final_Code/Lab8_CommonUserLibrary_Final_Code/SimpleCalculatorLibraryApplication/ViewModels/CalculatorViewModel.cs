using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using CalculatorUserLibrary.Commands;
using CalculatorUserLibrary.Models;
using CalculatorUserLibrary.Services;
using CalculatorUserLibrary.ViewModels;

namespace SimpleCalculatorLibraryApplication.ViewModels
{
    /// <summary>
    /// ViewModel основного WPF-приложения.
    /// Повторно используемые классы берутся из общей пользовательской библиотеки.
    /// </summary>
    public class CalculatorViewModel : BaseViewModel
    {
        private readonly CalculatorService _calculatorService = new CalculatorService();
        private readonly NumberFormatter _formatter = new NumberFormatter(2);
        private readonly LibraryInfoService _libraryInfoService = new LibraryInfoService();

        private string _display = "0.00";
        private string _formulaDisplay = string.Empty;
        private double? _firstNumber;
        private string _currentOperator;
        private bool _isNewInput;

        public CalculatorViewModel()
        {
            HistoryItems = new ObservableCollection<CalculationHistoryItem>();

            AppendSymbolCommand = new RelayCommand(AppendSymbol);
            SetOperatorCommand = new RelayCommand(SetOperator);
            CalculateCommand = new RelayCommand(delegate(object _) { CalculateResult(); });
            ClearCommand = new RelayCommand(delegate(object _) { ClearAll(); });
            ShowLibraryInfoCommand = new RelayCommand(delegate(object _) { ShowLibraryInfo(); });
        }

        public string Display
        {
            get { return _display; }
            set { SetProperty(ref _display, value); }
        }

        public string FormulaDisplay
        {
            get { return _formulaDisplay; }
            set { SetProperty(ref _formulaDisplay, value); }
        }

        public ObservableCollection<CalculationHistoryItem> HistoryItems { get; private set; }
        public ICommand AppendSymbolCommand { get; private set; }
        public ICommand SetOperatorCommand { get; private set; }
        public ICommand CalculateCommand { get; private set; }
        public ICommand ClearCommand { get; private set; }
        public ICommand ShowLibraryInfoCommand { get; private set; }

        private void ShowLibraryInfo()
        {
            LibraryInfo info = _libraryInfoService.GetLibraryInfo();

            MessageBox.Show(
                info.Name + "\n" +
                "Версия: " + info.Version + "\n" +
                info.Description + "\n" +
                info.AuthorGroup,
                "О пользовательской библиотеке",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void AppendSymbol(object parameter)
        {
            string symbol = parameter == null ? null : parameter.ToString();
            if (string.IsNullOrWhiteSpace(symbol)) return;
            if (symbol == ".") { AppendDecimalPoint(); return; }
            AppendDigit(symbol);
        }

        private void AppendDigit(string digit)
        {
            if (Display == "0" || Display == "0.00" || _isNewInput)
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
            if (string.IsNullOrWhiteSpace(operation)) return;

            double currentValue;
            if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out currentValue))
            {
                MessageBox.Show("Некорректное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_firstNumber.HasValue && !_isNewInput && !string.IsNullOrWhiteSpace(_currentOperator))
            {
                CalculateResult();
                double resultValue;
                if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out resultValue)) return;
                _firstNumber = resultValue;
            }
            else
            {
                _firstNumber = currentValue;
            }

            _currentOperator = operation;
            FormulaDisplay = string.Format(CultureInfo.InvariantCulture, "{0} {1}", _formatter.Format(_firstNumber.Value), _currentOperator);
            _isNewInput = true;
        }

        private void CalculateResult()
        {
            if (!_firstNumber.HasValue || string.IsNullOrWhiteSpace(_currentOperator)) return;

            double secondNumber;
            if (!double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out secondNumber))
            {
                MessageBox.Show("Некорректное число.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                double first = _firstNumber.Value;
                double result = _calculatorService.Calculate(first, secondNumber, _currentOperator);

                string firstText = _formatter.Format(first);
                string secondText = _formatter.Format(secondNumber);
                string resultText = _formatter.Format(result);

                FormulaDisplay = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} =", firstText, _currentOperator, secondText);
                Display = resultText;

                HistoryItems.Add(new CalculationHistoryItem
                {
                    Expression = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", firstText, _currentOperator, secondText),
                    ResultText = resultText
                });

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

        private void ClearAll()
        {
            Display = "0.00";
            FormulaDisplay = string.Empty;
            _firstNumber = null;
            _currentOperator = null;
            _isNewInput = false;
            HistoryItems.Clear();
        }

        public void HandleKeyboardInput(Key key, ModifierKeys modifiers)
        {
            if (key >= Key.D0 && key <= Key.D9) { AppendDigit((key - Key.D0).ToString()); return; }
            if (key >= Key.NumPad0 && key <= Key.NumPad9) { AppendDigit((key - Key.NumPad0).ToString()); return; }

            switch (key)
            {
                case Key.Add: SetOperator("+"); break;
                case Key.Subtract: SetOperator("-"); break;
                case Key.Multiply: SetOperator("*"); break;
                case Key.Divide: SetOperator("/"); break;
                case Key.OemPlus:
                    if ((modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) SetOperator("+"); else CalculateResult();
                    break;
                case Key.OemMinus: SetOperator("-"); break;
                case Key.Oem2: SetOperator("/"); break;
                case Key.D8:
                    if ((modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) SetOperator("*");
                    break;
                case Key.Decimal:
                case Key.OemPeriod: AppendDecimalPoint(); break;
                case Key.Enter: CalculateResult(); break;
                case Key.Escape: ClearAll(); break;
            }
        }
    }
}
