using LogicLayer;
using LogicLayerInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// Last Updated By: Caspian Wilson
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added dynamic button switching for Activate/Deactivate; added validation for Accept/Deny actions.
    /// </summary>
    public partial class ViewVolunteerRequests : Page
    {
        private IVolunteerManager _volunteerManager;
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Basic Contstructor
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		public ViewVolunteerRequests()
        {
            InitializeComponent();
            _volunteerManager = new VolunteerManager();
            RefreshData();
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Simple method that runs on every refresh, required for adding items.
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void RefreshData()
        {
            try
            {
                var requests = _volunteerManager.GetAllVolunteerRequestVMs();
                
                // Status Filter
                string statusFilter = "All Status";
                if (cbxStatusFilter.SelectedItem is ComboBoxItem statusItem)
                {
                    statusFilter = statusItem.Content.ToString();
                }
                if (statusFilter != "All Status")
                {
                    requests = requests.Where(r => r.StatusID == statusFilter).ToList();
                }

                // Active Filter
                string activeFilter = "All";
                if (cbxActiveFilter.SelectedItem is ComboBoxItem activeItem)
                {
                    activeFilter = activeItem.Content.ToString();
                }

                if (activeFilter == "Active Only")
                {
                    requests = requests.Where(r => r.Active).ToList();
                }
                else if (activeFilter == "Inactive Only")
                {
                    requests = requests.Where(r => !r.Active).ToList();
                }

                dgVolunteerRequests.ItemsSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Refreshes page when the status filter runs
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void cbxStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgVolunteerRequests != null)
            {
                RefreshData();
            }
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Refreshes page when enabling or disabling deleted items.
        /// /// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void cbxActiveFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgVolunteerRequests != null)
            {
                RefreshData();
            }
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Changes the color of the items on the page based on their active status
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void dgVolunteerRequests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgVolunteerRequests.SelectedItem is Volunteer selectedRequest)
            {
                if (selectedRequest.Active)
                {
                    btnDelete.Content = "Deactivate";
                    btnDelete.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#F8D7DA"); // Light Red
                    btnDelete.BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#DC3545");
                }
                else
                {
                    btnDelete.Content = "Activate";
                    btnDelete.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#D4EDDA"); // Light Green
                    btnDelete.BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#28A745");
                }
            }
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Refreshes page 
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: button for adding volunteers
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addEditPage = new AddEditVolunteerRequest(_volunteerManager);
            NavigationService.Navigate(addEditPage);
        }

		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: button for editing volunteers
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgVolunteerRequests.SelectedItem is Volunteer selectedRequest)
            {
                var addEditPage = new AddEditVolunteerRequest(_volunteerManager, selectedRequest);
                NavigationService.Navigate(addEditPage);
            }
            else
            {
                MessageBox.Show("Please select a request to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Allows you to accept a pending volunteer.
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnAccept_Click(object sender, RoutedEventArgs e)
        {
            if (dgVolunteerRequests.SelectedItem is Volunteer selectedRequest)
            {
                if (!selectedRequest.StatusID.Equals("Pending"))
                {
                    MessageBox.Show("Only Pending requests can be accepted.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    _volunteerManager.AcceptVolunteerRequest(selectedRequest.VolunteerID);
                    MessageBox.Show("Request accepted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a request to accept.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Allows you to deny a volunteer
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnDeny_Click(object sender, RoutedEventArgs e)
        {
            if (dgVolunteerRequests.SelectedItem is Volunteer selectedRequest)
            {
                if (!selectedRequest.StatusID.Equals("Pending"))
                {
                    MessageBox.Show("Only Pending requests can be denied.", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    _volunteerManager.DenyVolunteerRequest(selectedRequest.VolunteerID);
                    MessageBox.Show("Request denied.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a request to deny.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
		/// <summary>
		/// Creator: Caspian Wilson
		/// Created: 04/23/2026
		/// Summary: Removes a volunteer, does not truly delete
		/// Last Updated By: Caspian Wilson
		/// Last Updated: 04/23/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgVolunteerRequests.SelectedItem is Volunteer selectedRequest)
            {
                string action = selectedRequest.Active ? "deactivate" : "activate";
                var result = MessageBox.Show($"Are you sure you want to {action} this volunteer request?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (selectedRequest.Active)
                        {
                            _volunteerManager.DeactivateVolunteerRequest(selectedRequest.VolunteerID);
                        }
                        else
                        {
                            _volunteerManager.ActivateVolunteerRequest(selectedRequest.VolunteerID);
                        }
                        MessageBox.Show($"Request {action}d successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        RefreshData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a request to toggle status.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
