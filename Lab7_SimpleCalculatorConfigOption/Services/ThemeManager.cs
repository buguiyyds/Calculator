using System;
using System.Windows;

namespace SimpleCalculatorConfigOption1.Services
{
    /// <summary>
    /// Управляет переключением темы приложения.
    /// Загружает нужный словарь ресурсов и удаляет старую тему.
    /// </summary>
    public class ThemeManager
    {
        private const string LightThemePath = "Resources/LightTheme.xaml";
        private const string DarkThemePath = "Resources/DarkTheme.xaml";

        public void ApplyTheme(string themeName)
        {
            string selectedTheme = string.IsNullOrWhiteSpace(themeName)
                ? "Light"
                : themeName.Trim();

            string resourcePath = selectedTheme.Equals("Dark", StringComparison.OrdinalIgnoreCase)
                ? DarkThemePath
                : LightThemePath;

            RemoveOldThemeDictionaries();

            ResourceDictionary themeDictionary = new ResourceDictionary();
            themeDictionary.Source = new Uri(resourcePath, UriKind.Relative);

            Application.Current.Resources.MergedDictionaries.Insert(0, themeDictionary);
        }

        private void RemoveOldThemeDictionaries()
        {
            var dictionaries = Application.Current.Resources.MergedDictionaries;

            for (int i = dictionaries.Count - 1; i >= 0; i--)
            {
                ResourceDictionary dictionary = dictionaries[i];

                if (dictionary.Source == null)
                {
                    continue;
                }

                string source = dictionary.Source.OriginalString;

                if (source.IndexOf("LightTheme.xaml", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    source.IndexOf("DarkTheme.xaml", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    dictionaries.RemoveAt(i);
                }
            }
        }
    }
}
