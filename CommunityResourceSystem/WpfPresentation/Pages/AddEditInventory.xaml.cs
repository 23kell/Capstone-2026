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
using static System.Net.Mime.MediaTypeNames;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Asle Hagen
    /// Created: 04/08/2026
    /// Summary: Page to view item details, add items, and update items.
    /// Last Updated By: Asle Hagen
    /// Last Updated: 04/08/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public partial class AddEditInventory : Page
    {

        private IItemManager _itemManager;
        private IItemLocationManager _itemLocationManager;

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/08/2026
        /// Summary: Generic constructor, mostly for testing.
        /// Last Updated By: Asle Hagen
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
        /// Creator: Asle Hagen
        /// Created: 04/08/2026
        /// Summary: Generic constructor, mostly for testing.
        /// Last Updated By: Asle Hagen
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
        /// Creator: Asle Hagen
        /// Created: 04/08/2026
        /// Summary: Gets itemtypeids, puts them in a list of strings, and loops through that list to add options to the cmbItemTypes.
        /// Last Updated By: Asle Hagen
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
        /// Creator: Asle Hagen
        /// Created: 04/08/2026
        /// Summary: AddEditInventory to add item.
        /// Last Updated By: Asle Hagen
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





        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/08/2026
        /// Summary: Constuctor that creates page for edit or view based on action.
        /// Last Updated By: Asle Hagen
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

            // Load item info into boxes 
            txtItemName.Text = item.ItemID;
            // ai code
            ComboBoxItem itemType = new ComboBoxItem();
            itemType.Content = item.ItemTypeID;
            cmbItemType.Items.Add(itemType);
            cmbItemType.SelectedItem = itemType;
            ComboBoxItem itemLocation = new ComboBoxItem();
            itemLocation.Content = item.ItemLocationID;
            cmbItemLocation.Items.Add(itemLocation);
            cmbItemLocation.SelectedItem = itemLocation;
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
                btnSaveItem.Content = "Edit Item";
                btnBack.Content = "Back";



            }


        }

        /// <summary>
        /// Creator: Random Dev
        /// Created: 04/13/2026
        /// Summary: Takes a byte array and converts it to an image to be displayed on the page.
        /// https://stackoverflow.com/questions/9564174/convert-byte-array-to-image-in-wpf
        /// Last Updated By: Asle Hagen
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
        /// Creator: Asle Hagen
        /// Created: 04/08/2026
        /// Summary: SaveItemClickEvent
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/13/2026
        /// What was Changed: added if statement to only run if name is add item, will add edit item functionality later.
        /// </summary>
        private void btnSaveItem_Click(object sender, RoutedEventArgs e)
        {
            if (btnSaveItem.Content.Equals("Add Item"))
            {
                DataDomain.Item itemToAdd = null;
                try
                {
                    ValidateItemInputs();
                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message);
                    
                }
                // Create item object from inputs
                try
                {
                    itemToAdd = new DataDomain.Item()
                    {
                        ItemID = txtItemName.Text,
                        ItemTypeID = ((ComboBoxItem)cmbItemType.SelectedItem).Content.ToString(),

                        ItemLocationID = int.Parse(((ComboBoxItem)cmbItemLocation.SelectedItem).Content.ToString()),
                        AvgValue = decimal.Parse(txtAvgValue.Text),
                        Weight = decimal.Parse(txtItemWeight.Text),
                        QtyOnHand = int.Parse(txtItemQtyOnHand.Text),
                        QtyReserved = int.Parse(txtItemQtyReserved.Text),

                        ItemImage = null
                    };

                    if ((bool)chkIsFragile.IsChecked)
                    {
                        itemToAdd.IsFragile = true;
                    }

                    // value returned by source tostring when app has the blank image loaded
                    string imagePathNoImage = "pack://application:,,,/Images/BlankImage(NoImageSelected)/noimage.png";

                        // if not default image, convert to byte array and add to item
                    if (!imgItem.Source.Equals(imagePathNoImage))
                    {
                        string itemImagePath = imgItem.Source.ToString();
                        Uri imageUri = new Uri(itemImagePath);
                        byte[] itemImage = System.IO.File.ReadAllBytes(imageUri.LocalPath);
                        itemToAdd.ItemImage = itemImage;
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Failed to create item successfully");
                    return;
                }

                // add item to database
                try
                {
                    _itemManager.AddNewItem(itemToAdd);
                    MessageBox.Show("Item added successfully!");
                    var inventoryPage = new ViewInventory();
                    NavigationService.Navigate(inventoryPage);
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Failed to add item to database." + ex);
                }
            }
        }

        /// <summary>
        /// Creator: Asle Hagen
        /// Created: 04/08/2026
        /// Summary: Checks inputs in checkboxes making sure they are suitable for adding an item to the inventory. If any checks fail, a message box will pop up alerting the user.
        /// Last Updated By: Asle Hagen
        /// Last Updated: 04/08/2026
        /// What was Changed: Initial Creation
        /// </summary
        private void ValidateItemInputs()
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
            foreach (DataDomain.Item item in items)
            {
                if (item.ItemID == txtItemName.Text)
                {
                    throw new ApplicationException("An item with that name already exists. Please choose a different name.");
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
        /// Creator: Asle Hagen
        /// Created: 04/11/2026
        /// Summary: Opens file explorer for user to select an image for the item.
        /// Last Updated By: Asle Hagen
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
        /// Creator: Asle Hagen
        /// Created: 04/13/2026
        /// Summary: Redirects user back to inventory page.
        /// Future Updates: Pass in filter and sort options to inventory page so that when user goes back, they don't lose their place in the inventory list.
        /// Last Updated By: Asle Hagen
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
