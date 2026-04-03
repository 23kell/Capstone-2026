using System;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator:    Yahya Halim
    /// Created:    03/02/2026
    /// Summary:    Code-behind for the Donation Reschedule/Pause page. Handles user interactions
    ///                for rescheduling, pausing, and resuming donations with proper validation
    ///                and error handling.
    /// Last Updated By:    Yahya Halim
    /// Last Updated:       03/02/2026
    /// What Was Changed:   Initial Creation - Pause/Reschedule Feature


    /// </summary>
    public partial class frmDonationReschedule : Page
    {
        private readonly IDonationManager _donationManager;
        private readonly string _currentUserID;
        private Donation _currentDonation;

        public frmDonationReschedule(Donation donation, string userID, IDonationManager donationManager)
        {
            try
            {
                InitializeComponent();
                _currentDonation = donation;
                _currentUserID = userID;
                _donationManager = donationManager;
                
                if (_currentDonation == null)
                {
                    throw new ArgumentNullException(nameof(donation), "Donation cannot be null");
                }
                
                if (string.IsNullOrEmpty(_currentUserID))
                {
                    throw new ArgumentException("User ID cannot be null or empty", nameof(userID));
                }
                
                if (_donationManager == null)
                {
                    throw new ArgumentNullException(nameof(donationManager), "Donation manager cannot be null");
                }
                
                LoadDonationDetails();
                ConfigureUIForDonationStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing reschedule page: {ex.Message}", "Initialization Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Navigate back if initialization fails
                if (NavigationService?.CanGoBack == true)
                {
                    NavigationService.GoBack();
                }
            }
        }

        /// <summary>
        /// Loads the current donation details into the UI fields.
    

    /// </summary>
        private void LoadDonationDetails()
        {
            try
            {
                if (_currentDonation != null)
                {
                    // Check if donation is deactivated - if so, prevent pausing/rescheduling
                    if (!_currentDonation.Active)
                    {
                        MessageBox.Show("This donation has been deactivated and cannot be paused, resumed, or rescheduled.\n\nDeactivated donations can only be viewed.", 
                            "Cannot Modify Deactivated Donation", MessageBoxButton.OK, MessageBoxImage.Warning);
                        
                        // Navigate back if possible
                        if (NavigationService?.CanGoBack == true)
                        {
                            NavigationService.GoBack();
                        }
                        return;
                    }

                    txtDonationID.Text = _currentDonation.DonationID ?? "Unknown";
                    txtCurrentDate.Text = _currentDonation.DonationDate.ToString("MM/dd/yyyy");
                    txtStatus.Text = _currentDonation.Status ?? "Unknown";
                    txtDescription.Text = _currentDonation.DonationDescription ?? "No description";
                    txtHandoffType.Text = _currentDonation.HandoffType ?? "Unknown";
                    
                    // Set minimum date for DatePicker to today
                    dpNewDate.DisplayDateStart = DateTime.Today;
                    dpNewDate.SelectedDate = _currentDonation.DonationDate > DateTime.Today 
                        ? _currentDonation.DonationDate 
                        : DateTime.Today.AddDays(1);
                }
                else
                {
                    ShowError("No donation data available.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error loading donation details: {ex.Message}");
            }
        }

        /// <summary>
        /// Configures the UI based on the current donation status.
    

    /// </summary>
        private void ConfigureUIForDonationStatus()
        {
            try
            {
                if (_currentDonation == null) 
                {
                    ShowError("No donation data available for configuration.");
                    return;
                }

                // Hide all panels first
                reschedulePanel.Visibility = Visibility.Collapsed;
                pausePanel.Visibility = Visibility.Collapsed;
                resumePanel.Visibility = Visibility.Collapsed;

                switch (_currentDonation.Status?.ToLower())
                {
                    case "pending":
                    case "approved":
                        // Can reschedule or pause
                        reschedulePanel.Visibility = Visibility.Visible;
                        pausePanel.Visibility = Visibility.Visible;
                        break;
                        
                    case "paused":
                        // Can only resume
                        resumePanel.Visibility = Visibility.Visible;
                        break;
                        
                    case "completed":
                    case "cancelled":
                    case "declined":
                        // Cannot modify completed/cancelled donations
                        ShowError("This donation cannot be modified because it is " + _currentDonation.Status.ToLower() + ".");
                        break;
                        
                    default:
                        ShowError($"Unknown donation status: {_currentDonation.Status}");
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error configuring UI for donation status: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles the Back button click event.
    

    /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate back to the previous page
                if (NavigationService?.CanGoBack == true)
                {
                    NavigationService.GoBack();
                }
                else
                {
                    // If no navigation history, try to navigate to manage donations
                    var mainWindow = Window.GetWindow(this) as MainWindow;
                    if (mainWindow?.FeatureFrame != null)
                    {
                        mainWindow.FeatureFrame.Navigate(new Pages.pgManageDonations(mainWindow));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating back: {ex.Message}", "Navigation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Reschedule button click event.
    

    /// </summary>
        private void btnReschedule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HideMessages();

                // Validate input
                if (!dpNewDate.SelectedDate.HasValue)
                {
                    ShowError("Please select a new date for the donation.");
                    return;
                }

                DateTime newDate = dpNewDate.SelectedDate.Value;
                string reason = txtRescheduleReason.Text?.Trim();

                // Validate date
                if (newDate < DateTime.Today)
                {
                    ShowError("Cannot reschedule to a past date. Please select a future date.");
                    return;
                }

                if (newDate == _currentDonation.DonationDate.Date)
                {
                    ShowError("Please select a different date from the current donation date.");
                    return;
                }

                // Perform reschedule operation
                var result = _donationManager.RescheduleDonation(
                    _currentDonation.DonationID, 
                    _currentUserID, 
                    newDate, 
                    string.IsNullOrWhiteSpace(reason) ? null : reason);

                if (result.Success)
                {
                    ShowSuccess($"Donation successfully rescheduled to {newDate:MM/dd/yyyy}.");
                    // Update current donation data
                    _currentDonation.DonationDate = newDate;
                    LoadDonationDetails();
                }
                else
                {
                    ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred while rescheduling the donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles the Pause button click event.
    

    /// </summary>
        private void btnPause_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HideMessages();

                string reason = txtPauseReason.Text?.Trim();

                // Perform pause operation
                var result = _donationManager.PauseDonation(
                    _currentDonation.DonationID, 
                    _currentUserID, 
                    string.IsNullOrWhiteSpace(reason) ? null : reason);

                if (result.Success)
                {
                    ShowSuccess("Donation successfully paused. You can resume it at any time.");
                    // Update current donation data
                    _currentDonation.Status = "Paused";
                    LoadDonationDetails();
                    ConfigureUIForDonationStatus();
                }
                else
                {
                    ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred while pausing the donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles the Resume button click event.
    

    /// </summary>
        private void btnResume_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HideMessages();

                string reason = txtResumeReason.Text?.Trim();

                // Perform resume operation
                var result = _donationManager.ResumeDonation(
                    _currentDonation.DonationID, 
                    _currentUserID, 
                    string.IsNullOrWhiteSpace(reason) ? null : reason);

                if (result.Success)
                {
                    ShowSuccess("Donation successfully resumed and is now active.");
                    // Update current donation data
                    _currentDonation.Status = "Pending";
                    LoadDonationDetails();
                    ConfigureUIForDonationStatus();
                }
                else
                {
                    ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred while resuming the donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows a success message to the user.
    

    /// </summary>
        private void ShowSuccess(string message)
        {
            HideMessages();
            txtStatusMessage.Text = message;
            statusPanel.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Shows an error message to the user.
    

    /// </summary>
        private void ShowError(string message)
        {
            HideMessages();
            txtErrorMessage.Text = message;
            errorPanel.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Hides all message panels.
    

    /// </summary>
        private void HideMessages()
        {
            statusPanel.Visibility = Visibility.Collapsed;
            errorPanel.Visibility = Visibility.Collapsed;
        }
    }
}
