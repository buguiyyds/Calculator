using System.Windows;
using System.Windows.Input;
using SimpleCalculatorResources.ViewModels;

namespace SimpleCalculatorResources
{
    /// <summary>
    /// Главное окно приложения.
    /// Окно связывается с ViewModel и перенаправляет клавиатурный ввод.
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
