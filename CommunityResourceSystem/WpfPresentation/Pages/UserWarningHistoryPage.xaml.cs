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
    // =========================================================================
    // Row ViewModel
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            WPF row ViewModel wrapping a RestrictedUser record
    ///                     with display-ready computed properties.
    ///                     CRS-SYS-116 — View User Warning History.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class WarningHistoryRowViewModel
    {
        public string RestrictionType { get; set; }
        public string RestrictionReason { get; set; }
        public string ScopeDisplay { get; set; }
        public string IssuedDisplay { get; set; }
        public string ExpiresDisplay { get; set; }
        public string Status { get; set; }

        public string TypeColor => RestrictionType switch
        {
            "Ban" => "#F8D7DA",
            "Warning" => "#FFF3CD",
            "Suspension" => "#FFE5B4",
            _ => "#EEEEEE"
        };

        public string StatusColor => Status switch
        {
            "Active" => "#F8D7DA",
            "Permanent" => "#F8D7DA",
            "Expired" => "#EEEEEE",
            "Lifted" => "#D4EDDA",
            _ => "#F5F5F5"
        };

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Factory method from domain object.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public static WarningHistoryRowViewModel FromDomain(RestrictedUser r)
        {
            return new WarningHistoryRowViewModel
            {
                RestrictionType = r.RestrictionType,
                RestrictionReason = string.IsNullOrWhiteSpace(r.RestrictionReason)
                                    ? "No reason provided" : r.RestrictionReason,
                ScopeDisplay = string.IsNullOrWhiteSpace(r.RestrictionScope)
                                    ? "Full System" : r.RestrictionScope,
                IssuedDisplay = $"Issued {r.RestrictedAt:MMM d, yyyy}",
                ExpiresDisplay = r.ExpirationDate.HasValue
                                    ? r.ExpirationDate.Value.ToString("MMM d, yyyy")
                                    : "Permanent",
                Status = r.Status
            };
        }
    }

    // =========================================================================
    // Code-Behind
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Code-behind for UserWarningHistoryPage.
    ///                     Displays the full restriction and warning history for
    ///                     a specific user ordered most-recent-first.
    ///                     CRS-SYS-116 — View User Warning History.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public partial class UserWarningHistoryPage : Page
    {
        private readonly IRestrictedUserManager _restrictedUserManager;
        private readonly UserVM _accessToken;
        private readonly string _targetUserID;
        private readonly string _targetUserDisplay;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor. Accepts the target user's ID and an
        ///                     optional display name for the page header.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public UserWarningHistoryPage(UserVM accessToken, string targetUserID,
                                      string targetUserDisplay = null)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _targetUserID = targetUserID;
            _targetUserDisplay = targetUserDisplay ?? targetUserID;
            _restrictedUserManager = new BanManager();
            Loaded += (s, e) => LoadHistory();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Loads and displays the restriction history for the
        ///                     target user, ordered most-recent-first.
        ///                     CRS-SYS-116 — View User Warning History.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void LoadHistory()
        {
            txtUserDisplay.Text = _targetUserDisplay;

            try
            {
                var history = _restrictedUserManager
                    .GetUserRestrictions(_targetUserID)
                    .OrderByDescending(r => r.RestrictedAt)
                    .ToList();

                // Summary counts
                txtTotalCount.Text = history.Count.ToString();
                txtActiveCount.Text = history.Count(r => r.Active).ToString();
                txtWarningCount.Text = history.Count(r =>
                    r.RestrictionType.Equals("Warning",
                    StringComparison.OrdinalIgnoreCase)).ToString();
                txtBanCount.Text = history.Count(r =>
                    r.RestrictionType.Equals("Ban",
                    StringComparison.OrdinalIgnoreCase)).ToString();

                if (history.Count == 0)
                {
                    scrollHistory.Visibility = Visibility.Collapsed;
                    bdrNoHistory.Visibility = Visibility.Visible;
                    return;
                }

                var rows = history
                    .Select(WarningHistoryRowViewModel.FromDomain)
                    .ToList();

                icHistory.ItemsSource = rows;
                scrollHistory.Visibility = Visibility.Visible;
                bdrNoHistory.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load warning history:\n{ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Header back link click.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void txtBackLink_Click(object sender, MouseButtonEventArgs e)
        {
            NavigationService?.GoBack();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Back button click.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}