using System;
using System.Windows;

namespace FitClub.Services
{
    public static class ThemeService
    {
        private static bool _isDark = true;
        public static bool IsDark => _isDark;

        public static void Toggle()
        {
            _isDark = !_isDark;
            Apply();
        }

        public static void Apply()
        {
            var dicts = Application.Current.Resources.MergedDictionaries;
            dicts.Clear();

            var theme = new ResourceDictionary
            {
                Source = new Uri(_isDark
                    ? "Themes/DarkTheme.xaml"
                    : "Themes/LightTheme.xaml",
                    UriKind.Relative)
            };
            var styles = new ResourceDictionary
            {
                Source = new Uri("Themes/Styles.xaml", UriKind.Relative)
            };

            dicts.Add(theme);
            dicts.Add(styles);
        }
    }
}