using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Interaction logic for the volunteer task detail page. Displays all
    ///          details for a selected task and allows the volunteer to sign up.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added TaskType, Difficulty, and PhysicalRequirements to LoadTaskDetails()
    ///                   to display the new requirement fields. Implements CRS-VT-24.
    /// </summary>
    public partial class VolunteerTaskDetailPage : Page
    {
        private readonly VolunteerOpportunity _task;
        private readonly int _volunteerID;
        private readonly IRequestSignUpManager _requestSignUpManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Constructs the page with the selected task and volunteer ID,
        ///          then loads all task details into the display controls.
        /// </summary>
        public VolunteerTaskDetailPage(VolunteerOpportunity task, int volunteerID)
        {
            InitializeComponent();
            _task = task;
            _volunteerID = volunteerID;
            _requestSignUpManager = new RequestSignUpManager();

            LoadTaskDetails();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Populates all UI text controls with the task's property values.
        /// </summary>
        private void LoadTaskDetails()
        {
            txtHeaderTitle.Text = $"Volunteer Task #{_task.TaskID}";
            txtTaskStatus.Text = $"Status: {_task.TaskStatus}";

            txtTaskID.Text = _task.TaskID.ToString();
            txtDescription.Text = string.IsNullOrWhiteSpace(_task.TaskDescription)
                ? "No description available."
                : _task.TaskDescription;

            // Mouftaou Orou Dramani — populate new requirement fields (CRS-VT-24) (04/23/2026)
            txtTaskType.Text = string.IsNullOrWhiteSpace(_task.TaskType)
                ? "General"
                : _task.TaskType;

            txtDifficulty.Text = string.IsNullOrWhiteSpace(_task.Difficulty)
                ? "Moderate"
                : _task.Difficulty;

            txtPhysicalRequirements.Text = string.IsNullOrWhiteSpace(_task.PhysicalRequirements)
                ? "No physical requirements listed."
                : _task.PhysicalRequirements;

            txtAddress.Text = string.IsNullOrWhiteSpace(_task.Address)
                ? "No address available."
                : _task.Address;

            txtPhone.Text = string.IsNullOrWhiteSpace(_task.Phone)
                ? "No phone available."
                : _task.Phone;

            txtEmail.Text = string.IsNullOrWhiteSpace(_task.Email)
                ? "No email available."
                : _task.Email;

            txtPostedDate.Text = _task.PostedDate.ToString("g");
            txtTaskDate.Text = _task.TaskDate.HasValue
                ? _task.TaskDate.Value.ToString("f")
                : "No scheduled date";

            txtGroupID.Text = _task.GroupID.ToString();

            txtExpectationBefore.Text = string.IsNullOrWhiteSpace(_task.ExpectationBefore)
                ? "No information provided."
                : _task.ExpectationBefore;

            txtExpectationDuring.Text = string.IsNullOrWhiteSpace(_task.ExpectationDuring)
                ? "No information provided."
                : _task.ExpectationDuring;

            txtExpectationAfter.Text = string.IsNullOrWhiteSpace(_task.ExpectationAfter)
                ? "No information provided."
                : _task.ExpectationAfter;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Navigates back to the previous page when Back is clicked.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Confirms and processes the sign-up for the displayed task.
        /// </summary>
        private void btnSignUp_Click(object sender, RoutedEventArgs e)
        {
            string taskDateText = _task.TaskDate.HasValue
                ? _task.TaskDate.Value.ToString("g")
                : "No scheduled date";

            MessageBoxResult result = MessageBox.Show(
                $"Do you want to sign up for this task?\n\n" +
                $"Task ID: {_task.TaskID}\n" +
                $"Description: {_task.TaskDescription}\n" +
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
                bool signedUp = _requestSignUpManager.SignUpVolunteer(_volunteerID, _task.TaskID);

                if (signedUp)
                {
                    MessageBox.Show(
                        "You have successfully signed up for the volunteer task. Your request is now pending approval.",
                        "Sign Up Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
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
