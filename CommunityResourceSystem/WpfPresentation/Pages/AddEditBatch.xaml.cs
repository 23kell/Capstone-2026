using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 04/23/2026
    /// Summary: Code-behind for AddEditBatch page.
    /// </summary>
    public partial class AddEditBatch : Page
    {
        private IBatchManager _batchManager;
        private IPerishableLocationManager _locationManager;
        private PerishableBatch _batch;
        private PerishableBatch _oldBatch; // For updates
        private bool _isEditMode = false;
        private bool _isViewOnly = false;

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Default constructor for AddEditBatch
        /// </summary>
        public AddEditBatch()
        {
            InitializeComponent();
            _batchManager = new BatchManager();
            _locationManager = new PerishableLocationManager();
            _batch = new PerishableBatch()
            {
                ExpirationDate = DateTime.Now.AddDays(7),
                DateObtained = DateTime.Now
            };
            _isEditMode = false;
            LoadData();
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Overloaded constructor for AddEditBatch (Edit/View mode)
        /// </summary>
        public AddEditBatch(PerishableBatch batch, bool isViewOnly = false)
        {
            InitializeComponent();
            _batchManager = new BatchManager();
            _locationManager = new PerishableLocationManager();
            
            // Deep copy to preserve old values for update procedure
            _oldBatch = new PerishableBatch()
            {
                PerishableBatchID = batch.PerishableBatchID,
                PerishableItemTypeID = batch.PerishableItemTypeID,
                PerishableLocationID = batch.PerishableLocationID,
                ItemCount = batch.ItemCount,
                Description = batch.Description,
                ExpirationDate = batch.ExpirationDate,
                DateObtained = batch.DateObtained,
                Weight = batch.Weight,
                Fragile = batch.Fragile,
                Active = batch.Active
            };
            
            _batch = batch;
            _isEditMode = true;
            _isViewOnly = isViewOnly;
            LoadData();
            PopulateControls();
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Loads data and sets UI state
        /// </summary>
        private void LoadData()
        {
            try
            {
                var allBatches = _batchManager.GetAllPerishableBatches();
                var types = allBatches.Where(b => b.Active).Select(b => b.PerishableItemTypeID).Distinct().ToList();
                cmbItemType.ItemsSource = types;

                var locations = _locationManager.GetPerishableLocations();
                cmbLocation.ItemsSource = locations;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            txtTitle.Text = _isEditMode ? "Edit Batch" : "Add Batch";
            if (_isViewOnly) txtTitle.Text = "Batch Details";

            btnSave.Content = _isEditMode ? "Update Batch" : "Save Batch";
            if (_isViewOnly) btnSave.Visibility = Visibility.Collapsed;
            
            if (_isEditMode)
            {
                lblBatchID.Visibility = Visibility.Visible;
                txtBatchID.Visibility = Visibility.Visible;
                txtBatchID.Text = _batch.PerishableBatchID.ToString();
            }

            if (_isViewOnly)
            {
                cmbItemType.IsEnabled = false;
                cmbLocation.IsEnabled = false;
                txtItemCount.IsReadOnly = true;
                txtWeight.IsReadOnly = true;
                dtpExpiration.IsEnabled = false;
                dtpObtained.IsEnabled = false;
                chkFragile.IsEnabled = false;
                txtDescription.IsReadOnly = true;
            }

            if (!_isEditMode)
            {
                dtpExpiration.SelectedDate = _batch.ExpirationDate;
                dtpObtained.SelectedDate = _batch.DateObtained;
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Populates controls with batch data
        /// </summary>
        private void PopulateControls()
        {
            cmbItemType.Text = _batch.PerishableItemTypeID;
            cmbLocation.SelectedValue = _batch.PerishableLocationID;
            txtItemCount.Text = _batch.ItemCount.ToString();
            txtWeight.Text = _batch.Weight.ToString();
            dtpExpiration.SelectedDate = _batch.ExpirationDate;
            dtpObtained.SelectedDate = _batch.DateObtained;
            chkFragile.IsChecked = _batch.Fragile;
            txtDescription.Text = _batch.Description;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Handles the save button click event
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                PerishableBatch newBatchData = new PerishableBatch()
                {
                    PerishableItemTypeID = cmbItemType.Text,
                    PerishableLocationID = (int)cmbLocation.SelectedValue,
                    ItemCount = int.Parse(txtItemCount.Text),
                    Weight = decimal.Parse(txtWeight.Text),
                    ExpirationDate = dtpExpiration.SelectedDate ?? DateTime.Now,
                    DateObtained = dtpObtained.SelectedDate ?? DateTime.Now,
                    Fragile = chkFragile.IsChecked ?? false,
                    Description = txtDescription.Text
                };

                if (!_isEditMode)
                {
                    newBatchData.Active = true;
                    if (_batchManager.AddPerishableBatch(newBatchData) == 1)
                    {
                        MessageBox.Show("Batch successfully added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    newBatchData.PerishableBatchID = _batch.PerishableBatchID;
                    newBatchData.Active = _batch.Active;
                    if (_batchManager.EditPerishableBatch(newBatchData))
                    {
                        MessageBox.Show("Batch successfully updated.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

                NavigationService.Navigate(new ViewInventory());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving batch: " + ex.Message + "\n\nNote: This requires the corresponding stored procedures to exist in the database.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Validates user inputs
        /// </summary>
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(cmbItemType.Text))
            {
                MessageBox.Show("Please select or enter an item type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (cmbLocation.SelectedValue == null)
            {
                MessageBox.Show("Please select a location.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!int.TryParse(txtItemCount.Text, out _))
            {
                MessageBox.Show("Please enter a valid item count.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!decimal.TryParse(txtWeight.Text, out _))
            {
                MessageBox.Show("Please enter a valid weight.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Handles the cancel button click event
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ViewInventory());
        }
    }
}
