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
using DataDomain;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-02
    /// Summary: Code for details of ItemLocations page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-02
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ItemLocationDetails : Page
    {
        private IItemLocationManager _itemLocationManager;
        private ItemLocationVM _itemLocation;
        private int _itemLocationID;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-02
        /// Summary: Constructor to pass in a IItemLocationManger
        ///          and an Id
        /// will be used to check roles
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationDetails(IItemLocationManager itemLocationManager, int itemLocationID)
        {
            InitializeComponent();
            _itemLocationManager = itemLocationManager;
            _itemLocationID = itemLocationID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-02
        /// Summary: When the page loads try to get the ItemLocation from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _itemLocation = _itemLocationManager.GetItemLocationVMByID(_itemLocationID);
                DisplayInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-02
        /// Summary: navigates the user back to the previous page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.FeatureFrame.GoBack();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-02
        /// Summary: Displays the info from the ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayInfo() 
        {
            if (_itemLocation == null)
            {
                return;
            }

            if (!String.IsNullOrEmpty(_itemLocation.ItemID))
            {
                lblItemID.Content = _itemLocation.ItemID;
            }

            lblStorageType.Content = _itemLocation.ItemLocationTypeID;
            lblStorageAvailable.Content = _itemLocation.StorageAvailable + " (lbs.)";
            lblCurrentWeight.Content = _itemLocation.CurrentWeight + " (Volume)";
            lblMaxWeight.Content = _itemLocation.MaxWeight + " (lbs.)";
            lblStorageSize.Content = _itemLocation.StorageSize + " (lbs.)";
            lblFull.Content = _itemLocation.IsFull ? "Full" : "Not Full";
            lblActive.Content = _itemLocation.Active ? "Active" : "Inactive";
        }
    }
}
