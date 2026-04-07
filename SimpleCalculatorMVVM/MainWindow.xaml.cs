using System.Windows;
using System.Windows.Input;
using SimpleCalculatorMVVM.ViewModels;

namespace SimpleCalculatorMVVM
{
    /// <summary>
    /// Главное окно приложения.
    /// В архитектуре MVVM окно только инициализирует ViewModel
    /// и перенаправляет клавиатурный ввод.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CalculatorViewModel _viewModel = new();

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