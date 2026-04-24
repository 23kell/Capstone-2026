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
    /// Summary: Code for the Perishable Location Details page.
    ///          Loads and displays all details for a single
    ///          PerishableLocationVM by ID.
    /// Last Updated By: Camren Munn
    /// Last Updated: 2026-04-23
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class PerishableLocationDetails : Page
    {
        IPerishableLocationManager _locationManager;
        int _perishableLocationID;

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Constructor that accepts the selected location's ID
        ///          and an existing manager instance passed from the list page
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationDetails(int perishableLocationID, IPerishableLocationManager locationManager)
        {
            InitializeComponent();
            _perishableLocationID = perishableLocationID;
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
        /// Summary: Retrieves the PerishableLocationVM by ID and populates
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
                PerishableLocationVM location = _locationManager.GetPerishableLocationVMbyID(_perishableLocationID);

                if (location == null)
                {
                    MessageBox.Show("Perishable location not found.", "Not Found",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                txtLocationID.Text = location.PerishableLocationID.ToString();
                txtLocationType.Text = location.PerishableLocationTypeID;
                txtStorageSize.Text = location.StorageSize?.ToString("N2") ?? "N/A";
                txtMaxWeight.Text = location.MaxWeight?.ToString("N2") ?? "N/A";
                txtIsFull.Text = location.IsFull ? "Yes" : "No";
                txtActive.Text = location.Active ? "Yes" : "No";

                txtItemType.Text = location.PerishableItemTypeID ?? "None";
                txtItemCount.Text = location.ItemCount > 0 ? location.ItemCount.ToString() : "None";
                txtCurrentWeight.Text = location.CurrentWeight > 0 ? location.CurrentWeight.ToString("N2") : "None";
                txtStorageAvailable.Text = location.MaxWeight.HasValue
                    ? location.StorageAvailable.ToString("N2")
                    : "N/A";
                txtExpirationDate.Text = location.ExpirationDate.HasValue
                    ? location.ExpirationDate.Value.ToShortDateString()
                    : "None";

                if (location.TempLog != null && location.TempLog.Count > 0)
                {
                    lstTempLog.ItemsSource = location.TempLog;
                }
                else
                {
                    lstTempLog.Items.Add("No temperature logs recorded.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Navigates back to the ViewPerishableLocations page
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