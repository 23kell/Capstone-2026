using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;
// TODO: Add these using statements as needed:
// using DataDomain;
// using LogicLayerInterfaces;
// using LogicLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 02/22/2026
    /// Summary: A page for viewing all provider restrictions.
    /// Last Updated By: Lawson Brandenburg
    /// Last Updated: 02/22/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public partial class CreateOrEditProviderRestriction : Page
    {
        IProviderRestrictionManager _providerRestrictionManager;
        UserVM _accessToken;
        UserManager _userManager;
        ServiceProviderManager _serviceProviderManager;
        int _providerRestrictionID;
        ProviderRestriction _providerRestriction;
        bool _isEdit;
        // TODO: Add your manager interfaces here
        // Example:
        // private IAppointmentManager _appointmentManager;

        public CreateOrEditProviderRestriction(UserVM accessToken, IProviderRestrictionManager providerRestrictionManager)
        {
            _userManager = new UserManager();
            _serviceProviderManager = new ServiceProviderManager();
            _providerRestrictionManager = providerRestrictionManager;
            _providerRestriction = new ProviderRestriction();
            _accessToken = accessToken;
            _isEdit = false;
            InitializeComponent();

        }

        public CreateOrEditProviderRestriction(UserVM accessToken, IProviderRestrictionManager providerRestrictionManager, ProviderRestriction providerRestriction)
        {
            _userManager = new UserManager();
            _serviceProviderManager = new ServiceProviderManager();
            _providerRestrictionManager = providerRestrictionManager;
            _providerRestriction = providerRestriction;
            _accessToken = accessToken;
            _isEdit = true;
            InitializeComponent();
        }
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: The load event for the page.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/01/2026
        /// What was Changed: Added functionality for Modifying restrictions.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!_isEdit)
            {
                btnRestrictionAction.Content = "Add Restriction";
                fillRestrictionTypes();
                btnSearch.Visibility = Visibility.Visible;
                txtUserSearchBox.Visibility = Visibility.Visible;
                cmbProviderNames.Visibility = Visibility.Visible;
                lblProviderName.Visibility = Visibility.Visible;
                getAllProviders();
            }
            else
            {
                btnRestrictionAction.Content = "Save Changes";
                fillRestrictionTypes();
                fillUserInformation(_accessToken);
                cmbProviderNames.Visibility = Visibility.Hidden;
                lblProviderName.Visibility = Visibility.Hidden;
                btnSearch.Visibility = Visibility.Hidden;
                txtUserSearchBox.Visibility = Visibility.Hidden;
                txtAdditonalNotes.Text = _providerRestriction.AdditionalNotes;
                txtRestrictionReason.Text = _providerRestriction.RestrictionReason;
                if (_providerRestriction.RestrictionDuration == null)
                {
                    return;
                }
                else
                {
                    datePkrRestrictionDuration.Text = _providerRestriction.RestrictionDuration.ToString();
                }
            }
        }
        
        private void getAllProviders()
        {
            cmbProviderNames.Items.Clear();
            cmbProviderNames.ItemsSource = null;

            cmbProviderNames.ItemsSource = _serviceProviderManager
                .GetServiceProvidersByUserId(_accessToken.UserID);
            cmbProviderNames.DisplayMemberPath = "OrganizationName";
            cmbProviderNames.SelectedValuePath = "ProviderID";
        }

        /// Creator: Lawson Brandenburg
        /// Created: 03/01/2026
        /// Summary: A method for checking if the user can be sent back and is sent back if they can be.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/01/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void SendUserBack()
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: A method for filling fillings the combobox with all restriciton types.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/24/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void fillRestrictionTypes()
        {
            cmbRestrictionTypes.Items.Clear();
            cmbRestrictionTypes.ItemsSource = null;

            cmbRestrictionTypes.ItemsSource = _providerRestrictionManager.GetProviderRestrictionTypes();
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/25/2026
        /// Summary: A method for filling the grid with user information after a search.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/25/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void fillUserInformation(User user)
        {
            grdUserSearchResult.Visibility = Visibility.Visible;
            txtAccountStatus.Text = string.Empty;
            txtUserEmail.Text = string.Empty;
            txtUserID.Text = string.Empty;
            txtUserFullName.Text = string.Empty;
            txtUserID.Visibility = Visibility.Visible;
            lblUserID.Visibility = Visibility.Visible;
            lblAccountStatus.Visibility = Visibility.Visible;
            cmbRestrictionTypes.SelectedIndex = 0;

            txtUserFullName.Text = user.GivenName + " " + user.FamilyName;
            txtUserEmail.Text = user.Email;
            txtUserID.Text = user.UserID;
            if (user.IsActive)
            {
                txtAccountStatus.Text = "ACTIVE";
            }
            else
            {
                txtAccountStatus.Text = "INACTIVE";
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: The click event for searching for a user which finds a user by their email
        ///     and stores information about them for assigning the record.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/23/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            User user = null;
            string userEmail = txtUserSearchBox.Text;
            if (string.IsNullOrEmpty(userEmail)) 
            {
                MessageBox.Show("You must enter an email before searching.");
                return;
            }
            try
            {
                user = _userManager.GetUserByEmail(userEmail);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Something went wrong while getting user with that email. " + ex);
            }
            fillUserInformation(user);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/25/2026
        /// Summary: The main click event for create/modify which will check that input is valid
        ///     then attempt to construct and add the object ot the database.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/25/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnRestrictionAction_Click(object sender, RoutedEventArgs e)
        {
            bool inputComplete = ValidateInput();
            string providerID;
            if (!inputComplete) 
            {
                return;
            }
            try
            {
                if (!_isEdit)
                {
                    providerID = cmbProviderNames.SelectedValue.ToString();
                }
                else
                {
                    providerID = _providerRestriction.ProviderID;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("We could not find a provider linked to your account.");
                return;
            }

            if (!_isEdit && btnRestrictionAction.Content == "Add Restriction") 
            {
                ProviderRestriction newRestriction = new ProviderRestriction()
                {
                    AdditionalNotes = txtAdditonalNotes.Text,
                    RestrictionType = cmbRestrictionTypes.SelectedItem.ToString(),
                    RestrictionReason = txtRestrictionReason.Text,
                    ProviderID = providerID,
                    UserID = txtUserID.Text,
                };
                if(cmbRestrictionDuration.SelectedIndex == 0)
                {
                    newRestriction.RestrictionDuration = null;
                } else
                {
                    newRestriction.RestrictionDuration = DateTime.Parse(datePkrRestrictionDuration.Text);
                }
                try
                {
                    _providerRestrictionID = _providerRestrictionManager.AddProviderRestriction(newRestriction);
                }
                catch (Exception ex)
                {

                    MessageBox.Show("There was an error adding a provider restriction, " + ex);
                    return;
                }
                MessageBox.Show("Successfully added restriction record, returning you to previous page.");
                SendUserBack();
            } else
            {
                int rowsAffected = 0;
                ProviderRestriction updatedProviderRestriction = new ProviderRestriction()
                {
                    RestrictionID = _providerRestriction.RestrictionID,
                    AdditionalNotes = txtAdditonalNotes.Text,
                    RestrictionType = cmbRestrictionTypes.SelectedItem.ToString(),
                    RestrictionReason = txtRestrictionReason.Text,
                };
                if (cmbRestrictionDuration.SelectedIndex == 0)
                {
                    updatedProviderRestriction.RestrictionDuration = null;
                }
                else
                {
                    updatedProviderRestriction.RestrictionDuration = DateTime.Parse(datePkrRestrictionDuration.Text);
                }
                try
                {
                    rowsAffected = _providerRestrictionManager.ModifyProviderRestriction(updatedProviderRestriction);
                }
                catch (Exception ex)
                {

                    MessageBox.Show("There was an error modifying that provider restriction, " + ex);
                    return;
                }
                MessageBox.Show("Successfully changed a restriction record, returning you to previous page.");
                SendUserBack();
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: The click event for the cancel button, it calls the SendUserBack method.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/24/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnCancelRestriction_Click(object sender, RoutedEventArgs e)
        {
            SendUserBack();
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/27/2026
        /// Summary: A method for checking if all input fields are valid.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/27/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private bool ValidateInput()
        {
            bool inputSuccess;
            if (cmbRestrictionTypes.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a restriction type");
                inputSuccess = false;
                return inputSuccess;
            }
            if (txtUserSearchBox.Text.IsNullOrEmpty() && !_isEdit)
            {
                MessageBox.Show("You must select a user before creating a restriction record.");
                inputSuccess = false;
                return inputSuccess;
            }
            if (cmbRestrictionDuration.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a restriction duration");
                inputSuccess = false;
                return inputSuccess;
            }
            if (txtAdditonalNotes.Text.IsNullOrEmpty())
            {
                _providerRestriction.AdditionalNotes = "None";
            }
            if (txtRestrictionReason.Text.IsNullOrEmpty()) 
            {
                MessageBox.Show("Please enter a reason for the restriction.");
                inputSuccess = false;
                return inputSuccess;
            }
            if (datePkrRestrictionDuration.Text.IsNullOrEmpty() && cmbRestrictionDuration.SelectedIndex ==1)
            {
                MessageBox.Show("Please enter a duration for the restriction.");
                inputSuccess = false;
                return inputSuccess;
            }
            if (cmbRestrictionTypes.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a restriction type.");
                inputSuccess = false;
                return inputSuccess;
            }
            if (cmbRestrictionDuration.SelectedIndex == 1 && !IsValidDate(datePkrRestrictionDuration.Text))
            {
                MessageBox.Show("Please enter a valid date in the MM/DD/YYYY format.");
                inputSuccess = false;
                return inputSuccess;
            }
            inputSuccess = true;
            return inputSuccess;

        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/01/2026
        /// Summary: A method used for checking that the date entered into the 
        ///     date-time picker is valid.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 01/01/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private bool IsValidDate(string inputDate)
        {
            return DateTime.TryParseExact(
                inputDate,
                "MMM dd, yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedDate)
                && parsedDate.Date >= DateTime.Today;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/01/2026
        /// Summary: A method for checking when the selected index has changed
        ///     so that the date-time picker can be revealed if needed.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/01/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void cmbRestrictionDuration_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbRestrictionDuration.SelectedIndex == 0)
            {
                lblRestrictionDurationEntry.Visibility = Visibility.Hidden;
                datePkrRestrictionDuration.Visibility = Visibility.Hidden;
                return;
            }
            else if (cmbRestrictionDuration.SelectedIndex == 1)
            {
                lblRestrictionDurationEntry.Visibility = Visibility.Visible;
                datePkrRestrictionDuration.Visibility = Visibility.Visible;
                return;
            }
        }



        // TODO: Add additional event handlers for your controls here
        // Example:
        // private void cmbServiceType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        // {
        //     // Handle selection change
        // }
    }
}