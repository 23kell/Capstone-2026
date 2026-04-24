using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Interaction logic for the volunteer sign up page. Loads all active
    ///          volunteer tasks and lets the user view details or sign up directly.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Switched from ITaskAccessor (direct DAL call) to IVolunteerTaskManager
    ///                   so the page goes through the logic layer like all other pages.
    ///                   This also fixes a column-count mismatch crash introduced when
    ///                   TaskAccessor.MapOpportunity() was updated to read 15 columns but
    ///                   the old sp_select_all_active_tasks had not yet been recreated.
    ///                   Added btnHome_Click to allow the volunteer to return home without
    ///                   using the application menu.
    /// </summary>
    public partial class VolunteerSignUpPage : Page
    {
        private readonly IRequestSignUpManager _requestSignUpManager;
        // Mouftaou Orou Dramani — use manager instead of accessor directly (04/23/2026)
        private readonly IVolunteerTaskManager _taskManager;
        private readonly int _volunteerID;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Constructs the page with the volunteer's ID, initializes dependencies,
        ///          and loads all active tasks into the data grid.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Replaced TaskAccessor with VolunteerTaskManager.
        /// </summary>
        public VolunteerSignUpPage(int volunteerID)
        {
            InitializeComponent();
            _volunteerID          = volunteerID;
            _taskManager          = new VolunteerTaskManager();
            _requestSignUpManager = new RequestSignUpManager();

            LoadTasks();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all active tasks via the manager and binds them to the data grid.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Calls GetAllActiveTasks() on the manager instead of the accessor.
        /// </summary>
        private void LoadTasks()
        {
            try
            {
                List<VolunteerOpportunity> tasks = _taskManager.GetAllActiveTasks();
                dgTasks.ItemsSource = tasks;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load volunteer tasks.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates back to the home page when the Home button is clicked.
        /// </summary>
        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            // Mouftaou Orou Dramani — navigate home via MainWindow.NavigateToHome() (04/23/2026)
            var parentWindow = Window.GetWindow(this) as MainWindow;
            parentWindow?.NavigateToHome();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Refreshes the task list when the Refresh button is clicked.
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTasks();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Navigates to the task detail page for the selected task.
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (dgTasks.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a task first.",
                    "No Task Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            VolunteerOpportunity selectedTask = (VolunteerOpportunity)dgTasks.SelectedItem;
            NavigationService?.Navigate(new VolunteerTaskDetailPage(selectedTask, _volunteerID));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Confirms and processes the sign-up for the selected task.
        ///          Shows a confirmation dialog before submitting.
        /// </summary>
        private void btnSignUp_Click(object sender, RoutedEventArgs e)
        {
            if (dgTasks.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a task before signing up.",
                    "No Task Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            VolunteerOpportunity selectedTask = (VolunteerOpportunity)dgTasks.SelectedItem;

            string taskDateText = selectedTask.TaskDate.HasValue
                ? selectedTask.TaskDate.Value.ToString("g")
                : "No scheduled date";

            MessageBoxResult result = MessageBox.Show(
                $"Do you want to sign up for this task?\n\n" +
                $"Task ID: {selectedTask.TaskID}\n" +
                $"Description: {selectedTask.TaskDescription}\n" +
                $"Date: {taskDateText}",
                "Confirm Sign Up",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                bool signedUp = _requestSignUpManager.SignUpVolunteer(_volunteerID, selectedTask.TaskID);

                if (signedUp)
                {
                    MessageBox.Show(
                        "You have successfully signed up for the volunteer task. Your request is now pending approval.",
                        "Sign Up Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LoadTasks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Sign Up Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
