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
    /// Created: 03/05/2026
    /// Summary: This page contains the logic for the edit waste log feature.
    /// Last updated by: Camren Munn
    /// Last updated: 03/05/2026
    /// Changes: Initial Creation
    /// </summary>
    public partial class EditWasteLog : Page
    {
        private WasteLog _selectedWasteLog;
        private IWasteLogManager _wasteLogManager = new WasteLogManager();


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/05/2026
        /// Summary: This constructor takes in the selected waste log from the manage waste logs page and pre-populates the two text boxes.
        /// Last updated by: Camren Munn
        /// Last updated: 03/05/2026
        /// Changes: Initial Creation
        /// </summary>
        public EditWasteLog(WasteLog selectedWasteLog)
        {
            InitializeComponent();

            _selectedWasteLog = selectedWasteLog;

            // Pre-populate fields with existing values
            txtItemCount.Text = _selectedWasteLog.ItemCount.ToString();
            txtWasteReason.Text = _selectedWasteLog.WasteReason;

            try
            {
                List<Item> items = _wasteLogManager.RetrieveAllItems();
                Item currentItem = null;
                foreach (var item in items)
                {
                    if (item.ItemID == _selectedWasteLog.ItemID)
                    {
                        currentItem = item;
                        break;
                    }
                }

                lblAvailableQty.Text = currentItem != null
                ? $"Available: {currentItem.QtyOnHand}"
                : "Available: 0";
            }
            catch
            {
                lblAvailableQty.Text = "";
            }
        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/05/2026
        /// Summary: This method contains all of the error checking and save logic for
        ///          the save button on the edit waste log page.
        /// Last updated by: Camren Munn
        /// Last updated: 5/1/2026
        /// Changes: Added ItemID and WasteLogID to newWasteLog construction so the
        ///          object is fully populated when passed to the manager
        /// </summary>
        private void btnSaveWasteLogEdit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemCount.Text))
            {
                MessageBox.Show("Item count cannot be empty.");
                return;
            }

            if (!int.TryParse(txtItemCount.Text, out int itemCount))
            {
                MessageBox.Show("Item count must be a valid whole number.");
                return;
            }

            if (itemCount <= 0)
            {
                MessageBox.Show("Item count must be greater than zero.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtWasteReason.Text))
            {
                MessageBox.Show("Waste reason cannot be empty.");
                return;
            }

            if (txtWasteReason.Text.Length > 250)
            {
                MessageBox.Show("Waste reason cannot exceed 250 characters.");
                return;
            }

            WasteLog newWasteLog = new WasteLog()
            {
                WasteLogID = _selectedWasteLog.WasteLogID,
                ItemID = _selectedWasteLog.ItemID,
                ItemCount = itemCount,
                WasteReason = txtWasteReason.Text
            };

            try
            {
                int rowsAffected = _wasteLogManager.EditWasteLog(_selectedWasteLog, newWasteLog);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Waste log updated successfully.");
                    NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show("Update failed. No matching record found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating waste log: " + ex.Message
                    + "\n\nInner Exception: " + ex.InnerException?.Message);
            }
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/05/2026
        /// Summary: This method contains the logic to direct the user back to the manage waste logs page after they click the cancel button.
        /// Last updated by: Camren Munn
        /// Last updated: 03/05/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnCancelWasteLogEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
