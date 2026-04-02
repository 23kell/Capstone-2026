using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;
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
    /// Creator: Celeste Brammer
    /// Created: 02/20/2026
    /// Summary: Code for the AcceptedDonationList.xaml page
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 02/20/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public partial class AcceptedDonationList : Page
    {
        UserVM _accessToken;
        IItemManager _itemManager;
        List<Item> _allItems;
        List<Item> _filteredItems;
        bool _loading;
        public AcceptedDonationList(UserVM accessToken)
        {
            _loading = true;
            _accessToken = accessToken;
            _itemManager = new ItemManager();
            InitializeComponent();
            LoadItemList();
            PopulateFilterBox();
            _loading = false;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Initializes the _allItems list when the page is created
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        void LoadItemList()
        {
            try
            {
                _allItems = _itemManager.GetAllItems();
                _filteredItems = _allItems;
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

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/21/2026
        /// Summary: Populates the Item Type filter with ItemTypes present in database
        /// Last Updated: 02/25/2026
        /// What Was Changed: Now uses the GetItemTypeIDs method
        /// </summary>
        void PopulateFilterBox()
        {
            cmbItemTypeFilter.Items.Clear();
            cmbItemTypeFilter.Items.Add("All Item Types");
            cmbItemTypeFilter.SelectedIndex = 0;
            List<string> itemTypes = new List<string>();
            try
            {
                itemTypes = _itemManager.GetItemTypeIDs();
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
            foreach (var itemType in itemTypes)
            {
                cmbItemTypeFilter.Items.Add(itemType);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Shows initial item list when loading page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateItemGrid();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Displays Items using elements in _filteredItems
        ///          If list is empty, displays a notice for no results
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        void UpdateItemGrid()
        {
            if(_filteredItems != null && _filteredItems.Count > 0)
            {
                gridItems.Visibility = Visibility.Visible;
                bdrNoResults.Visibility = Visibility.Collapsed;
                gridItems.ItemsSource = _filteredItems;
                // Removes ItemLocationID
                gridItems.Columns.RemoveAt(1);
                // Removes ItemImage
                gridItems.Columns.RemoveAt(7);

                gridItems.Columns[0].Header = "Name";
                gridItems.Columns[2].Header = "Fragile";
                gridItems.Columns[3].Header = "Item Type";
                gridItems.Columns[4].Header = "Average Value";
                gridItems.Columns[5].Header = "Quantity";
                gridItems.Columns[6].Header = "Quantity Reserved";
            }
            else
            {
                gridItems.Visibility = Visibility.Collapsed;
                bdrNoResults.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Calls ApplyFilters method when search button is clicked
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Applies the search, filter, and sort all at once
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void ApplyFilters()
        {
            string search;
                if (txtSearch.Text.IsNullOrEmpty() || txtSearch.Text.Equals("Search by name..."))
                {
                    search = "";
                }
                else
                {
                    search = txtSearch.Text;
                }
                _filteredItems = _itemManager.SearchAcceptedDonationsByName(search, _allItems);

                // If selecting a filter
                if (cmbItemTypeFilter.SelectedIndex != 0)
                {
                    _filteredItems = _itemManager.FilterAcceptedDonationsByItemType(cmbItemTypeFilter.SelectedItem.ToString(), _filteredItems);
                }

                // If sorting in descending order
                if (cmbSortOrder.SelectedIndex == 1)
                {
                    _filteredItems = _itemManager.SortAcceptedDonationsByName(_filteredItems, false);
                }

                if (_allItems.Count == _filteredItems.Count)
                {
                    txtItemCount.Text = "Showing all items";
                }
                else
                {
                    txtItemCount.Text = "Showing " + _filteredItems.Count.ToString() + " out of " + _allItems.Count.ToString() + " items";
                }
                UpdateItemGrid();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Clears placeholder text when user focuses
        ///          on the searchbar. Logic stolen from the Service Provider List page
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            // Clear placeholder text when user clicks in search box
            if (txtSearch.Text == "Search by name...")
            {
                txtSearch.Text = "";
                txtSearch.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Restores placeholder text if the searchbar is empty
        ///          when user clicks away. Logic stolen from the Service Provider List page
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            // Restore placeholder text if search box is empty
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search by name...";
                txtSearch.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Clears filters and applies default filters (which shows all items)
        ///          when the button is clicked
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            // Reset search and filters
            txtSearch.Text = "";
            txtSearch_LostFocus(sender, e);
            cmbSortOrder.SelectedIndex = 0;
            cmbItemTypeFilter.SelectedIndex = 0;

            // Apply default filters
            ApplyFilters();

        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Applies filters when the sort order is changed
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void cmbSortOrder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(_allItems != null)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Applies filters when the ItemType filter is changed
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void cmbItemTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_loading)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/21/2026
        /// Summary: Calls btnClearFilter click event
        /// Last Updated: 02/21/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnNoResultsClearFilter_Click(object sender, RoutedEventArgs e)
        {
            btnClearFilters_Click(sender, e);
        }


        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/04/2026
        /// Summary: btnAddItem_Click to add a new item to the acceptable donations list
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            AddAcceptedDonationItem addAcceptedDonationItemPage = new AddAcceptedDonationItem(_accessToken, _itemManager);
            this.NavigationService.Navigate(addAcceptedDonationItemPage);
        }


        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/04/2026
        /// Summary: btnViewEditDeactivateItemDetail_Click to view the detail, edit and deactivate an item on the acceptable donation list
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnViewEditDeactivateItemDetail_Click(object sender, RoutedEventArgs e)
        {
            if(gridItems.SelectedItem != null)
            {
                try
                {
                    Item selectedItem = (Item)gridItems.SelectedItem;
                    Item itemToViewEdit = _itemManager.GetItemByID(selectedItem.ItemID);

                    EditDeactivateAcceptableDonationItem editDeactivateAcceptableDonationItem = new EditDeactivateAcceptableDonationItem(_accessToken, _itemManager, itemToViewEdit);
                    this.NavigationService.Navigate(editDeactivateAcceptableDonationItem);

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
                MessageBox.Show("You must select an item to view it.", "Select an Item",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

        }


    }
}
