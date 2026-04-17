// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Code-behind for the WPF User Settings page (CRS-SYS-103).
//                 Applies theme AND font size live as the user changes controls,
//                 saves both to DB and AppPreferences on Save, reverts both on Cancel.
//                 Place at: WpfPresentation/Pages/UserSettingsPage.xaml.cs
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Added FontSizeManager calls for live preview, save, and revert.

using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using WpfPresentation.Themes;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Displays and saves user settings. Loads existing settings on
    ///          Page_Loaded, applies theme and font size live as the user changes
    ///          controls, saves both to the database and AppPreferences on
    ///          btnSave_Click, and reverts both on btnCancel_Click.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Added FontSizeManager for live font size preview and revert.
    /// </summary>
    public partial class UserSettingsPage : Page
    {
        private readonly UserVM _accessToken;
        private readonly IUserSettingsManager _userSettingsManager;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Constructor — receives the logged-in user token and manager.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public UserSettingsPage(UserVM accessToken, IUserSettingsManager userSettingsManager)
        {
            _accessToken = accessToken;
            _userSettingsManager = userSettingsManager;
            InitializeComponent();
            Loaded += UserSettingsPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Loads saved settings and populates controls. Wires live preview
        ///          handlers AFTER populating to avoid spurious applies on load.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Added font size ComboBox population and live preview wiring.
        /// </summary>
        private void UserSettingsPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var settings = _userSettingsManager.GetOrCreateUserSettings(_accessToken.UserID);

                chkMessagesOptIn.IsChecked = settings.MessagesOptIn;
                rdoThemeLight.IsChecked = settings.Theme != "dark";
                rdoThemeDark.IsChecked = settings.Theme == "dark";

                foreach (ComboBoxItem item in cmbFontSize.Items)
                {
                    if ((string)item.Tag == settings.FontSize)
                    {
                        cmbFontSize.SelectedItem = item;
                        break;
                    }
                }

                // Wire live preview AFTER populating to avoid spurious applies
                rdoThemeLight.Checked += ThemeRadio_Changed;
                rdoThemeDark.Checked += ThemeRadio_Changed;
                cmbFontSize.SelectionChanged += FontSize_Changed;
            }
            catch (Exception ex)
            {
                txtError.Text = $"Could not load settings: {ex.Message}";
                pnlError.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Live preview — applies selected theme via ThemeManager immediately.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ThemeRadio_Changed(object sender, RoutedEventArgs e)
        {
            ThemeManager.ApplyTheme(rdoThemeDark.IsChecked == true ? "dark" : "light");
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Live preview — applies selected font size via FontSizeManager
        ///          immediately so the user sees text resize before clicking Save.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void FontSize_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFontSize.SelectedItem is ComboBoxItem item)
            {
                FontSizeManager.ApplyFontSize((string)item.Tag);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Saves settings to DB and AppPreferences. Applies both theme
        ///          and font size to ensure live state matches what was saved.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/16/2026
        /// What Was Changed: Navigates to homepage if settings are saved successfully
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            pnlError.Visibility = Visibility.Collapsed;

            var selectedFontItem = cmbFontSize.SelectedItem as ComboBoxItem;
            var fontSize = selectedFontItem != null ? (string)selectedFontItem.Tag : "medium";
            var theme = rdoThemeDark.IsChecked == true ? "dark" : "light";

            var settings = new UserSettings
            {
                UserID = _accessToken.UserID,
                MessagesOptIn = chkMessagesOptIn.IsChecked == true,
                Theme = theme,
                FontSize = fontSize
            };

            try
            {
                bool saved = _userSettingsManager.SaveUserSettings(settings);

                if (saved)
                {
                    AppPreferences.Save(theme, fontSize);
                    ThemeManager.ApplyTheme(theme);
                    FontSizeManager.ApplyFontSize(fontSize);

                    MessageBox.Show("Settings saved successfully.", "Settings",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    this.NavigationService.Navigate(new HomePage());
                }
                else
                {
                    MessageBox.Show("Settings could not be saved. Please try again.", "Settings",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                txtError.Text = $"Error saving settings: {ex.Message}";
                pnlError.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Reverts BOTH theme and font size to last saved AppPreferences
        ///          values, then navigates back without saving.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/16/2026
        /// What Was Changed: Changed go back naviation to rediret to home page 
        ///         so the user is not stuck in a loop with the log in page
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.ApplyTheme(AppPreferences.LoadTheme());
            FontSizeManager.ApplyFontSize(AppPreferences.LoadFontSize());
            this.NavigationService.Navigate(new HomePage());
        }
    }
}