using DataDomain;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

// Alias to resolve ambiguity between DataDomain.UserVM and any other UserVM
using UserVM = DataDomain.UserVM;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: Code-behind for Donation Offer Details page. Shows detailed
    ///          information about a donation offer and allows users to request it.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation - UC-ADO-01 WPF Donation Offer Details
    /// </summary>
    public partial class pgDonationOfferDetails : Page
    {
        private DonationOfferViewModel _offer;
        private UserVM _user;
        private MainWindow _mainWindow;

        /// <summary>
        /// Constructor
        /// </summary>
        public pgDonationOfferDetails(DonationOfferViewModel offer, UserVM user, MainWindow mainWindow)
        {
            InitializeComponent();
            _offer = offer;
            _user = user;
            _mainWindow = mainWindow;
            Loaded += Page_Loaded;
        }

        /// <summary>
        /// Page load event - populate data
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateData();
        }

        /// <summary>
        /// Populates the page with offer data
        /// </summary>
        private void PopulateData()
        {
            // Header
            txtTitle.Text = _offer.DonationDescription ?? "Donation Offer";
            txtDonor.Text = $"From: {_offer.DisplayName}";
            txtDate.Text = _offer.DonationDate.ToString("MMM d, yyyy");
            txtHandoff.Text = _offer.HandoffType;

            // Availability badge
            if (_offer.IsAvailable)
            {
                if (_offer.QuantityRemaining <= 5)
                {
                    txtAvailability.Text = $"⚠️ Only {_offer.QuantityRemaining} left!";
                    txtAvailability.Foreground = new SolidColorBrush(Colors.DarkOrange);
                }
                else
                {
                    txtAvailability.Text = $"✅ {_offer.QuantityRemaining} Available";
                    txtAvailability.Foreground = new SolidColorBrush(Colors.Green);
                }
                btnRequest.IsEnabled = true;
                txtRequestStatus.Text = "Your request will be reviewed by our team";
            }
            else
            {
                if (_offer.QuantityRemaining <= 0)
                {
                    txtAvailability.Text = "❌ Out of Stock";
                    txtAvailability.Foreground = new SolidColorBrush(Colors.Red);
                    txtRequestStatus.Text = "All items have been claimed";
                }
                else
                {
                    txtAvailability.Text = $"⏳ {_offer.Status}";
                    txtAvailability.Foreground = new SolidColorBrush(Colors.Orange);
                    txtRequestStatus.Text = $"This offer is currently {_offer.Status.ToLower()}";
                }
                btnRequest.IsEnabled = false;
            }

            // Items list
            icItems.ItemsSource = _offer.OfferLines;

            // Notes
            if (string.IsNullOrEmpty(_offer.Notes))
            {
                borderNotes.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtNotes.Text = _offer.Notes;
            }

            // Donor info
            txtDonorName.Text = _offer.DisplayName;
            txtDonorEmail.Text = _offer.Email;

            // Stats
            statItemTypes.Text = _offer.OfferLines.Count.ToString();
            statTotalItems.Text = _offer.TotalQuantityAvailable.ToString();
            statRemaining.Text = _offer.QuantityRemaining.ToString();
        }

        /// <summary>
        /// Request button click
        /// </summary>
        private void btnRequest_Click(object sender, RoutedEventArgs e)
        {
            if (_user == null)
            {
                MessageBox.Show("Please log in to request donation offers.", "Authentication Required",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            NavigationService?.Navigate(new pgRequestDonationOffer(_offer, _user, _mainWindow));
        }

        /// <summary>
        /// Back button click
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
            else
            {
                NavigationService?.Navigate(new pgDonationOffers(_user, _mainWindow));
            }
        }
    }
}
