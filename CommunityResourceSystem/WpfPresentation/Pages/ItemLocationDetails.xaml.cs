using System;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Camren Munn
    /// Created: 2026-04-23
    /// Summary: Code for the Item Location Details page.
    ///          Loads and displays all details for a single
    ///          ItemLocationVM by ID.
    /// Last Updated By: Camren Munn
    /// Last Updated: 2026-04-23
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ItemLocationDetails : Page
    {
        IItemLocationManager _locationManager;
        int _itemLocationID;

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Constructor that accepts the selected location's ID
        ///          and an existing manager instance passed from the list page
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationDetails(int itemLocationID, IItemLocationManager locationManager)
        {
            InitializeComponent();
            _itemLocationID = itemLocationID;
            _locationManager = locationManager;
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Loads the location details when the page is navigated to
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadLocationDetails();
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Retrieves the ItemLocationVM by ID and populates
        ///          all fields on the page. Shows a message box if the
        ///          location could not be found or retrieval fails.
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadLocationDetails()
        {
            try
            {
                ItemLocationVM location = _locationManager.GetItemLocationVMByID(_itemLocationID);

                if (location == null)
                {
                    MessageBox.Show("Item location not found.", "Not Found",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                txtLocationID.Text = location.ItemLocationID.ToString();
                txtLocationType.Text = location.ItemLocationTypeID;
                txtStorageSize.Text = location.StorageSize?.ToString("N2") ?? "N/A";
                txtMaxWeight.Text = location.MaxWeight?.ToString("N2") ?? "N/A";
                txtIsFull.Text = location.IsFull ? "Yes" : "No";
                txtActive.Text = location.Active ? "Yes" : "No";

                txtItemID.Text = location.ItemID ?? "None";
                txtCurrentWeight.Text = location.CurrentWeight > 0 ? location.CurrentWeight.ToString("N2") : "None";
                txtStorageAvailable.Text = location.MaxWeight.HasValue
                    ? location.StorageAvailable.ToString("N2")
                    : "N/A";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Navigates back to the ViewItemLocations page
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}