using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using SimpleCalculatorConfigOption1.Commands;
using SimpleCalculatorConfigOption1.Models;
using SimpleCalculatorConfigOption1.Services;

namespace SimpleCalculatorConfigOption1.ViewModels
{
    /// <summary>
    /// Основная ViewModel калькулятора.
    /// Загружает настройки из appsettings.json и применяет их к приложению.
    /// Дополнительно содержит команды для пользовательских ресурсов:
    /// окно "О программе", окно "О разработчиках" и проверку звука.
    /// </summary>
    public class CalculatorViewModel : BaseViewModel
    {
        private readonly CalculatorService _calculatorService = new CalculatorService();
        private readonly ConfigurationService _configurationService = new ConfigurationService();
        private readonly ThemeManager _themeManager = new ThemeManager();

        private AppConfiguration _configuration;
        private string _applicationTitle;
        private string _configurationInfo;
        private string _display = "0";
        private string _formulaDisplay = string.Empty;
        private Visibility _historyVisibility = Visibility.Visible;
        private double? _firstNumber;
        private string _currentOperator;
        private bool _isNewInput;

        public CalculatorViewModel()
        {
            HistoryItems = new ObservableCollection<CalculationHistoryItem>();

            AppendSymbolCommand = new RelayCommand(AppendSymbol);
            SetOperatorCommand = new RelayCommand(SetOperator);
            CalculateCommand = new RelayCommand(delegate (object _) { CalculateResult(); });
            ClearCommand = new RelayCommand(delegate (object _) { ClearAll(); });
            ReloadConfigurationCommand = new RelayCommand(delegate (object _) { LoadAndApplyConfiguration(); });

            AboutProgramCommand = new RelayCommand(delegate (object _) { ShowAboutProgram(); });
            AboutDevelopersCommand = new RelayCommand(delegate (object _) { ShowAboutDevelopers(); });
            TestSoundCommand = new RelayCommand(delegate (object _) { PlayTestSound(); });

            LoadAndApplyConfiguration();
        }

        public string ApplicationTitle
        {
            get { return _applicationTitle; }
            set { SetProperty(ref _applicationTitle, value); }
        }

        public string ConfigurationInfo
        {
            get { return _configurationInfo; }
            set { SetProperty(ref _configurationInfo, value); }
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

        public Visibility HistoryVisibility
        {
            get { return _historyVisibility; }
            set { SetProperty(ref _historyVisibility, value); }
        }

        public ObservableCollection<CalculationHistoryItem> HistoryItems { get; private set; }

        public ICommand AppendSymbolCommand { get; private set; }
        public ICommand SetOperatorCommand { get; private set; }
        public ICommand CalculateCommand { get; private set; }
        public ICommand ClearCommand { get; private set; }
        public ICommand ReloadConfigurationCommand { get; private set; }

        // Команды для трех зеленых кнопок.
        public ICommand AboutProgramCommand { get; private set; }
        public ICommand AboutDevelopersCommand { get; private set; }
        public ICommand TestSoundCommand { get; private set; }

        private void LoadAndApplyConfiguration()
        {
            _configuration = _configurationService.LoadConfiguration();

            ApplicationTitle = _configuration.Title;
            HistoryVisibility = _configuration.ShowHistory ? Visibility.Visible : Visibility.Collapsed;

            _themeManager.ApplyTheme(_configuration.Theme);

            UpdateConfigurationInfo();
            FormatCurrentDisplay();
        }

        private void UpdateConfigurationInfo()
        {
            string themeText = _configuration.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase)
                ? "тёмная"
                : "светлая";

            string historyText = _configuration.ShowHistory ? "включена" : "отключена";

            ConfigurationInfo = string.Format(
                CultureInfo.InvariantCulture,
                "Файл конфигурации: тема = {0}; знаков после запятой = {1}; история = {2}",
                themeText,
                _configuration.DecimalPlaces,
                historyText);
        }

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
                CalculateResult();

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
                FormatNumber(_firstNumber.Value),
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

            try
            {
                double first = _firstNumber.Value;
                double result = _calculatorService.Calculate(first, secondNumber, _currentOperator);

                FormulaDisplay = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1} {2} =",
                    FormatNumber(first),
                    _currentOperator,
                    FormatNumber(secondNumber));

                Display = FormatNumber(result);

