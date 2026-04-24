// IUserManager contract expected by this page:
//   List<User> GetAllUsers()   — all users in the system
// If your IUserManager exposes client / employee display lookups under
// different method names (e.g. GetAllClients, GetStaffUsers), the only
// change needed is in TryResolveDisplayName below.

using DataAccessInterfaces;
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
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Code-behind for ServiceReferralCaseListPage.
    ///                   Loads the current employee's caseload (or all cases
    ///                   in supervisor mode) and binds them to the card list.
    ///                   Implements CRS-SYS-56 (Employee: View All Assigned
    ///                   Referrals and Details).
    ///
    ///                   Supervisor mode: when the logged-in user has Admin
    ///                   or Manager role, the "All cases" checkbox becomes
    ///                   visible and lets them switch between personal
    ///                   caseload and system-wide view.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public partial class ServiceReferralCaseListPage : Page
    {
        private readonly UserVM _accessToken;
        private readonly IServiceReferralCaseManager _caseManager;
        private readonly IUserManager _userManager;
        private Dictionary<string, string> _userDisplayCache;

        // Parameterless ctor for the production path — matches the WPF
        // convention used throughout the codebase (e.g. ReferralListPage).
        public ServiceReferralCaseListPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _caseManager = new ServiceReferralCaseManager();
            _userManager = new UserManager();
            _userDisplayCache = new Dictionary<string, string>();

            InitializeComponent();
            Loaded += ServiceReferralCaseListPage_Loaded;
        }

        // Constructor-injection overload — used by unit tests or any future
        // DI-wired entry point.
        public ServiceReferralCaseListPage(
            UserVM accessToken,
            IServiceReferralCaseManager caseManager,
            IUserManager userManager)
        {
            _accessToken = accessToken;
            _caseManager = caseManager;
            _userManager = userManager;
            _userDisplayCache = new Dictionary<string, string>();

            InitializeComponent();
            Loaded += ServiceReferralCaseListPage_Loaded;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Toggles supervisor-mode UI on page entry and
        ///                   triggers the initial data load.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void ServiceReferralCaseListPage_Loaded(object sender, RoutedEventArgs e)
        {
            bool isSupervisor = HasRole("Admin") || HasRole("Manager");
            chkAllCases.Visibility = isSupervisor ? Visibility.Visible : Visibility.Collapsed;
            btnOpenReport.Visibility = isSupervisor ? Visibility.Visible : Visibility.Collapsed;

            LoadCases();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Reloads the case list whenever either filter
        ///                   checkbox changes.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            // Loaded handler hasn't fired yet on first construction
            if (!IsLoaded) return;
            LoadCases();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves cases from the manager based on the
        ///                   current filter state, enriches them with
        ///                   client display names, and binds to the card
        ///                   ItemsControl.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void LoadCases()
        {
            try
            {
                bool includeClosed = chkIncludeClosed.IsChecked == true;
                bool allCasesView = chkAllCases.IsChecked == true
                                    && chkAllCases.Visibility == Visibility.Visible;

                List<ServiceReferralCase> cases = allCasesView
                    ? _caseManager.GetAllCases(includeClosed)
                    : _caseManager.GetCasesByAssignedEmployee(
                        _accessToken.UserID, includeClosed);

                var cards = cases
                    .Select(c => new ServiceReferralCaseCardViewModel(
                        c, TryResolveDisplayName(c.ClientUserID)))
                    .ToList();

                icCases.ItemsSource = cards;

                bool hasResults = cards.Count > 0;
                scrollResults.Visibility =
                    hasResults ? Visibility.Visible : Visibility.Collapsed;
                bdrNoResults.Visibility =
                    hasResults ? Visibility.Collapsed : Visibility.Visible;

                txtResultCount.Text = cards.Count switch
                {
                    0 => "No cases found",
                    1 => "Showing 1 case",
                    _ => $"Showing {cards.Count} cases"
                };
                txtNoResultsSub.Text = allCasesView
                    ? "The system has no cases matching the current filter."
                    : "You have no assigned cases matching the current filter.";

                txtPageTitle.Text = allCasesView ? "All Cases" : "My Caseload";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading cases:\n\n{ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Navigates to case detail on card click.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void CaseCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border b &&
                b.DataContext is ServiceReferralCaseCardViewModel card)
            {
                NavigationService?.Navigate(
                    new ServiceReferralCaseDetailPage(
                        card.CaseID, _accessToken, _caseManager, _userManager));
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Navigates to the Create-Case page (CRS-SYS-55).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnCreateNew_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(
                new CreateOrEditServiceReferralCasePage(
                    _accessToken, _caseManager, _userManager));
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Navigates to the Report page (CRS-SYS-61) for
        ///                   supervisor users.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnOpenReport_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(
                new ServiceReferralCaseReportPage(
                    _accessToken, _caseManager));
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Back navigation — tries NavigationService first,
        ///                   falls back to HomePage.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new HomePage(_accessToken));
        }

        // =====================================================================
        // Helpers
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Checks whether the logged-in user has the given
        ///                   role. Safe against null Roles collection.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private bool HasRole(string role)
        {
            return _accessToken?.Roles != null &&
                   _accessToken.Roles.Contains(role);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Resolves a UserID to a display name (given +
        ///                   family). Caches results to avoid repeat lookups
        ///                   when the same client appears on multiple cards.
        ///                   Returns the raw ID if lookup fails.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private string TryResolveDisplayName(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID)) return "(unknown)";
            if (_userDisplayCache.TryGetValue(userID, out var cached))
                return cached;

            string display = userID;
            try
            {
                var allUsers = _userManager.GetUsers();
                var match = allUsers.FirstOrDefault(u => u.UserID == userID);
                if (match != null)
                    display = $"{match.GivenName} {match.FamilyName}".Trim();
            }
            catch
            {
                // Fall back to raw ID
            }
            _userDisplayCache[userID] = display;
            return display;
        }
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Card ViewModel for a ServiceReferralCase on the
    ///                   caseload list. Formats status/priority colors and
    ///                   the OpenedDate for display.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseCardViewModel
    {
        public int CaseID { get; }
        public string CaseTitle { get; }
        public string ClientDisplayName { get; }
        public string ReferralType { get; }
        public string Status { get; }
        public string Priority { get; }
        public string StatusColor { get; }
        public string PriorityColor { get; }
        public string OpenedDateDisplay { get; }

        public ServiceReferralCaseCardViewModel(
            ServiceReferralCase c, string clientDisplayName)
        {
            CaseID = c.CaseID;
            CaseTitle = c.CaseTitle;
            ClientDisplayName = clientDisplayName ?? c.ClientUserID;
            ReferralType = c.ReferralType;
            Status = c.Status;
            Priority = c.Priority;
            OpenedDateDisplay = c.OpenedDate.ToString("MMM d, yyyy");

            StatusColor = c.Status switch
            {
                "Open" => "#4A90A4",
                "InProgress" => "#2C7BE5",
                "Closed" => "#6C757D",
                _ => "#4A90A4"
            };

            PriorityColor = c.Priority switch
            {
                "Urgent" => "#C0392B",
                "Low" => "#6C757D",
                _ => "#2C3E50"
            };
        }
    }
}
