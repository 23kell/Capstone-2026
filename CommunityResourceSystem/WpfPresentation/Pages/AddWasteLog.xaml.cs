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
        /// Summary: This method loads in all available items that can be wassted out for the item drop down menu.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void LoadItems()
        {
            List<Item> items = _wasteLogManager.RetrieveAllItems();
            cmbWasteItem.ItemsSource = items;
            cmbWasteItem.DisplayMemberPath = "ItemID";
            cmbWasteItem.SelectedValuePath = "ItemID";
        }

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
        /// Created: 02/13/2026
        /// Summary: This button is used to submit a waste log.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate that an item is selected
                if (cmbWasteItem.SelectedValue == null)
                {
                    MessageBox.Show("Please select an item.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbWasteItem.Focus();
                    return;
                }

                // Validate Item Count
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

                // Validate Waste Reason
                if (string.IsNullOrWhiteSpace(txtWasteReason.Text))
                {
                    MessageBox.Show("Please enter a waste reason.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtWasteReason.Focus();
                    return;
                }

                // Get values from form
                string itemID = cmbWasteItem.SelectedValue.ToString();
                string wasteReason = txtWasteReason.Text.Trim();

                // Call your manager to add the waste log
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
