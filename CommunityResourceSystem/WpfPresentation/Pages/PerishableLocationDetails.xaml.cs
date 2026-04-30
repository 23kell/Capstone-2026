using System;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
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
    /// Last Updated By: Edward McKeown
    /// Last Updated: 2026-04-27
    /// What Was Changed: CRS gold-standard pass — added explicit private modifier
    ///                   to _locationManager and _perishableLocationID class fields
    ///                   per project convention; replaced MessageBox-and-swallow
    ///                   catch block in LoadLocationDetails with the professor-
    ///                   mandated pattern catch (Exception ex) { throw ex; } —
    ///                   exception is now propagated rather than displayed and
    ///                   discarded; removed unused using LogicLayer; (only
    ///                   LogicLayerInterfaces is actually referenced — the
    ///                   IPerishableLocationManager interface); retargeted all
    ///                   single-value field assignments from txt*.Text (TextBox)
    ///                   to lbl*.Content (Label) to match the new two-column Label
    ///                   readout XAML layout — preserved Camren's null-safety and
    ///                   numeric formatting (N2 fallbacks); added human-readable
    ///                   booleans for the Active and IsFull fields ("Active"/
    ///                   "Inactive" and "Full"/"Not Full" instead of "Yes"/"No");
    ///                   renamed txtIsFull -> lblIsFull (was lblFull-style
    ///                   shorthand in the old XAML — kept full IsFull naming for
    ///                   consistency with the model property); preserved Temperature
    ///                   Log ListBox population logic verbatim (lstTempLog).
    /// </summary>
    public partial class PerishableLocationDetails : Page
    {
        private IPerishableLocationManager _locationManager;
        private int _perishableLocationID;

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Constructor that accepts the selected location's ID
        ///          and an existing manager instance passed from the list page.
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
        /// Summary: Loads the location details when the page is navigated to.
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
        ///          all Label controls and the Temperature Log ListBox on
        ///          the page. Shows a message box if the location could not
        ///          be found; rethrows any data-access exceptions per the
        ///          professor-mandated catch pattern.
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// Last Updated By: Edward McKeown
        /// Last Updated: 2026-04-27
        /// What Was Changed: Replaced txt*.Text assignments with lbl*.Content
        ///                   to match the new Label-based XAML layout; switched
        ///                   IsFull / Active to human-readable strings ("Full"/
        ///                   "Not Full", "Active"/"Inactive"); replaced MessageBox-
        ///                   and-swallow catch with professor-mandated catch
        ///                   (Exception ex) { throw ex; }.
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

                lblLocationID.Content = location.PerishableLocationID.ToString();
                lblLocationType.Content = location.PerishableLocationTypeID;
                lblStorageSize.Content = location.StorageSize?.ToString("N2") ?? "N/A";
                lblMaxWeight.Content = location.MaxWeight?.ToString("N2") ?? "N/A";
                lblIsFull.Content = location.IsFull ? "Full" : "Not Full";
                lblActive.Content = location.Active ? "Active" : "Inactive";

                lblItemType.Content = location.PerishableItemTypeID ?? "None";
                lblItemCount.Content = location.ItemCount > 0
                    ? location.ItemCount.ToString()
                    : "None";
                lblCurrentWeight.Content = location.CurrentWeight > 0
                    ? location.CurrentWeight.ToString("N2")
                    : "None";
                lblStorageAvailable.Content = location.MaxWeight.HasValue
                    ? location.StorageAvailable.ToString("N2")
                    : "N/A";
                lblExpirationDate.Content = location.ExpirationDate.HasValue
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
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Navigates back to the ViewPerishableLocations page.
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