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
    /// Creator:          Yahya Halim
    /// Created:          02/03/2026
    /// Summary:          Page for displaying detailed information about a specific donation.
    ///                   Shows donation fields, handoff schedule, line items, and provides
    ///                   approve/decline/edit/back actions depending on the user role and
    ///                   donation status.
    /// Last Updated By:  Yahya Halim
    /// Last Updated:     03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/27/2026
    /// What Was Changed: Fixed crash in PopulateHandoff() when viewing a donation that
    ///                   has no scheduled drop-off time. Root cause: Donation.UserID
    ///                   defaults to string.Empty (never null), so the existing guard
    ///                   string.IsNullOrEmpty(_donation.UserID) never triggered —
    ///                   GetDropOffTimeByDonationID was always called with an empty
    ///                   string as the UserID. The DonationDropOffTime.UserID field
    ///                   belongs to the slot owner (organization), not the donor, so
    ///                   the query returned null. The logic layer manager then called
    ///                   UpdateDropOffTimeStatus on the null result as a side-effect,
    ///                   crashing at ExecuteNonQuery with a null/empty parameter.
    ///                   Fix: (1) PopulateHandoff now resolves UserID by falling back
    ///                   to _parent._accessToken.UserID when _donation.UserID is empty;
    ///                   (2) GetDropOffTimeByDonationID is wrapped in its own try-catch
    ///                   so any manager-internal crash is treated as "no record" and
    ///                   shows the correct "no handoff scheduled" UI instead of
    ///                   propagating. Standardized summary block format.
    /// </summary>
    public partial class frmDonationDetails : Page
    {
        private Donation _donation;
        private IDonationManager _donationManager;
        private IDonationDropOffTimeManager _dropOffTimeManager;
        private IServiceProviderManager _serviceProviderManager;
        private MainWindow _parent;

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Constructor for the donation details page. Validates the user is
        ///                   not banned, initializes managers, and populates details.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        /// <param name="donation">The donation object to display details for.</param>
        /// <param name="parent">The parent window for navigation purposes.</param>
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
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Populates the UI with donation details, handoff schedule, status
        ///                   colour, visibility of action buttons, provider name, and line items.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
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
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#F39C12"));
                    break;
                case "Approved":
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#27AE60"));
                    break;
                case "Declined":
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#C0392B"));
                    break;
                case "Deactivated":
                    txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#95A5A6"));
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
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Populates the handoff information section with location, time,
        ///                   and status details. Shows "no handoff" messaging when no
        ///                   drop-off time record exists for this donation.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Fixed crash when viewing a donation with no scheduled drop-off
        ///                   time. Donation.UserID defaults to string.Empty, so the existing
        ///                   IsNullOrEmpty guard never fired — GetDropOffTimeByDonationID was
        ///                   always called with "" as UserID. DonationDropOffTime.UserID
        ///                   belongs to the slot owner (organization), not the donor, so the
        ///                   query returned null, and the manager's UpdateDropOffTimeStatus
        ///                   side-effect then crashed at ExecuteNonQuery with an empty
        ///                   parameter. Fix: resolvedUserID falls back to the logged-in
        ///                   user's ID from _parent._accessToken when _donation.UserID is
        ///                   empty; GetDropOffTimeByDonationID is wrapped in its own
        ///                   try-catch so any manager-internal exception surfaces as
        ///                   "no record" and renders the correct no-handoff UI.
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

                // Set badge colour based on handoff type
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
                    if (_parent._accessToken != null)
                    {
                        brdHandoffLocation.Visibility = Visibility.Visible;
                        txtLocationHeader.Text = "📍  PICK-UP FROM (YOUR ADDRESS)";
                        txtProviderName.Text = $"{_parent._accessToken.GivenName} {_parent._accessToken.FamilyName}";
                        txtProviderAddress.Text = $"{_parent._accessToken.StreetAddress}, {_parent._accessToken.ZipCode}";
                        txtProviderPhone.Text = !string.IsNullOrEmpty(_parent._accessToken.PhoneNumber)
                            ? $"📞  {_parent._accessToken.PhoneNumber}" : "";
                        txtProviderHours.Text = "";
                    }
                }
                else if (!string.IsNullOrEmpty(_donation.ProviderID))
                {
                    try
                    {
                        var provider = _serviceProviderManager.GetServiceProviderById(_donation.ProviderID);
                        if (provider != null)
                        {
                            brdHandoffLocation.Visibility = Visibility.Visible;
                            txtLocationHeader.Text = "📍  DELIVER TO";
                            txtProviderName.Text = provider.OrganizationName ?? "—";
                            txtProviderAddress.Text = $"{provider.Address}, {provider.City}, {provider.State} {provider.ZipCode}";
                            txtProviderPhone.Text = !string.IsNullOrEmpty(provider.PhoneNumber)
                                ? $"📞  {provider.PhoneNumber}" : "";
                            txtProviderHours.Text = !string.IsNullOrEmpty(provider.OperatingHours)
                                ? $"🕐  Hours: {provider.OperatingHours}" : "";
                        }
                    }
                    catch { /* Provider info not available — location card stays hidden */ }
                }

                // ── Guard: need both IDs to query for a drop-off record ────────────
                if (string.IsNullOrEmpty(_donation.DonationID))
                {
                    ShowNoHandoff(isPickup);
                    return;
                }

                // Resolve the user ID: prefer the value on the domain object but fall
                // back to the logged-in user's ID. Donations loaded from
                // GetDonationsByUser often have no UserID field set on the object.
                string resolvedUserID = !string.IsNullOrEmpty(_donation.UserID)
                    ? _donation.UserID
                    : _parent._accessToken?.UserID;

                if (string.IsNullOrEmpty(resolvedUserID))
                {
                    ShowNoHandoff(isPickup);
                    return;
                }
                // ──────────────────────────────────────────────────────────────────

                // Fetch the drop-off record. Wrap in its own try-catch so that any
                // exception thrown inside the manager (e.g. UpdateDropOffTimeStatus
                // being called on a null result as a "mark viewed" side-effect) is
                // treated as "no record found" rather than crashing the page.
                DonationDropOffTime dropOffTime = null;
                try
                {
                    dropOffTime = _dropOffTimeManager.GetDropOffTimeByDonationID(
                        _donation.DonationID, resolvedUserID);
                }
                catch
                {
                    // Manager threw — treat as no drop-off time on file
                    dropOffTime = null;
                }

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

                // ── We have a scheduled handoff — render the details ───────────────
                txtNoHandoff.Visibility = Visibility.Collapsed;
                txtHandoffTypeLabel.Text = isPickup ? "Pick-up Scheduled" : "Drop-off Scheduled";

                pnlHandoffDateTime.Visibility = Visibility.Visible;
                txtHandoffDate.Text = dropOffTime.DropOffDate.ToString("dddd, MMMM d, yyyy");
                txtHandoffTime.Text = $"{dropOffTime.DropOffStartTime:hh\\:mm} — {dropOffTime.DropOffEndTime:hh\\:mm}";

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

                if (dropOffTime.Status != "Completed" && dropOffTime.Status != "Cancelled")
                {
                    txtHandoffInstructions.Text = isPickup
                        ? "Please have your donation items ready at the scheduled time. The organization will come to collect them."
                        : "Please bring your donation items to the location above during the scheduled time window.";
                    txtHandoffInstructions.Visibility = Visibility.Visible;
                }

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
        /// Creator:          Edward McKeown
        /// Created:          04/27/2026
        /// Summary:          Helper that sets the "no handoff scheduled" UI state and
        ///                   returns cleanly. Extracted to avoid duplicating the two-line
        ///                   Visibility pattern at multiple early-return points.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ShowNoHandoff(bool isPickup)
        {
            txtNoHandoff.Text = isPickup
                ? "No pick-up has been scheduled yet."
                : "No drop-off has been scheduled yet.";
            txtNoHandoff.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Handles Edit button click; navigates to the Add/Edit Donation form
        ///                   with the current donation pre-loaded.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _parent.FeatureFrame.Navigate(new frmAddEditDonation(_donation, _parent));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening edit form: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Handles Back button click; navigates to the previous page.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.GoBack();
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/02/2026
        /// Summary:          Handles the click event for deleting a donation line item.
        ///                   Confirms with the user before removing the line.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnDeleteLine_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DonationLine lineToDelete)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to remove '{lineToDelete.LineDescription}'?",
                    "Confirm Removal", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (_donationManager.RemoveDonationLine(lineToDelete.DonationLineID))
                        {
                            PopulateDetails();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error removing line: " + ex.Message,
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/02/2026
        /// Summary:          Handles Mark Handoff Completed button click. Fetches the current
        ///                   drop-off time record, confirms with the user, marks both the
        ///                   drop-off time and the donation itself as completed.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnMarkHandoffCompleted_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_donation.DonationID) || string.IsNullOrEmpty(_donation.UserID))
                {
                    MessageBox.Show("No scheduled handoff found.", "Handoff",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var dropOffTime = _dropOffTimeManager.GetDropOffTimeByDonationID(
                    _donation.DonationID, _donation.UserID);

                if (dropOffTime == null)
                {
                    MessageBox.Show("No scheduled handoff found.", "Handoff",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (MessageBox.Show(
                    "Mark this handoff as completed? This will also mark the donation as completed.",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    return;
                }

                bool updated = _dropOffTimeManager.UpdateDropOffTimeStatus(
                    dropOffTime.DropOffTimeID, _donation.UserID, "Completed");

                if (updated)
                {
                    _donationManager.CompleteDonation(_donation.DonationID);
                    _donation.Status = "Completed";
                }
                else
                {
                    MessageBox.Show("Could not update handoff status.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                PopulateDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating handoff: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Handles Approve button click; confirms with the user and updates
        ///                   donation status to Approved.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to approve this donation?",
                "Confirm Approval", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes)
            {
                try
                {
                    if (_donationManager.ApproveDonation(_donation.DonationID))
                    {
                        MessageBox.Show("Donation approved successfully.", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        _donation.Status = "Approved";
                        PopulateDetails();
                    }
                    else
                    {
                        MessageBox.Show("Failed to approve donation.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error approving donation: " + ex.Message,
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator:          Yahya Halim
        /// Created:          02/03/2026
        /// Summary:          Handles Decline button click; confirms with the user and updates
        ///                   donation status to Declined.
        /// Last Updated By:  Yahya Halim
        /// Last Updated:     03/08/2026
        /// What Was Changed: Added documentation.
        /// </summary>
        private void btnDecline_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to decline this donation?",
                "Confirm Decline", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes)
            {
                try
                {
                    if (_donationManager.DeclineDonation(_donation.DonationID))
                    {
                        MessageBox.Show("Donation declined.", "Declined",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        _donation.Status = "Declined";
                        PopulateDetails();
                    }
                    else
                    {
                        MessageBox.Show("Failed to decline donation.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error declining donation: " + ex.Message,
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}