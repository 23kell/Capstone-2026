// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Static theme manager for CRS-SYS-103 WPF dark mode support.
//                 Merges either LightTheme.xaml or DarkTheme.xaml into
//                 Application.Current.Resources at runtime. Uses DynamicResource
//                 bindings in MainWindow.xaml to react instantly.
//                 Place at: WpfPresentation/Themes/ThemeManager.cs
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using System;
using System.Windows;

namespace WpfPresentation.Themes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Manages runtime theme switching for the CRS WPF application.
    ///          Loads LightTheme.xaml or DarkTheme.xaml from the Themes folder
    ///          and merges them into Application.Current.Resources so that all
    ///          DynamicResource bindings in MainWindow.xaml update immediately
    ///          without requiring a restart.
    ///          Only MainWindow chrome elements use DynamicResource — individual
    ///          feature pages retain their hardcoded colors for MVP scope.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public static class ThemeManager
    {
        // URI template for the pack:// scheme used by WPF resource loading.
        // "WpfPresentation" must match the assembly name in WpfPresentation.csproj.
        private const string ThemeUriTemplate =
            "pack://application:,,,/WpfPresentation;component/Themes/{0}Theme.xaml";

        // Key used to track which merged dictionary is the current theme so we
        // can remove the old one before adding the new one.
        private static ResourceDictionary _currentThemeDictionary = null;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Applies the specified theme by merging its ResourceDictionary
        ///          into Application.Current.Resources. Removes the previously
        ///          applied theme dictionary first to avoid duplicate keys.
        ///          Call this from UserSettingsPage after saving, and from
        ///          App.OnStartup (via App_xaml.cs) to restore the saved preference.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="theme">"light" or "dark" (case-insensitive).</param>
        public static void ApplyTheme(string theme)
        {
            if (string.IsNullOrWhiteSpace(theme))
                theme = "light";

            // Capitalise first letter to match file name: "Light" or "Dark"
            var themeName = char.ToUpper(theme[0]) + theme.Substring(1).ToLower();
            var uri = new Uri(string.Format(ThemeUriTemplate, themeName),
                              UriKind.Absolute);

            try
            {
                var newDict = new ResourceDictionary { Source = uri };

                var appResources = Application.Current.Resources.MergedDictionaries;

                // Remove the previous theme dictionary if one is tracked
                if (_currentThemeDictionary != null &&
                    appResources.Contains(_currentThemeDictionary))
                {
                    appResources.Remove(_currentThemeDictionary);
                }

                appResources.Add(newDict);
                _currentThemeDictionary = newDict;
            }
            catch (Exception ex)
            {
                // Log and fall back silently — a missing theme file should not
                // crash the application
                System.Diagnostics.Debug.WriteLine(
                    $"[ThemeManager] Failed to load theme '{themeName}': {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Returns the current theme name ("light" or "dark") by
        ///          inspecting the tracked theme dictionary's Source URI.
        ///          Returns "light" if no theme has been applied yet.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static string CurrentTheme =>
            _currentThemeDictionary?.Source?.OriginalString
                                   ?.Contains("Dark") == true
                ? "dark"
                : "light";
    }
}