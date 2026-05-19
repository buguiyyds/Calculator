using System.Windows;
using System.Windows.Input;
using SimpleCalculatorConfigOption1.ViewModels;

namespace SimpleCalculatorConfigOption1
{
    /// <summary>
    /// Главное окно приложения.
    /// Окно только подключает ViewModel и передает клавиатурный ввод.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CalculatorViewModel _viewModel = new CalculatorViewModel();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _viewModel;
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            _viewModel.HandleKeyboardInput(e.Key, Keyboard.Modifiers);
        }
    }
}
