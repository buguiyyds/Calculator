using CalculatorUserLibrary.Models;

namespace CalculatorUserLibrary.Services
{
    /// <summary>
    /// Сервис, возвращающий сведения о подключенной пользовательской библиотеке.
    /// </summary>
    public class LibraryInfoService
    {
        public LibraryInfo GetLibraryInfo()
        {
            return new LibraryInfo
            {
                Name = "CalculatorUserLibrary",
                Version = "1.0",
                Description = "Общая пользовательская библиотека для WPF-калькуляторов: команды, базовая ViewModel, сервис вычислений, форматтер чисел и модели данных.",
                AuthorGroup = "Группа 10701324"
            };
        }
    }
}
