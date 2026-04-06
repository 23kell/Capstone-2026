// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Runtime font size manager for CRS-SYS-103 WPF font size setting.
//                 Updates the CrsBaseFontSize Double resource in
//                 Application.Current.Resources so that all elements in
//                 MainWindow that use TextElement.FontSize="{DynamicResource
//                 CrsBaseFontSize}" inherit the new size instantly without
//                 requiring a restart.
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
    /// Summary: Applies a named font size preference ("small", "medium", "large")
    ///          by updating the CrsBaseFontSize Double resource in
    ///          Application.Current.Resources. Because MainWindow's root Grid
    ///          binds TextElement.FontSize to this DynamicResource, all child
    ///          TextBlocks and Labels that don't override FontSize explicitly
    ///          will inherit the new value immediately.
    ///          Font size values (matching web site.css scaling):
    ///            small  = 11.0 px  (web: 12px base)
    ///            medium = 13.0 px  (web: 14px base — WPF default)
    ///            large  = 15.0 px  (web: 16px base)
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public static class FontSizeManager
    {
        private const string ResourceKey = "CrsBaseFontSize";

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Applies the given font size preference by updating
        ///          CrsBaseFontSize in Application.Current.Resources.
        ///          Unknown values fall back silently to "medium".
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="fontSize">"small", "medium", or "large".</param>
        public static void ApplyFontSize(string fontSize)
        {
            double size = fontSize switch
            {
                "small" => 11.0,
                "large" => 15.0,
                _ => 13.0   // "medium" or anything unrecognised
            };

            try
            {
                Application.Current.Resources[ResourceKey] = size;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[FontSizeManager] Failed to apply font size '{fontSize}': {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Returns the currently applied font size label by reading
        ///          CrsBaseFontSize back from Application.Current.Resources.
        ///          Returns "medium" if the key is not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static string CurrentFontSize
        {
            get
            {
                if (Application.Current.Resources.Contains(ResourceKey) &&
                    Application.Current.Resources[ResourceKey] is double size)
                {
                    return size switch
                    {
                        <= 11.0 => "small",
                        >= 15.0 => "large",
                        _ => "medium"
                    };
                }
                return "medium";
            }
        }
    }
}