using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SimpleCalculatorConfigOption1.Services;
using SimpleCalculatorConfigOption1.ViewModels;

namespace SimpleCalculatorConfigOption1
{
    /// <summary>
    /// Главное окно приложения.
    /// Здесь также демонстрируется использование звукового ресурса при нажатии кнопок.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CalculatorViewModel _viewModel = new CalculatorViewModel();
        private readonly SoundService _soundService = new SoundService();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _viewModel;

            AddHandler(Button.ClickEvent, new RoutedEventHandler(AnyButton_Click));
        }

        private void AnyButton_Click(object sender, RoutedEventArgs e)
        {
            _soundService.PlayButtonClickSound();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            _viewModel.HandleKeyboardInput(e.Key, Keyboard.Modifiers);
        }

        private void AboutProgramButton_Click(object sender, RoutedEventArgs e)
        {
            AboutProgramWindow window = new AboutProgramWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void AboutDevelopersButton_Click(object sender, RoutedEventArgs e)
        {
            AboutDevelopersWindow window = new AboutDevelopersWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void TestSoundButton_Click(object sender, RoutedEventArgs e)
        {
            _soundService.PlaySuccessSound();
        }
    }
}
