using LogicLayerInterfaces;
using LogicLayer;
using DataDomain;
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
using System.Printing;

namespace WpfPresentation.Pages
{
    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This page contains the logic for the managewastelogspage.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: Initial Creation
    /// </summary>
    public partial class ManageWasteLogPage : Page
    {
        private IWasteLogManager _wasteLogManager;

        public ManageWasteLogPage()
        {
            InitializeComponent();
            _wasteLogManager = new WasteLogManager();
            FillWasteLogGrid();
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method is used to fill and refresh the wastelog data grids.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void FillWasteLogGrid()
        {
            datWasteLogGrid.ItemsSource = null;
            datWasteLogGrid.Items.Clear();

            datWasteLogGrid.ItemsSource = _wasteLogManager.RetrieveAllActiveWasteLogs();

        }



        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This button allows the user to "Delete" a waste log(the method actually marks the wastelog as non-active).
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnDeleteWasteLog_Click(object sender, RoutedEventArgs e)
        {
            if (datWasteLogGrid.SelectedItems.Count > 0)
            {
                var result = MessageBox.Show("Are you sure you want to delete this WasteLog?", "WasteLog Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        WasteLog selectedWasteLog = (WasteLog)datWasteLogGrid.SelectedItem;
                        _wasteLogManager.DeleteWasteLog(selectedWasteLog);
                        FillWasteLogGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error Deleting WasteLog", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This button navigates the user to a new add waste log page and creates the form.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnCreateWasteLog_Click(object sender, RoutedEventArgs e)
        {
            AddWasteLog addWasteLogPage = new AddWasteLog();
            this.NavigationService.Navigate(addWasteLogPage);
            FillWasteLogGrid();
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method is used to refresh the wastelog data grid when the page is brought back from the addwastelog page.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void datWasteLogGrid_Loaded(object sender, RoutedEventArgs e)
        {
            FillWasteLogGrid();
        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/05/2026
        /// Summary: This button navigates the user to the edit waste log page, creating the form and making sure a waste log was selected.
        /// Last updated by: Camren Munn
        /// Last updated: 03/05/2026
        /// Changes: Initial Creation
        /// </summary>
        /// 
        private void btnUpdateWasteLog_Click(object sender, RoutedEventArgs e)
        {
            WasteLog selectedWasteLog = (WasteLog)datWasteLogGrid.SelectedItem;

            if (selectedWasteLog == null)
            {
                MessageBox.Show("Please select a waste log to edit.");
                return;
            }

            EditWasteLog editWindow = new EditWasteLog(selectedWasteLog);
            this.NavigationService.Navigate(editWindow);

            // Refresh the grid when the edit window closes
            FillWasteLogGrid();
        }
    }
}
