using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.IO.Packaging;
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
    /// Creator: Ryan VandenBerg
    /// Created: 03/03/2026
    /// Summary: Page used to add or edit sponsor information. 
    ///          The page will determine whether it is in add or edit mode based on the constructor used to create the page.
    /// Last Updated By: Ryan VandenBerg
    /// Last Updated: 03/03/2026
    /// What was Changed: Initial Creation.
    /// </summary>
    public partial class AddEditSponsorPage : Page
    {
        private ISponsorManager _sponsorManager;
        private string _userID;
        private string _sponsorID;
        private Sponsor _oldSponsor;
        private HashSet<string> _changedFields;
        private bool _isEditMode;

        public string UserId
        {
            set { _userID = value; }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: constructor for the add sponsor page.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        public AddEditSponsorPage()
        {
            InitializeComponent();
            _sponsorManager = new SponsorManager();
            _userID = null;
            _changedFields = new HashSet<string>();
            _isEditMode = false;
            _sponsorID = null;

            CreateMode();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: constructor for the edit sponsor page.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        public AddEditSponsorPage(string sponsorID)
        {
            InitializeComponent();
            _sponsorManager = new SponsorManager();
            _changedFields = new HashSet<string>();
            _isEditMode = true;
            _sponsorID = sponsorID;

            EditMode();
            LoadData();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: constructor for the add sponsor page.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void CreateMode()
        {
            txtPageTitle.Text = "Add New Sponsor";
            this.Title = "Create Sponsor";

            btnSubmit.Content = "Create Sponsor";
            btnSubmit.Background = new SolidColorBrush(Color.FromRgb(40, 167, 69));
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: constructor for the edit sponsor page.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void EditMode()
        {
            txtPageTitle.Text = "Update Sponsor";
            this.Title = "Update Sponsor";

            btnSubmit.Content = "Save Changes";
            btnSubmit.Background = new SolidColorBrush(Color.FromRgb(70, 130, 180));
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: this method loads the sponsor data into the form fields when in edit mode.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void LoadData()
        {
            try
            {
                _oldSponsor = _sponsorManager.GetSponsorByID(_sponsorID);
                _userID = _oldSponsor.UserID;
                PopulateData();
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "Sponsor Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading sponsor data:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: this method populates the form fields with the existing sponsor data when in edit mode.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void PopulateData()
        {
            if (_oldSponsor == null)
            {
                return;
            }

            txtName.Text = _oldSponsor.Name;
            txtContactPerson.Text = _oldSponsor.ContactPerson;
            txtContactEmail.Text = _oldSponsor.ContactEmail;
            txtContactPhone.Text = _oldSponsor.ContactPhone;
            txtNotes.Text = _oldSponsor.Notes;
            txtDescription.Text = _oldSponsor.Description;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: this method tracks changes to form fields when in edit mode so that only modified fields will be updated in the database.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void Field_Changed(object sender, EventArgs e)
        {
            if (_isEditMode)
            {
                var control = sender as Control;
                if (control != null)
                {
                    _changedFields.Add(control.Name);
                }
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: this method creates a new sponsor record in the database when in add mode 
        ///          and updates the existing sponsor record when in edit mode. It also includes error handling for both operations.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (_isEditMode)
            {
                UpdateSponsor();
            }
            else
            {
                CreateSponsor();
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method creates a new sponsor record in the database using the data entered in the form fields. 
        ///          It also includes error handling for validation errors, database errors, and unexpected exceptions.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void CreateSponsor()
        {
            if (string.IsNullOrWhiteSpace(_userID))
            {
                MessageBox.Show(
                    "Invalid user. Please re-login and try again.",
                    "Session Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            try
            {
                var sponsor = new Sponsor
                {
                    UserID = _userID,
                    Name = txtName.Text.Trim(),
                    ContactPerson = txtContactPerson.Text.Trim(),
                    ContactEmail = txtContactEmail.Text.Trim(),
                    ContactPhone = txtContactPhone.Text.Trim(),
                    Notes = txtNotes.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var result = _sponsorManager.CreateSponsor(sponsor);

                MessageBox.Show(
                    $"Sponsor '{result.Name}' created successfully \n\nID: {result.SponsorID}",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                var detailPage = new SponsorDetailPage(result.SponsorID);
                this.NavigationService.Navigate(detailPage);
            }
            catch (ValidationException vex)
            {
                MessageBox.Show(
                    $"Validation Error:\n\n{vex.Message}",
                    "Validation Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Operation Error:\n\n{ioex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method updates an existing sponsor record in the database using the data entered in the form fields.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void UpdateSponsor()
        {
            if (string.IsNullOrWhiteSpace(_userID))
            {
                MessageBox.Show(
                    "Invalid user. Please re-login and try again.",
                    "Session Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            try
            {
                var updatedSponsor = new Sponsor
                {
                    SponsorID = _sponsorID,
                    UserID = _userID,
                    Name = txtName.Text.Trim(),
                    ContactPerson = txtContactPerson.Text.Trim(),
                    ContactEmail = txtContactEmail.Text.Trim(),
                    ContactPhone = txtContactPhone.Text.Trim(),
                    Notes = txtNotes.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };
                var result = _sponsorManager.UpdateSponsor(_oldSponsor, updatedSponsor);
                MessageBox.Show(
                    $"Sponsor '{updatedSponsor.Name}' updated successfully \n\nID: {updatedSponsor.SponsorID}",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                var detailPage = new SponsorDetailPage(_sponsorID);
                this.NavigationService.Navigate(detailPage);
            }
            catch (ValidationException vex)
            {
                MessageBox.Show(
                    $"Validation Error:\n\n{vex.Message}",
                    "Validation Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                if (ioex.Message.Contains("concurrency"))
                {
                    MessageBox.Show(
                        "This sponsor record has been modified by another user. Please reload and try again.",
                        "Concurrency Conflict",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    LoadData();
                }
                else
                {
                    MessageBox.Show(
                        $"Error:\n\n{ioex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: this method creates a new sponsor record in the database when in add mode 
        ///          and updates the existing sponsor record when in edit mode. It also includes error handling for both operations.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 03/03/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (_isEditMode && _changedFields.Count > 0)
            {
                var result = MessageBox.Show(
                    "You have unsaved changes. Are you sure you want to cancel?",
                    "Confirm Cancel",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }
            else if (!_isEditMode)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to cancel? All entered data will be lost.",
                    "Confirm Cancel",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }

            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }
    }
}
