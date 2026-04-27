using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 04/22/2026
    /// Last Updated By: Caspian Wilson
    /// Last Updated: 04/23/2026
    /// What Was Changed: Injected IUserManager; added User and Group dropdowns; ensured non-nullable fields use empty strings.
    /// </summary>
    public partial class AddEditVolunteerRequest : Page
    {
        private IVolunteerManager _volunteerManager;
        private IUserManager _userManager;
        private Volunteer _volunteer;
        private bool _isAddMode;


		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Basic Constructor
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		public AddEditVolunteerRequest(IVolunteerManager volunteerManager, Volunteer volunteer = null)
        {
            InitializeComponent();
            _volunteerManager = volunteerManager;
            _userManager = new UserManager();
            _volunteer = volunteer;

            LoadComboBoxes();

            if (_volunteer == null)
            {
                _isAddMode = true;
                lblTitle.Text = "Add Volunteer Request";
            }
            else
            {
                _isAddMode = false;
                lblTitle.Text = "Edit Volunteer Request";
                PopulateControls();
            }
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Method for loading combo boxes
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void LoadComboBoxes()
        {
            try
            {
                cmbUserID.ItemsSource = _userManager.GetUsers();
                cmbGroupID.ItemsSource = _volunteerManager.GetAllGroups();
                cmbStatus.ItemsSource = _volunteerManager.GetAllStatuses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lists: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Adds items to the edit collumns automatically
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void PopulateControls()
        {
            try
            {
                cmbUserID.SelectedValue = _userManager.GetUser(_volunteer.UserID).Email;
                cmbGroupID.SelectedValue = _volunteer.GroupID;
                cmbStatus.SelectedValue = _volunteer.StatusID;
                chkActive.IsChecked = _volunteer.Active;
                txtWebsite.Text = _volunteer.Website;
                txtDescription.Text = _volunteer.Description;
                chkTrackHours.IsChecked = _volunteer.VolunteerHourTrack;
                txtAvgRequestTime.Text = _volunteer.AvgRequestTime;
                txtWillingness.Text = _volunteer.WillingnessDescription;
            } catch (SqlException e)
            {
                MessageBox.Show(e.Message);
                return;
            }
        }

		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: The method that runs when saing, does a number of responsibilities
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string selectedEmail = cmbUserID.Text;
            if (string.IsNullOrWhiteSpace(selectedEmail))
            {
                MessageBox.Show("User Email is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string userID = "";
            try
            {
                var user = _userManager.GetUserByEmail(selectedEmail);
                if (user == null)
                {
                    MessageBox.Show("User not found with that email.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                userID = user.UserID;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error finding user: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (cmbGroupID.SelectedValue == null)
            {
                MessageBox.Show("Please select a group.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            int groupId = (int)cmbGroupID.SelectedValue;

            string statusID = "Pending";
            if (cmbStatus.SelectedValue != null)
            {
                statusID = cmbStatus.SelectedValue.ToString();
            }

            var newVolunteer = new Volunteer
            {
                UserID = userID,
                GroupID = groupId,
                Active = chkActive.IsChecked ?? true,
                Website = txtWebsite.Text ?? "",
                Description = txtDescription.Text ?? "",
                VolunteerHourTrack = chkTrackHours.IsChecked ?? false,
                AvgRequestTime = txtAvgRequestTime.Text ?? "",
                WillingnessDescription = txtWillingness.Text ?? "",
                StatusID = statusID,
                SignedUp = _isAddMode ? DateTime.Now : _volunteer.SignedUp,
                RequestsCompleted = _isAddMode ? 0 : _volunteer.RequestsCompleted,
                RequestsInProgress = _isAddMode ? 0 : _volunteer.RequestsInProgress,
                VolunteerHours = _isAddMode ? 0 : _volunteer.VolunteerHours,
                ReviewAvg = _isAddMode ? "" : (_volunteer.ReviewAvg ?? ""),
                VolunteerID = _isAddMode ? 0 : _volunteer.VolunteerID
            };

            try
            {
                if (_isAddMode)
                {
                    _volunteerManager.AddVolunteerRequest(newVolunteer);
                    MessageBox.Show("Volunteer request added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _volunteerManager.EditVolunteerRequest(_volunteer, newVolunteer);
                    MessageBox.Show("Volunteer request updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving volunteer request: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Simple Cancel
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
