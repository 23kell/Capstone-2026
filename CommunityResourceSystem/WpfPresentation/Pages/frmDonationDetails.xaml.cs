using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using DataAccessFakes;
using DataAccessLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/03/2026
    /// Summary: Page for displaying detailed information about a specific donation.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting
    /// </summary>
    public partial class frmDonationDetails : Page
    {
        private Donation _donation;
        private IDonationManager _donationManager;
        private IDonationDropOffTimeManager _dropOffTimeManager;
        private IServiceProviderManager _serviceProviderManager;
        private MainWindow _parent;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Constructor for the donation details page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donation">The donation object to display details for</param>
        /// <param name="parent">The parent window for navigation purposes</param>
        public frmDonationDetails(Donation donation, MainWindow parent)
        {
            try
            {
                _parent = parent;

                // Check if user is banned
                if (_parent._accessToken != null && !string.IsNullOrEmpty(_parent._accessToken.UserID))
                {
                    var banManager = new BanManager();
                    if (banManager.IsUserRestricted(_parent._accessToken.UserID))
                    {
                        var activeRestrictions = banManager.GetActiveRestrictions(_parent._accessToken.UserID);
                        _parent.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                        return;
                    }
                }

                InitializeComponent();
                _donation = donation;
                var accessor = new DonationAccessor();
                var notificationManager = new NotificationManager();
                _donationManager = new DonationManager();
                _dropOffTimeManager = new DonationDropOffTimeManager();
                _serviceProviderManager = new ServiceProviderManager();
                PopulateDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing donation details page: " + ex.Message,
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Populates the UI with donation details.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void PopulateDetails()
        {
            txtDonationID.Text = _donation.DonationID;
            txtDate.Text = _donation.DonationDate.ToShortDateString();
            txtDonorName.Text = $"{_donation.GivenName} {_donation.FamilyName}";
            txtEmail.Text = _donation.Email;
            txtDescription.Text = _donation.DonationDescription;

            PopulateHandoff();

            txtStatus.Text = _donation.Status;
            switch (_donation.Status)
            {
                case "Pending":
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#F39C12"));
                    break;
                case "Approved":
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27AE60"));
                    break;
                case "Declined":
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#C0392B"));
                    break;
                case "Deactivated":
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#95A5A6"));
                    break;
                default:
                    txtStatus.Foreground = System.Windows.Media.Brushes.Black;
                    break;
            }

            if (!_donation.Active)
            {
                brdDeactivated.Visibility = Visibility.Visible;
                btnEdit.Visibility = Visibility.Collapsed;
                if (btnApprove != null) btnApprove.Visibility = Visibility.Collapsed;
                if (btnDecline != null) btnDecline.Visibility = Visibility.Collapsed;
            }
            else
            {
                brdDeactivated.Visibility = Visibility.Collapsed;
                if (_donation.Status == "Pending" || _donation.Status == "Paused" || _donation.Status == "Rescheduled")
                {
                    btnEdit.Visibility = Visibility.Visible;
                    if (btnApprove != null) btnApprove.Visibility = Visibility.Visible;
                    if (btnDecline != null) btnDecline.Visibility = Visibility.Visible;
                }
                else
                {
                    btnEdit.Visibility = Visibility.Collapsed;
                    if (btnApprove != null) btnApprove.Visibility = Visibility.Collapsed;
                    if (btnDecline != null) btnDecline.Visibility = Visibility.Collapsed;
                }
            }

            if (!string.IsNullOrEmpty(_donation.ProviderID))
            {
                try
                {
                    var provider = _serviceProviderManager.GetServiceProviderById(_donation.ProviderID);
                    txtOrganization.Text = provider?.OrganizationName ?? "Unknown Provider";
                }
                catch { txtOrganization.Text = "Unknown Provider"; }
            }
            else
            {
                txtOrganization.Text = "None";
            }

            try
            {
                var lines = _donationManager.GetDonationLines(_donation.DonationID);
                icLineItems.ItemsSource = lines;
                
                // Hide delete buttons if donation is not active
                if (!_donation.Active)
                {
                    icLineItems.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load line items: " + ex.Message);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Populates the handoff information section with location, time, and status details.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void PopulateHandoff()
        {
            try
            {
                string handoffType = _donation.HandoffType ?? "Drop-off";
                bool isPickup = handoffType == "Pick-up";

                // Set handoff type badge
                txtHandoffIcon.Text = isPickup ? "🚚" : "📦";
                txtHandoffTypeLabel.Text = isPickup ? "Pick-up" : "Drop-off";

                // Set badge color based on type
                var badgeBrush = new System.Windows.Media.LinearGradientBrush();
                if (isPickup)
                {
                    badgeBrush.GradientStops.Add(new System.Windows.Media.GradientStop(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E67E22"), 0));
                    badgeBrush.GradientStops.Add(new System.Windows.Media.GradientStop(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#F39C12"), 1));
                }
                else
                {
                    badgeBrush.GradientStops.Add(new System.Windows.Media.GradientStop(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#4A90A4"), 0));
                    badgeBrush.GradientStops.Add(new System.Windows.Media.GradientStop(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#5BB8D0"), 1));
                }
                brdHandoffTypeBadge.Background = badgeBrush;

                // Populate location card
                if (isPickup)
                {
                    // For pick-up, show donor (logged-in user) information
                    if (_parent._accessToken != null)
                    {
                        brdHandoffLocation.Visibility = Visibility.Visible;
                        txtLocationHeader.Text = "📍  PICK-UP FROM (YOUR ADDRESS)";
                        txtProviderName.Text = $"{_parent._accessToken.GivenName} {_parent._accessToken.FamilyName}";
                        txtProviderAddress.Text = $"{_parent._accessToken.StreetAddress}, {_parent._accessToken.ZipCode}";
                        txtProviderPhone.Text = !string.IsNullOrEmpty(_parent._accessToken.PhoneNumber) ? $"📞  {_parent._accessToken.PhoneNumber}" : "";
                        txtProviderHours.Text = ""; // No hours for donor address
                    }
                }
                else if (!string.IsNullOrEmpty(_donation.ProviderID))
                {
                    // For drop-off, show provider information
                    try
                    {
                        var provider = _serviceProviderManager.GetServiceProviderById(_donation.ProviderID);
                        if (provider != null)
                        {
                            brdHandoffLocation.Visibility = Visibility.Visible;
                            txtLocationHeader.Text = "📍  DELIVER TO";
                            txtProviderName.Text = provider.OrganizationName ?? "—";
                            txtProviderAddress.Text = $"{provider.Address}, {provider.City}, {provider.State} {provider.ZipCode}";
                            txtProviderPhone.Text = !string.IsNullOrEmpty(provider.PhoneNumber) ? $"📞  {provider.PhoneNumber}" : "";
                            txtProviderHours.Text = !string.IsNullOrEmpty(provider.OperatingHours) ? $"🕐  Hours: {provider.OperatingHours}" : "";
                        }
                    }
                    catch { /* Provider info not available */ }
                }

                // Check for scheduled handoff time
                if (string.IsNullOrEmpty(_donation.DonationID) || string.IsNullOrEmpty(_donation.UserID))
                {
                    txtNoHandoff.Text = isPickup
                        ? "No pick-up has been scheduled yet."
                        : "No drop-off has been scheduled yet.";
                    txtNoHandoff.Visibility = Visibility.Visible;
                    return;
                }

                var dropOffTime = _dropOffTimeManager.GetDropOffTimeByDonationID(_donation.DonationID, _donation.UserID);

                if (dropOffTime == null)
                {
                    if (_donation.Status == "Completed")
                    {
                        txtNoHandoff.Text = "✅  This donation handoff has been completed.";
                        txtNoHandoff.Foreground = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27AE60"));
                        txtHandoffTypeLabel.Text = isPickup ? "Pick-up — Completed" : "Drop-off — Completed";
                    }
                    else
                    {
                        txtNoHandoff.Text = isPickup
                            ? "No pick-up has been scheduled yet. The organization will arrange a time to collect your donation."
                            : "No drop-off has been scheduled yet. Please schedule a time to deliver your donation.";

                        txtHandoffInstructions.Text = isPickup
                            ? "You will be notified when the organization schedules a pick-up for your items."
                            : "Contact the service provider to arrange a drop-off time during their operating hours.";
                        txtHandoffInstructions.Visibility = Visibility.Visible;
                    }
                    txtNoHandoff.Visibility = Visibility.Visible;
                    return;
                }

                // We have a scheduled handoff — show the details
                txtNoHandoff.Visibility = Visibility.Collapsed;
                txtHandoffTypeLabel.Text = isPickup ? "Pick-up Scheduled" : "Drop-off Scheduled";

                // Date and time
                pnlHandoffDateTime.Visibility = Visibility.Visible;
                txtHandoffDate.Text = dropOffTime.DropOffDate.ToString("dddd, MMMM d, yyyy");
                txtHandoffTime.Text = $"{dropOffTime.DropOffStartTime:hh\\:mm} — {dropOffTime.DropOffEndTime:hh\\:mm}";

                // Status badge
                pnlHandoffStatus.Visibility = Visibility.Visible;
                txtHandoffStatus.Text = dropOffTime.Status;
                switch (dropOffTime.Status)
                {
                    case "Available":
                        brdHandoffStatus.Background = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E3F2FD"));
                        txtHandoffStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2196F3"));
                        break;
                    case "Booked":
                        brdHandoffStatus.Background = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFF3E0"));
                        txtHandoffStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E67E22"));
                        break;
                    case "Completed":
                        brdHandoffStatus.Background = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E8F5E9"));
                        txtHandoffStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27AE60"));
                        break;
                    case "Cancelled":
                        brdHandoffStatus.Background = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FDEAEC"));
                        txtHandoffStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#C0392B"));
                        break;
                    default:
                        brdHandoffStatus.Background = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ECF0F1"));
                        txtHandoffStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#7F8C8D"));
                        break;
                }

                // Instructions based on handoff type and status
                if (dropOffTime.Status != "Completed" && dropOffTime.Status != "Cancelled")
                {
                    txtHandoffInstructions.Text = isPickup
                        ? "Please have your donation items ready at the scheduled time. The organization will come to collect them."
                        : "Please bring your donation items to the location above during the scheduled time window.";
                    txtHandoffInstructions.Visibility = Visibility.Visible;
                }

                // Show Mark Completed button
                bool canComplete = _donation.Active 
                    && dropOffTime.Active
                    && dropOffTime.Status != "Completed"
                    && dropOffTime.Status != "Cancelled"
                    && _donation.Status != "Completed";
                btnMarkHandoffCompleted.Visibility = canComplete ? Visibility.Visible : Visibility.Collapsed;
            }
            catch
            {
                txtNoHandoff.Text = "Unable to load handoff information.";
                txtNoHandoff.Visibility = Visibility.Visible;
                btnMarkHandoffCompleted.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Handles edit button click to navigate to edit donation page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate to edit donation page with current donation
                _parent.FeatureFrame.Navigate(new frmAddEditDonation(_donation, _parent));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening edit form: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Handles close button click to navigate back to the previous page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.GoBack();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Handles the click event for deleting a donation line item.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="sender">The button that was clicked</param>
        /// <param name="e">The routed event arguments</param>
        private void btnDeleteLine_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DonationLine lineToDelete)
            {
                var result = MessageBox.Show($"Are you sure you want to remove '{lineToDelete.LineDescription}'?",
                                           "Confirm Removal", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_donationManager.RemoveDonationLine(lineToDelete.DonationLineID))
                        {
                            PopulateDetails(); // Refresh list
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error removing line: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Handles the click event for marking a handoff as completed.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="sender">The button that was clicked</param>
        /// <param name="e">The routed event arguments</param>
        private void btnMarkHandoffCompleted_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_donation.DonationID) || string.IsNullOrEmpty(_donation.UserID))
                {
                    MessageBox.Show("No scheduled handoff found.", "Handoff", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var dropOffTime = _dropOffTimeManager.GetDropOffTimeByDonationID(_donation.DonationID, _donation.UserID);
                if (dropOffTime == null)
                {
                    MessageBox.Show("No scheduled handoff found.", "Handoff", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (MessageBox.Show("Mark this handoff as completed? This will also mark the donation as completed.", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    return;
                }

                bool updated = _dropOffTimeManager.UpdateDropOffTimeStatus(dropOffTime.DropOffTimeID, _donation.UserID, "Completed");
                if (updated)
                {
                    // Also mark the donation itself as completed
                    _donationManager.CompleteDonation(_donation.DonationID);
                    _donation.Status = "Completed"; // Update local object for UI refresh
                }
                else
                {
                    MessageBox.Show("Could not update handoff status.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                PopulateDetails(); // Refresh everything
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating handoff: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to approve this donation?", "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (_donationManager.ApproveDonation(_donation.DonationID))
                    {
                        MessageBox.Show("Donation approved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        _donation.Status = "Approved";
                        PopulateDetails();
                    }
                    else
                    {
                        MessageBox.Show("Failed to approve donation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error approving donation: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnDecline_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to decline this donation?", "Confirm Decline", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (_donationManager.DeclineDonation(_donation.DonationID))
                    {
                        MessageBox.Show("Donation declined.", "Declined", MessageBoxButton.OK, MessageBoxImage.Information);
                        _donation.Status = "Declined";
                        PopulateDetails();
                    }
                    else
                    {
                        MessageBox.Show("Failed to decline donation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error declining donation: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}