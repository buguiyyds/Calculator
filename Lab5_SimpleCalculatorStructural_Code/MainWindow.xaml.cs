using System.Windows;
using System.Windows.Input;
using SimpleCalculatorStructural.ViewModels;

namespace SimpleCalculatorStructural
{
    /// <summary>
    /// Главное окно приложения.
    /// Окно отвечает только за привязку ViewModel и передачу клавиатурного ввода.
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
