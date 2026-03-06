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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/27/2026
    /// Summary: This class displays a list of shipments in DataGrid, allows filtering by
    ///          status, date range, and search terms, and provides navigation to create
    ///          or view detailed event pages based on user roles. 
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 02/27/2026
    /// Changes: ShipmentPage Initial creation.
    /// </summary>
    public partial class ShipmentPage : Page
    {
        private IShipmentManager _shipmentManager;
        private List<ShipmentVM> _allShipments;
        private ShipmentVM _selectedShipment;
        private readonly UserVM _accessToken;

        public ShipmentPage(UserVM accessToken)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _shipmentManager = new ShipmentManager();
            DataContext = this;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method handles the Loaded loads all shipments 
        ///          and manage page access based on user roles.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: Page_Loaded Initial creation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            bool isAuthorized = 
                _accessToken?.Roles != null &&
               (_accessToken.Roles.Contains("Admin") ||
                _accessToken.Roles.Contains("Manager") ||
                _accessToken.Roles.Contains("Shipping Clerk"));

            if (!isAuthorized)
            {
                MessageBox.Show("You do not have permission to view this page.");
                NavigationService?.GoBack();
                return;
            }
            LoadShipments();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method retrieves all shipments from the manager and updates the display.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: LoadShipments Initial creation.
        /// </summary>
        private void LoadShipments()
        {
            try
            {
                _allShipments = _shipmentManager.GetAllShipments();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load shipments: " + ex.Message, "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method applies all active filters (date range, status, search) to the shipment list.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: ApplyFilters Initial creation.
        /// </summary>
        private void ApplyFilters()
        {
            if (_allShipments == null) return;

            IEnumerable<ShipmentVM> filtered = _allShipments;

            // Date range filter (SendOutTime)
            if (dpFromDate.SelectedDate != null)
            {
                filtered = filtered.Where(s => s.SendOutTime >= dpFromDate.SelectedDate);
            }
            if (dpToDate.SelectedDate != null)
            {    
                filtered = filtered.Where(s => s.SendOutTime <= dpToDate.SelectedDate.Value.AddDays(1).AddSeconds(-1));
            }

            // Status filter
            if (cboStatus.SelectedItem is ComboBoxItem selectedStatus)
            {
                if (cboStatus.SelectedIndex == 1)
                {
                    filtered = filtered.Where(s => s.IsActive);
                }
                else if (cboStatus.SelectedIndex == 2)
                { 
                    filtered = filtered.Where(s => !s.IsActive);
                }
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string term = txtSearch.Text.ToLower();
                filtered = filtered.Where(s =>
                    s.ShipmentID.ToString().Contains(term) ||
                    (s.RequesterFullName?.ToLower().Contains(term) ?? false) ||
                    (s.ShipperName?.ToLower().Contains(term) ?? false) ||
                    (s.Instructions?.ToLower().Contains(term) ?? false) ||
                    (s.RequestStreetAddress?.ToLower().Contains(term) ?? false) ||
                    (s.RequestCity?.ToLower().Contains(term) ?? false) ||
                    (s.RequestState?.ToLower().Contains(term) ?? false) ||
                    (s.RequestZipCode?.ToLower().Contains(term) ?? false) ||
                    (s.SendOutTime?.ToString("MM/dd/yyyy").Contains(term) ?? false) ||
                    (s.ReceivedTime?.ToString("MM/dd/yyyy").Contains(term) ?? false)
                );
            }

            dgShipments.ItemsSource = filtered.ToList();
            UpdateCounter();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method updates total and active counts.
        /// Last Updated: 02/27/2026
        /// Changes: UpdateCounter Initial creation.
        /// </summary>
        private void UpdateCounter()
        {
            if (_allShipments != null)
            {
                txtTotalShipments.Text = _allShipments.Count.ToString();
                txtActiveShipments.Text = _allShipments.Count(s => s.IsActive).ToString();
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method handles date filter changes.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: DateFilter_Changed Initial creation.
        /// </summary>
        private void DateFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method handles status filter changes.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: cboStatus_SelectionChanged Initial creation.
        /// </summary>
        private void cboStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method handles search text changes.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: txtSearch_TextChanged Initial creation.
        /// </summary>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method clears all filters and reloads the full shipment list.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: btnClearFilters_Click Initial creation.
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            dpFromDate.SelectedDate = null;
            dpToDate.SelectedDate = null;
            cboStatus.SelectedIndex = 0; // "All Shipments"
            txtSearch.Clear();
            ApplyFilters();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method handles row selection in DataGrid – enables action buttons.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: dgShipments_SelectedCellsChanged Initial creation.
        /// </summary>
        private void dgShipments_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            _selectedShipment = dgShipments.SelectedItem as ShipmentVM;
            if (_selectedShipment != null)
            {
                btnViewShipment.IsEnabled = true;
                btnToggleActive.IsEnabled = true;
                btnToggleActive.Content = _selectedShipment.IsActive ? "Deactivate" : "Activate";
                btnToggleActive.Background = _selectedShipment.IsActive ?
                    new SolidColorBrush(Color.FromRgb(255, 100, 100)) :
                    new SolidColorBrush(Color.FromRgb(100, 255, 100));
            }
            else
            {
                btnViewShipment.IsEnabled = false;
                btnToggleActive.IsEnabled = false;
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method navigates the user to the to create a shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: btnCreateShipment_Click Initial creation.
        /// </summary>
        private void btnCreateShipment_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateShipmentPage(_accessToken));
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method navigates the user to the details/view page for the selected shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: btnViewShipment_Click Initial creation.
        /// </summary>
        private void btnViewShipment_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedShipment == null)
            {
                return;
            }

            NavigationService?.Navigate(
                new ShipmentDetailPage(_selectedShipment.ShipmentID, _accessToken));
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method toggles the active status of the selected shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/27/2026
        /// Changes: btnToggleActive_Click Initial creation.
        /// </summary>
        private void btnToggleActive_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedShipment == null) return;

            try
            {
                if (_selectedShipment.IsActive)
                {
                    // Deactivate
                    if (MessageBox.Show("Deactivate this shipment?", "Confirm",
                                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        _shipmentManager.DeactivateShipment(_selectedShipment.ShipmentID);
                        _selectedShipment.IsActive = false;
                    }
                }
                else
                {
                    // Activate
                    if (MessageBox.Show("Activate this shipment?", "Confirm",
                                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        _shipmentManager.ReactivateShipment(_selectedShipment.ShipmentID);
                        _selectedShipment.IsActive = true;
                    }
                }
                LoadShipments(); // refresh the list
                btnToggleActive.IsEnabled = false;
                btnViewShipment.IsEnabled = false;
                _selectedShipment = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to change shipment status: " + ex.Message, "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}