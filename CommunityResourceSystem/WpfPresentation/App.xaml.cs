// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Application entry point for the CRS WPF application.
//                 Always starts in light theme / medium font size.
//                 The user's saved preference is applied AFTER login via
//                 SetUpUI() in MainWindow.xaml.cs, not at startup.
//                 This ensures a clean default state for every new session
//                 regardless of what the previous user had saved.
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Removed AppPreferences restore on startup. App now always
//                   opens in light/medium. SetUpUI() applies the logged-in
//                   user's saved preference from the database after login.

using System.Windows;
using WpfPresentation.Themes;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Applies light theme and medium font size as the default startup
    ///          state. The logged-in user's saved preferences are loaded from
    ///          the database by SetUpUI() in MainWindow after a successful login,
    ///          not here. This guarantees every new session starts clean.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Simplified to always apply defaults, not restore saved pref.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Applies default appearance (light theme, medium font) before
        ///          the main window opens. User-specific preferences are applied
        ///          after login in MainWindow.SetUpUI().
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Simplified to always apply defaults.
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Always start with the default appearance.
            // The user's saved theme and font size are applied by
            // SetUpUI() in MainWindow.xaml.cs after a successful login.
            ThemeManager.ApplyTheme("light");
            FontSizeManager.ApplyFontSize("medium");
        }
    }
}