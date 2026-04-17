using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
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

namespace WpfPresentation.Pages
{
    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/13/2026
    /// Summary: This page is used to manage shipping addresses for the user.
    /// Last updated by: Camren Munn
    /// Last updated: 03/13/2026
    /// Changes: Initial Creation
    /// </summary>
    /// 
    public partial class ManageShipTo : Page
    {
        public UserVM _accessToken;
        public IShipToManager _shipToManager;
        public ManageShipTo(UserVM accessToken)
        {
            _accessToken = accessToken;
            _shipToManager = new ShipToManager();

            InitializeComponent();
            FillShipToDataGrid();
        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This loaded event method ensures that when the page loads the fillshiptodatagrid method is ran again in case it failed elsewhere.
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>
        /// 

        private void datShipToGrid_Loaded(object sender, RoutedEventArgs e)
        {
            FillShipToDataGrid();
        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This button navigates the user to the add ship to log page where they can create and submit new shipping addresses
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>
        /// 

        private void btnCreateShipTo_Click(object sender, RoutedEventArgs e)
        {
            AddShipToLog addShipToLog = new AddShipToLog(_accessToken);
            this.NavigationService.Navigate(addShipToLog);
            FillShipToDataGrid();
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This button directs the user to an edit page for the selected ship to log
        /// Last updated by: Camren Munn
        /// Last updated: 03/25/2026
        /// Changes: Added Logic for this button
        /// </summary>
        /// 

        private void btnUpdateShipTo_Click(object sender, RoutedEventArgs e)
        {
            if (datShipToGrid.SelectedItems.Count > 0)
            {
                ShipTo selectedShipToLog = (ShipTo)datShipToGrid.SelectedItem;
                EditShipTo editShipToLog = new EditShipTo(selectedShipToLog);
                this.NavigationService.Navigate(editShipToLog);
                FillShipToDataGrid();
            }
          
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This button is used to delete a ship to log from the datagrid after the log has been selected 
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>
        /// 
        private void btnDeleteShipTo_Click(object sender, RoutedEventArgs e)
        {
            if (datShipToGrid.SelectedItems.Count > 0)
            {
                var result = MessageBox.Show("Are you sure you want to delete this Shipping Address?", "Ship To Log Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        ShipTo selectedShipToLog = (ShipTo)datShipToGrid.SelectedItem;
                        _shipToManager.DeactivateShipToLog(selectedShipToLog);
                        FillShipToDataGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error Deleting Ship To Log", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This method is used to load and reload the ship to data grid
        /// Last updated by: Camren Munn
        /// Last updated: 03/13/2026
        /// Changes: Initial Creation
        /// </summary>
        /// 
        private void FillShipToDataGrid()
        {
            datShipToGrid.ItemsSource = null;
            datShipToGrid.Items.Clear();

            var logs = _shipToManager.GetAllActiveShipToLogs(_accessToken.UserID);
            datShipToGrid.ItemsSource = logs;
        }
    }
}
