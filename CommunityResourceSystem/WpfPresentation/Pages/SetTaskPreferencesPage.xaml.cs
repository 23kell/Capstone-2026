using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Code-behind for SetTaskPreferencesPage (CRS-VT-86). Loads all distinct
    ///          active task types as CheckBoxes. Pre-checks the types the user has
    ///          already saved. The Save button replaces all preferences using the
    ///          replace strategy (delete-all then re-insert).
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class SetTaskPreferencesPage : Page
    {
        private readonly MainWindow                  _parent;
        private readonly UserVM                      _user;
        private readonly IVolunteerTaskManager       _taskManager;
        private readonly IUserTaskPreferenceManager  _preferenceManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Default constructor — creates concrete manager instances.
        /// </summary>
        public SetTaskPreferencesPage(MainWindow parent, UserVM user)
        {
            InitializeComponent();
            _parent            = parent;
            _user              = user;
            _taskManager       = new VolunteerTaskManager();
            _preferenceManager = new UserTaskPreferenceManager();
            Loaded            += (_, __) => LoadPage();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Injected constructor for testing.
        /// </summary>
        public SetTaskPreferencesPage(MainWindow parent, UserVM user,
            IVolunteerTaskManager taskManager, IUserTaskPreferenceManager preferenceManager)
        {
            InitializeComponent();
            _parent            = parent;
            _user              = user;
            _taskManager       = taskManager;
            _preferenceManager = preferenceManager;
            Loaded            += (_, __) => LoadPage();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Builds the check boxes.
        /// </summary>
        private void LoadPage()
        {
            try
            {
                List<string> allTypes    = _taskManager.GetAllTaskTypes();
                List<string> savedTypes  = _preferenceManager
                    .GetPreferences(_user.UserID)
                    .Select(p => p.TaskType)
                    .ToList();

                spTaskTypes.Children.Clear();

                foreach (string type in allTypes)
                {
                    var cb = new CheckBox
                    {
                        Content   = type,
                        Tag       = type,
                        IsChecked = savedTypes.Contains(type, StringComparer.OrdinalIgnoreCase),
                        Margin    = new Thickness(0, 6, 0, 0),
                        FontSize  = 14
                    };
                    spTaskTypes.Children.Add(cb);
                }

                if (allTypes.Count == 0)
                {
                    spTaskTypes.Children.Add(new TextBlock
                    {
                        Text       = "No task types are currently available.",
                        Foreground = System.Windows.Media.Brushes.Gray,
                        FontSize   = 13,
                        Margin     = new Thickness(0, 10, 0, 0)
                    });
                }
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Unable to load task preferences.\n\n" + detail,
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Collects checked types and saves them via the replace strategy.
        ///          Shows a success message and navigates back on completion.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var selected = spTaskTypes.Children
                .OfType<CheckBox>()
                .Where(cb => cb.IsChecked == true)
                .Select(cb => cb.Tag as string ?? "")
                .Where(t => t.Length > 0)
                .ToList();

            try
            {
                _preferenceManager.SavePreferences(_user.UserID, selected);
                MessageBox.Show(
                    selected.Count > 0
                        ? $"Your preferences have been saved ({selected.Count} type(s) selected)."
                        : "Your preferences have been cleared.",
                    "Saved",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _parent.FeatureFrame.Navigate(new HomePage(_user));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save preferences.\n\n" + ex.Message,
                    "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Cancel and back buttoms logic.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
            => _parent.FeatureFrame.Navigate(new HomePage(_user));

        private void btnBack_Click(object sender, RoutedEventArgs e)
            => _parent.FeatureFrame.Navigate(new HomePage(_user));
    }
}
