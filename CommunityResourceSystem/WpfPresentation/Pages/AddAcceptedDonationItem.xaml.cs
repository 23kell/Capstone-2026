using Azure.Core;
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
    /// <summary>
    /// Creator: Nicole Shireman
    /// Created: 03/06/2026
    /// Summary: Interaction logic for AddAcceptedDonationItem.xaml
    /// Last Updated: 03/06/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public partial class AddAcceptedDonationItem : Page
    {
        UserVM _accessToken;
        IItemManager _itemManager;
        List<string> _itemTypes;
        Item _item;

        public AddAcceptedDonationItem(UserVM accessToken, IItemManager itemManager)
        {
            _accessToken = accessToken;
            _itemManager = itemManager;
            InitializeComponent();
            PopulateItemTypeBox();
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
                MessageBox.Show("Please enter a non-negative quantity reserved.");
                txtQtyReserved.Focus();
                txtQtyReserved.SelectAll();
                return;
            }

            // ItemImage ----tbd

            _item = new Item
            {
                ItemID = txtItemName.Text,
                ItemLocationID = null,
                Weight = parsedItemWeight,
                IsFragile = (bool)ckboxFragile.IsChecked,
                ItemTypeID = cmbxItemType.Text,
                AvgValue = parsedAvgValue,
                QtyOnHand = parsedQtyOnHand,
                QtyReserved = parsedQtyReserved,
                ItemImage = null
            };


            // Check if it's a new itemType.
            if (!_itemTypes.Contains(_item.ItemTypeID))
            {
                ItemType itemType = new ItemType
                {
                    ItemTypeID = _item.ItemTypeID,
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

            // add item
            try
            {
                bool result = _itemManager.AddNewItem(_item);
                if (result == false)
                {
                    throw new Exception("Item Not Added");
                }
                else
                {
                    MessageBox.Show("Item Added");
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

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to cancel? Your item won't be saved.",
                "Cancel anyway?", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                this.NavigationService.Navigate(new AcceptedDonationList(_accessToken));
            }
        }
    }
}
