using DataDomain;
using Emoji.Wpf;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.IO;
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
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;
using static System.Collections.Specialized.BitVector32;
using static System.Net.Mime.MediaTypeNames;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 04/08/2026
    /// Summary: Page to view item details, add items, and update items.
    /// Last Updated By: Former Team Member
    /// Last Updated: 04/08/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public partial class AddEditInventory : Page
    {

        private IItemManager _itemManager;
        private IItemLocationManager _itemLocationManager;
        private DataDomain.Item _oldItem;
        private string _action;

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/08/2026
        /// Summary: Generic constructor, mostly for testing.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/08/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public AddEditInventory()
        {
            InitializeComponent();
            _itemManager = new ItemManager();
            _itemLocationManager = new ItemLocationManager();

            // create page
            AddItemTypesToDropDown();
            AddItemLocationsToDropDown();
            AddDefaultImage();

        }
        private void AddDefaultImage()
        {
            this.imgItem.Source = new BitmapImage(new Uri("pack://application:,,,/Images/BlankImage(NoImageSelected)/noimage.png"));
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/08/2026
        /// Summary: Generic constructor, mostly for testing.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/08/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void AddItemLocationsToDropDown()
        {
            List<ItemLocation> itemLocations = null;
            try
            {
                itemLocations = _itemLocationManager.GetItemLocations();
            }
            catch (ApplicationException ex)
            {

                MessageBox.Show("Could not get item locations" + ex);
            }

            // create combo box items from list of item types
            foreach (ItemLocation itemLocation in itemLocations)
            {
                ComboBoxItem itemLocationBox = new ComboBoxItem();
                itemLocationBox.Name = "cmbiItemLocation" + itemLocation.ItemLocationID;
                itemLocationBox.Content = itemLocation.ItemLocationID;
                cmbItemLocation.Items.Add(itemLocationBox);
            }

            return;
        }


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/08/2026
        /// Summary: Gets itemtypeids, puts them in a list of strings, and loops through that list to add options to the cmbItemTypes.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/08/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void AddItemTypesToDropDown()
        {
            List<string> itemTypes = null;
            try
            {
                itemTypes = _itemManager.GetItemTypeIDs();
            }
            catch (ApplicationException ex)
            {

                MessageBox.Show("Could not get item type IDs" + ex);
            }

            // create combo box items from list of item types
            foreach (string itemType in itemTypes)
            {
                ComboBoxItem itemTypeBox = new ComboBoxItem();
                itemTypeBox.Name = "cmbiItemType" + itemType;
                itemTypeBox.Content = itemType;
                cmbItemType.Items.Add(itemTypeBox);
            }

            return;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/08/2026
        /// Summary: AddEditInventory to add item.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/08/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public AddEditInventory(IItemManager itemManager)
        {
            //cmbItemLocation cmbItemType 
            _itemManager = itemManager;
            _itemLocationManager = new ItemLocationManager();
            // create page
            InitializeComponent();

            // load item types and item locations into respective combo boxes
            AddItemTypesToDropDown();
            AddItemLocationsToDropDown();
            AddDefaultImage();
            _action = "add";
            btnSaveItem.Content = "Add Item";




        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/08/2026
        /// Summary: Constuctor that creates page for edit or view based on action.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/15/2026
        /// What was Changed: Change from loading in image for null image to showing a text block
        /// <paramref name="action"/> view or edit, determines what to show user.
        /// <paramref name="item"/> the item to view or edit, null if adding an item.
        /// </summary>
        public AddEditInventory(DataDomain.Item item, string action)
        {
            InitializeComponent();
            _itemManager = new ItemManager();
            _itemLocationManager = new ItemLocationManager();
            List<ItemLocation> locations = _itemLocationManager.GetItemLocations();

            // Load item info into boxes 
            txtItemName.Text = item.ItemID;
            // ai code
            ComboBoxItem itemType = new ComboBoxItem();
            itemType.Content = item.ItemTypeID;
            cmbItemType.Items.Add(itemType);
            cmbItemType.SelectedItem = itemType;
            ComboBoxItem itemLocation = new ComboBoxItem();
            foreach (var j in locations)
            {
                cmbItemLocation.Items.Add(j.ItemLocationID);
                if ((itemLocation.Content != null) && (itemLocation.Content.Equals(j.ItemLocationID)))
                {
                    cmbItemLocation.SelectedItem = itemLocation;
                }
                /*
                cmbItemLocation.Items.Add(j.ItemLocationTypeID);
                if ((itemLocation.Content != null) && (itemLocation.Content.Equals(j.ItemLocationID)))
                {
                    cmbItemLocation.SelectedItem = itemLocation;
                }
                // This code naturally works, but prevents the item from saving for some reason.
                */
            }
            if (item.IsFragile)
            {
                chkIsFragile.IsChecked = true;
            }
            txtAvgValue.Text = item.AvgValue.ToString();
            txtItemWeight.Text = item.Weight.ToString();
            txtItemQtyOnHand.Text = item.QtyOnHand.ToString();
            txtItemQtyReserved.Text = item.QtyReserved.ToString();
            if (item.ItemImage != null)
            { 
                var image = LoadImage(item.ItemImage);
                imgItem.Source = image;
            }
            else
            {
                imgItem.Visibility = Visibility.Hidden;
                txtNoImage.Visibility = Visibility.Visible;
            }
            // UI Adjustments based on action
            // Make boxes non -editable if action is view
            if (action == "view")
            {
                txtItemName.IsReadOnly = true;
                cmbItemType.IsEnabled = false;
                cmbItemLocation.IsEnabled = false;
                chkIsFragile.IsEnabled = false;
                txtAvgValue.IsReadOnly = true;
                txtItemWeight.IsReadOnly = true;
                txtItemQtyOnHand.IsReadOnly = true;
                txtItemQtyReserved.IsReadOnly = true;
                // set buttons up
                btnChangeImage.IsEnabled = false;
                btnChangeImage.Visibility = Visibility.Hidden;
                btnSaveItem.Visibility = Visibility.Collapsed;
                btnBack.Content = "Back";
            }
            else if (action == "edit")
            {
                txtItemName.IsReadOnly = true; // Primary keys usually shouldn't be edited
                btnSaveItem.Content = "Update Item";
                btnBack.Content = "Cancel";
            }

        }


        

        /// <summary>
        /// Creator: Random Dev
        /// Created: 04/13/2026
        /// Summary: Takes a byte array and converts it to an image to be displayed on the page.
        /// https://stackoverflow.com/questions/9564174/convert-byte-array-to-image-in-wpf
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/13/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private static BitmapImage LoadImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/08/2026
        /// Summary: SaveItemClickEvent
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/13/2026
        /// What was Changed: added if statement to only run if name is add item, will add edit item functionality later.
        /// </summary>
        private void btnSaveItem_Click(object sender, RoutedEventArgs e)
        {
            bool isEdit = true;

            if (_action != null)
            {
                isEdit = (_action.Equals("edit"));
            }
            
            try
            {
                // check if item location selected
                if (cmbItemLocation.SelectedItem != null)
                {
                    ValidateItemInputs(isEdit);
                } else
                {
                    MessageBox.Show("You Need to Select an Item Location!", "Reset", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                DataDomain.Item itemData = new DataDomain.Item()
                {
                    ItemID = txtItemName.Text,
                    ItemTypeID = (cmbItemType.SelectedItem).ToString(),
                    ItemLocationID = 
                    int.Parse((cmbItemLocation.SelectedItem).ToString()),
                    AvgValue = string.IsNullOrWhiteSpace(txtAvgValue.Text) ? (decimal?)null : decimal.Parse(txtAvgValue.Text),
                    Weight = decimal.Parse(txtItemWeight.Text),
                    QtyOnHand = int.Parse(txtItemQtyOnHand.Text),
                    QtyReserved = int.Parse(txtItemQtyReserved.Text),
                    IsFragile = chkIsFragile.IsChecked ?? false
                };

                // Handle Image
                string imagePathNoImage = "pack://application:,,,/Images/BlankImage(NoImageSelected)/noimage.png";
                if (imgItem.Source != null && !imgItem.Source.ToString().Equals(imagePathNoImage))
                {
                    string itemImagePath = imgItem.Source.ToString();
                    if (itemImagePath.StartsWith("file:///"))
                    {
                        Uri imageUri = new Uri(itemImagePath);
                        itemData.ItemImage = System.IO.File.ReadAllBytes(imageUri.LocalPath);
                    }
                    else if (isEdit)
                    {
                        if (_oldItem != null)
                        {
                            itemData.ItemImage = _oldItem.ItemImage;
                        }
                    }
                }
                else if (isEdit)
                {
                    if (_oldItem != null)
                    {
                        itemData.ItemImage = _oldItem.ItemImage;
                    }
                }

                if (!isEdit)
                {
                    _itemManager.AddNewItem(itemData);
                    MessageBox.Show("Item added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    if (_oldItem != null)
                    {
                        if (_itemManager.UpdateItemByID(_oldItem.ItemID, _oldItem, itemData))
                        {
                            MessageBox.Show("Item updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }

                NavigationService.Navigate(new ViewInventory());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save item: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/08/2026
        /// Summary: Checks inputs in checkboxes making sure they are suitable for adding an item to the inventory. If any checks fail, a message box will pop up alerting the user.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/08/2026
        /// What was Changed: Initial Creation
        /// </summary
        private void ValidateItemInputs(bool isEdit = false)
        {
            List<DataDomain.Item> items = null;
            // check item name null or empty
            if (txtItemName.Text == null || txtItemName.Text.Trim() == "")
            {
                throw new ApplicationException("Please enter a item name.");

            }

            try
            {
                items = _itemManager.GetAllItems();
            }
            catch (ApplicationException ex)
            {

                throw new ApplicationException("Failed to get list of items." + ex);
            }
            // check if item name already exists
            // check if item name already exists (skip if editing same item)
            if (!isEdit)
            {
                foreach (DataDomain.Item item in items)
                {
                    if (item.ItemID == txtItemName.Text)
                    {
                        throw new ApplicationException("An item with that name already exists. Please choose a different name.");
                    }
                }
            }



            //check item type selected
            if (cmbItemType.SelectedIndex == -1)
            {
                throw new ApplicationException("Please select an item type.");
            }

            // check if qty on hand is null or empty string
            if (txtItemQtyOnHand.Text == null || txtItemQtyOnHand.Text.Trim() == "")
            {
                throw new ApplicationException("Please enter a quantity on hand.");
            }


            // check if avg value is a valid double and greater than 0
            try
            {
                string avgValueString = txtAvgValue.Text;
                double avgValueTrue = double.Parse(avgValueString);
                if (avgValueTrue < 0)
                {
                    
                    txtAvgValue.Text = "";
                    throw new ApplicationException("Average value must be greater than 0.");
                }
            }
            catch (Exception ex)
            {
                txtAvgValue.Text = "";
                throw new ApplicationException("Please enter a valid double for average value.");
            }

            // check if weight is a valid double and greater than 0
            try
            {
                string weightString = txtItemWeight.Text;
                double weightTrue = double.Parse(weightString);
                if (weightTrue < 0)
                {
                    
                    txtItemWeight.Text = "";
                    throw new ApplicationException("Weight must be greater than 0.");
                }
            }
            catch (Exception ex)
            {

                
                txtItemWeight.Text = "";
                throw new ApplicationException("Please enter a valid double for weight.");
            }

            // check if qtyOnHand is a valid integer and greater than 0
            try
            {
                string qtyOnHandString = txtItemQtyOnHand.Text;
                int qtyOnHandTrue = int.Parse(qtyOnHandString);
                if (qtyOnHandTrue < 0)
                {
                    txtItemQtyOnHand.Text = "";
                    throw new ApplicationException("Quantity on hand must be greater than 0.");
                }
            }
            catch (Exception ex)
            {


                txtItemQtyOnHand.Text = "";
                throw new ApplicationException("Please enter a valid integer for quantity on hand.");
            }

            // check if qtyReserved is a valid integer and greater than 0
            try
            {
                string qtyReservedString = txtItemQtyReserved.Text;
                int qtyReservedTrue = int.Parse(qtyReservedString);
                if (qtyReservedTrue < 0)
                {

                    txtItemQtyReserved.Text = "";
                    throw new ApplicationException("Quantity reserved must be greater than 0.");
                }
            }
            catch (Exception ex)
            {


                txtItemQtyReserved.Text = "";
                throw new ApplicationException("Please enter a valid integer for quantity reserved.");
            }

            // check if qtyReserved is a less than qtyOnHand 
            try
            {
                string qtyReservedString = txtItemQtyReserved.Text;
                string qtyOnHandString = txtItemQtyOnHand.Text;
                int qtyReservedTrue = int.Parse(qtyReservedString);
                int qtyOnHandTrue = int.Parse(qtyOnHandString);
                if (qtyReservedTrue > qtyOnHandTrue)
                {

                    txtItemQtyReserved.Text = "";
                    throw new ApplicationException("Quantity reserved must be less than or equal to quantity on hand.");
                }
            }
            catch (Exception ex)
            {


                txtItemQtyReserved.Text = "";
                throw new ApplicationException("Please enter a valid integer for quantity reserved.");
            }

            return ;
        }

        // https://stackoverflow.com/questions/10315188/open-file-dialog-and-select-a-file-using-wpf-controls-and-c-sharp
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/11/2026
        /// Summary: Opens file explorer for user to select an image for the item.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/11/2026
        /// What was Changed: Initial Creation
        /// </summary
        private void btnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            // Create OpenFileDialog 
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

            // Set filter for file extension and default file extension 
            dlg.DefaultExt = ".png";
            dlg.Filter = "JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg";

            // Display OpenFileDialog by calling ShowDialog method 
            Nullable<bool> result = dlg.ShowDialog();

            // Get the selected file name and display in a TextBox 
            if (result == true)
            {
                // Open document 
                string filename = dlg.FileName;
                imgItem.Source = new BitmapImage(new Uri(filename));
            }
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 04/13/2026
        /// Summary: Redirects user back to inventory page.
        /// Future Updates: Pass in filter and sort options to inventory page so that when user goes back, they don't lose their place in the inventory list.
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/13/2026
        /// What was Changed: Initial Creation
        /// </summary
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            var inventoryPage = new ViewInventory();
            NavigationService.Navigate(inventoryPage);
        }
    }
}
