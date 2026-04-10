using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: Code-behind for WalkInProviderDetailPage.xaml. Loads and displays
    ///          full details for a single walk-in service provider including their
    ///          active walk-in periods. Implements CRS-SR-07 (View Walk-In Provider's
    ///          Page). Navigates back to WalkInSearchPage on Back button click.
    ///          Navigates to WalkInPeriodDetailPage when a period mini-card is clicked.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class WalkInProviderDetailPage : Page
    {
        private readonly IServiceProviderManager _providerManager;
        private readonly IWalkInPeriodManager _walkInManager;
        private readonly string _providerID;

        private ServiceProvider _provider;
        private List<WalkInPeriodMiniCardVm> _periodCards = new();

        // =====================================================================
        // Constructors
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Constructor receiving the provider ID and manager instances
        ///          passed from WalkInSearchPage on card click.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInProviderDetailPage(
            string providerID,
            IServiceProviderManager providerManager,
            IWalkInPeriodManager walkInManager)
        {
            _providerID = providerID;
            _providerManager = providerManager;
            _walkInManager = walkInManager;
            InitializeComponent();
            Loaded += WalkInProviderDetailPage_Loaded;
        }

        // =====================================================================
        // Page Load
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Loads provider details and active walk-in periods on page entry.
        ///          Maps to CRS-SR-07 Normal Flow steps 2 and 3.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void WalkInProviderDetailPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            LoadProviderDetail();
            LoadWalkInPeriods();
        }

        private void LoadProviderDetail()
        {
            try
            {
                _provider = _providerManager.GetServiceProviderById(_providerID);

                if (_provider == null)
                {
                    MessageBox.Show(
                        "Provider not found.",
                        "Not Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    NavigationService?.GoBack();
                    return;
                }

                BindProviderFields();
            }
            catch (Exception ex)
            {
                // CRS-SR-07 Exception 3a: information fails to load
                MessageBox.Show(
                    $"Failed to load provider details:\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void BindProviderFields()
        {
            // Header
            txtProviderName.Text = _provider.OrganizationName;
            txtBreadcrumb.Text =
                $"Walk-In Services / {_provider.OrganizationName}";

            // Service type badge
            txtTypeBadge.Text = _provider.ServiceType?.ToUpper() ?? "SERVICE";
            bdrTypeBadge.Background = _provider.ServiceType switch
            {
                "Emergency" => new SolidColorBrush(Color.FromRgb(0xC0, 0x39, 0x2B)),
                "Walk-in" => new SolidColorBrush(Color.FromRgb(0x2C, 0x3E, 0x50)),
                _ => new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xA4))
            };

            // Service Overview
            txtDescription.Text =
                string.IsNullOrWhiteSpace(_provider.Description)
                    ? "No description provided."
                    : _provider.Description;
            txtOperatingHours.Text =
                string.IsNullOrWhiteSpace(_provider.OperatingHours)
                    ? "See provider for current hours."
                    : _provider.OperatingHours;

            // Location & Contact
            txtAddress.Text =
                $"{_provider.Address}, {_provider.City}, {_provider.State} {_provider.ZipCode}";
            txtPhone.Text = _provider.PhoneNumber ?? "—";
            txtEmail.Text = _provider.Email ?? "—";
            txtWebsite.Text =
                string.IsNullOrWhiteSpace(_provider.Website) ? "—" : _provider.Website;

            // Eligibility
            txtEligibility.Text =
                string.IsNullOrWhiteSpace(_provider.EligibilityRequirements)
                    ? "No specific eligibility requirements listed."
                    : _provider.EligibilityRequirements;

            // What to Expect
            txtBefore.Text = string.IsNullOrWhiteSpace(_provider.BeforeInstructions)
                ? "No before-service instructions provided."
                : _provider.BeforeInstructions;
            txtDuring.Text = string.IsNullOrWhiteSpace(_provider.DuringInstructions)
                ? "No during-service instructions provided."
                : _provider.DuringInstructions;
            txtAfter.Text = string.IsNullOrWhiteSpace(_provider.AfterInstructions)
                ? "No after-service instructions provided."
                : _provider.AfterInstructions;
        }

        private void LoadWalkInPeriods()
        {
            try
            {
                var periods = _walkInManager
                    .GetAllWalkInPeriodsByProvider(_providerID)
                    .Where(p => p.Active)
                    .OrderBy(p => p.ServiceDate)
                    .ThenBy(p => p.StartTime)
                    .ToList();

                // Today's period count for the overview panel
                int todayCount = periods.Count(
                    p => p.ServiceDate.Date == DateTime.Today);
                txtPeriodsToday.Text = todayCount switch
                {
                    0 => "No periods today",
                    1 => "1 period today",
                    _ => $"{todayCount} periods today"
                };

                _periodCards = periods
                    .Select(p => new WalkInPeriodMiniCardVm(p))
                    .ToList();

                icPeriods.ItemsSource = _periodCards;

                bool hasPeriods = _periodCards.Count > 0;
                icPeriods.Visibility = hasPeriods
                    ? Visibility.Visible : Visibility.Collapsed;
                txtNoPeriods.Visibility = hasPeriods
                    ? Visibility.Collapsed : Visibility.Visible;

                txtPeriodCount.Text = _periodCards.Count switch
                {
                    0 => "No active periods",
                    1 => "1 active period",
                    _ => $"{_periodCards.Count} active periods"
                };
            }
            catch (Exception ex)
            {
                txtNoPeriods.Text =
                    $"Unable to load walk-in periods: {ex.Message}";
                txtNoPeriods.Visibility = Visibility.Visible;
                icPeriods.Visibility = Visibility.Collapsed;
            }
        }

        // =====================================================================
        // Event Handlers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Navigates to WalkInPeriodDetailPage when a period mini-card is clicked.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PeriodCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is WalkInPeriodMiniCardVm card)
            {
                NavigationService?.Navigate(
                    new WalkInPeriodDetailPage(card.PeriodID));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Navigates back to WalkInSearchPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(
                    new WalkInSearchPage(_providerManager, _walkInManager));
        }
    }

    // =========================================================================
    // ViewModel — walk-in period mini-card
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/19/2026
    /// Summary: Presentation-layer ViewModel for a walk-in period mini-card inside
    ///          WalkInProviderDetailPage. Maps a WalkInPeriod domain object to
    ///          compact bindable display properties.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInPeriodMiniCardVm
    {
        public string PeriodID { get; }
        public string ServiceName { get; }
        public string ScheduleSummary { get; }
        public string CapacitySummary { get; }
        public string CapacityColor { get; }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/19/2026
        /// Summary: Maps a WalkInPeriod domain object to mini-card display properties.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInPeriodMiniCardVm(WalkInPeriod period)
        {
            PeriodID = period.PeriodID;
            ServiceName = period.ServiceName;

            ScheduleSummary =
                $"{period.ServiceDate:ddd, MMM d}  •  " +
                $"{DateTime.Today.Add(period.StartTime):h:mm tt} – " +
                $"{DateTime.Today.Add(period.EndTime):h:mm tt}";

            int available = period.MaxCapacity - period.CurrentClients;
            CapacitySummary = available > 0
                ? $"{available} spots open"
                : "Full";

            // Capacity badge color: green when open, red when full
            CapacityColor = available > 0 ? "#28A745" : "#C0392B";
        }
    }
}