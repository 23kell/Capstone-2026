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
using WpfPresentation.Pages;

namespace WpfPresentation
{
    /// <summary>
    /// Interaction logic for AddEditUserAccount.xaml
    /// </summary>
    public partial class AddEditUserAccount : Page
    {
        IUserManager _userManager;
        RoleManager _roleManager;
        bool _isEdit;
        UserVM _accessToken;
        MainWindow _parent;

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/27/2026
        /// Summary: Constructor for AddEditUserAccount. When no user is logged in, page is opened in "create mode"
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public AddEditUserAccount(MainWindow parent)
        {
            InitializeComponent();
            _userManager = new UserManager();
            _roleManager = new RoleManager();
            _accessToken = new UserVM();
            _isEdit = false;
            _parent = parent;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/27/2026
        /// Summary: Constructor for AddEditUserAccount. When user is logged in, this page is opened in "edit mode"
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public AddEditUserAccount(MainWindow parent, UserVM accessToken)
        {
            InitializeComponent();
            _userManager = new UserManager();
            _accessToken = accessToken;
            _isEdit = true;
            _parent = parent;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Handles the logic necessary for when the user clicks the submit button
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Setup
            string givenName = txtGivenName.Text.Trim();
            string familyName = txtFamilyName.Text.Trim();
            string zipCode = txtZipCode.Text.Trim();
            string streetAddress = txtStreetAddress.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            string password = "";
            string confirmPassword = "";

            lblGivenNameError.Text = "";
            lblFamilyNameError.Text = "";
            lblZipCodeError.Text = "";
            lblEmailError.Text = "";
            lblPhoneNumberError.Text = "";
            lblPasswordError.Text = "";
            lblConfirmPasswordError.Text = "";
            lblStreetAddressError.Text = "";
            // Resets font size of error labels if they can shrink due to long error messages
            lblGivenNameError.FontSize = 15;
            lblFamilyNameError.FontSize = 15;
            lblPhoneNumberError.FontSize = 15;
            lblZipCodeError.FontSize = 15;
            lblStreetAddressError.FontSize = 15;


            try
            {
                // HashSha256 can throw exceptions
                if (pwdPassword.Password.Trim().Length > 0)

                {
                    if (pwdPassword.Password.Trim().Length > 0)
                    {
                        password = _userManager.HashSha256(pwdPassword.Password);
                    }

                    // Only deal with confirming password in create mode
                    if (!_isEdit)
                    {
                        if (pwdConfirmPassword.Password.Trim().Length > 0)
                        {
                            confirmPassword = _userManager.HashSha256(pwdConfirmPassword.Password);
                        }
                    }
                }
            }
            // Shouldn't ever be called, but just in case
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Please enter a password");
                return;
            }

            bool valid = ValidateUserInput(givenName, familyName, zipCode, email, phoneNumber, password, confirmPassword, streetAddress);

            if (valid)
            {
                // Construct UserAccount object
                User user = new User()
                {
                    GivenName = givenName,
                    FamilyName = familyName,
                    ZipCode = zipCode,
                    Email = email,
                    PhoneNumber = _userManager.CleanPhone(phoneNumber),
                    StreetAddress = streetAddress,
                };

                // Call methods to create account or edit account depending on _isEdit
                if (_isEdit)
                {
                    EditAccount(user, password);
                }
                else
                {
                    CreateAccount(user, password);
                }
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Runs through all validation checks to determine if user input is valid.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private bool ValidateUserInput(string givenName, string familyName, string zipCode, string email, string phoneNumber, string password, string confirmPassword, string streetAddress)
        {
            bool valid = true;

            // Validate fields
            if (givenName.Length == 0)
            {
                valid = false;
                lblGivenNameError.Text = "Given Name field is required.";
            }
            else if (!_userManager.ValidateInputIsOnlyLetters(givenName))
            {
                valid = false;
                lblGivenNameError.FontSize = 10;
                lblGivenNameError.Text = "Given Name field is invalid (Valid characters are \"A-Z\", \".\", \"_\", \"'\", and spaces)";
            }

            if (familyName.Length == 0)
            {
                valid = false;
                lblFamilyNameError.Text = "Family Name field is required.";
            }
            else if (!_userManager.ValidateInputIsOnlyLetters(familyName))
            {
                valid = false;
                lblFamilyNameError.FontSize = 10;
                lblFamilyNameError.Text = "Family Name field is invalid (Valid characters are \"A-Z\", \".\", \"_\", \"'\", and spaces)";
            }

            if (zipCode.Length == 0)
            {
                valid = false;
                lblZipCodeError.Text = "Zip Code field is required.";
            }
            else if (!_userManager.IsValidZipCode(zipCode))
            {
                valid = false;
                lblZipCodeError.FontSize = 10;
                lblZipCodeError.Text = "Invalid ZIP Code format (Valid formats are \"12345\" or \"12345-6789\")";
            }

            if (password.Length == 0)
            {
                valid = false;
                lblPasswordError.Text = "Password is required.";
            }
            // Only deal with confirm password in create mode
            else if (!_isEdit)
            {
                if (confirmPassword.Length == 0)
                {
                    valid = false;
                    lblConfirmPasswordError.Text = "You must confirm your password.";
                }
                else if (!ConfirmPasswordsMatch(password, confirmPassword))
                {
                    valid = false;
                    lblConfirmPasswordError.Text = "Passwords do not match.";
                }
            }

            try
            {
                if (email.Length == 0)
                {
                    valid = false;
                    lblEmailError.Text = "Email field is reqired.";
                }
                else if (!_userManager.ValidateEmail(email))
                {
                    valid = false;
                    lblEmailError.Text = "Email is invalid.";
                }
                else if (_userManager.IsDuplicateEmail(email))
                {
                    if (_isEdit)
                    {
                        // When editing, the user should be able to enter their own email without setting off any errors.
                        if ((!email.Equals(_accessToken.Email)))
                        {
                            valid = false;
                            lblEmailError.Text = "Email is already in use.";
                        }
                    }
                    else
                    {
                        valid = false;
                        lblEmailError.Text = "Email is already in use.";
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException == null)
                {
                    MessageBox.Show(ex.Message);
                }
                else
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                valid = false;
                lblEmailError.Text = ex.Message;
            }

            // Validate phone number if field is not empty (since phone number is optional)
            if (phoneNumber.Length != 0)
            {
                if (_userManager.CleanPhone(phoneNumber).Length != 10)
                {
                    valid = false;
                    lblPhoneNumberError.FontSize = 10;
                    lblPhoneNumberError.Text = "Phone number is invalid. Please enter only 10 digits. (ex: 111 111 1111)";
                }
            }

            return valid;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Checks whether the password and confirm password match, returning true if so.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private bool ConfirmPasswordsMatch(string password, string confirmPassword)
        {
            return password.Equals(confirmPassword);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Calls the manager method for editing a userAccount
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void EditAccount(User editedAccount, string passwordHash)
        {
            bool result = false;

            try
            {
                if (_userManager.AuthenticateUser(editedAccount.Email, pwdPassword.Password))
                {
                    result = _userManager.EditAccount(editedAccount, _accessToken.UserID);
                }
                else
                {
                    lblPasswordError.Text = "Incorrect password";
                }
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

            if (result)
            {
                MessageBox.Show("Changes Saved!");
                _parent._accessToken = _userManager.LoginUser(editedAccount.Email, pwdPassword.Password);
                NavigationService?.Navigate(new HomePage());
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Calls the manager method for creating a userAccount
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void CreateAccount(User newAccount, string passwordHash)
        {
            bool result = false;
            try
            {
                result = _userManager.CreateAccount(newAccount, passwordHash) != "";
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                } else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (result)
            {
                MessageBox.Show("Successfully created account!");
                _parent._accessToken = _userManager.LoginUser(newAccount.Email, pwdPassword.Password);
                NavigationService?.Navigate(new HomePage());
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/4/2026
        /// Summary: Changes the text if opened in edit mode
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
           if (_isEdit)
            {
                lblAddEditUserTitle.Text = "EDIT ACCOUNT";
                btnSubmit.Content = "Save Changes";
                txtGivenName.Text = _accessToken.GivenName;
                txtFamilyName.Text = _accessToken.FamilyName;
                txtZipCode.Text = _accessToken.ZipCode;
                txtEmail.Text = _accessToken.Email;
                txtStreetAddress.Text = _accessToken.StreetAddress;
                txtPhoneNumber.Text = StylizePhoneNumber(_accessToken.PhoneNumber);
                lblConfirmPassword.Visibility = Visibility.Collapsed;
                pwdConfirmPassword.Visibility = Visibility.Collapsed;
                lblPassword.Text = "Enter Current Password*";
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/11/2026
        /// Summary: Stylizes the phone number output so it's not just a wall of numbers
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/11/2026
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
        /// Creator: Celeste Brammer
        /// Created: 2/11/2026
        /// Summary: Handles clicking the cancel button
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/11/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            // If editing account, take user to home page when cancelling
            if (_isEdit)
            {
                NavigationService?.Navigate(new HomePage());
            }
            else
            {
                _parent.FeatureFrame.Navigate(new LoginPage(_parent));
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/11/2026
        /// Summary: Calls the submit button's click event when pressing the enter key
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/11/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void Page_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                btnSubmit_Click(sender, e);
            }
        }
    }
}
