// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Lightweight app-level preference store using .NET IsolatedStorage.
//                 Persists theme and font-size preferences so they survive restarts
//                 without requiring the user to be logged in (the database requires
//                 a UserID which isn't available until after login).
//                 Place at: WpfPresentation/Themes/AppPreferences.cs
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using System;
using System.IO;
using System.IO.IsolatedStorage;

namespace WpfPresentation.Themes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Reads and writes CRS appearance preferences to IsolatedStorage.
    ///          Used by App.OnStartup (before login) and by UserSettingsPage
    ///          (after login, in addition to the DB save).
    ///          File stored: crs_preferences.txt in user-scoped isolated storage.
    ///          Format: one key=value per line, e.g.:
    ///            theme=dark
    ///            fontSize=large
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public static class AppPreferences
    {
        private const string FileName = "crs_preferences.txt";

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Returns the saved theme ("light" or "dark"). Returns "light"
        ///          if the file does not exist or the value is missing/invalid.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static string LoadTheme()
        {
            var value = ReadKey("theme");
            return (value == "dark") ? "dark" : "light";
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Returns the saved font size ("small", "medium", or "large").
        ///          Returns "medium" if missing or invalid.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static string LoadFontSize()
        {
            var value = ReadKey("fontSize");
            return (value == "small" || value == "large") ? value : "medium";
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Persists theme and font size to isolated storage. Called
        ///          from UserSettingsPage.btnSave_Click after a successful DB save.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static void Save(string theme, string fontSize)
        {
            try
            {
                using var store = IsolatedStorageFile.GetUserStoreForAssembly();
                using var writer = new StreamWriter(
                    new IsolatedStorageFileStream(FileName, FileMode.Create, store));
                writer.WriteLine($"theme={theme}");
                writer.WriteLine($"fontSize={fontSize}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[AppPreferences] Save failed: {ex.Message}");
            }
        }

        // ── Private helpers ──────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Reads a single key from the isolated storage preferences file.
        ///          Returns null if the key is not found or the file doesn't exist.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private static string ReadKey(string key)
        {
            try
            {
                using var store = IsolatedStorageFile.GetUserStoreForAssembly();
                if (!store.FileExists(FileName))
                {
                    return null;
                }

                using var reader = new StreamReader(
                    new IsolatedStorageFileStream(FileName, FileMode.Open, store));

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split('=', 2);
                    if (parts.Length == 2 &&
                        parts[0].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                    {
                        return parts[1].Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[AppPreferences] ReadKey('{key}') failed: {ex.Message}");
            }
            return null;
        }
    }
}