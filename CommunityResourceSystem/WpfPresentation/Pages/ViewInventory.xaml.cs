// TODO: Add these using statements as needed:
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Diagnostics;
using System.Threading.Channels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using WpfPresentation.Pages;


namespace WpfPresentation
{
    /// <summary>
    /// Creator: Asle Hagen
    /// Created: 01/29/2026
    /// Summary: Feature to view inventory.
    /// Last Updated By: Asle Hagen
    /// Last Updated: 02/12/2026
    /// What was Changed: update addbatchrows and added view button functionality    
    /// </summary>
    public partial class ViewInventory : Page
    {
        // TODO: Add your manager interfaces here
        // Example:
        // Managers
        private IItemManager _itemManager;
        private IBatchManager _batchManager;

        // Variables to keep track of selected rows for highlighting
        // _selectedRow keeps track of the currently selected main item row (black border)
        private Border _selectedRow = null;
        // _selectedBatch keeps track of the currently selected batch row within an expanded item (red border)
        private Border _selectedBatch = null;

        public ViewInventory()
        {

            InitializeComponent();

            _itemManager = new ItemManager();
            _batchManager = new BatchManager();

        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 04/17/2026
        /// Summary: When the page loads tries to add all Items and Batches
        ///          into the data grid
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 04/17/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                int itemCount = AddItemRow();
                AddBatchesRow(itemCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 2/10/2026
        /// Summary: Method to fill item grid with batches data. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/13/2026
        /// What was Changed: Updated with ai to make specific batch selection row highlight work, also added comment for clarity.
        /// </summary>
        private int AddBatchesRow(int itemCount)
        {
            // SETUP
            // counter for rows
            int rowCount = itemCount;

            // set of perishable item types
            HashSet<string> perishableTypes = new HashSet<string>();

            // get list of perishable batches
            List<PerishableBatch> _batchesList = _batchManager.GetAllPerishableBatches();

            // update result count 
            lblInvItemResultCount.Content = "Result Count: " + (_batchesList.Count + itemCount);

            // loop through list of batches, add perishable item types to hashset
            // https://stackoverflow.com/questions/18277019/c-add-strings-to-an-array-if-the-array-does-not-contain-the-string
            foreach (PerishableBatch batch in _batchesList)
            {
                perishableTypes.Add(batch.PerishableItemTypeID);
            }
            // END SETUP
            // CREATE HEADER ROW AND EXPANDER
            // loop through hashset of perishable item types,
            // getting batches by type for each one and creating expanders with their info 
            foreach (string type in perishableTypes)
            {
                List<PerishableBatch> batchesByType = _batchManager.GetPerishableBatchesByType(type);

                // create row
                RowDefinition rowBatch = new RowDefinition();
                rowBatch.Height = new GridLength(1, GridUnitType.Auto);

                // add row to grid
                grdItem.RowDefinitions.Add(rowBatch);

                // create itemBorder for highlight on selection, and add to grid
                Border itemBorder = new Border();
                itemBorder.IsHitTestVisible = false; // Let clicks pass through to the expander
                itemBorder.BorderThickness = new Thickness(1);
                itemBorder.BorderBrush = Brushes.Gray;
                itemBorder.Margin = new Thickness(0, 0, 0, 1);
                grdItem.Children.Add(itemBorder);
                Grid.SetRow(itemBorder, rowCount);
                Grid.SetColumnSpan(itemBorder, 4);

                // create expander for batch type
                Expander expBatchType = new Expander();
                string typeName = type.Replace(" ", string.Empty);
                expBatchType.Name = typeName + "Batch" + rowCount;

                // Create header grid for expander     
                Grid grdExpanderHeaderGrid = new Grid();
                // Around where you create grdExpanderHeaderGrid Google gemini code
                grdExpanderHeaderGrid.Background = Brushes.Transparent; // Makes the "empty" space clickable
                grdExpanderHeaderGrid.MouseLeftButtonDown += grdItem_MouseLeftButtonDown;
                grdExpanderHeaderGrid.Tag = itemBorder; // Ensure this points to the highlight border
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.Margin = new Thickness(-25, 0, 0, 0);

                // create text block for batch type name
                TextBlock txtBatchTypeName = CreateItemTextBlock(rowCount, "txtBatchTypeName");
                txtBatchTypeName.Text = type;
                txtBatchTypeName.Tag = itemBorder; // Ensure this points to the highlight border

                // add text block to grid
                grdExpanderHeaderGrid.Children.Add(txtBatchTypeName);
                Grid.SetColumn(txtBatchTypeName, 0);

                // get total item count for this batch type
                int totalBatchItemCount = 0;
                foreach (PerishableBatch batch in batchesByType)
                {
                    totalBatchItemCount += (int)batch.ItemCount;
                }

                // create text block for batch type total item count
                TextBlock txtBatchCount = CreateItemTextBlock(rowCount, "txtBatchCount");
                txtBatchCount.Text = totalBatchItemCount.ToString();

                // add text block to grid
                grdExpanderHeaderGrid.Children.Add(txtBatchCount);

                //Grid.SetRow(txtBatchCount, rowCount);
                Grid.SetColumn(txtBatchCount, 1);

                // get nearest expiration date for this batch type
                // want to display location of batch with nearest expiration date, so loop through batches to find nearest expiration and location
                DateTime nearestExpiration = DateTime.MaxValue;
                PerishableBatch nearestBatch = null;
                foreach (PerishableBatch batch in batchesByType)
                {
                    if (batch.ExpirationDate < nearestExpiration)
                    {
                        nearestExpiration = (DateTime)batch.ExpirationDate;
                        nearestBatch = batch;
                    }
                }

                // create text block for location of batch with nearest expiration date
                TextBlock txtBatchNearestExpirationLocation = CreateItemTextBlock(rowCount, "txtBatchNearestExpirationLocation");
                txtBatchNearestExpirationLocation.Text = nearestBatch.PerishableLocationID.ToString();
                grdExpanderHeaderGrid.Children.Add(txtBatchNearestExpirationLocation);

                //Grid.SetRow(txtBatchNearestExpirationLocation, rowCount);
                Grid.SetColumn(txtBatchNearestExpirationLocation, 2);

                // create text block for total weight of batch type
                decimal totalBatchTypeWeight = 0;
                foreach (PerishableBatch batch in batchesByType)
                {
                    totalBatchTypeWeight += (decimal)batch.Weight;
                }
                // create text block for batch type total item count
                TextBlock txtBatchesWeight = CreateItemTextBlock(rowCount, "txtBatchWeight");
                txtBatchesWeight.Text = totalBatchTypeWeight.ToString();

                // add text block to grid
                grdExpanderHeaderGrid.Children.Add(txtBatchesWeight);

                Grid.SetColumn(txtBatchesWeight, 3);
                expBatchType.Header = grdExpanderHeaderGrid;
                expBatchType.FontSize = 28;
                expBatchType.HorizontalAlignment = HorizontalAlignment.Stretch;
                expBatchType.VerticalAlignment = VerticalAlignment.Center;

                // add expander to grid and set col and row
                grdItem.Children.Add(expBatchType);
                Grid.SetRow(expBatchType, rowCount);
                Grid.SetColumnSpan(expBatchType, 4);
                // END HEADER ROW AND EXPANDER
                // START BATCH DETAILS
                // add Stackpanel for batch details inside expander
                StackPanel spBatches = new StackPanel();
                expBatchType.Content = spBatches;

                // create uniform grid to hold textblocks for batch details
                UniformGrid grdBatchDetails = new UniformGrid();
                grdBatchDetails.Columns = 4;
                spBatches.Children.Add(grdBatchDetails);

                // loop through batches of this type, adding textblocks into the uniform grid for each batch's info
                int i = 1;
                foreach (PerishableBatch periBatch in batchesByType)
                {
                    // 1. Create the Border (The Red "Sub-Batch" highlighter)
                    Border batchRowBorder = new Border();
                    batchRowBorder.BorderThickness = new Thickness(1);
                    batchRowBorder.BorderBrush = Brushes.Transparent;
                    batchRowBorder.Margin = new Thickness(2);
                    // lets us link the batch to the border so we can retrieve the batch info when the border is clicked for selection
                    batchRowBorder.DataContext = periBatch;

                    // 2. Create the Grid that will live INSIDE this specific border
                    UniformGrid grdBatchRow = new UniformGrid();
                    grdBatchRow.Columns = 4;
                    grdBatchRow.Name = "grdBatchRow" + rowCount + "_" + i;

                    // Link the border to the grid so the selection logic knows this is a sub-batch
                    batchRowBorder.Child = grdBatchRow;

                    // 3. Create the TextBlocks and add them to the INNER grid (grdBatchRow)
                    // Note: The Tag of these TextBlocks is set to the batchRowBorder, so when they are clicked, the selection logic can find the correct border to highlight
                    TextBlock txtBatchName = CreateItemTextBlock(rowCount, "txtBatchName");
                    txtBatchName.Text = periBatch.PerishableItemTypeID + i;
                    txtBatchName.Tag = batchRowBorder; // Selection reference
                    grdBatchRow.Children.Add(txtBatchName);

                    TextBlock txtBatchItemCount = CreateItemTextBlock(rowCount, "txtBatchItemCount");
                    txtBatchItemCount.Text = periBatch.ItemCount.ToString();
                    txtBatchItemCount.Tag = batchRowBorder;
                    grdBatchRow.Children.Add(txtBatchItemCount);

                    TextBlock txtBatchLocation = CreateItemTextBlock(rowCount, "txtBatchLocation");
                    txtBatchLocation.Text = periBatch.PerishableLocationID.ToString();
                    txtBatchLocation.Tag = batchRowBorder;
                    grdBatchRow.Children.Add(txtBatchLocation);

                    TextBlock txtBatchWeight = CreateItemTextBlock(rowCount, "txtBatchWeight");
                    txtBatchWeight.Text = periBatch.Weight.ToString();
                    txtBatchWeight.Tag = batchRowBorder;
                    grdBatchRow.Children.Add(txtBatchWeight);

                    // 4. Add the Border (containing the grid/text) to the StackPanel
                    spBatches.Children.Add(batchRowBorder);

                    i++;
                }

                // set tag for border color change
                // setting tag allows program to know when grdExpanderHeaderGrid is clicked
                // refer it to the border we created for it in this loop
                grdExpanderHeaderGrid.Tag = itemBorder;


                rowCount++;

            }
            // END BATCH DETAILS


            return rowCount;

        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 2/5/2026
        /// Summary: Method to fill item grid with item data. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/5/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private int AddItemRow()
        {
            // counter for rows
            int rowCount = 0;

            // get list of items
            List<Item> _itemList = _itemManager.GetAllItems();

            // update result count 
            lblInvItemResultCount.Content = "Result Count: " + _itemList.Count;

            // loop through items, and info to grid
            foreach (Item i in _itemList)
            {
                // create row
                RowDefinition rowItem = new RowDefinition();
                rowItem.Height = new GridLength(50);

                // add row to grid
                grdItem.RowDefinitions.Add(rowItem);

                // create text block for item name
                TextBlock txtItemName = CreateItemTextBlock(rowCount, "txtItemName");
                txtItemName.Text = i.ItemID.ToString();

                // add text block to grid and set col and row
                grdItem.Children.Add(txtItemName);
                Grid.SetRow(txtItemName, rowCount);
                Grid.SetColumn(txtItemName, 0);

                // repeat text block for each column
                // create text block for item count
                TextBlock txtItemCount = CreateItemTextBlock(rowCount, "txtItemCount");
                txtItemCount.Text = i.QtyOnHand.ToString();


                // add text block to grid and set col and row
                grdItem.Children.Add(txtItemCount);
                Grid.SetRow(txtItemCount, rowCount);
                Grid.SetColumn(txtItemCount, 1);
                // create text block for item location
                TextBlock txtItemLocation = CreateItemTextBlock(rowCount, "txtItemLocation");
                txtItemLocation.Text = i.ItemLocationID.ToString();

                // add text block to grid and set col and row
                grdItem.Children.Add(txtItemLocation);
                Grid.SetRow(txtItemLocation, rowCount);
                Grid.SetColumn(txtItemLocation, 2);

                // create text block for item location
                TextBlock txtItemWeight = CreateItemTextBlock(rowCount, "txtItemWeight");
                txtItemWeight.Text = i.Weight.ToString();


                // add text block to grid and set col and row
                grdItem.Children.Add(txtItemWeight);
                Grid.SetRow(txtItemWeight, rowCount);
                Grid.SetColumn(txtItemWeight, 3);

                // add border around row
                Border itemBorder = new Border();
                itemBorder.Name = "brdItem" + rowCount;
                itemBorder.BorderThickness = new Thickness(1);
                itemBorder.BorderBrush = System.Windows.Media.Brushes.Gray;
                itemBorder.Margin = new Thickness(0.0, 0, 0, 1);
                itemBorder.MouseLeftButtonDown += grdItem_MouseLeftButtonDown;
                itemBorder.DataContext = i; // Link the item data to the border for selection reference

                // add border to grid
                grdItem.Children.Add(itemBorder);
                Grid.SetRow(itemBorder, rowCount);
                Grid.SetColumnSpan(itemBorder, 4);

                // set tag of textblocks to this grid for selection changes
                txtItemName.Tag = itemBorder;
                txtItemCount.Tag = itemBorder;
                txtItemLocation.Tag = itemBorder;
                txtItemWeight.Tag = itemBorder;

                // increment row count
                rowCount++;

            }

            return rowCount;
        }


        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 2/12/2026
        /// Summary: Method to create textblock for item info. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private TextBlock CreateItemTextBlock(int rowCount, string txtName)
        {
            TextBlock txtItemName = new TextBlock();
            txtItemName.Name = txtName + rowCount;
            txtItemName.FontSize = 28;
            txtItemName.HorizontalAlignment = HorizontalAlignment.Center;
            txtItemName.VerticalAlignment = VerticalAlignment.Center;
            txtItemName.Height = 50;
            txtItemName.TextAlignment = TextAlignment.Center;
            txtItemName.Width = 210;
            txtItemName.MouseLeftButtonDown += grdItem_MouseLeftButtonDown;
            return txtItemName;
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 2/5/2026
        /// Summary: Method to show which item is selected / perishable batch. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/13/2026
        /// What was Changed: add comments for clarity on how selection logic works
        /// </summary>
        private void grdItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // if sender (object clicked) is framework element (A ui component in xaml space) 
            // and Tag of element is a border (set when items and batches are created)
            // create a border variable called itemSelected and set it to the tag of the sender (which is the border around the item or batch row we want to highlight)
            if (sender is FrameworkElement element && element.Tag is Border itemSelected)
            {
                // check if border selected is a batch
                bool isSubBatch = itemSelected.Child is UniformGrid;

                // if it is batch
                if (isSubBatch)
                {
                    // Selection logic for red border
                    // if _selectedBatch is not null, (other batch is highlighted currently)
                    // _selectedBatch variable holds the border of currently highlighted batch, so set its border brush back to transparent to "un-highlight" it before highlighting the new batch
                    if (_selectedBatch != null)
                    {
                        _selectedBatch.BorderBrush = Brushes.Transparent;
                    }
                    itemSelected.BorderBrush = Brushes.Red;
                    itemSelected.BorderThickness = new Thickness(2);
                    _selectedBatch = itemSelected;

                    // Handled is TRUE here because we are deep inside the expander
                    // Batch inside expander, so tell program the click is "handled" (over)
                    // otherwise it would act as clicking the expander and close it instead of highlighting the batch row
                    e.Handled = true;
                }
                else
                {
                    // Selection logic for black border (Main Row)
                    // Runs when batch expander clicked / item row clicked
                    // Sets border back to normal gray
                    if (_selectedRow != null)
                    {
                        _selectedRow.BorderBrush = Brushes.Gray;
                        _selectedRow.BorderThickness = new Thickness(1);
                    }
                    // sets new row selected to black
                    itemSelected.BorderBrush = Brushes.Black;
                    itemSelected.BorderThickness = new Thickness(2);
                    // sets _selectedRow
                    _selectedRow = itemSelected;

                    // Clear batch selection
                    if (_selectedBatch != null)
                    {
                        _selectedBatch.BorderBrush = Brushes.Transparent;
                        _selectedBatch = null;
                    }

                    // Handled is FALSE here so the Expander sees the click and toggles
                    // outside batch, so stil want expander to open and close when clicking the main item row or the expander header
                    // so false
                    e.Handled = false;
                }
            }
        }




        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/05/2026
        /// Summary: Opens filter when clicked. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/5/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void cbxInvFilter_GotFocus(object sender, RoutedEventArgs e)
        {
            cbxInvFilter.IsDropDownOpen = true;
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/11/2026
        /// Summary: Changes view to display items. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/11/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnViewItem_Click(object sender, RoutedEventArgs e)
        {
            // Reset item grid 
            grdItem.RowDefinitions.Clear();
            grdItem.Children.Clear();
            // build item rows again, getting the count
            int itemCount = AddItemRow();
            // reset result count
            lblInvItemResultCount.Content = "Result Count: " + itemCount;
            // change buttons 
            btnAddItem.Visibility = Visibility.Visible;
            // hide inv view buttons
            btnAddItemInvView.Visibility = Visibility.Hidden;
            btnAddPerishableInvView.Visibility = Visibility.Hidden;
            // set button names
            //btnViewItemDetails.Content = (Not setting rn);
            btnAddItem.Content = "Add Item";
            btnEditItem.Content = "Edit Item";
            btnRemoveItem.Content = "Remove Item";
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/11/2026
        /// Summary: Changes view to display perishables. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/11/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnViewPerishables_Click(object sender, RoutedEventArgs e)
        {
            // Reset item grid 
            grdItem.RowDefinitions.Clear();
            grdItem.Children.Clear();
            // build perishable batches again, getting the count
            int periBatchCount = AddBatchesRow(0);
            // reset result count
            lblInvItemResultCount.Content = "Result Count: " + periBatchCount;
            // change buttons 
            btnAddItem.Visibility = Visibility.Visible;
            // hide inv view buttons
            btnAddItemInvView.Visibility = Visibility.Hidden;
            btnAddPerishableInvView.Visibility = Visibility.Hidden;
            // set button names
            //btnViewItemDetails.Content = (Not setting rn);
            btnAddItem.Content = "Add Batch";
            btnEditItem.Content = "Edit Batch";
            btnRemoveItem.Content = "Remove Batch";
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/11/2026
        /// Summary: Changes view to display inventory. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/11/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnViewInv_Click(object sender, RoutedEventArgs e)
        {
            // Reset item grid 
            grdItem.RowDefinitions.Clear();
            grdItem.Children.Clear();
            // Fill item grid with items
            int inventoryCount = AddItemRow();
            //Fill item grid with batches, starting at row count of items to avoid overlap
            AddBatchesRow(inventoryCount);
            // reset result count 
            lblInvItemResultCount.Content = "Result Count: " + inventoryCount;
            // hide add item
            btnAddItem.Visibility = Visibility.Hidden;
            // show inv view buttons
            btnAddItemInvView.Visibility = Visibility.Visible;
            btnAddPerishableInvView.Visibility = Visibility.Visible;
            // set button names
            //btnViewItemDetails.Content = (Not setting rn);
            btnEditItem.Content = "Edit";
            btnRemoveItem.Content = "Remove";

        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/13/2026
        /// Summary: Returns the selected item or batch based on what is currently selected.If nothing is selected, it returns null. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/13/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public object GetSelectedItemOrBatch()
        {
            // 1. Check if a Batch (Perishable) is selected first, as it's more specific
            if (_selectedBatch != null && _selectedBatch.DataContext != null)
            {
                return _selectedBatch.DataContext;
                // This will likely return your 'Batch' or 'Perishable' object
            }

            // 2. If no batch is selected, check for a main row selection
            if (_selectedRow != null && _selectedRow.DataContext != null)
            {
                return _selectedRow.DataContext;
                // This returns the 'Item' object associated with that row
            }

            return null;
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/13/2026
        /// Summary: Gets page with item or batch details based on what is currently selected. If nothing is selected, it gives user a pop up. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/13/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnViewItemDetails_Click(object sender, RoutedEventArgs e)
        {
            var selectedItemOrBatch = GetSelectedItemOrBatch();
            if (selectedItemOrBatch == null)
            {
                MessageBox.Show("No item or batch selected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (selectedItemOrBatch is Item item)
            {
                // Navigate to item details page, passing the selected item
                var detailsPage = new AddEditInventory(item, "view");
                NavigationService.Navigate(detailsPage);
            }

            if (selectedItemOrBatch is PerishableBatch batch)
            {
                // Navigate to a perishable batch details page
                var detailsPage = new DetailPerishableBatch(batch.PerishableBatchID);
                NavigationService.Navigate(detailsPage);
            }

        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/13/2026
        /// Summary: Opens add item page
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/13/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            var detailsPage = new AddEditInventory(_itemManager);
            NavigationService.Navigate(detailsPage);

        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/13/2026
        /// Summary: Opens add item page for inventory view
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/13/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnAddItemInvView_Click(object sender, RoutedEventArgs e)
        {
            var detailsPage = new AddEditInventory(_itemManager);
            NavigationService.Navigate(detailsPage);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 04/17/2026
        /// Summary: Navigates the user to the Create page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 04/17/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnAddPerishableInvView_Click(object sender, RoutedEventArgs e)
        {
            var createPage = new CreatePerishableBatch();
            NavigationService.Navigate(createPage);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 04/17/2026
        /// Summary: Navigate the user to the Edit page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 04/17/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnEditItem_Click(object sender, RoutedEventArgs e)
        {
            var selectedItemOrBatch = GetSelectedItemOrBatch();

            if (selectedItemOrBatch is PerishableBatch batch)
            {
                var editPage = new CreatePerishableBatch(batch.PerishableBatchID);
                NavigationService.Navigate(editPage);
            }
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var selectedItemOrBatch = GetSelectedItemOrBatch();
            if (selectedItemOrBatch is Item item)
            {
                _itemManager.DeactivateReactivateItemByID(item.ItemID, false);
                MessageBox.Show($"Item {item.ItemID} has been deactivated.");
            }
            if (selectedItemOrBatch is PerishableBatch batch)
            {
                _batchManager.DeactivatePerishableBatch(batch.PerishableBatchID);
                MessageBox.Show($"Perishable batch {batch.PerishableBatchID} has been deactivated.");
            }
        }
    }
}