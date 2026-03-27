using Azure.Core;
using DataDomain;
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
    /// <summary>
    /// Creator: Nicole Shireman
    /// Created: 03/22/2026
    /// Summary: Class Designed to Handle Items.
    /// Last Updated By: Nicole Shireman
    /// Last Updated: 03/22/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public partial class EditDeactivateAcceptableDonationItem : Page
    {
        UserVM _accessToken;
        IItemManager _itemManager;
        List<string> _itemTypes;
        Item _item;

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Constructor Method
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public EditDeactivateAcceptableDonationItem(UserVM accessToken, IItemManager itemManager, Item item)
        {
            _accessToken = accessToken;
            _itemManager = itemManager;
            _item = item;
            InitializeComponent();
            PopulateItemTypeBox();
            PopulateItemData();
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Method to detect when page loads
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (_item.IsActive == false)
            {
                btnDeactivateReactivate.Background = Brushes.DarkSlateBlue;
                btnDeactivateReactivate.Content = "Activate";
            }
        }

        public void PopulateItemTypeBox()
        {
            try
            {
                _itemTypes = _itemManager.GetItemTypeIDs();
                cmbxItemType.ItemsSource = _itemTypes;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void PopulateItemData()
        {
            txtItemName.Text = _item.ItemID;
            txtItemWeight.Text = _item.Weight.ToString();
            ckboxFragile.IsChecked = _item.IsFragile;
            cmbxItemType.Text = _item.ItemTypeID;
            txtAvgValue.Text = _item.AvgValue.ToString();
            txtQtyOnHand.Text = _item.QtyOnHand.ToString();
            txtQtyReserved.Text = _item.QtyReserved.ToString();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to cancel? Your changes won't be saved.",
                "Cancel anyway?", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                this.NavigationService.Navigate(new AcceptedDonationList(_accessToken));
            }
        }

        private void btnDeactivateReactivate_Click(object sender, RoutedEventArgs e)
        {
            string messageBoxMessage = "";
            string messageBoxCaption = "";
            bool newActiveStatus;

            if (_item.IsActive == true)
            {
                messageBoxMessage = "Are you sure you want to deactivate this item?";
                messageBoxCaption = "Confirm Deactivation";
                newActiveStatus = false;
            }
            else
            {
                messageBoxMessage = "Are you sure you want to reactivate this item?";
                messageBoxCaption = "Confirm Reactivation";
                newActiveStatus = true;
            }
            MessageBoxResult result = MessageBox.Show(
                messageBoxMessage,
                messageBoxCaption,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
                
            if(result == MessageBoxResult.Yes)
            {
                try
                {
                    bool deactivataeResult = _itemManager.DeactivateReactivateItemByID(_item.ItemID, newActiveStatus);

                    if (deactivataeResult == false)
                    {
                        throw new Exception("Item Not Updated");
                    }
                    else
                    {
                        MessageBox.Show("Item Updated");
                    }

                    this.NavigationService.Navigate(new AcceptedDonationList(_accessToken));
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                    }
                    else
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                return;
            }    
        }
         
        

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // form validation
            if (txtItemName.Text.Length < 2 || txtItemName.Text.Length > 100)
            {
                MessageBox.Show("Please make your item name between 2 and 100 characters.");
                txtItemName.Focus();
                txtItemName.SelectAll();
                return;
            }

            decimal parsedItemWeight;
            if (!decimal.TryParse(txtItemWeight.Text, out parsedItemWeight) || parsedItemWeight <= 0)
            {
                MessageBox.Show("Please enter a positive item weight.");
                txtItemWeight.Focus();
                txtItemWeight.SelectAll();
                return;
            }

            // Fragile - no validation needed, checkbox

            // ItemTypeID
            if (cmbxItemType.Text.Length < 2 || cmbxItemType.Text.Length > 150)
            {
                MessageBox.Show("Please make your item name between 2 and 150 characters.");
                cmbxItemType.Focus();
                return;
            }

            // AvgValue
            decimal parsedAvgValue;
            if (!decimal.TryParse(txtAvgValue.Text, out parsedAvgValue) || parsedAvgValue < 0)
            {
                MessageBox.Show("Please enter a non negative value.");
                txtAvgValue.Focus();
                txtAvgValue.SelectAll();
                return;
            }

            // QtyOnHand
            int parsedQtyOnHand;
            if (!int.TryParse(txtQtyOnHand.Text, out parsedQtyOnHand) || parsedQtyOnHand < 0)
            {
                MessageBox.Show("Please enter a positive quantity.");
                txtQtyOnHand.Focus();
                txtQtyOnHand.SelectAll();
                return;
            }
            // QtyReserved
            int parsedQtyReserved;
            if (!int.TryParse(txtQtyReserved.Text, out parsedQtyReserved) || parsedQtyReserved < 0)
            {
                MessageBox.Show("Please enter a positive quantity reserved.");
                txtQtyReserved.Focus();
                txtQtyReserved.SelectAll();
                return;
            }

            // ItemImage ----tbd

            Item newItem = new Item()
            {
                ItemID = _item.ItemID,
                ItemLocationID = _item.ItemLocationID,
                Weight = parsedItemWeight,
                IsFragile = (bool)ckboxFragile.IsChecked,
                ItemTypeID = cmbxItemType.Text,
                AvgValue = parsedAvgValue,
                QtyOnHand = parsedQtyOnHand,
                QtyReserved = parsedQtyReserved,
                ItemImage = _item.ItemImage
            };


            // Check if it's a new itemType.
            if (!_itemTypes.Contains(newItem.ItemTypeID))
            {
                ItemType itemType = new ItemType
                {
                    ItemTypeID = newItem.ItemTypeID,
                    Description = null,
                    Requirements = null,
                    IsActive = true
                };

                try
                {
                    bool result = _itemManager.AddNewItemType(itemType);
                    if (result == false)
                    {
                        throw new Exception("Item Type Not Added");
                    }
                    else
                    {
                        MessageBox.Show("Item Type Added");
                    }
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                    }
                    else
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }

            // update item
            try
            {
                bool result = _itemManager.UpdateItemByID(_item.ItemID, _item, newItem);

                if (result == false)
                {
                    throw new Exception("Item Not Updated");
                }
                else
                {
                    MessageBox.Show("Item Updated");
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }

            // if you get here everything worked and are redirecting to a refrehsed version of the list
            this.NavigationService.Navigate(new AcceptedDonationList(_accessToken));
        }
    }
}
