using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/15/2026
    /// Summary: This class provides interaction logic for SectionUserDetailPage.xaml, 
    ///          displaying comprehensive details about a specific section user and their corresponding system profile.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 04/15/2026
    /// Changes: SectionUserDetailPage Initial Creation. Added dynamic user fetching.
    /// </summary>
    public partial class SectionUserDetailPage : Page
    {
        private SectionUser _sectionUser;
        private User _user;
        private readonly IUserManager _userManager; // Add standard logic layer interface

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Initializes the SectionUserDetailPage with the selected section user and their user profile.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Constructor Initial Creation. Instantiated UserManager.
        /// </summary>
        public SectionUserDetailPage(SectionUser sectionUser, User user = null)
        {
            InitializeComponent();
            _sectionUser = sectionUser ?? throw new ArgumentNullException(nameof(sectionUser));
            _user = user; // Passed user object if available from a previous lookup or logic execution
            _userManager = new UserManager(); // Initialize the logic manager
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for when the page loads. Populates the text fields with the section user's data. 
        ///          Fetches the user if they were not passed into the constructor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Added fetch logic call.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateSectionUserInfo();

            // Only fetch from the database if the user wasn't passed in previously
            if (_user == null && !string.IsNullOrWhiteSpace(_sectionUser.UserID))
            {
                FetchUserDetails();
            }

            if (_user != null)
            {
                PopulateUserInfo();
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Fetches the full user details using the Logic Layer based on the SectionUser's UserID.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void FetchUserDetails()
        {
            try
            {
                // Assumes your IUserManager has a GetUserById or SelectUserById method
                _user = _userManager.GetUser(_sectionUser.UserID);
            }
            catch (Exception ex)
            {
                // Display error but allow the section details to remain visible
                MessageBox.Show($"Failed to load underlying user profile details: {ex.Message}", 
                                "Data Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Populates the UI fields for the SectionUser model.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PopulateSectionUserInfo()
        {
            txtSectionID.Text = _sectionUser.SectionID;
            txtSectionUserID.Text = _sectionUser.UserID;
            txtLetterGrade.Text = _sectionUser.LetterGrade.ToString();
            txtCreatedAt.Text = _sectionUser.CreatedAt.ToString("MM/dd/yyyy");
            txtUpdatedAt.Text = _sectionUser.UpdatedAt.ToString("MM/dd/yyyy");
            txtSectionActive.Text = _sectionUser.Active ? "Yes" : "No";
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Populates the UI fields for the User model (if provided).
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void PopulateUserInfo()
        {
            txtGivenName.Text = _user.GivenName ?? "N/A";
            txtFamilyName.Text = _user.FamilyName ?? "N/A";
            txtEmail.Text = _user.Email ?? "N/A";
            txtPhone.Text = _user.PhoneNumber ?? "N/A";
            txtUserID.Text = _user.UserID ?? "N/A";
            txtAddress.Text = _user.StreetAddress ?? "N/A";
            txtZipCode.Text = _user.ZipCode ?? "N/A";
            txtUserActive.Text = _user.IsActive ? "Yes" : "No";
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Navigates the user back to the previous page (master list).
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Navigates the user to the AddEdit page in Edit Mode, passing the current section user payload.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_sectionUser != null)
            {
                NavigationService?.Navigate(new AddEditSectionUserPage(_sectionUser));
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Navigates to the page to submit the final grade
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnSubmitGrade_Click(object sender, RoutedEventArgs e)
        {
            if (_sectionUser != null)
            {
                NavigationService?.Navigate(new SubmitSectionUserRecord(_sectionUser));
            }
        }
    }
}