                if (_configuration.ShowHistory)
                {
                    HistoryItems.Add(new CalculationHistoryItem
                    {
                        Expression = string.Format(
                            CultureInfo.InvariantCulture,
                            "{0} {1} {2}",
                            FormatNumber(first),
                            _currentOperator,
                            FormatNumber(secondNumber)),
                        ResultText = FormatNumber(result)
                    });
                }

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
            Display = "0";
            FormulaDisplay = string.Empty;
            _firstNumber = null;
            _currentOperator = null;
            _isNewInput = false;
            HistoryItems.Clear();
        }

        private string FormatNumber(double value)
        {
            int decimalPlaces = _configuration == null ? 2 : _configuration.DecimalPlaces;
            string format = "F" + decimalPlaces.ToString(CultureInfo.InvariantCulture);
            return value.ToString(format, CultureInfo.InvariantCulture);
        }

        private void FormatCurrentDisplay()
        {
            double currentValue;

            if (double.TryParse(Display, NumberStyles.Any, CultureInfo.InvariantCulture, out currentValue))
            {
                Display = FormatNumber(currentValue);
            }
        }

        // Зеленая кнопка "О программе".
        private void ShowAboutProgram()
        {
            PlayShortSystemSound();

            MessageBox.Show(
                "Простой калькулятор — конфигурация ресурсов\n\n" +
                "Лабораторная работа №7\n" +
                "Тема: конфигурационные файлы ресурсов приложения.\n\n" +
                "Программа демонстрирует:\n" +
                "• загрузку параметров из appsettings.json;\n" +
                "• переключение темы оформления;\n" +
                "• настройку количества знаков после запятой;\n" +
                "• использование пользовательских ресурсов;\n" +
                "• подключение изображений, иконки и звукового ресурса.",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Зеленая кнопка "О разработчиках".
        private void ShowAboutDevelopers()
        {
            PlayShortSystemSound();

            Window window = new Window();
            window.Title = "О разработчиках";
            window.Width = 560;
            window.Height = 420;
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.ResizeMode = ResizeMode.NoResize;

            Grid root = new Grid();
            root.Margin = new Thickness(16);

            RowDefinition rowTitle = new RowDefinition();
            rowTitle.Height = GridLength.Auto;

            RowDefinition rowContent = new RowDefinition();
            rowContent.Height = new GridLength(1, GridUnitType.Star);

            root.RowDefinitions.Add(rowTitle);
            root.RowDefinitions.Add(rowContent);

            TextBlock title = new TextBlock();
            title.Text = "Информация о разработчиках";
            title.FontSize = 22;
            title.FontWeight = FontWeights.Bold;
            title.Margin = new Thickness(0, 0, 0, 14);
            title.TextAlignment = TextAlignment.Center;
            Grid.SetRow(title, 0);
            root.Children.Add(title);

            Grid content = new Grid();
            content.ColumnDefinitions.Add(new ColumnDefinition());
            content.ColumnDefinitions.Add(new ColumnDefinition());
            Grid.SetRow(content, 1);

            content.Children.Add(CreateDeveloperPanel(
                "Чжао Чэньхао",
                "Группа: 10701324",
                "Email: a1334366696@gmail.com",
                "pack://application:,,,/Resources/Images/developer1.jpg",
                0));

            content.Children.Add(CreateDeveloperPanel(
                "Чэн Синьци",
                "Группа: 10701324",
                "Email: a1334366696@gmail.com",
                "pack://application:,,,/Resources/Images/developer2.jpg",
                1));

            root.Children.Add(content);

            window.Content = root;
            window.ShowDialog();
        }

        private StackPanel CreateDeveloperPanel(string name, string group, string email, string imagePath, int column)
        {
            StackPanel panel = new StackPanel();
            panel.Margin = new Thickness(10);
            panel.HorizontalAlignment = HorizontalAlignment.Center;
            Grid.SetColumn(panel, column);

            Border photoBorder = new Border();
            photoBorder.Width = 150;
            photoBorder.Height = 150;
            photoBorder.BorderThickness = new Thickness(1);
            photoBorder.BorderBrush = Brushes.Gray;
            photoBorder.Margin = new Thickness(0, 0, 0, 12);

            Image image = new Image();
            image.Stretch = Stretch.UniformToFill;

            try
            {
                image.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                photoBorder.Child = image;
            }
            catch
            {
                TextBlock placeholder = new TextBlock();
                placeholder.Text = "Фото";
                placeholder.HorizontalAlignment = HorizontalAlignment.Center;
                placeholder.VerticalAlignment = VerticalAlignment.Center;
                placeholder.FontSize = 18;
                photoBorder.Child = placeholder;
            }

            panel.Children.Add(photoBorder);

            TextBlock nameText = new TextBlock();
            nameText.Text = name;
            nameText.FontSize = 18;
            nameText.FontWeight = FontWeights.Bold;
            nameText.TextAlignment = TextAlignment.Center;
            nameText.Margin = new Thickness(0, 0, 0, 6);
            panel.Children.Add(nameText);

            TextBlock groupText = new TextBlock();
            groupText.Text = group;
            groupText.FontSize = 15;
            groupText.TextAlignment = TextAlignment.Center;
            groupText.Margin = new Thickness(0, 0, 0, 4);
            panel.Children.Add(groupText);

            TextBlock emailText = new TextBlock();
            emailText.Text = email;
            emailText.FontSize = 14;
            emailText.TextAlignment = TextAlignment.Center;
            emailText.TextWrapping = TextWrapping.Wrap;
            panel.Children.Add(emailText);

            return panel;
        }

        // Зеленая кнопка "Проверить звук".
        private void PlayTestSound()
        {
            try
            {
                Uri soundUri = new Uri("pack://application:,,,/Resources/Sounds/button_click.wav", UriKind.Absolute);
                StreamResourceInfo resourceInfo = Application.GetResourceStream(soundUri);

                if (resourceInfo != null && resourceInfo.Stream != null)
                {
                    SoundPlayer player = new SoundPlayer(resourceInfo.Stream);
                    player.Play();
                }
                else
                {
                    PlayShortSystemSound();
                }
            }
            catch
            {
                PlayShortSystemSound();
            }
        }

        private void PlayShortSystemSound()
        {
            try
            {
                SystemSounds.Asterisk.Play();
            }
            catch
            {
                // Если системный звук недоступен, приложение продолжает работу без ошибки.
            }
        }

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