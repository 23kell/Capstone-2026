using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Summary: Code-behind for WalkInPeriodListPage. Combines CRS-SP-14 (View All)
    ///          and CRS-SP-15 (Filter) into a unified list view with card-based layout,
    ///          integrated filters, capacity status badges, and pagination.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What was Changed: Initial Creation.
    /// </summary>
    public partial class WalkInPeriodListPage : Page
    {
        private IWalkInPeriodManager _walkInPeriodManager;
        private string _providerID;
        private List<WalkInPeriod> _allPeriods;
        private List<WalkInPeriod> _filteredPeriods;
        private int _currentPage = 1;
        private const int PAGE_SIZE = 8;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Constructor. Accepts providerID to load walk-in periods for that provider.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="providerID">The service provider whose walk-in periods to display</param>
        public WalkInPeriodListPage(string providerID)
        {
            InitializeComponent();
            _walkInPeriodManager = new WalkInPeriodManager();
            _providerID = providerID;
            _allPeriods = new List<WalkInPeriod>();
            _filteredPeriods = new List<WalkInPeriod>();

            LoadPeriods();
        }

        // ==================== DATA LOADING ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Loads all walk-in periods for the provider from the logic layer,
        ///          populates the service type filter dropdown, and applies current filters.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void LoadPeriods()
        {
            try
            {
                _allPeriods = _walkInPeriodManager.GetAllWalkInPeriodsByProvider(_providerID);
                PopulateServiceTypeFilter();
                ApplyFilters();
            }
            catch (ArgumentException aex)
            {
                MessageBox.Show(
                    $"Error:\n\n{aex.Message}",
                    "Invalid Provider",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading walk-in periods:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Populates the service type filter dropdown with distinct service types
        ///          from the loaded periods.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PopulateServiceTypeFilter()
        {
            cmbServiceTypeFilter.Items.Clear();
            cmbServiceTypeFilter.Items.Add(new ComboBoxItem { Content = "All Service Types", IsSelected = true });

            var serviceTypes = _allPeriods
                .Select(p => p.WalkInServiceType)
                .Distinct()
                .OrderBy(t => t);

            foreach (var type in serviceTypes)
            {
                cmbServiceTypeFilter.Items.Add(new ComboBoxItem { Content = type });
            }

            cmbServiceTypeFilter.SelectedIndex = 0;
        }

        // ==================== FILTERING (CRS-SP-15) ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Applies all current filter selections to the full period list,
        ///          updates the filtered list, resets pagination, and refreshes the display.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ApplyFilters()
        {
            var filtered = _allPeriods.AsEnumerable();

            // Service Type filter
            string serviceTypeFilter = GetSelectedComboBoxText(cmbServiceTypeFilter);
            if (!string.IsNullOrEmpty(serviceTypeFilter) && serviceTypeFilter != "All Service Types")
            {
                filtered = filtered.Where(p =>
                    p.WalkInServiceType.Equals(serviceTypeFilter, StringComparison.OrdinalIgnoreCase));
            }

            // Status filter
            string statusFilter = GetSelectedComboBoxText(cmbStatusFilter);
            if (statusFilter == "Active Only")
            {
                filtered = filtered.Where(p => p.Active);
            }
            else if (statusFilter == "Inactive Only")
            {
                filtered = filtered.Where(p => !p.Active);
            }

            // Urgency Level filter
            string urgencyFilter = GetSelectedComboBoxText(cmbUrgencyFilter);
            if (!string.IsNullOrEmpty(urgencyFilter) && urgencyFilter != "All Urgency Levels")
            {
                filtered = filtered.Where(p =>
                    p.UrgencyLevel.Equals(urgencyFilter, StringComparison.OrdinalIgnoreCase));
            }

            // Date filter
            if (dpDateFilter.SelectedDate.HasValue)
            {
                filtered = filtered.Where(p => p.ServiceDate.Date == dpDateFilter.SelectedDate.Value.Date);
            }

            _filteredPeriods = filtered.ToList();
            _currentPage = 1;
            UpdateSummaryStats();
            RenderPeriodCards();
            UpdatePagination();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Event handler for filter control changes. Triggers filter reapplication.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_allPeriods != null)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Clears all filters and resets the display to show all periods.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            cmbServiceTypeFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            cmbUrgencyFilter.SelectedIndex = 0;
            dpDateFilter.SelectedDate = null;
            ApplyFilters();
        }

        // ==================== SUMMARY STATS ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Updates the summary statistics bar with active now count,
        ///          today's totals, clients served, and current capacity percentage.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void UpdateSummaryStats()
        {
            var activePeriods = _allPeriods.Where(p => p.Active).ToList();
            var todayPeriods = activePeriods.Where(p => p.ServiceDate.Date == DateTime.Today).ToList();

            int activeNow = todayPeriods.Count(p =>
                DateTime.Now.TimeOfDay >= p.StartTime && DateTime.Now.TimeOfDay <= p.EndTime);
            int totalCapacity = todayPeriods.Sum(p => p.MaxCapacity);
            int totalClients = todayPeriods.Sum(p => p.CurrentClients);
            double capacityPct = totalCapacity > 0 ? (double)totalClients / totalCapacity * 100 : 0;

            txtActiveNow.Text = $"Active Now: {activeNow} periods";
            txtTodaysTotal.Text = $"Today's Total: {todayPeriods.Count} periods";
            txtClientsServed.Text = $"Clients Served Today: {totalClients} / {totalCapacity}";
            txtCurrentCapacity.Text = $"Current Capacity: {capacityPct:F0}%";
        }

        // ==================== CARD RENDERING ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Renders walk-in period cards for the current page. Each card shows
        ///          service name, type, date/time, location, urgency, capacity status
        ///          with a colored progress bar, and action buttons (View Details, Edit, Close Early).
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void RenderPeriodCards()
        {
            pnlPeriodCards.Children.Clear();

            if (_filteredPeriods.Count == 0)
            {
                txtNoResults.Visibility = Visibility.Visible;
                return;
            }

            txtNoResults.Visibility = Visibility.Collapsed;

            // Get current page items
            var pageItems = _filteredPeriods
                .Skip((_currentPage - 1) * PAGE_SIZE)
                .Take(PAGE_SIZE);

            foreach (var period in pageItems)
            {
                pnlPeriodCards.Children.Add(CreatePeriodCard(period));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Creates a single period card Border element with all content
        ///          matching the UI mockup design (card layout with status badge,
        ///          capacity bar, and action buttons).
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private Border CreatePeriodCard(WalkInPeriod period)
        {
            // Determine status colors
            string status = period.CapacityStatus;
            Color statusColor;
            Color borderColor;
            switch (status)
            {
                case "AT CAPACITY":
                    statusColor = Color.FromRgb(220, 53, 69);    // Red
                    borderColor = Color.FromRgb(220, 53, 69);
                    break;
                case "NEAR CAPACITY":
                    statusColor = Color.FromRgb(232, 148, 26);   // Orange
                    borderColor = Color.FromRgb(232, 148, 26);
                    break;
                case "ACTIVE NOW":
                    statusColor = Color.FromRgb(40, 167, 69);    // Green
                    borderColor = Color.FromRgb(40, 167, 69);
                    break;
                case "UPCOMING":
                    statusColor = Color.FromRgb(108, 117, 125);  // Gray
                    borderColor = Color.FromRgb(70, 130, 180);
                    break;
                default:
                    statusColor = Color.FromRgb(70, 130, 180);   // Steel Blue
                    borderColor = Color.FromRgb(70, 130, 180);
                    break;
            }

            if (!period.Active)
            {
                statusColor = Color.FromRgb(108, 117, 125);
                borderColor = Color.FromRgb(180, 180, 180);
                status = "INACTIVE";
            }

            // Urgency badge color
            Color urgencyColor;
            switch (period.UrgencyLevel)
            {
                case "Emergency":
                    urgencyColor = Color.FromRgb(220, 53, 69);   // Red
                    break;
                case "Urgent":
                    urgencyColor = Color.FromRgb(232, 148, 26);  // Orange
                    break;
                default:
                    urgencyColor = Color.FromRgb(108, 117, 125); // Gray
                    break;
            }

            // Main card border - fixed width for two-column WrapPanel layout
            var card = new Border
            {
                BorderBrush = new SolidColorBrush(borderColor),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(5),
                Margin = new Thickness(0, 0, 10, 10),
                Padding = new Thickness(12),
                Background = Brushes.White,
                Width = 395,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            // Hover effect
            card.MouseEnter += (s, e) =>
            {
                card.Background = new SolidColorBrush(Color.FromRgb(240, 248, 255));
                card.BorderBrush = new SolidColorBrush(Color.FromRgb(74, 144, 164));
            };
            card.MouseLeave += (s, e) =>
            {
                card.Background = Brushes.White;
                card.BorderBrush = new SolidColorBrush(borderColor);
            };

            var contentPanel = new StackPanel();

            // Row 0: Service Name + Badges
            var headerGrid = new Grid { Margin = new Thickness(0, 0, 0, 4) };
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            headerGrid.Children.Add(new TextBlock
            {
                Text = period.ServiceName,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            });

            var badgePanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(5, 0, 0, 0) };

            // Status badge
            var statusBadge = new Border
            {
                Background = new SolidColorBrush(statusColor),
                CornerRadius = new CornerRadius(3),
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(0, 0, 4, 0)
            };
            statusBadge.Child = new TextBlock
            {
                Text = status,
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 9
            };
            badgePanel.Children.Add(statusBadge);

            // Urgency badge
            var urgencyBadge = new Border
            {
                Background = new SolidColorBrush(urgencyColor),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(6, 2, 6, 2)
            };
            urgencyBadge.Child = new TextBlock
            {
                Text = period.UrgencyLevel,
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 9
            };
            badgePanel.Children.Add(urgencyBadge);

            Grid.SetColumn(badgePanel, 1);
            headerGrid.Children.Add(badgePanel);
            contentPanel.Children.Add(headerGrid);

            // Row 1: Service Type subtitle
            contentPanel.Children.Add(new TextBlock
            {
                Text = period.WalkInServiceType,
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(232, 148, 26)),
                Margin = new Thickness(0, 0, 0, 6)
            });

            // Row 2: Date and Time
            string dateText = period.ServiceDate.Date == DateTime.Today
                ? "Today"
                : period.ServiceDate.Date == DateTime.Today.AddDays(1)
                    ? "Tomorrow"
                    : period.ServiceDate.ToString("ddd, MMM d");
            contentPanel.Children.Add(new TextBlock
            {
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(102, 102, 102)),
                Margin = new Thickness(0, 0, 0, 2),
                Text = $"📅 {dateText}  •  🕐 {period.FormattedTimeRange}"
            });

            // Row 3: Location
            contentPanel.Children.Add(new TextBlock
            {
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(102, 102, 102)),
                Margin = new Thickness(0, 0, 0, 6),
                Text = $"📍 {period.AppointmentLocation}, {period.City}",
                TextTrimming = TextTrimming.CharacterEllipsis
            });

            // Row 4: Capacity progress bar
            double pct = period.CapacityPercentage;
            var capacityRow = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            capacityRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            capacityRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var progressBorder = new Border
            {
                Height = 18,
                CornerRadius = new CornerRadius(3),
                Background = new SolidColorBrush(Color.FromRgb(233, 236, 239)),
                Margin = new Thickness(0, 0, 8, 0)
            };
            var progressGrid = new Grid();
            var progressFill = new Border
            {
                Height = 18,
                CornerRadius = new CornerRadius(3),
                Background = new SolidColorBrush(statusColor),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = Math.Max(0, Math.Min(260, 260 * pct / 100))
            };
            var progressText = new TextBlock
            {
                Text = pct >= 100 ? "FULL" : $"{pct:F0}%",
                Foreground = pct > 15 ? Brushes.White : new SolidColorBrush(Color.FromRgb(102, 102, 102)),
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            progressGrid.Children.Add(progressFill);
            progressGrid.Children.Add(progressText);
            progressBorder.Child = progressGrid;
            Grid.SetColumn(progressBorder, 0);
            capacityRow.Children.Add(progressBorder);

            var capacityLabel = new TextBlock
            {
                Text = $"{period.CurrentClients}/{period.MaxCapacity}",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(statusColor),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(capacityLabel, 1);
            capacityRow.Children.Add(capacityLabel);
            contentPanel.Children.Add(capacityRow);

            // Row 5: Action buttons
            var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 0) };

            var btnViewDetails = new Button
            {
                Content = "View Details",
                Width = 85,
                Height = 25,
                Margin = new Thickness(0, 0, 5, 0),
                Background = new SolidColorBrush(Color.FromRgb(70, 130, 180)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 10,
                BorderThickness = new Thickness(0),
                Tag = period.PeriodID
            };
            btnViewDetails.Click += btnViewDetails_Click;
            btnPanel.Children.Add(btnViewDetails);

            var btnEditPeriod = new Button
            {
                Content = "Edit Period",
                Width = 85,
                Height = 25,
                Margin = new Thickness(0, 0, 5, 0),
                Background = new SolidColorBrush(Color.FromRgb(52, 58, 64)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 10,
                BorderThickness = new Thickness(0),
                Tag = period.PeriodID
            };
            btnEditPeriod.Click += btnEditPeriod_Click;
            btnPanel.Children.Add(btnEditPeriod);

            if (period.Active)
            {
                var btnCloseEarly = new Button
                {
                    Content = "Close Early",
                    Width = 85,
                    Height = 25,
                    Background = new SolidColorBrush(Color.FromRgb(108, 117, 125)),
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold,
                    FontSize = 10,
                    BorderThickness = new Thickness(0),
                    Tag = period.PeriodID
                };
                btnCloseEarly.Click += btnCloseEarly_Click;
                btnPanel.Children.Add(btnCloseEarly);
            }

            contentPanel.Children.Add(btnPanel);
            card.Child = contentPanel;
            return card;
        }

        // ==================== PAGINATION ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Updates pagination controls and result count display.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void UpdatePagination()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)_filteredPeriods.Count / PAGE_SIZE));
            txtPageInfo.Text = $"Page {_currentPage} of {totalPages}";
            txtResultCount.Text = $"{_filteredPeriods.Count} period(s) found";
            btnPrevious.IsEnabled = _currentPage > 1;
            btnNext.IsEnabled = _currentPage < totalPages;
        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                RenderPeriodCards();
                UpdatePagination();
            }
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)_filteredPeriods.Count / PAGE_SIZE);
            if (_currentPage < totalPages)
            {
                _currentPage++;
                RenderPeriodCards();
                UpdatePagination();
            }
        }

        // ==================== NAVIGATION HANDLERS ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Navigates to the Create New Walk-in Period page.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnCreateNew_Click(object sender, RoutedEventArgs e)
        {
            var createPage = new ManageWalkInPeriodPage(_providerID);
            this.NavigationService.Navigate(createPage);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Navigates to the detail view for the selected period.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is string periodID)
            {
                var detailPage = new WalkInPeriodDetailPage(periodID);
                this.NavigationService.Navigate(detailPage);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Navigates to the edit page for the selected period.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnEditPeriod_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is string periodID)
            {
                var editPage = new ManageWalkInPeriodPage(_providerID, periodID);
                this.NavigationService.Navigate(editPage);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Handles Close Early button - quick deactivation with confirmation.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnCloseEarly_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is string periodID)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to close this walk-in period early?\n\n" +
                    "This will deactivate the period immediately.",
                    "Confirm Close Early",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _walkInPeriodManager.DeactivateWalkInPeriod(
                            periodID, "Closed early by provider", "Period closed early from list view", "Immediate");

                        MessageBox.Show(
                            "Walk-in period closed successfully.",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        LoadPeriods(); // Refresh
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Error closing period:\n\n{ex.Message}",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
            }
        }

        // ==================== HELPER METHODS ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Gets the text content of the selected ComboBox item.
        /// Last updated by: Edward McKeown
        /// Last updated: 02/14/2026
        /// Changes: Initial Creation.
        /// </summary>
        private string GetSelectedComboBoxText(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                return selectedItem.Content?.ToString();
            }
            return null;
        }
    }
}