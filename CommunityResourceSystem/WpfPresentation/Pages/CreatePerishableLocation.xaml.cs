using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;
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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-29
    /// Summary: Code for Create and Edit page for 
    /// Perishable Storage Locations
    /// Last Updated By: Camren Munn
    /// Last Updated: 2026-04-23
    /// What Was Changed: Added initial temperature input handling in create mode
    /// </summary>
    public partial class CreatePerishableLocation : Page
    {
        IPerishableLocationManager _locationManager;
        PerishableLocationVM _currentLocation;
        bool isCreateMode;
        UserVM _accessToken;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-29
        /// Summary: Default constructor sets the mode to create
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-29
        /// What Was Changed: Initial Creation
        /// </summary>
        public CreatePerishableLocation(UserVM accessToken)
        {
            InitializeComponent();
            _locationManager = new PerishableLocationManager();
            isCreateMode = true;
            _accessToken = accessToken;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-02
        /// Summary: Constructor to pass in an PerishableLocation
        /// The PerishableLocation will fill out the form and be editable
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-02
        /// What Was Changed: Initital Creation
        /// </summary>
        public CreatePerishableLocation(PerishableLocationVM perishableLocation, IPerishableLocationManager perishableLocationManager)
        {
            InitializeComponent();
            _locationManager = perishableLocationManager;
            _currentLocation = perishableLocation;
            isCreateMode = false;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-29
        /// Summary: Hides components depending on if it's for create or edit
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Show/hide initial temperature field based on mode
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            FillComboBox();
            btnSave.IsDefault = true;

            if (isCreateMode)
            {
                cmbStatus.SelectedIndex = 0;
                cmbStatus.IsEnabled = false;
               // btnTempLog.IsEnabled = false;
                txtStoring.IsEnabled = false;
               // lstTempLog.IsEnabled = false;
                btnDelete.Visibility = Visibility.Collapsed;
                //lstTempLog.Items.Clear();
               // lblNoTempLog.Visibility = Visibility.Visible;
                lblStoring.Visibility = Visibility.Collapsed;
                txtStoring.Visibility = Visibility.Collapsed;

                // Show initial temperature field in create mode
                lblInitialTemp.Visibility = Visibility.Visible;
                txtInitialTemp.Visibility = Visibility.Visible;
            }
            else
            {
                lblStoring.Visibility = Visibility.Visible;
                txtStoring.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
               // btnTempLog.IsEnabled = true;
                txtStoring.IsEnabled = true;
                txtStoring.IsEnabled = false;

                // Hide initial temperature field in edit mode
                lblInitialTemp.Visibility = Visibility.Collapsed;
                txtInitialTemp.Visibility = Visibility.Collapsed;

                if (_currentLocation.PerishableItemTypeID == null ||
                    _currentLocation.PerishableItemTypeID.Replace(" ", "") == "")
                {
                    txtStoring.Text = "N/A";
                }
                else
                {
                    txtStoring.Text = _currentLocation.PerishableItemTypeID;
                }

                cmbPerishableType.SelectedItem = cmbPerishableType.Items
                                                    .OfType<PerishableLocationType>()
                                                    .FirstOrDefault(type => type.PerishableLocationTypeID == _currentLocation.PerishableLocationTypeID);

                txtSize.Text = _currentLocation.StorageSize.ToString();
                txtMaxWeight.Text = _currentLocation.MaxWeight.ToString();
                if (!_currentLocation.IsFull)
                {
                    cmbStatus.SelectedIndex = 0;
                }
                else
                {
                    cmbStatus.SelectedIndex = 1;
                }
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-29
        /// Summary: Saves the changes made on the form
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-02
        /// What Was Changed: Added EditStorageLocation if isCreateMode is false
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (isCreateMode)
            {
                AddStorageLocation();
            }
            else
            {
                EditStorageLocation();
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-29
        /// Summary: Loads cmbPerishableType with the ids from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-29
        /// What Was Changed: Initial Creation
        /// </summary>
        private void FillComboBox()
        {
            IPerishableLocationTypeManager typeManager = new PerishableLocationTypeManager();

            try
            {
                cmbPerishableType.ItemsSource = typeManager.GetPerishableLocationTypes()
                                                            .Prepend(new PerishableLocationType()
                                                            {
                                                                PerishableLocationTypeID = "Select a type"
                                                            });

                cmbPerishableType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-29
        /// Summary: Sends the form information to the manager to 
        /// Create a new storage location
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Added initial temperature log on create
        /// </summary>
        private void AddStorageLocation()
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                _currentLocation = new PerishableLocationVM()
                {
                    PerishableLocationTypeID = cmbPerishableType.Text,
                    IsFull = false,
                    MaxWeight = decimal.Parse(txtMaxWeight.Text),
                    StorageSize = decimal.Parse(txtSize.Text),
                    Active = true
                };

                int newID = _locationManager.AddPerishableLocation(_currentLocation);

                if (newID != 0)
                {
                    // Log the initial temperature if one was provided
                    if (!txtInitialTemp.Text.IsNullOrEmpty())
                    {
                        double initialTemp = double.Parse(txtInitialTemp.Text);
                        _locationManager.AddTemperatureLog(newID, _accessToken.UserID, initialTemp);
                    }

                    MessageBox.Show("Your location was successfully added.");
                    NavigationService?.GoBack();
                }
                else
                {
                    MessageBox.Show("There was an error trying to add your storage location.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-02
        /// Summary: Sends the form information to the manager to 
        /// Update the current storage location
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-02
        /// What Was Changed: Initial Creation
        /// </summary>
        private void EditStorageLocation()
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                _currentLocation.PerishableLocationTypeID = cmbPerishableType.Text;
                _currentLocation.MaxWeight = decimal.Parse(txtMaxWeight.Text);
                _currentLocation.StorageSize = decimal.Parse(txtSize.Text);

                if (cmbStatus.SelectedIndex == 0)
                {
                    _currentLocation.IsFull = false;
                }
                else if (cmbStatus.SelectedIndex == 1)
                {
                    _currentLocation.IsFull = true;
                }

                if (_locationManager.EditPerishableLocation(_currentLocation))
                {
                    MessageBox.Show("Your storage location was successfully updated.");
                    NavigationService?.GoBack();
                }
                else
                {
                    MessageBox.Show("Your storage location failed to updated.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-29
        /// Summary: Validates the Users input to 
        /// make sure everything is filled out
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-29
        /// What Was Changed: Initial Creation
        /// </summary>
        private bool ValidateInput()
        {
            bool isValid = true;

            if (cmbPerishableType.SelectedIndex < 1)
            {
                cmbPerishableType.Focus();
                isValid = false;
                MessageBox.Show("Please select a storage location type.");
            }
            else if (cmbStatus.SelectedIndex < 0)
            {
                cmbStatus.Focus();
                isValid = false;
                MessageBox.Show("Please reselect a status type.");
            }
            else if (txtSize.Text.IsNullOrEmpty())
            {
                txtSize.Focus();
                isValid = false;
                MessageBox.Show("Please enter a storage size.");
            }
            else if (txtMaxWeight.Text.IsNullOrEmpty())
            {
                txtMaxWeight.Focus();
                isValid = false;
                MessageBox.Show("Please enter a max weight.");
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Camern Munn
        /// Created: 2026-01-29
        /// Summary: Blocks a user from pressing space
        /// or pasting code
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-29
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BlockSpaceAndPaste(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
                e.Handled = true;

            if (e.Key == Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                e.Handled = true;

            if (e.Key == Key.Insert && (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                e.Handled = true;
        }

        /// <summary>
        /// Creator: Camern Munn
        /// Created: 2026-01-29
        /// Summary: Restricts the users input to numbers only
        /// and a size of (9.2) decimal
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-29
        /// What Was Changed: Initial Creation
        /// </summary>
        private void NumbersOnly(object sender, TextCompositionEventArgs e)
        {
            TextBox tb = sender as TextBox;

            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c) && c != '.')
                {
                    e.Handled = true;
                    break;
                }

                if (c == '.' && tb.Text.Contains('.'))
                {
                    e.Handled = true;
                    return;
                }

                if (c == '.' && tb.SelectionStart == 0)
                {
                    e.Handled = true;
                    return;
                }

                if (tb.Text.Contains('.'))
                {
                    int indexOfDot = tb.Text.IndexOf('.');
                    int digitsAfterDot = tb.Text.Length - indexOfDot - 1;

                    if (tb.SelectionStart > indexOfDot && digitsAfterDot >= 2)
                    {
                        e.Handled = true;
                        return;
                    }
                }

                if (c != '.')
                {
                    if (!tb.Text.Contains('.'))
                    {
                        if (tb.Text.Length >= 7)
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                    else
                    {
                        int indexOfDot = tb.Text.IndexOf('.');
                        if (tb.SelectionStart <= indexOfDot && indexOfDot >= 8)
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-01-29
        /// Summary: Blocks the user from right clicking on the textbox
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-29
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BlockRightClick(object sender, MouseButtonEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb != null)
            {
                tb.ContextMenu = null;
                e.Handled = true;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-29
        /// Summary: Returns the user to the page before
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-29
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (isCreateMode)
            {
                MessageBoxResult conformationWindow = MessageBox.Show
                (
                    "Are you sure you want to cancel adding this storage location?",
                    "Confirm Cancelation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (conformationWindow == MessageBoxResult.Yes)
                {
                    NavigationService?.GoBack();
                }
            }
            else
            {
                MessageBoxResult conformationWindow = MessageBox.Show
                (
                    "Are you sure you want to cancel your changes?",
                    "Confirm Cancelation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (conformationWindow == MessageBoxResult.Yes)
                {
                    NavigationService?.GoBack();
                }
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-03
        /// Summary: Sends a request to deactivate
        /// the PerishableLocation from the database
        /// Last Updated: 2026-02-24
        /// What Was Changed: Changed it so a user can only deactivate locations with no items in them
        /// </summary>
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult conformationWindow = MessageBox.Show
            (
                "Are you sure you want to deactivate this perishable storage location.",
                "Confirm Deactivation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (conformationWindow != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (!String.IsNullOrWhiteSpace(_currentLocation.PerishableItemTypeID))
                {
                    MessageBox.Show("Can not deactivate a storage location with items still inside.");
                    return;
                }
                int id = _currentLocation.PerishableLocationID;
                if (_locationManager.DeactivatePerishableLocation(id))
                {
                    MessageBox.Show("This storage location was successfully deactivated.");
                    NavigationService?.GoBack();
                }
                else
                {
                    MessageBox.Show("This storage location couldn't be deactived.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }
    }
}