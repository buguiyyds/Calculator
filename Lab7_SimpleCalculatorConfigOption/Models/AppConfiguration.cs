namespace SimpleCalculatorConfigOption1.Models
{
    /// <summary>
    /// Модель конфигурации приложения.
    /// Данные загружаются из файла appsettings.json.
    /// </summary>
    public class AppConfiguration
    {
        public string Title { get; set; }
        public string Theme { get; set; }
        public int DecimalPlaces { get; set; }
        public bool ShowHistory { get; set; }

        public AppConfiguration()
        {
            Title = "Простой калькулятор — конфигурация ресурсов";
            Theme = "Light";
            DecimalPlaces = 2;
            ShowHistory = true;
        }
    }
}
