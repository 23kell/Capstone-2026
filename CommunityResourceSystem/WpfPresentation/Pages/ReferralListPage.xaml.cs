using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for ReferralListPage.xaml. Loads all referrals
    ///          for the logged-in user and displays them as cards.
    ///          Implements CRS-SYS-56 (View All Assigned Referrals).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ReferralListPage : Page
    {
        private readonly UserVM _accessToken;
        private readonly IReferralManager _referralManager;

        public ReferralListPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _referralManager = new ReferralManager();
            InitializeComponent();
            Loaded += ReferralListPage_Loaded;
        }

        public ReferralListPage(UserVM accessToken, IReferralManager referralManager)
        {
            _accessToken = accessToken;
            _referralManager = referralManager;
            InitializeComponent();
            Loaded += ReferralListPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Triggers referral list load on page entry.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ReferralListPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadReferrals();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all referrals for the logged-in user and binds them
        ///          to the card ItemsControl. Toggles no-results state.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadReferrals()
        {
            try
            {
                var referrals = _referralManager
                    .GetReferralsByUser(_accessToken.UserID);

                var cards = referrals
                    .Select(r => new ReferralCardViewModel(r))
                    .ToList();

                icReferrals.ItemsSource = cards;

                bool hasResults = cards.Count > 0;
                scrollResults.Visibility =
                    hasResults ? Visibility.Visible : Visibility.Collapsed;
                bdrNoResults.Visibility =
                    hasResults ? Visibility.Collapsed : Visibility.Visible;

                txtResultCount.Text = cards.Count switch
                {
                    0 => "No referrals found",
                    1 => "Showing 1 referral",
                    _ => $"Showing {cards.Count} referrals"
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading referrals:\n\n{ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles a click on a referral card Border and navigates to the
        ///          ReferralDetailPage for the selected referral ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ReferralCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is ReferralCardViewModel card)
            {
                NavigationService?.Navigate(
                    new ReferralDetailPage(card.ReferralID, _accessToken,
                        _referralManager));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates to CreateReferralRecord to begin a new referral entry.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCreateNew_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CreateReferralRecord(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates back in the frame stack, or falls back to HomePage
        ///          if no back entry is available.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(new HomePage(_accessToken));
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Card ViewModel for ReferralListPage. Maps a Referral domain
    ///          object to display properties including status and priority colors.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ReferralCardViewModel
    {
        public int ReferralID { get; }
        public string Title { get; }
        public string ReferredFullName { get; }
        public string ProviderID { get; }
        public string Status { get; }
        public string Priority { get; }
        public string StatusColor { get; }
        public string PriorityColor { get; }

        public ReferralCardViewModel(Referral r)
        {
            ReferralID = r.ReferralID;
            Title = r.Title;
            ReferredFullName = $"{r.ReferredGivenName} {r.ReferredFamilyName}".Trim();
            ProviderID = r.ProviderID;
            Status = r.Status;
            Priority = r.Priority;

            StatusColor = r.Status switch
            {
                "Submitted" => "#4A90A4",
                "Assigned" => "#2C7BE5",
                "In Progress" => "#E8941A",
                "Resolved" => "#28A745",
                _ => "#6C757D"
            };

            PriorityColor = r.Priority switch
            {
                "Urgent" => "#C0392B",
                "Low" => "#6C757D",
                _ => "#2C3E50"
            };
        }
    }
}