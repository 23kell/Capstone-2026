using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-02
    /// Summary: Code for details of PerishableLocation page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-02
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class PerishableLocationDetails : Page
    {
        private IPerishableLocationManager _perishableLocationManager;
        private PerishableLocationVM _perishableLocation;
        private int _perishableLocationID;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-02
        /// Summary: Constructor to pass in a IPerishableLocationManager
        ///          and an id
        /// will be used to check roles
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationDetails(IPerishableLocationManager perishableLocationManager, int perishableLocationID)
        {
            InitializeComponent();
            _perishableLocationManager = perishableLocationManager;
            _perishableLocationID = perishableLocationID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-02
        /// Summary: When the page loads try to get the PerishableLocation from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _perishableLocation = _perishableLocationManager.GetPerishableLocationVMbyID(_perishableLocationID);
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
        /// Summary: Displays the info from the PerishableLocationVM
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayInfo()
        {
            if (_perishableLocation == null)
            {
                return;
            }

            if (!String.IsNullOrEmpty(_perishableLocation.PerishableItemTypeID))
            {
                lblItemID.Content = _perishableLocation.PerishableItemTypeID;
            }

            lblStorageType.Content = _perishableLocation.PerishableLocationTypeID;
            lblStorageAvailable.Content = _perishableLocation.StorageAvailable + " (lbs.)";
            lblItemCount.Content = _perishableLocation.ItemCount;
            lblExpirationDate.Content = _perishableLocation.ExpirationDate.HasValue ? _perishableLocation.ExpirationDate : "None";
            lblCurrentWeight.Content = _perishableLocation.CurrentWeight + " (lbs.)";
            lblMaxWeight.Content = _perishableLocation.MaxWeight + " (lbs.)";
            lblStorageSize.Content = _perishableLocation.StorageSize + " (Volume)";
            lblFull.Content = _perishableLocation.IsFull ? "Full" : "Not Full";
            lblActive.Content = _perishableLocation.Active ? "Active" : "Inactive";

            if (_perishableLocation.TempLog.Any())
            {
                datTempLogs.ItemsSource = _perishableLocation.TempLog.Select(x => x.ToString() + "°F");
            }
            else
            { 
                grdTempLogs.Visibility = Visibility.Collapsed;
            }
        }
    }
}
