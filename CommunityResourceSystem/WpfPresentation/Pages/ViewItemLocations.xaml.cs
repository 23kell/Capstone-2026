using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Code for View list of ItemLocations page.
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation.
    /// Last Updated By: Camren Munn
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added datStorageLocations_MouseDoubleClick to navigate
    ///                   to ItemLocationDetails when a row is double-clicked.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/27/2026
    /// What Was Changed: Merged Camren Munn's 04/23/2026 datStorageLocations_MouseDoubleClick
    ///                   method onto the Gold Standard code-behind base. XAML updated to
    ///                   wire MouseDoubleClick="datStorageLocations_MouseDoubleClick"
    ///                   on the DataGrid element.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/27/2026
    /// What Was Changed: Changed LoadDataGrid SelectedIndex from 0 to -1 so no row
    ///                   is auto-selected (and auto-expanded) on page load.
    ///                   Added datStorageLocations_PreviewMouseDown handler so clicking
    ///                   an already-selected row deselects it, collapsing the detail
    ///                   panel — without this rows had no way to be closed.
    ///                   Implemented btnViewLocation_Click with a "Coming Soon" popup.
    /// </summary>
    public partial class ViewItemLocations : Page
    {
        IItemLocationManager _locationManager;
        ItemLocationVM _currentLocation;
        UserVM _accessToken;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Constructor to pass in a UserVM — used to check roles.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ViewItemLocations(UserVM accessToken)
        {
            InitializeComponent();
            _locationManager = new ItemLocationManager();
            _accessToken = accessToken;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Checks if the user should see some buttons,
        ///          then loads the DataGrid.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDataGrid();

            if (_accessToken.Roles.Contains("Manager"))
            {
                btnAddStorage.Visibility = Visibility.Visible;
                btnEditStorage.Visibility = Visibility.Visible;
                btnDeleteStorage.Visibility = Visibility.Visible;
            }
            else
            {
                btnAddStorage.Visibility = Visibility.Collapsed;
                btnEditStorage.Visibility = Visibility.Collapsed;
                btnDeleteStorage.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Displays a "Coming Soon" message — feature not yet implemented.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Replaced empty stub with Coming Soon MessageBox.
        /// </summary>
        private void btnViewLocation_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "View Available Storage is coming soon.",
                "Coming Soon",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sends the user to the CreateItemLocation page.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnAddStorage_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new CreateItemLocation());
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sends the user to the CreateItemLocation page in edit mode,
        ///          passing the selected item.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnEditStorage_Click(object sender, RoutedEventArgs e)
        {
            _currentLocation = datStorageLocations.SelectedItem as ItemLocationVM;

            if (_currentLocation == null)
            {
                return;
            }

            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new CreateItemLocation(_currentLocation, _locationManager));
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Asks for confirmation to deactivate the selected record.
        ///          Prevents deactivation if the location still has items stored.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-24
        /// What Was Changed: Changed it so a user can only deactivate locations
        ///                   with no items in them.
        /// </summary>
        private void btnDeleteStorage_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult conformationWindow = MessageBox.Show
            (
                "Are you sure you want to deactivate this item storage location.",
                "Confirm Deactivation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (conformationWindow != MessageBoxResult.Yes)
            {
                return;
            }

            _currentLocation = datStorageLocations.SelectedItem as ItemLocationVM;

            try
            {
                if (!String.IsNullOrWhiteSpace(_currentLocation.ItemID))
                {
                    MessageBox.Show("Can not deactivate a storage location with items still inside.");
                    return;
                }

                int id = _currentLocation.ItemLocationID;
                if (_locationManager.DeactivateItemLocation(id))
                {
                    MessageBox.Show("This storage location was successfully deactivated.");
                    LoadDataGrid();
                }
                else
                {
                    MessageBox.Show("This storage location couldn't be deactived.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Sets the ItemsSource for the DataGrid. SelectedIndex is -1 so
        ///          no row is pre-selected or pre-expanded on load.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Changed SelectedIndex from 0 to -1 so the detail panel
        ///                   is not automatically expanded when the page opens.
        /// </summary>
        private void LoadDataGrid()
        {
            try
            {
                datStorageLocations.ItemsSource = _locationManager.GetItemLocationVMs();
                datStorageLocations.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/27/2026
        /// Summary: Handles PreviewMouseLeftButtonDown on the DataGrid. If the user
        ///          clicks a row that is already selected, deselects it so the
        ///          RowDetailsTemplate collapses. Without this, rows expanded by a
        ///          single click have no way to be closed.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void datStorageLocations_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Find the DataGridRow under the mouse
            var row = ItemsControl.ContainerFromElement(
                datStorageLocations,
                e.OriginalSource as DependencyObject) as DataGridRow;

            if (row == null)
            {
                return;
            }

            // If the clicked row is already selected, deselect it to collapse the panel
            if (row.IsSelected)
            {
                datStorageLocations.SelectedIndex = -1;
                e.Handled = true;
            }
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 04/23/2026
        /// Summary: Navigates to ItemLocationDetails for the storage location
        ///          that is double-clicked in the DataGrid.
        /// Last Updated By: Camren Munn
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void datStorageLocations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            _currentLocation = datStorageLocations.SelectedItem as ItemLocationVM;

            if (_currentLocation == null)
            {
                return;
            }

            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.Navigate(new ItemLocationDetails(_currentLocation.ItemLocationID, _locationManager));
        }
    }
}