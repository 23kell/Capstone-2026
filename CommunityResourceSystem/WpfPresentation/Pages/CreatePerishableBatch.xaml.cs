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
using LogicLayer;
using LogicLayerInterfaces;
using Xceed.Wpf.Toolkit.PropertyGrid;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-13
    /// Summary: Code for View Create and Edit a Perishable Batch Page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-13
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class CreatePerishableBatch : Page
    {
        private IBatchManager _batchManager;
        private IPerishableLocationManager _locationManager;
        private List<string> _locationTypes;
        private List<int> _locationIDs;
        private PerishableBatch _batch;
        private PerishableBatch _oldBatch;
        private int _batchID;
        private bool isEditMode;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Default constructor for creating a perishable batch
        ///          Sets isEditMode to false
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        public CreatePerishableBatch()
        {
            InitializeComponent();

            isEditMode = false;
            _batchID = 0;
            _batchManager = new BatchManager();
            _locationManager = new PerishableLocationManager();
            _locationTypes = new List<string>();
            _batch = new PerishableBatch();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Takes in an int used to find the PerishableBatch
        ///          Sets isEditMode to true
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        public CreatePerishableBatch(int batchID)
        {
            InitializeComponent();

            isEditMode = true;
            _batchID = batchID;
            _batchManager = new BatchManager();
            _locationManager = new PerishableLocationManager();
            _locationTypes = new List<string>();
            _batch = new PerishableBatch();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Loads the combo boxes if isEditMode is true 
        ///          preload the data from the PerishableBatchID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComboBoxes();

            if (isEditMode)
            {
                PopulateData();
                txtTitle.Text = "Edit Perishable Batch: " + _oldBatch.PerishableBatchID;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Creates a new PerishableBatch if isEditMode is false
        ///          Otherwise update the PerishableBatch
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (isEditMode)
            {
                UpdateBatch();
            }
            else
            {
                AddBatch();
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Returns the user to the previous page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            GoBack();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Updates the storage type below the storage id combo box
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void cmbLocationID_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbLocationID.SelectedIndex < 0)
            {
                return;
            }
            int index = cmbLocationID.SelectedIndex;

            txtLocationType.Text = _locationTypes[index];
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Loads the combo boxes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadComboBoxes()
        {
            try
            {
                // Perishable Item Types
                cmbItemType.ItemsSource = _batchManager.GetPerishableItemTypeIDs();
                cmbItemType.SelectedIndex = 0;

                // Storage Location
                var locations = _locationManager.GetPerishableLocationVMs();

                _locationIDs = locations.Where(l => l.PerishableItemTypeID == null)
                                                     .Select(l => l.PerishableLocationID)
                                                     .OrderBy(l => l).ToList();
                _locationTypes = locations.Select(l => l.PerishableLocationTypeID).ToList();
                if (_locationIDs.Any())
                {
                    cmbLocationID.ItemsSource = _locationIDs;
                }
                else
                {
                    cmbLocationID.ItemsSource = new string[] { "No Available Location" };
                }
                cmbLocationID.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Fills out the input boxes with the PerishableBatch's data
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PopulateData()
        {
            try
            {
                _oldBatch = _batchManager.GetPerishableBatchByID(_batchID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }

            if (_oldBatch == null)
            {
                GoBack();
            }

            cmbLocationID.ItemsSource = _locationIDs.Prepend(_oldBatch.PerishableLocationID);

            cmbItemType.SelectedItem = _oldBatch.PerishableItemTypeID;
            cmbLocationID.SelectedItem = _oldBatch.PerishableLocationID;
            txtDescription.Text = _oldBatch.Description;
            txtItemCount.Text = _oldBatch.ItemCount.ToString();
            dpExpiration.Text = _oldBatch.ExpirationDate.ToString();
            txtWeight.Text = _oldBatch.Weight.ToString();
            chkFragile.IsChecked = _oldBatch.Fragile;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Validate the users input returns true by default
        ///          returns false if any errors exist
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private bool ValidateInput()
        {
            bool isValid = true;

            if (cmbItemType.SelectedIndex < 0)
            {
                MessageBox.Show("Something went wrong please select another Item Type.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
            }
            else if (cmbLocationID.SelectedIndex < 0)
            {
                MessageBox.Show("Something went wrong please select another Storage Location.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
            }
            else if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Description is required.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                txtDescription.Focus();
            }
            else if (txtDescription.Text.Length > 100)
            {
                MessageBox.Show("Description must be less than 100 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                txtDescription.Focus();
            }
            else if (string.IsNullOrWhiteSpace(txtItemCount.Text))
            {
                MessageBox.Show("Item count is required.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                txtItemCount.Focus();
            }
            else if (!Int32.TryParse(txtItemCount.Text, out int itemCount) ||
                    itemCount <= 0)
            {
                MessageBox.Show("Item count must be a whole posotive number.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                txtItemCount.Focus();
            }
            else if (string.IsNullOrWhiteSpace(dpExpiration.Text))
            {
                MessageBox.Show("Expirate Date is required.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                dpExpiration.Focus();
            }
            else if (!DateOnly.TryParse(dpExpiration.Text, out DateOnly date) ||
                    date <= DateOnly.FromDateTime(DateTime.Now))
            {
                MessageBox.Show("Expirate Date must be a date in the future.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                dpExpiration.Focus();
            }
            else if (string.IsNullOrWhiteSpace(txtWeight.Text))
            {
                MessageBox.Show("Weight is required.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                txtWeight.Focus();
            }
            else if (!Decimal.TryParse(txtWeight.Text, out decimal weight) ||
                    weight <= 0)
            {
                MessageBox.Show("Weight must be a whole posotive number.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                isValid = false;
                txtWeight.Focus();
            }
            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Attempts to add the perishable batch to the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void AddBatch()
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                BuildBatch();
                int newID = _batchManager.AddPerishableBatch(this._batch);
                PerishableBatch batch = _batchManager.GetPerishableBatchByID(newID);

                if (batch != null)
                {
                    MessageBox.Show("Perishable batch was successfully added.");
                    GoBack();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Attempts to update the perishable batch to the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void UpdateBatch()
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                BuildBatch();
                bool wasUpdated = _batchManager.EditPerishableBatch(_batch);

                if (wasUpdated)
                {
                    MessageBox.Show($"Perishable batch {_batch.PerishableBatchID} was successfully updated.");
                    GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Creates the batch to be updated or created.
        ///          Using the user inputs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BuildBatch()
        {
            string locationID = cmbLocationID.SelectedItem.ToString();

            _batch.PerishableItemTypeID = cmbItemType.SelectedItem.ToString();
            _batch.PerishableLocationID = Int32.Parse(cmbLocationID.SelectedItem.ToString());
            _batch.Description = txtDescription.Text;
            _batch.ItemCount = Int32.Parse(txtItemCount.Text);
            _batch.ExpirationDate = DateTime.Parse(dpExpiration.Text);
            _batch.Weight = Decimal.Parse(txtWeight.Text);
            _batch.Fragile = (bool)chkFragile.IsChecked;

            if (_oldBatch != null)
            {
                _batch.PerishableBatchID = _oldBatch.PerishableBatchID;
                _batch.DateObtained = _oldBatch.DateObtained;
                _batch.Active = _oldBatch.Active;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Returns the user to the list page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Initial Creation
        /// </summary>
        private void GoBack()
        {
            var listPage = new ViewInventory();
            NavigationService.Navigate(listPage);
        }
    }
}
