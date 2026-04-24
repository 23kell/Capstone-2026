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
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Added donation check-in integration to show which items
    ///                   came from donation check-ins, their quantities, and donation source.
    /// </summary>
    public partial class AcceptedDonationList : Page
    {
        UserVM _accessToken;
        IItemManager _itemManager;
        IDonationCheckInManager _checkInManager;
        List<Item> _allItems;
        List<Item> _filteredItems;
        List<DonationCheckIn> _completedCheckIns;
        Dictionary<string, int> _incomingQuantities = new Dictionary<string, int>();
        bool _loading;
        public AcceptedDonationList(UserVM accessToken)
        {
            _loading = true;
            _accessToken = accessToken;
            _itemManager = new ItemManager();
            _checkInManager = new DonationCheckInManager();
            InitializeComponent();
            LoadItemList();
            LoadCheckInData();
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
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Loads all completed donation check-in records to cross-reference
        ///          with inventory items for source tracking.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added logic to also load incoming quantities from Approved donations.
        /// </summary>
        void LoadCheckInData()
        {
            try
            {
                // 1. Process Checked-in Items (already in storage)
                var allCheckIns = _checkInManager.GetAllDonationCheckIns();
                _completedCheckIns = allCheckIns?
                    .Where(c => c.StorageStatus == "In Storage" && c.Active)
                    .ToList() ?? new List<DonationCheckIn>();

                // 2. Process Incoming/Approved Donations
                LogicLayer.DonationManager donationManager = new LogicLayer.DonationManager();
                _incomingQuantities.Clear();
                var approvedDonations = donationManager.GetDonationsByStatus("Approved");
                
                int totalIncomingQty = 0;
                foreach (var donation in approvedDonations)
                {
                    var lines = donationManager.GetDonationLines(donation.DonationID);
                    foreach (var line in lines)
                    {
                        string targetItemID = !string.IsNullOrEmpty(line.ItemID) ? line.ItemID : line.LineDescription;
                        if (!string.IsNullOrEmpty(targetItemID))
                        {
                            if (!_incomingQuantities.ContainsKey(targetItemID))
                                _incomingQuantities[targetItemID] = 0;
                            _incomingQuantities[targetItemID] += line.ItemQuantity;
                            totalIncomingQty += line.ItemQuantity;
                        }
                    }
                }

                // Update the info text to summarize both checked-in and incoming
                if (_completedCheckIns.Count > 0 || totalIncomingQty > 0)
                {
                    int totalQtyFromDonations = _completedCheckIns.Sum(c => c.ItemQuantity);
                    int uniqueItemsFromDonations = _completedCheckIns.Select(c => c.ItemID).Distinct().Count();
                    
                    string summary = "";
                    if (_completedCheckIns.Count > 0)
                    {
                        summary += $"📦 {totalQtyFromDonations} items received from {_completedCheckIns.Count} check-in(s). ";
                    }
                    if (totalIncomingQty > 0)
                    {
                        summary += $"🚚 {totalIncomingQty} items currently Incoming (Approved).";
                    }

                    txtCheckInSummary.Text = summary;
                    txtCheckInSummary.Visibility = Visibility.Visible;
                }
                else
                {
                    txtCheckInSummary.Visibility = Visibility.Collapsed;
                }
            }
            catch
            {
                _completedCheckIns = new List<DonationCheckIn>();
                _incomingQuantities.Clear();
                txtCheckInSummary.Visibility = Visibility.Collapsed;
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added donation check-in source column highlighting
        /// </summary>
        void UpdateItemGrid()
        {
            if(_filteredItems != null && _filteredItems.Count > 0)
            {
                gridItems.Visibility = Visibility.Visible;
                bdrNoResults.Visibility = Visibility.Collapsed;

                // Build display models with check-in info
                var displayList = _filteredItems.Select(item =>
                {
                    var itemCheckIns = _completedCheckIns?
                        .Where(c => c.ItemID == item.ItemID)
                        .ToList() ?? new List<DonationCheckIn>();

                    int qtyFromDonations = itemCheckIns.Sum(c => c.ItemQuantity);
                    string donationIDs = itemCheckIns.Any()
                        ? string.Join(", ", itemCheckIns.Select(c => c.DonationID).Distinct())
                        : "";
                    
                    int incomingQty = _incomingQuantities.ContainsKey(item.ItemID) ? _incomingQuantities[item.ItemID] : 0;

                    return new AcceptedItemDisplayVM
                    {
                        ItemID = item.ItemID,
                        ItemTypeID = item.ItemTypeID,
                        IsFragile = item.IsFragile,
                        Weight = item.Weight,
                        AvgValue = item.AvgValue,
                        QtyOnHand = item.QtyOnHand,
                        QtyReserved = item.QtyReserved,
                        QtyFromDonations = qtyFromDonations,
                        IncomingQty = incomingQty,
                        DonationSources = donationIDs,
                        IsActive = item.IsActive
                    };
                }).ToList();

                gridItems.ItemsSource = displayList;

                // Configure columns after auto-generation
                gridItems.AutoGenerateColumns = false;
                gridItems.Columns.Clear();

                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Name",
                    Binding = new Binding("ItemID"),
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Item Type",
                    Binding = new Binding("ItemTypeID"),
                    Width = new DataGridLength(100)
                });
                gridItems.Columns.Add(new DataGridCheckBoxColumn
                {
                    Header = "Fragile",
                    Binding = new Binding("IsFragile"),
                    Width = new DataGridLength(60)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Weight",
                    Binding = new Binding("Weight") { StringFormat = "F2" },
                    Width = new DataGridLength(70)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Avg Value",
                    Binding = new Binding("AvgValue") { StringFormat = "C2" },
                    Width = new DataGridLength(80)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Qty On Hand",
                    Binding = new Binding("QtyOnHand"),
                    Width = new DataGridLength(90)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Qty Reserved",
                    Binding = new Binding("QtyReserved"),
                    Width = new DataGridLength(90)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Incoming (Approved)",
                    Binding = new Binding("IncomingQty"),
                    Width = new DataGridLength(130)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "From Donations",
                    Binding = new Binding("QtyFromDonations"),
                    Width = new DataGridLength(110)
                });
                gridItems.Columns.Add(new DataGridTextColumn
                {
                    Header = "Donation Source(s)",
                    Binding = new Binding("DonationSources"),
                    Width = new DataGridLength(140)
                });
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added "Donation Check-In" filter option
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
                    string selectedFilter = cmbItemTypeFilter.SelectedItem.ToString();
                    
                    // Special filter: items that came from donation check-ins
                    if (selectedFilter == "From Donation Check-In")
                    {
                        var donationItemIDs = _completedCheckIns?
                            .Select(c => c.ItemID)
                            .Distinct()
                            .ToList() ?? new List<string>();
                        _filteredItems = _filteredItems
                            .Where(i => donationItemIDs.Contains(i.ItemID))
                            .ToList();
                    }
                    else
                    {
                        _filteredItems = _itemManager.FilterAcceptedDonationsByItemType(selectedFilter, _filteredItems);
                    }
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Updated to handle AcceptedItemDisplayVM selection
        /// </summary>
        private void btnViewEditDeactivateItemDetail_Click(object sender, RoutedEventArgs e)
        {
            if(gridItems.SelectedItem != null)
            {
                try
                {
                    string selectedItemID;
                    if (gridItems.SelectedItem is AcceptedItemDisplayVM displayVM)
                    {
                        selectedItemID = displayVM.ItemID;
                    }
                    else if (gridItems.SelectedItem is Item selectedDirectItem)
                    {
                        selectedItemID = selectedDirectItem.ItemID;
                    }
                    else
                    {
                        MessageBox.Show("Could not determine which item was selected.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Item itemToViewEdit = _itemManager.GetItemByID(selectedItemID);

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

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/15/2026
        /// Summary: Refreshes both the item list and check-in data
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _loading = true;
            LoadItemList();
            LoadCheckInData();
            PopulateFilterBox();
            _loading = false;
            ApplyFilters();
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: Display view model for the Accepted Items grid that includes
    ///          donation check-in source information alongside item data.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class AcceptedItemDisplayVM
    {
        public string ItemID { get; set; }
        public string ItemTypeID { get; set; }
        public bool IsFragile { get; set; }
        public decimal Weight { get; set; }
        public decimal? AvgValue { get; set; }
        public int QtyOnHand { get; set; }
        public int? QtyReserved { get; set; }
        public int QtyFromDonations { get; set; }
        public int IncomingQty { get; set; }
        public string DonationSources { get; set; }
        public bool IsActive { get; set; }
    }
}
