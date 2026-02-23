using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using WpfPresentation.Pages;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/08/2026
    /// Summary: This class displays a list of events in card view, allows filtering by
    ///          status, date range, and search terms, and provides navigation to create
    ///          or view detailed event pages based on user roles.
    /// Last Updated By:
    /// Last Updated:
    /// Changes: EventsPage Initial creation.
    /// </summary>
    public partial class EventsPage : Page
    {
        private readonly IEventManager _eventManager;
        private List<EventVM> _allEvents = new();
        private EventVM _selectedEvent;
        private readonly UserVM _accessToken;
        private Border _selectedBorder;

        public DateTime CurrentDateTime => DateTime.Now;

        public EventsPage(UserVM accessToken)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _eventManager = new LogicLayer.EventManager();
            Loaded += EventsPage_Loaded;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method handles the Loaded event of the page, configures UI elements
        ///          based on user roles, and loads events.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: EventsPage_Loaded Initial creation.
        /// </summary>
        private void EventsPage_Loaded(object sender, RoutedEventArgs e)
        {
            bool isAdminOrManager =
                _accessToken?.Roles != null &&
                (_accessToken.Roles.Contains("Admin") ||
                 _accessToken.Roles.Contains("Manager"));

            if (!isAdminOrManager)
            {
                // Non-admin/manager users
                btnCreateEvent.Visibility = Visibility.Collapsed;
                btnViewEvent.Visibility = Visibility.Collapsed; 
                cboStatus.Visibility = Visibility.Collapsed;
                txtstatus.Visibility = Visibility.Collapsed;
                cboStatus.SelectedIndex = 1; // Active Only

            }
            else
            {
                cboStatus.SelectedIndex = 0; // All Events
                cboStatus.IsEnabled = true;
            }

            LoadEvents();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method retrieves all events from the event manager and applies filters
        ///          to display them in the UI.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: LoadEvents Initial creation.
        /// </summary>
        private void LoadEvents()
        {
            try
            {
                _allEvents = _eventManager.GetAllEvents() ?? new List<EventVM>();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading event list: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                if (this.NavigationService.CanGoBack) 
                {
                    this.NavigationService.GoBack();
                }
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method applies status, date range, and search term filters to the list
        ///          of events and updates the card view and counters accordingly.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: ApplyFilters Initial creation.
        /// </summary>
        private void ApplyFilters()
        {
            if (!IsLoaded) return;

            IEnumerable<EventVM> filtered = _allEvents;

            bool isAdminOrManager =
                _accessToken?.Roles != null &&
                (_accessToken.Roles.Contains("Admin") ||
                 _accessToken.Roles.Contains("Manager"));

            // Date range filter 
            if (!isAdminOrManager)
            {
                filtered = filtered.Where(e => e.IsActive);
            }
            else
            {
                // Admin / Manager can filter by status
                if (cboStatus.SelectedIndex == 1) // Active
                {
                    filtered = filtered.Where(e => e.IsActive);
                }
                else if (cboStatus.SelectedIndex == 2) // Inactive
                {
                    filtered = filtered.Where(e => !e.IsActive);
                }
            }

            // Date range filter (works for everyone)
            if (dpFromDate.SelectedDate.HasValue)
            {
                filtered = filtered.Where(e =>
                    e.EventDateTime >= dpFromDate.SelectedDate.Value.Date);
            }

            if (dpToDate.SelectedDate.HasValue)
            {
                filtered = filtered.Where(e =>
                    e.EventDateTime <= dpToDate.SelectedDate.Value
                        .Date.AddDays(1).AddSeconds(-1));
            }

            // Status filtering
            if (!isAdminOrManager)
            {
                filtered = filtered.Where(e => e.IsActive);
            }
            else
            {
                if (cboStatus.SelectedIndex == 1)
                {
                    filtered = filtered.Where(e => e.IsActive);
                }
                else if (cboStatus.SelectedIndex == 2)
                {
                    filtered = filtered.Where(e => !e.IsActive);
                }
            }

            // Search filtering
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string term = txtSearch.Text.ToLower();
                filtered = filtered.Where(e =>
                    (e.EventName?.ToLower().Contains(term) ?? false) ||
                    (e.Location?.ToLower().Contains(term) ?? false) ||
                    (e.GroupName?.ToLower().Contains(term) ?? false) ||
                    (e.EventDateTime.ToString("MM/dd/yyyy").ToLower().Contains(term)) ||
                    (e.Description?.ToLower().Contains(term) ?? false));
            }

            var list = filtered.ToList();

            // Card Veiw Binding
            icEvents.ItemsSource = list;

            // Counters
            if (isAdminOrManager)
            {
                lblTotalEvents.Visibility = Visibility.Visible;
                txtTotalEvents.Visibility = Visibility.Visible;
                txtTotalEvents.Text = list.Count.ToString();
            }
            else
            {
                lblTotalEvents.Visibility = Visibility.Collapsed;
                txtTotalEvents.Visibility = Visibility.Collapsed;
            }

            txtActiveEvents.Text = list.Count(e => e.IsActive).ToString();

            btnViewEvent.IsEnabled = isAdminOrManager && _selectedEvent != null;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method handles changes to the date filters and reapplies the event filters.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: DateFilter_Changed Initial creation.
        /// </summary>
        private void DateFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            ApplyFilters();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method handles changes to the status ComboBox selection and reapplies filters.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: cboStatus_SelectionChanged Initial creation.
        /// </summary>
        private void cboStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            ApplyFilters();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method handles changes in the search textbox and reapplies filters
        ///          to display matching events.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: txtSearch_TextChanged Initial creation.
        /// </summary>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsLoaded) return;
            ApplyFilters();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method clears all filters including status, date range, and search term,
        ///          then reloads all events.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnClearFilters_Click Initial creation.
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            cboStatus.SelectedIndex = 0;
            txtSearch.Clear();
            dpFromDate.SelectedDate = null;
            dpToDate.SelectedDate = null;
            ApplyFilters();
        }

        // CARD CLICK SELECTION
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method handles the click event on an event card, highlights the selected card,
        ///          and sets the currently selected event for further actions.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: EventCard_Click Initial creation.
        /// </summary>
        private void EventCard_Click(object sender, MouseButtonEventArgs e)
        {
            // Remove highlight from previous
            if (_selectedBorder != null)
            {
                _selectedBorder.Background = Brushes.White;
                _selectedBorder.BorderBrush = Brushes.LightGray;
                _selectedBorder.BorderThickness = new Thickness(1);
            }

            // Highlight current
            _selectedBorder = sender as Border;
            if (_selectedBorder == null) return;

            _selectedBorder.Background = new SolidColorBrush(Color.FromRgb(230, 242, 247));
            _selectedBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(74, 144, 164));
            _selectedBorder.BorderThickness = new Thickness(2);

            // Set selected event
            _selectedEvent = _selectedBorder.DataContext as EventVM;

            bool isAdminOrManager =
                _accessToken?.Roles != null &&
                (_accessToken.Roles.Contains("Admin") ||
                 _accessToken.Roles.Contains("Manager"));

            btnViewEvent.IsEnabled = isAdminOrManager && _selectedEvent != null;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method navigates the user to the CreateEventPage to create a new event.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnCreateEvent_Click Initial creation.
        /// </summary>
        private void btnCreateEvent_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CreateEventPage(_accessToken));
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/08/2026
        /// Summary: This method navigates the user to the EventDetailPage to view detailed
        ///          information about the selected event.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnViewEvent_Click Initial creation.
        /// </summary>
        private void btnViewEvent_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEvent == null)
            {
                return;
            }

            NavigationService?.Navigate(
                new EventDetailPage(_selectedEvent.EventID, _accessToken));
        }
    }
}