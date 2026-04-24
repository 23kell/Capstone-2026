using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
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
    /// Creator:    Celeste Brammer
    /// Created:    3/5/2026
    /// Summary:    UI page for creating and editing a referral
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/5/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public partial class CreateReferralRecord : Page
    {
        UserVM _accessToken;
        IReferralManager _referralManager;
        IUserManager _userManager;
        Referral _newReferral;
        Referral? _referralToEdit;
        bool _editing;
        List<ServiceProvider> _providers;

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Constructor for the CreateReferralRecord page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public CreateReferralRecord(UserVM accessToken)
        {
            _accessToken = accessToken;
            _referralManager = new ReferralManager();
            _userManager = new UserManager();
            _editing = false;
            _newReferral = new Referral();

            InitializeComponent();

            PopulateServiceProviderList();
            PopulatePriorityList();
        }



        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Constructor for the CreateReferralRecord page when editing
        ///             an existing referral
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public CreateReferralRecord(UserVM accessToken, Referral referralToEdit)
        {
            _accessToken = accessToken;
            _referralManager = new ReferralManager();
            _userManager = new UserManager();
            _referralToEdit = referralToEdit;
            _editing = true;
            _newReferral = new Referral();

            InitializeComponent();

            PopulateServiceProviderList();
            PopulatePriorityList();
            PrepopulateFields();
            lblPageTitle.Text = "Edit Referral";
            btnSubmit.Content = "Save Changes";
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Populates the text boxes and comboboxes before editing
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void PrepopulateFields()
        {
            if (_referralToEdit != null)
            {
                ServiceProvider? currentProvider = null;
                foreach (ServiceProvider provider in _providers)
                {
                    if (provider.ProviderID.Equals(_referralToEdit.ProviderID))
                    {
                        currentProvider = provider;
                    }
                }

                if (currentProvider != null)
                {
                    for (int i = 0; i < _providers.Count; i++)
                    {
                        if (_providers[i].OrganizationName.Equals(currentProvider.OrganizationName))
                        {
                            cboProvider.SelectedIndex = i + 1;
                            break;
                        }
                    }
                }

                if (_referralToEdit.Priority.Equals("Low"))
                {
                    cboPriority.SelectedIndex = 0;
                }
                else if (_referralToEdit.Priority.Equals("Urgent"))
                {
                    cboPriority.SelectedIndex = 2;
                }

                if (_referralToEdit.PreferredContactMethod.Equals("phone"))
                {
                    cboContactMethod.SelectedIndex = 2;
                }
                else if (_referralToEdit.PreferredContactMethod.Equals("email"))
                {
                    cboContactMethod.SelectedIndex = 1;
                }

                txtReferralTitle.Text = _referralToEdit.Title;
                txtReferralDescription.Text = _referralToEdit.Description;
                txtGivenName.Text = _referralToEdit.ReferredGivenName;
                txtFamilyName.Text = _referralToEdit.ReferredFamilyName;
                txtPhone.Text = StylizePhoneNumber(_referralToEdit.ReferredPhone);
                txtEmail.Text = _referralToEdit.ReferredEmail;
                txtConsiderations.Text = _referralToEdit.Considerations;

                if (_referralToEdit.IsSenior)
                {
                    chkSenior.IsChecked = true;
                }
                if (_referralToEdit.IsVeteran)
                {
                    chkVeteran.IsChecked = true;
                }
                if (_referralToEdit.HasDisability)
                {
                    chkDisability.IsChecked = true;
                }
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 3/6/2026
        /// Summary: Stylizes the phone number output
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/6/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private string StylizePhoneNumber(string? phoneNumber)
        {
            string output = "";
            if (phoneNumber != null)
            {
                string firstPart = "(" + phoneNumber.Substring(0, 3) + ") ";
                string secondPart = phoneNumber.Substring(3, 3) + "-" + phoneNumber.Substring(6, 4);
                output = firstPart + secondPart;
            }
            return output;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Populates the cboPriority with priorities
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void PopulatePriorityList()
        {
            cboPriority.Items.Clear();
            List<string> priorities = new List<string>()
            {
                "Low",
                "Normal",
                "Urgent",
            };

            foreach (string priority in priorities)
            {
                cboPriority.Items.Add(priority);
            }

            cboPriority.SelectedIndex = 1;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Populates the cboProvider with service provider names
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void PopulateServiceProviderList()
        {
            _providers = new List<ServiceProvider>();
            try
            {
                _providers = new ServiceProviderManager().GetAllServiceProviders();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);

                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }

            foreach (ServiceProvider provider in _providers)
            {
                cboProvider.Items.Add(provider.OrganizationName);
            }
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Handles logic for clicking the submit button
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            _newReferral = new Referral();
            bool valid = false;
            valid = Validate();

            if (valid)
            {
                _newReferral.UserID = _accessToken.UserID;
                _newReferral.ProviderID = GetSelectedProviderID();
                _newReferral.Title = txtReferralTitle.Text;
                _newReferral.Description = txtReferralDescription.Text;
                _newReferral.Priority = cboPriority.SelectedItem.ToString();
                _newReferral.ReferredGivenName = txtGivenName.Text;
                _newReferral.ReferredFamilyName = txtFamilyName.Text;
                _newReferral.ReferredEmail = txtEmail.Text.Trim().Length == 0 ? "" : txtEmail.Text;
                _newReferral.ReferredPhone = txtPhone.Text.Trim().Length == 0 ? "" : _userManager.CleanPhone(txtPhone.Text);
                switch (cboContactMethod.SelectedIndex)
                {
                    case 1:
                        _newReferral.PreferredContactMethod = "email";
                        break;

                    case 2:
                        _newReferral.PreferredContactMethod = "phone";
                        break;

                    default:
                        _newReferral.PreferredContactMethod = "";
                        break;
                }
                _newReferral.Considerations = txtConsiderations.Text;
                _newReferral.IsVeteran = chkVeteran.IsChecked.Value;
                _newReferral.IsSenior = chkSenior.IsChecked.Value;
                _newReferral.HasDisability = chkDisability.IsChecked.Value;

                if (_editing)
                {
                    if (Update())
                    {
                        MessageBox.Show("Successfully updated referral information!");
                        NavigationService.Navigate(new HomePage(_accessToken));
                    }
                }
                else
                {
                    int id = Create();
                    if (id != -1)
                    {
                        MessageBox.Show("Successfully created referral!");
                        NavigationService.Navigate(new HomePage(_accessToken));
                    }
                }
            }
            else
            {
                MessageBox.Show("One or more fields are invalid", "Unable to Save Referral");
            }
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Converts selected provider name to its ID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private string GetSelectedProviderID()
        {
            string selected = cboProvider.SelectedItem.ToString();
            string id = "";

            foreach (ServiceProvider provider in _providers)
            {
                if (selected.Equals(provider.OrganizationName))
                {
                    id = provider.ProviderID;
                }
            }
            return id;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Handles logic for updating a referral
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private bool Update()
        {
            bool result = false;

            try
            {
                // referralToEdit can never be null here
                result = _referralManager.UpdateReferral(_newReferral, _referralToEdit.ReferralID);
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }

            return result;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Handles logic for creating a new referral
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private int Create()
        {
            int id = -1;
            try
            {
                id = _referralManager.AddReferral(_newReferral);
            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            return id;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Calls validator logic from the managers
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private bool Validate()
        {
            bool valid = true;

            txtConsiderationsError.Text = "";
            txtEmailError.Text = "";
            txtFamilyNameError.Text = "";
            txtGivenNameError.Text = "";
            txtPhoneError.Text = "";
            txtProviderError.Text = "";
            txtReferralDescriptionError.Text = "";
            txtReferralTitleError.Text = "";

            const int maxTitleLength = 200;
            const int maxDescriptionLength = 1000;
            const int maxNameLength = 100;

            if (txtReferralTitle.Text.Trim().Length <= 0)
            {
                valid = false;
                txtReferralTitleError.Text = "Title cannot be blank";
            }
            else if (txtReferralTitle.Text.Length > maxTitleLength)
            {
                valid = false;
                txtReferralTitleError.Text = "Title cannot exceed 200 characters";
            }

            if (txtReferralDescription.Text.Length > maxDescriptionLength)
            {
                valid = false;
                txtReferralDescriptionError.Text = "Description cannot exceed 1,000 characters";
            }

            if (txtGivenName.Text.Trim().Length <= 0)
            {
                valid = false;
                txtGivenNameError.Text = "Given Name cannot be blank";
            }
            else if (txtGivenName.Text.Length > maxNameLength)
            {
                valid = false;
                txtGivenNameError.Text = "Given Name cannot exceed 200 characters";
            }
            else if (!_userManager.ValidateInputIsOnlyLetters(txtGivenName.Text))
            {
                valid = false;
                txtGivenNameError.Text = "Please only use letters and spaces";
            }

            if (txtFamilyName.Text.Trim().Length <= 0)
            {
                valid = false;
                txtFamilyNameError.Text = "Family Name cannot be blank";
            }
            else if (txtFamilyName.Text.Length > maxNameLength)
            {
                valid = false;
                txtFamilyNameError.Text = "Family Name cannot exceed 200 characters";
            }
            else if (!_userManager.ValidateInputIsOnlyLetters(txtFamilyName.Text))
            {
                valid = false;
                txtFamilyNameError.Text = "Please only use letters and spaces";
            }

            if (cboContactMethod.Text == "E-Mail" && txtEmail.Text.Trim().Length <= 0)
            {
                valid = false;
                txtEmailError.Text = "E-Mail cannot be blank if it is the preferred contact method";
            }
            else if (cboContactMethod.Text == "Phone" && txtPhone.Text.Trim().Length <= 0)
            {
                valid = false;
                txtPhoneError.Text = "Phone number cannot be blank if it is the preferred contact method";
            }
            else if (txtEmail.Text.Trim().Length <= 0 && txtPhone.Text.Trim().Length <= 0)
            {
                valid = false;
                txtEmailError.Text = "You must enter either an E-Mail address or phone number";
                txtPhoneError.Text = "You must enter either an E-Mail address or phone number";
            }
            else
            {
                if (txtEmail.Text.Trim().Length > 0 && !_userManager.ValidateEmail(txtEmail.Text.Trim()))
                {
                    valid = false;
                    txtEmailError.Text = "Invalid E-Mail pattern";
                }
                if (txtPhone.Text.Trim().Length > 0 && _userManager.CleanPhone(txtPhone.Text).Length != 10)
                {
                    valid = false;
                    txtPhoneError.Text = "Phone number is invalid. Please enter only 10 digits. (ex: 111 111 1111)";
                }
            }

            if (txtConsiderations.Text.Length > maxDescriptionLength)
            {
                valid = false;
                txtConsiderationsError.Text = "Considerations text cannot exceed 1,000 characters";
            }

            if (cboProvider.SelectedIndex == 0)
            {
                valid = false;
                txtProviderError.Text = "Please select an available service provider";
            }



            return valid;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Cancels the referral addition when button is clicked
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to cancel? All entered information will be lost!", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result.Equals(MessageBoxResult.Yes))
            {
                NavigationService.Navigate(new HomePage(_accessToken));
            }
        }
    }
}
