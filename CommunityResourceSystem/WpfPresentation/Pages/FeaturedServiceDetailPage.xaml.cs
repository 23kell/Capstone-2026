using System;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for FeaturedServiceDetailPage.xaml. Loads and displays
    ///          full details for a single featured service listing. Navigates back
    ///          to FeaturedServicesPage on Back button click. Navigates to account
    ///          creation on Create Account CTA click.
    ///          Part of CRS-SYS-02 (View Featured Services).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class FeaturedServiceDetailPage : Page
    {
        private readonly IServiceListManager _serviceListManager;
        private readonly int _serviceListID;

        // =====================================================================
        // Constructors
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Constructor receiving the service list ID and manager instance
        ///          passed from FeaturedServicesPage on card click.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public FeaturedServiceDetailPage(
            int serviceListID,
            IServiceListManager serviceListManager)
        {
            _serviceListID = serviceListID;
            _serviceListManager = serviceListManager;
            InitializeComponent();
            Loaded += FeaturedServiceDetailPage_Loaded;
        }

        // =====================================================================
        // Page Load
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Loads and binds service detail on page entry.
        ///          Maps to CRS-SYS-02 Alternative Flow 3b step 2.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void FeaturedServiceDetailPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            LoadServiceDetail();
        }

        private void LoadServiceDetail()
        {
            try
            {
                var service = _serviceListManager
                    .GetDetailsForServiceList(_serviceListID);

                if (service == null || service.ServiceListID == 0)
                {
                    MessageBox.Show(
                        "Service details not found.",
                        "Not Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    NavigationService?.GoBack();
                    return;
                }

                BindServiceFields(service);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load service details:\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void BindServiceFields(ServiceListVM service)
        {
            // Header
            txtServiceName.Text =
                service.ServiceName ?? "Unnamed Service";
            txtBreadcrumb.Text =
                $"Featured Services / {service.ServiceName}";

            // Description
            txtDescription.Text =
                string.IsNullOrWhiteSpace(service.ServiceDescription)
                    ? "No description provided."
                    : service.ServiceDescription;

            // Availability
            txtAvailability.Text =
                string.IsNullOrWhiteSpace(service.GeneralAvailability)
                    ? "See service provider for current hours."
                    : service.GeneralAvailability;

            // Contact
            txtPhone.Text = string.IsNullOrWhiteSpace(service.Phone)
                ? "—" : service.Phone;
            txtEmail.Text = string.IsNullOrWhiteSpace(service.Email)
                ? "—" : service.Email;
            txtWebsite.Text = string.IsNullOrWhiteSpace(service.WebsiteLink)
                ? "—" : service.WebsiteLink;

            // Requirements
            txtRequirements.Text =
                string.IsNullOrWhiteSpace(service.ListingRequirements)
                    ? "No specific requirements listed."
                    : service.ListingRequirements;

            // Location — only show section if location data exists
            bool hasLocation =
                !string.IsNullOrWhiteSpace(service.Address) ||
                !string.IsNullOrWhiteSpace(service.City);

            if (hasLocation)
            {
                bdrLocation.Visibility = Visibility.Visible;
                var parts = new System.Collections.Generic.List<string>();
                if (!string.IsNullOrWhiteSpace(service.Address))
                    parts.Add(service.Address);
                if (!string.IsNullOrWhiteSpace(service.City))
                    parts.Add(service.City);
                if (!string.IsNullOrWhiteSpace(service.USState))
                    parts.Add(service.USState);
                if (!string.IsNullOrWhiteSpace(service.ZipCode))
                    parts.Add(service.ZipCode);
                txtLocation.Text = string.Join(", ", parts);
            }
        }

        // =====================================================================
        // Event Handlers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates back to FeaturedServicesPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(
                    new FeaturedServicesPage(_serviceListManager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates to account creation. Maps to CRS-SYS-02
        ///          Alternative Flow 3b: guest clicks Create an Account.
        ///          Passes the MainWindow parent reference required by
        ///          AddEditUserAccount's constructor.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCreateAccount_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                NavigationService?.Navigate(new AddEditUserAccount(mainWindow));
            }
            else
            {
                MessageBox.Show(
                    "Unable to open account creation. Please use the menu.",
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}