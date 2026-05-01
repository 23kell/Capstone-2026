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

namespace WpfPresentation.Pages
{
    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This page contains the logic for the add waste log feature.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: Initial Creation
    /// </summary>
    public partial class AddWasteLog : Page
    {
        private IWasteLogManager _wasteLogManager;
        public AddWasteLog()
        {
            InitializeComponent();
            _wasteLogManager = new WasteLogManager();
            LoadItems();

        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method loads in all available items that can be wasted out
        ///          for the item drop down menu and stores them in _availableItems
        ///          for use in quantity validation.
        /// Last updated by: Camren Munn
        /// Last updated: 04/30/2026
        /// Changes: Items are now stored in _availableItems field in addition to being
        ///          bound to the combo box
        /// </summary>
        private void LoadItems()
        {
            _availableItems = _wasteLogManager.RetrieveAllItems();
            cmbWasteItem.ItemsSource = _availableItems;
            cmbWasteItem.DisplayMemberPath = "ItemID";
            cmbWasteItem.SelectedValuePath = "ItemID";
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 04/30/2026
        /// Summary: Stores the list of available items loaded from the database,
        ///          used to validate waste quantity against QtyOnHand before submitting.
        /// Last updated by: Camren Munn
        /// Last updated: 04/30/2026
        /// Changes: Initial Creation
        /// </summary>
        private List<Item> _availableItems;

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This button allows the user to cancel an add waste log, clearing the form and taking the user back to managewastelogspage.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            NavigationService.GoBack();
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 04/30/2026
        /// Summary: This method fires when the user selects an item from the dropdown.
        ///          It updates the available quantity label so the user knows how many
        ///          of that item are currently on hand before entering a waste count.
        /// Last updated by: Camren Munn
        /// Last updated: 04/30/2026
        /// Changes: Initial Creation
        /// </summary>
        private void cmbWasteItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbWasteItem.SelectedItem is Item selectedItem)
            {
                lblAvailableQty.Text = $"Available: {selectedItem.QtyOnHand}";
            }
            else
            {
                lblAvailableQty.Text = "";
            }
        }


        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This button is used to submit a waste log. Validates that the entered
        ///          item count does not exceed the quantity on hand for the selected item
        ///          before calling the manager to create the waste log.
        /// Last updated by: Camren Munn
        /// Last updated: 04/30/2026
        /// Changes: Added quantity on hand validation against _availableItems before submission
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbWasteItem.SelectedValue == null)
                {
                    MessageBox.Show("Please select an item.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbWasteItem.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtItemCount.Text))
                {
                    MessageBox.Show("Please enter an item count.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtItemCount.Focus();
                    return;
                }

                if (!int.TryParse(txtItemCount.Text, out int itemCount) || itemCount <= 0)
                {
                    MessageBox.Show("Please enter a valid positive number for item count.",
                        "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtItemCount.Focus();
                    return;
                }

                string itemID = cmbWasteItem.SelectedValue.ToString();

                // Validate waste count against available quantity on hand
                Item chosenItem = _availableItems?.FirstOrDefault(i => i.ItemID == itemID);
                if (chosenItem != null && itemCount > chosenItem.QtyOnHand)
                {
                    MessageBox.Show(
                        $"Cannot waste {itemCount} items — only {chosenItem.QtyOnHand} are available.",
                        "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtItemCount.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtWasteReason.Text))
                {
                    MessageBox.Show("Please enter a waste reason.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtWasteReason.Focus();
                    return;
                }

                string wasteReason = txtWasteReason.Text.Trim();

                int rowsAffected = _wasteLogManager.CreateWasteLog(itemID, itemCount, wasteReason);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Waste log created successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    ClearForm();
                    NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show("Failed to create waste log. Please try again.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method clears the form for when the user leaves the page so that the same form cannot be submitted multiple times.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void ClearForm()
        {
            cmbWasteItem.SelectedIndex = -1;
            txtItemCount.Clear();
            txtWasteReason.Clear();
            cmbWasteItem.Focus();
        }
    }
}
