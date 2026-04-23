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
    // ViewModel — wraps ServiceProviderApplication for WPF binding
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Lightweight WPF ViewModel that wraps a
    ///                     ServiceProviderApplication domain object and exposes
    ///                     display-ready properties for card binding.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ProviderApplicationCardViewModel
    {
        public int ApplicationID { get; set; }
        public string OrganizationName { get; set; }
        public string ContactName { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string LocationSummary { get; set; }
        public string SubmittedSummary { get; set; }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns a background color string for the status badge.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public string StatusColor => Status switch
        {
            "Pending" => "#FFF3CD",
            "Approved" => "#D4EDDA",
            "Denied" => "#F8D7DA",
            _ => "#EEEEEE"
        };

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Factory method — converts a domain object to this ViewModel.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public static ProviderApplicationCardViewModel FromDomain(ServiceProviderApplication app)
        {
            return new ProviderApplicationCardViewModel
            {
                ApplicationID = app.ApplicationID,
                OrganizationName = app.OrganizationName,
                ContactName = app.ContactName,
                Email = app.Email,
                Status = app.Status,
                LocationSummary = $"{app.ServiceType}  •  {app.City}, {app.State}",
                SubmittedSummary = $"Submitted {app.SubmittedAt:MMM d, yyyy}"
            };
        }
    }

    // =========================================================================
    // Code-Behind
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Code-behind for ProviderApplicationListPage.
    ///                     Loads applications filtered by the status dropdown and
    ///                     navigates to ProviderApplicationDetailPage on card click.
    ///                     Admin only — caller is responsible for enforcing the role
    ///                     check before navigating here.
    ///                     CRS-SYS-104 — View Pending Service Provider Applications.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Fixed CS1503 — changed _accessToken field and constructor
    ///                     parameter type from UserClaim to UserVM to match
    ///                     MainWindow._accessToken used throughout the WPF project.
    /// </summary>
    public partial class ProviderApplicationListPage : Page
    {
        private readonly IServiceProviderApplicationManager _manager;
        private readonly UserVM _accessToken;
        private List<ServiceProviderApplication> _allApplications;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor. Wires up the manager and loads the initial
        ///                     Pending application list.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ProviderApplicationListPage(UserVM accessToken)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _manager = new ServiceProviderApplicationManager();

            Loaded += (s, e) => LoadApplications();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Loads applications from the manager based on the current
        ///                     filter selection and binds card ViewModels to the
        ///                     ItemsControl.
        ///                     CRS-SYS-104 — View Pending Service Provider Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void LoadApplications()
        {
            try
            {
                string statusFilter = GetSelectedStatus();
                _allApplications = _manager.GetApplicationsByStatus(statusFilter);

                var cards = _allApplications
                    .Select(ProviderApplicationCardViewModel.FromDomain)
                    .ToList();

                icApplications.ItemsSource = cards;

                bool hasResults = cards.Count > 0;
                scrollApplications.Visibility = hasResults
                    ? Visibility.Visible : Visibility.Collapsed;
                bdrNoResults.Visibility = hasResults
                    ? Visibility.Collapsed : Visibility.Visible;

                string label = statusFilter == null ? "all" : statusFilter.ToLower();
                txtResultsCount.Text = $"Showing {cards.Count} {label} application(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load applications:\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Translates the ComboBox selection to a status string
        ///                     suitable for passing to GetApplicationsByStatus.
        ///                     Null means "return all".
        ///                     CRS-SYS-107 — Filter Service Provider Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Added CRS-SYS-107 coverage note — filter was already
        ///                     implemented; formally documenting it as such.
        /// </summary>
        private string GetSelectedStatus()
        {
            if (cmbStatusFilter.SelectedItem is ComboBoxItem selected)
            {
                return selected.Content.ToString() switch
                {
                    "Pending Only" => "Pending",
                    "Approved" => "Approved",
                    "Denied" => "Denied",
                    "All Applications" => null,
                    _ => "Pending"
                };
            }

            return "Pending";
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Reloads the list when the status filter dropdown changes.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_manager != null)
            {
                LoadApplications();
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Refreshes the list from the database.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadApplications();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Navigates to ProviderApplicationDetailPage for the clicked
        ///                     application card.
        ///                     CRS-SYS-105 — View Service Provider Application Details.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void ApplicationCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is ProviderApplicationCardViewModel card)
            {
                var fullApplication = _allApplications
                    .FirstOrDefault(a => a.ApplicationID == card.ApplicationID);

                if (fullApplication != null)
                {
                    NavigationService?.Navigate(
                        new ProviderApplicationDetailPage(_accessToken, fullApplication));
                }
            }
        }
    }
}