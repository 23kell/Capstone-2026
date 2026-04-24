using DataDomain;
using DataAccessInterfaces;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Code-behind for the case report page (CRS-SYS-61).
    ///                   Loads grouped case counts from the manager's
    ///                   GetCaseReport method and binds them to a DataGrid.
    ///                   Supports optional OpenedDate range filtering via
    ///                   two DatePickers.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public partial class ServiceReferralCaseReportPage : Page
    {
        private readonly UserVM _accessToken;
        private readonly IServiceReferralCaseManager _caseManager;

        public ServiceReferralCaseReportPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _caseManager = new ServiceReferralCaseManager();
            InitializeComponent();
            Loaded += ServiceReferralCaseReportPage_Loaded;
        }

        public ServiceReferralCaseReportPage(
            UserVM accessToken,
            IServiceReferralCaseManager caseManager)
        {
            _accessToken = accessToken;
            _caseManager = caseManager;
            InitializeComponent();
            Loaded += ServiceReferralCaseReportPage_Loaded;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Loads the unfiltered report on entry.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void ServiceReferralCaseReportPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            LoadReport(null, null);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Loads the report with the supplied date filters.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void LoadReport(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var rows = _caseManager.GetCaseReport(startDate, endDate);
                dgReport.ItemsSource = rows;

                int total = rows.Sum(r => r.CaseCount);
                txtSummary.Text = total == 0
                    ? "No cases match the selected date range."
                    : $"Showing {rows.Count} grouped rows • {total} total cases.";
            }
            catch (ArgumentException argEx)
            {
                MessageBox.Show(
                    argEx.Message,
                    "Invalid date range",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load report:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Applies the date-range filter.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadReport(dpStartDate.SelectedDate, dpEndDate.SelectedDate);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Clears both date pickers and reloads the report.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            dpStartDate.SelectedDate = null;
            dpEndDate.SelectedDate = null;
            LoadReport(null, null);
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Back navigation.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(new HomePage(_accessToken));
        }
    }
}
