using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Alias to resolve ambiguity between DataDomain.UserVM and any other UserVM
using UserVM = DataDomain.UserVM;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: Code-behind for Request Donation Offer page. Handles form submission
    ///          for requesting items from donation offers.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation - UC-ADO-01 WPF Request Donation Offer
    /// </summary>
    public partial class pgRequestDonationOffer : Page
    {
        private DonationOfferViewModel _offer;
        private UserVM _user;
        private MainWindow _mainWindow;
        private INotificationManager _notificationManager;

        /// <summary>
        /// Constructor
        /// </summary>
        public pgRequestDonationOffer(DonationOfferViewModel offer, UserVM user, MainWindow mainWindow)
        {
            InitializeComponent();
            _offer = offer;
            _user = user;
            _mainWindow = mainWindow;
            _notificationManager = new NotificationManager();
            Loaded += Page_Loaded;
        }

        /// <summary>
        /// Page load event
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateSummary();
            SetupForm();
        }

        /// <summary>
        /// Populates the summary panel
        /// </summary>
        private void PopulateSummary()
        {
            txtSummaryDonation.Text = _offer.DonationDescription;
            txtSummaryDonor.Text = _offer.DisplayName;
            txtSummaryTypes.Text = _offer.OfferLines.Count.ToString();
            txtSummaryAvailable.Text = $"{_offer.QuantityRemaining} items";

            // Availability notice
            if (_offer.QuantityRemaining <= 5)
            {
                borderAvailability.Background = System.Windows.Media.Brushes.LightYellow;
                borderAvailability.BorderBrush = System.Windows.Media.Brushes.Orange;
                txtAvailabilityIcon.Text = "⚠️";
                txtAvailabilityIcon.Foreground = System.Windows.Media.Brushes.Orange;
                txtAvailabilityMessage.Text = $"Limited availability! Only {_offer.QuantityRemaining} items remaining.";
                txtAvailabilityMessage.Foreground = System.Windows.Media.Brushes.DarkOrange;
            }
            else
            {
                txtAvailabilityMessage.Text = $"Good news! {_offer.QuantityRemaining} items are available for request.";
            }

            // Quantity hint
            txtQtyHint.Text = $"Maximum available: {_offer.QuantityRemaining} items";
        }

        /// <summary>
        /// Sets up the form with default values
        /// </summary>
        private void SetupForm()
        {
            // Set default pickup date to tomorrow
            dpPickupDate.SelectedDate = DateTime.Today.AddDays(1);
            dpPickupDate.DisplayDateStart = DateTime.Today.AddDays(1);

            // Pre-fill phone if available
            if (_user != null && !string.IsNullOrEmpty(_user.PhoneNumber))
            {
                txtPhone.Text = _user.PhoneNumber;
            }
        }

        /// <summary>
        /// Number validation for quantity field
        /// </summary>
        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        /// <summary>
        /// Date picker validation
        /// </summary>
        private void dpPickupDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dpPickupDate.SelectedDate.HasValue && dpPickupDate.SelectedDate.Value <= DateTime.Today)
            {
                MessageBox.Show("Please select a date at least 1 day from today.", "Invalid Date",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                dpPickupDate.SelectedDate = DateTime.Today.AddDays(1);
            }
        }

        /// <summary>
        /// Submit button click
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Validate quantity
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 1)
            {
                MessageBox.Show("Please enter a valid quantity.", "Invalid Quantity",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (quantity > _offer.QuantityRemaining)
            {
                MessageBox.Show($"Only {_offer.QuantityRemaining} items are available.", "Quantity Exceeded",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validate date
            if (!dpPickupDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a pickup date.", "Date Required",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Create request ID
                string requestId = "REQ-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

                // Send notification to user
                _notificationManager.CreateCustomNotification(
                    _user?.UserID ?? "11111111-1111-1111-1111-111111111111",
                    "Donation Request Submitted",
                    $"Your request for {quantity} item(s) from donation {_offer.DonationID} has been submitted.",
                    "DonationOffer"
                );

                // Show confirmation
                MessageBox.Show(
                    $"Your request has been submitted successfully!\n\n" +
                    $"Request ID: {requestId}\n" +
                    $"Items: {quantity}\n" +
                    $"Pickup Date: {dpPickupDate.SelectedDate.Value:yyyy-MM-dd}\n\n" +
                    $"Our team will review your request and contact you within 24-48 hours.",
                    "Request Submitted",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Navigate back to offers page
                NavigationService?.Navigate(new pgDonationOffers(_user, _mainWindow));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting request: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Cancel button click
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
        }
    }
}
