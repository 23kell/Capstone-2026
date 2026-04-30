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
    /// Summary: Code for the Item Location Details page.
    ///          Loads and displays all details for a single
    ///          ItemLocationVM by ID.
    /// Last Updated By: Camren Munn
    /// Last Updated: 2026-04-23
    /// What Was Changed: Initial Creation
    /// Last Updated By: Edward McKeown
    /// Last Updated: 2026-04-27
    /// What Was Changed: CRS gold-standard pass — added explicit private modifier
    ///                   to _locationManager and _itemLocationID class fields per
    ///                   project convention; replaced MessageBox-and-swallow catch
    ///                   block in LoadLocationDetails with the professor-mandated
    ///                   pattern catch (Exception ex) { throw ex; } — exception is
    ///                   now propagated rather than displayed and discarded; removed
    ///                   unused using LogicLayer; (only LogicLayerInterfaces is
    ///                   actually referenced — the IItemLocationManager interface);
    ///                   retargeted all field assignments from txt*.Text (TextBox)
    ///                   to lbl*.Content (Label) to match the new two-column Label
    ///                   readout XAML layout — preserved Camren's null-safety and
    ///                   numeric formatting (N2 fallbacks); added Hunter's human-
    ///                   readable booleans for the Active and Full fields ("Active"
    ///                   /"Inactive" and "Full"/"Not Full" instead of "Yes"/"No");
    ///                   added lblLocationID assignment (new field on the XAML —
    ///                   appears as the top-left row above Item).
    /// </summary>
    public partial class ItemLocationDetails : Page
    {
        private IItemLocationManager _locationManager;
        private int _itemLocationID;

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Constructor that accepts the selected location's ID
        ///          and an existing manager instance passed from the list page.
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
        /// Summary: Retrieves the ItemLocationVM by ID and populates
        ///          all Label controls on the page. Shows a message box
        ///          if the location could not be found; rethrows any
        ///          data-access exceptions per the professor-mandated
        ///          catch pattern.
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// Last Updated By: Edward McKeown
        /// Last Updated: 2026-04-27
        /// What Was Changed: Replaced txt*.Text assignments with lbl*.Content
        ///                   to match the new Label-based XAML layout; added
        ///                   lblLocationID for the new Location ID row;
        ///                   switched Active/Full to human-readable strings
        ///                   ("Active"/"Inactive", "Full"/"Not Full"); replaced
        ///                   MessageBox-and-swallow catch with professor-mandated
        ///                   catch (Exception ex) { throw ex; }.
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

                lblLocationID.Content = location.ItemLocationID.ToString();
                lblItemID.Content = location.ItemID ?? "No item stored";
                lblStorageType.Content = location.ItemLocationTypeID;
                lblMaxWeight.Content = location.MaxWeight?.ToString("N2") ?? "N/A";
                lblStorageSize.Content = location.StorageSize?.ToString("N2") ?? "N/A";

                lblStorageAvailable.Content = location.MaxWeight.HasValue
                    ? location.StorageAvailable.ToString("N2")
                    : "N/A";
                lblCurrentWeight.Content = location.CurrentWeight > 0
                    ? location.CurrentWeight.ToString("N2")
                    : "None";
                lblActive.Content = location.Active ? "Active" : "Inactive";
                lblFull.Content = location.IsFull ? "Full" : "Not Full";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Navigates back to the ViewItemLocations page.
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