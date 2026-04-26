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
    /// Summary: Code-behind for VolunteerTasksPage. Implements CRS-VT-81 (View
    ///          Upcoming Tasks), CRS-VT-23 (Filter Tasks By Type), and CRS-VT-24
    ///          (View Task Requirements). Loads upcoming active tasks on open and
    ///          supports live filtering by date, location, and type. Selecting a
    ///          row reveals the full detail panel including difficulty and physical
    ///          requirements.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class VolunteerTasksPage : Page
    {
        private readonly MainWindow            _parent;
        private readonly UserVM                _user;
        private readonly IVolunteerTaskManager _taskManager;
        private List<VolunteerOpportunity>     _allTasks = new();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Default constructor — creates concrete VolunteerTaskManager.
        /// </summary>
        public VolunteerTasksPage(MainWindow parent, UserVM user)
        {
            InitializeComponent();
            _parent      = parent;
            _user        = user;
            _taskManager = new VolunteerTaskManager();
            Loaded      += (_, __) => LoadPage();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Injected constructor for unit-testable navigation in automated tests.
        /// </summary>
        public VolunteerTasksPage(MainWindow parent, UserVM user, IVolunteerTaskManager taskManager)
        {
            InitializeComponent();
            _parent      = parent;
            _user        = user;
            _taskManager = taskManager;
            Loaded      += (_, __) => LoadPage();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Gets upcoming tasks for volunteering for.
        /// </summary>
        private void LoadPage()
        {
            try
            {
                _allTasks = _taskManager.GetUpcomingActiveTasks();

                // Populate type filter; leading blank entry means "All".
                var types = new List<string> { "" };
                types.AddRange(_taskManager.GetAllTaskTypes());
                cboTaskType.ItemsSource   = types;
                cboTaskType.SelectedIndex = 0;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Unable to load volunteer tasks.\n\n" + detail,
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Add filters to the volunteer upcoming tasks page.
        /// </summary>
        private void ApplyFilters()
        {
            IEnumerable<VolunteerOpportunity> filtered = _allTasks;

            if (dpTaskDate.SelectedDate.HasValue)
            {
                DateTime selected = dpTaskDate.SelectedDate.Value.Date;
                filtered = filtered.Where(t => t.TaskDate.HasValue && t.TaskDate.Value.Date == selected);
            }

            string location = txtLocation.Text.Trim();
            if (location.Length > 0)
                filtered = filtered.Where(t => t.Address.Contains(location, StringComparison.OrdinalIgnoreCase));

            string type = cboTaskType.SelectedItem as string ?? "";
            if (type.Length > 0)
                filtered = filtered.Where(t => string.Equals(t.TaskType, type, StringComparison.OrdinalIgnoreCase));

            var results = filtered.ToList();
            dgTasks.ItemsSource  = results;
            tbEmptyState.Visibility = results.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            dgTasks.Visibility      = results.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            pnlDetail.Visibility    = Visibility.Collapsed;
        }
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: To update the volunteer upcoming tasks page.
        /// </summary>
        private void dpTaskDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void txtLocation_TextChanged(object sender, TextChangedEventArgs e)             => ApplyFilters();
        private void cboTaskType_SelectionChanged(object sender, SelectionChangedEventArgs e)   => ApplyFilters();

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            dpTaskDate.SelectedDate = null;
            txtLocation.Text        = string.Empty;
            cboTaskType.SelectedIndex = 0;
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Populates the detail panel when the user selects a task row.
        ///          Implements CRS-VT-24 (View Task Requirements).
        /// </summary>
        private void dgTasks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgTasks.SelectedItem is not VolunteerOpportunity task)
            {
                pnlDetail.Visibility = Visibility.Collapsed;
                return;
            }

            tbDetailTitle.Text  = task.TaskDescription;
            tbDifficulty.Text   = task.Difficulty;
            tbPhysicalReq.Text  = string.IsNullOrWhiteSpace(task.PhysicalRequirements)
                                      ? "No physical requirements listed."
                                      : task.PhysicalRequirements;
            tbPhone.Text        = string.IsNullOrWhiteSpace(task.Phone) ? "N/A" : task.Phone;
            tbEmail.Text        = string.IsNullOrWhiteSpace(task.Email) ? "N/A" : task.Email;
            tbBefore.Text       = task.ExpectationBefore;
            tbDuring.Text       = task.ExpectationDuring;
            tbAfter.Text        = task.ExpectationAfter;

            pnlDetail.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Closes the detail page.
        /// </summary>
        private void btnCloseDetail_Click(object sender, RoutedEventArgs e)
        {
            dgTasks.SelectedItem = null;
            pnlDetail.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Gets back to the taks list.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new HomePage(_user));
        }
    }
}
