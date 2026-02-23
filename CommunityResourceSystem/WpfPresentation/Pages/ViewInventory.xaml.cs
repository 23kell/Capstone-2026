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


namespace WpfPresentation
{
    /// <summary>
    /// Creator: Asle Hagen
    /// Created: 01/29/2026
    /// Summary: Feature to view inventory.
    /// Last Updated By: Asle Hagen
    /// Last Updated: 02/12/2026
    /// What was Changed: Created CreateItemTextBlock method and adjusted AddBatchesRow     
    /// </summary>
    public partial class ViewInventory : Page
    {
        // TODO: Add your manager interfaces here
        // Example:
        private IItemManager _itemManager;
        private Border _selectedRow = null;
        private IBatchManager _batchManager;

        public ViewInventory()
        {

            InitializeComponent();

            _itemManager = new ItemManager();
            _batchManager = new BatchManager();

            // Fill item grid with items
            int itemCount = AddItemRow();

            //Fill item grid with batches, starting at row count of items to avoid overlap
            AddBatchesRow(itemCount);
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 2/10/2026
        /// Summary: Method to fill item grid with batches data. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/20/2026
        /// What was Changed: Changed value names to match data domain in repo
        /// </summary>
        private int AddBatchesRow(int itemCount)
        {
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

                Border itemBorder = new Border();
                itemBorder.Name = "brdBatch" + rowCount;

                //itemBorder.IsHitTestVisible = false; // allows clicks to pass through border to expander for selection
                itemBorder.BorderThickness = new Thickness(1);
                itemBorder.BorderBrush = System.Windows.Media.Brushes.Gray;
                itemBorder.Margin = new Thickness(0.0, 0, 0, 1);
                itemBorder.MouseLeftButtonDown += grdItem_MouseLeftButtonDown;

                // add border to grid
                grdItem.Children.Add(itemBorder);
                Grid.SetRow(itemBorder, rowCount);
                Grid.SetColumnSpan(itemBorder, 4);

                // create expander for batch type
                Expander expBatchType = new Expander();
                string typeName = type.Replace(" ", string.Empty);
                expBatchType.Name = typeName + "Batch" + rowCount;

                // Create header grid for expander     
                Grid grdExpanderHeaderGrid = new Grid();
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition());
                grdExpanderHeaderGrid.Margin = new Thickness(-25, 0, 0, 0);

                // create text block for batch type name
                TextBlock txtBatchTypeName = CreateItemTextBlock(rowCount, "txtBatchTypeName");
                txtBatchTypeName.Text = type;

                // add text block to grid
                grdExpanderHeaderGrid.Children.Add(txtBatchTypeName);
                Grid.SetColumn(txtBatchTypeName, 0);

                // get total item count for this batch type
                int totalBatchItemCount = 0;
                foreach (PerishableBatch batch in batchesByType)
                {
                    totalBatchItemCount += batch.ItemCount;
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
                        nearestExpiration = batch.ExpirationDate;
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
                    totalBatchTypeWeight += batch.Weight;
                }
                // create text block for batch type total item count
                TextBlock txtBatchesWeight = CreateItemTextBlock(rowCount, "txtBatchWeight");
                txtBatchesWeight.Text = totalBatchTypeWeight.ToString();

                // add text block to grid
                grdExpanderHeaderGrid.Children.Add(txtBatchesWeight);

                //Grid.SetRow(txtBatchesWeight, rowCount);
                Grid.SetColumn(txtBatchesWeight, 3);
                expBatchType.Header = grdExpanderHeaderGrid;
                expBatchType.FontSize = 28;
                expBatchType.HorizontalAlignment = HorizontalAlignment.Stretch;
                expBatchType.VerticalAlignment = VerticalAlignment.Center;

                //expBatchType.Width = 840;
                expBatchType.MouseLeftButtonDown += grdItem_MouseLeftButtonDown;

                // add expander to grid and set col and row
                grdItem.Children.Add(expBatchType);
                Grid.SetRow(expBatchType, rowCount);
                Grid.SetColumnSpan(expBatchType, 4);

               

                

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
                    
                    TextBlock txtBatchName = CreateItemTextBlock(rowCount, "txtBatchName");
                    txtBatchName.Text = periBatch.PerishableItemTypeID + i;
                    grdBatchDetails.Children.Add(txtBatchName);
                    TextBlock txtBatchItemCount = CreateItemTextBlock(rowCount, "txtBatchItemCount");
                    txtBatchItemCount.Text = periBatch.ItemCount.ToString();
                    grdBatchDetails.Children.Add(txtBatchItemCount);
                    TextBlock txtBatchLocation = CreateItemTextBlock(rowCount, "txtBatchLocation");
                    txtBatchLocation.Text = periBatch.PerishableLocationID.ToString();
                    grdBatchDetails.Children.Add(txtBatchLocation);
                    TextBlock txtBatchWeight = CreateItemTextBlock(rowCount, "txtBatchWeight");
                    txtBatchWeight.Text = periBatch.Weight.ToString();
                    grdBatchDetails.Children.Add(txtBatchWeight);
                    ++i;

                }

                // set tag for border color change
                grdExpanderHeaderGrid.Tag = itemBorder;
                txtBatchTypeName.Tag = itemBorder;
                txtBatchCount.Tag = itemBorder;
                txtBatchNearestExpirationLocation.Tag = itemBorder;
                txtBatchesWeight.Tag = itemBorder;

                rowCount++;

            }


            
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
                TextBlock txtItemName = CreateItemTextBlock(rowCount,  "txtItemName");
                txtItemName.Text = i.ItemID.ToString();

                // add text block to grid and set col and row
                grdItem.Children.Add(txtItemName);
                Grid.SetRow(txtItemName, rowCount);
                Grid.SetColumn(txtItemName, 0);

                // repeat text block for each column
                // create text block for item count
                TextBlock txtItemCount = CreateItemTextBlock(rowCount,  "txtItemCount");
                txtItemCount.Text = i.QtyOnHand.ToString();


                // add text block to grid and set col and row
                grdItem.Children.Add(txtItemCount);
                Grid.SetRow(txtItemCount, rowCount);
                Grid.SetColumn(txtItemCount, 1);
                // create text block for item location
                TextBlock txtItemLocation = CreateItemTextBlock(rowCount,  "txtItemLocation");
                txtItemLocation.Text = i.ItemLocationID.ToString();

                // add text block to grid and set col and row
                grdItem.Children.Add(txtItemLocation);
                Grid.SetRow(txtItemLocation, rowCount);
                Grid.SetColumn(txtItemLocation, 2);

                // create text block for item location
                TextBlock txtItemWeight = CreateItemTextBlock(rowCount,  "txtItemWeight");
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
        /// Summary: Method to show which item is selected. 
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/5/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void grdItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock clickedBox && clickedBox.Tag is Border itemSelected)
            {
                // Clear previous selection
                if (_selectedRow != null)
                {
                    // reset border of old row
                    _selectedRow.BorderBrush = Brushes.Gray; 
                    _selectedRow.BorderThickness = new Thickness(1);
                }



                // Highlight new row
                itemSelected.BorderBrush = Brushes.Black;
                itemSelected.BorderThickness = new Thickness(2);
                itemSelected.CornerRadius = new CornerRadius(2);

                // Remember new selection
                _selectedRow = itemSelected;
            }



        }


    }
}