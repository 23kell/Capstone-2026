using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DataDomain;
using LogicLayerInterfaces;
using LogicLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/14/2026
    /// Summary: Code-behind for WalkInPeriodDetailPage. Implements CRS-SP-16 (View Detailed
    ///          Walk-in Period Information). Displays schedule, location, capacity status
    ///          with visual progress bar, service details, What to Expect (Before/During/After
    ///          instructions), and provider notes. Read-only view.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/18/2026
    /// What was Changed: Added population of BeforeInstructions, DuringInstructions,
    ///                   and AfterInstructions fields in PopulateDisplay method.
    /// </summary>
    public partial class WalkInPeriodDetailPage : Page
    {
        private IWalkInPeriodManager _walkInPeriodManager;
        private string _periodID;
        private WalkInPeriod _period;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Constructor. Accepts periodID to load and display.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        public WalkInPeriodDetailPage(string periodID)
        {
            InitializeComponent();
            _walkInPeriodManager = new WalkInPeriodManager();
            _periodID = periodID;
            LoadPeriodDetails();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Loads period details from the logic layer and populates all display fields.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void LoadPeriodDetails()
        {
            try
            {
                _period = _walkInPeriodManager.GetWalkInPeriodById(_periodID);
                PopulateDisplay();
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "Period Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                NavigateBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading period details:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Populates all UI elements with the loaded period data.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PopulateDisplay()
        {
            if (_period == null) return;

            // Title and ID
            txtPeriodName.Text = _period.ServiceName;
            txtPeriodID.Text = $"Period ID: {_period.PeriodID}";

            // Status Badge
            string status = _period.Active ? _period.CapacityStatus : "INACTIVE";
            txtStatusBadge.Text = status;
            Color badgeColor = GetStatusColor(status);
            bdrStatusBadge.Background = new SolidColorBrush(badgeColor);

            // Schedule Information
            txtDate.Text = _period.ServiceDate.ToString("dddd, MMMM d, yyyy");
            txtTimeRange.Text = _period.FormattedTimeRange;
            txtDuration.Text = $"{_period.Duration.TotalHours:F0} hours";
            txtRecurring.Text = string.IsNullOrWhiteSpace(_period.RecurringSchedule)
                ? "One-time" : _period.RecurringSchedule;

            // Location & Contact
            txtLocation.Text = _period.AppointmentLocation;
            txtAddress.Text = $"{_period.City}, {_period.State} {_period.ZipCode}";
            txtContact.Text = !string.IsNullOrWhiteSpace(_period.Phone) ? _period.Phone : "Not provided";

            // Capacity Status
            double pct = _period.CapacityPercentage;
            txtCapacityBar.Text = $"{_period.CurrentClients} of {_period.MaxCapacity} spots filled ({pct:F0}%)";
            bdrCapacityFill.Width = Math.Max(0, Math.Min(810, 810 * pct / 100));
            bdrCapacityFill.Background = new SolidColorBrush(GetStatusColor(status));
            txtCapacityBar.Foreground = pct > 40 ? Brushes.White : Brushes.Black;

            txtTotalCapacity.Text = _period.MaxCapacity.ToString();
            txtCurrentClients.Text = _period.CurrentClients.ToString();
            txtAvailableSpots.Text = _period.AvailableSpots.ToString();

            // Wait time estimate (shown when near or at capacity)
            if (pct >= 70 && _period.Active)
            {
                int estimatedMinutes = (int)(pct / 100.0 * 35);
                txtWaitTime.Text = $"Estimated Wait Time: {estimatedMinutes}-{estimatedMinutes + 10} minutes based on current queue";
                bdrWaitTime.Visibility = Visibility.Visible;
            }

            // Service Details
            txtServiceType.Text = $"{_period.WalkInServiceType} - Walk-in";

            // Service areas as tag badges
            pnlServiceAreas.Children.Clear();
            if (!string.IsNullOrWhiteSpace(_period.ServiceAreas))
            {
                foreach (var area in _period.ServiceAreas.Split(','))
                {
                    var tagBorder = new Border
                    {
                        Background = new SolidColorBrush(Color.FromRgb(233, 236, 239)),
                        CornerRadius = new CornerRadius(3),
                        Padding = new Thickness(10, 4, 10, 4),
                        Margin = new Thickness(0, 0, 5, 5)
                    };
                    tagBorder.Child = new TextBlock
                    {
                        Text = area.Trim(),
                        FontSize = 12
                    };
                    pnlServiceAreas.Children.Add(tagBorder);
                }
            }

            // Requirements
            txtRequirements.Text = !string.IsNullOrWhiteSpace(_period.EligibilityRequirements)
                ? _period.EligibilityRequirements.Replace(",", ", ")
                : "None specified";

            // Provider Notes
            txtProviderNotes.Text = !string.IsNullOrWhiteSpace(_period.SpecialRequirements)
                ? _period.SpecialRequirements
                : "No additional notes.";

            // What to Expect - Before, During, After
            txtBeforeInstructions.Text = !string.IsNullOrWhiteSpace(_period.BeforeInstructions)
                ? _period.BeforeInstructions
                : "No instructions provided.";

            txtDuringInstructions.Text = !string.IsNullOrWhiteSpace(_period.DuringInstructions)
                ? _period.DuringInstructions
                : "No instructions provided.";

            txtAfterInstructions.Text = !string.IsNullOrWhiteSpace(_period.AfterInstructions)
                ? _period.AfterInstructions
                : "No instructions provided.";
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Returns the appropriate color for a capacity status string.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private Color GetStatusColor(string status)
        {
            switch (status)
            {
                case "AT CAPACITY": return Color.FromRgb(220, 53, 69);
                case "NEAR CAPACITY": return Color.FromRgb(232, 148, 26);
                case "ACTIVE NOW": return Color.FromRgb(40, 167, 69);
                case "UPCOMING": return Color.FromRgb(108, 117, 125);
                case "INACTIVE": return Color.FromRgb(108, 117, 125);
                default: return Color.FromRgb(70, 130, 180);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Navigates back to the list page.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/16/2026
        /// Changes: Navigate directly to list page using ProviderID from the loaded period,
        ///          instead of using GoBack() which could return to the create/edit form.
        /// </summary>
        private void btnBackToList_Click(object sender, RoutedEventArgs e)
        {
            if (_period != null)
            {
                this.NavigationService.Navigate(new WalkInPeriodListPage(_period.ProviderID));
            }
            else
            {
                NavigateBack();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Navigates back to the list page.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation
        /// </summary>
        private void NavigateBack()
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }
    }
}