using System;
using System.Globalization;
using System.IO;
using System.Text.Json;
using SimpleCalculatorConfigOption1.Models;

namespace SimpleCalculatorConfigOption1.Services
{
    /// <summary>
    /// Сервис загрузки конфигурации из внешнего JSON-файла.
    /// </summary>
    public class ConfigurationService
    {
        private readonly string _configurationPath;

        public ConfigurationService()
        {
            _configurationPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuration", "appsettings.json");
        }

        public AppConfiguration LoadConfiguration()
        {
            if (!File.Exists(_configurationPath))
            {
                return new AppConfiguration();
            }

            string json = File.ReadAllText(_configurationPath);
            AppConfiguration configuration = JsonSerializer.Deserialize<AppConfiguration>(json);

            if (configuration == null)
            {
                return new AppConfiguration();
            }

            NormalizeConfiguration(configuration);
            return configuration;
        }

        private void NormalizeConfiguration(AppConfiguration configuration)
        {
            if (string.IsNullOrWhiteSpace(configuration.Title))
            {
                configuration.Title = "Простой калькулятор — конфигурация ресурсов";
            }

            if (string.IsNullOrWhiteSpace(configuration.Theme))
            {
                configuration.Theme = "Light";
            }

            if (!configuration.Theme.Equals("Light", StringComparison.OrdinalIgnoreCase) &&
                !configuration.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase))
            {
                configuration.Theme = "Light";
            }

            if (configuration.DecimalPlaces < 0)
            {
                configuration.DecimalPlaces = 0;
            }

            if (configuration.DecimalPlaces > 6)
            {
                configuration.DecimalPlaces = 6;
            }
        }

        public string GetConfigurationPath()
        {
            return _configurationPath;
        }
    }
}
