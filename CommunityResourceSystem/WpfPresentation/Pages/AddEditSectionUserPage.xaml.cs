using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Xceed.Wpf.Toolkit;
using MessageBox = System.Windows.MessageBox;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/15/2026
    /// Summary: This class provides interaction logic for AddEditSectionUserPage.xaml, facilitating the creation and updating of section users.
    /// Last updated by: Cooper Wilson
    /// Last updated: 04/17/2026
    /// Changes: Made changes to add method
    /// </summary>
    public partial class AddEditSectionUserPage : Page
    {
        private SectionUser _sectionUser;
        private readonly ISectionUserManager _sectionUserManager;
        private ISectionUserRecordManager _sectionUserRecordManager;
        private readonly bool _isEditMode;

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Initializes the AddEditSectionUserPage in 'Add' mode.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Constructor Initial Creation.
        /// </summary>
        public AddEditSectionUserPage()
        {
            InitializeComponent();
            _sectionUserManager = new SectionUserManager();
            _sectionUserRecordManager = new SectionUserRecordManager();
            _sectionUser = new SectionUser();
            _isEditMode = false;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Initializes the AddEditSectionUserPage in 'Edit' mode with passed user data.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Constructor Initial Creation.
        /// </summary>
        public AddEditSectionUserPage(SectionUser sectionUser)
        {
            InitializeComponent();
            _sectionUserManager = new SectionUserManager();
            _sectionUserRecordManager = new SectionUserRecordManager();
            _sectionUser = sectionUser ?? throw new ArgumentNullException(nameof(sectionUser));
            _isEditMode = true;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Executes upon page load. Sets up the UI state based on whether it is adding or editing.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Now hides the grade ComboBox during Add Mode.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isEditMode)
            {
                txtPageTitle.Text = "Edit Section User";
                txtSectionSubtitle.Text = "Modify Existing Section Details";

                // Map data
                txtSectionID.Text = _sectionUser.SectionID;
                txtUserID.Text = _sectionUser.UserID;
                chkActive.IsChecked = _sectionUser.Active;

                // Disable identifiers because identifiers typically act as a composite key and shouldn't be edited directly.
                txtSectionID.IsEnabled = false;
                txtUserID.IsEnabled = false;

                // Ensure grade options are visible for editing
                lblLetterGrade.Visibility = Visibility.Visible;
                cmbLetterGrade.Visibility = Visibility.Visible;
                lblActive.Visibility = Visibility.Visible;
                chkActive.Visibility = Visibility.Visible;

                SelectGradeInComboBox(_sectionUser.LetterGrade.ToString());
            }
            else
            {
                txtPageTitle.Text = "Add New Section User";
                txtSectionSubtitle.Text = "Provide Details for New Record";

                // Hide grade picking during Add mode. It defaults to '*' in the save logic.
                lblLetterGrade.Visibility = Visibility.Hidden;
                cmbLetterGrade.Visibility = Visibility.Hidden;
                lblActive.Visibility = Visibility.Hidden;
                chkActive.Visibility = Visibility.Hidden;
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Safely extracts and selects the right combobox value for the bound character grade.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void SelectGradeInComboBox(string grade)
        {
            foreach (ComboBoxItem item in cmbLetterGrade.Items)
            {
                if (item.Content.ToString() == grade)
                {
                    cmbLetterGrade.SelectedItem = item;
                    break;
                }
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for saving the record logic based on current application state.
        /// Last updated by: Cooper Wilson
        /// Last updated: 04/17/2026
        /// Changes: Added logic to not allow users who have previously been 
        ///          banned from a class to be signed up for a new section.
        ///          Also gives a way to unban the user.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Simple string validation for fields present in both Add and Edit
            if (string.IsNullOrWhiteSpace(txtSectionID.Text) || 
                string.IsNullOrWhiteSpace(txtUserID.Text))
            {
                MessageBox.Show("Please complete all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Edit-Mode specific UI validation
            if (_isEditMode && cmbLetterGrade.SelectedItem == null)
            {
                MessageBox.Show("Please select a letter grade.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Add-Mode specific user validation
            // Seeing if a user has ever been banned from a class
            bool banned = _sectionUserRecordManager.GetAllSectionUserRecords()
                .Any(record => record.Result.Equals("Banned") && record.UserID.Equals(txtUserID.Text));
            if(!_isEditMode && banned)
            {
                MessageBoxResult result = MessageBox.Show("That user has been banned before and is no longer allowed to take classes\nWould you like to unban them?", "Error", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if(result == MessageBoxResult.Yes)
                {
                    // Unban user
                    bool unbanned = _sectionUserRecordManager.UnbanSectionUserRecord(txtUserID.Text);
                    if(!unbanned)
                    {
                        MessageBox.Show("Failed to unban user, please try again later.", "Error", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    return;
                }
            }

                // Database Existence Validation ONLY during Creation (Add Mode) 
                if (!_isEditMode)
            { 
                try
                {
                    // 1. Verify User exists
                    IUserManager userManager = new UserManager();
                    var user = userManager.GetUser(txtUserID.Text.Trim());
                    if (user == null || string.IsNullOrEmpty(user.UserID))
                    {
                        MessageBox.Show("The specified User ID does not exist in the system.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // 2. Verify Section exists
                    ISectionManager sectionManager = new SectionManager();
                    var sections = sectionManager.SelectSections();
                    if (!sections.Any(s => s.SectionId.Equals(txtSectionID.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show("The specified Section ID does not exist.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unable to validate if user or section exists: {ex.Message}", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            // Repopulate object model core fields
            _sectionUser.SectionID = txtSectionID.Text.Trim();
            _sectionUser.UserID = txtUserID.Text.Trim();
            _sectionUser.Active = chkActive.IsChecked ?? false;
            
            // Handle Grade Application
            if (_isEditMode)
            {
                string gradeString = ((ComboBoxItem)cmbLetterGrade.SelectedItem).Content.ToString();
                _sectionUser.LetterGrade = gradeString[0];
            }
            else
            {
                // Automatically assign default grade during Creation without looking at the combo box
                _sectionUser.LetterGrade = '*'; 
            }

            try
            {
                if (_isEditMode)
                {
                    if (_sectionUserManager.UpdateSectionUsers(_sectionUser))
                    {
                        MessageBox.Show("Section user updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService?.GoBack();
                    }
                }
                else
                {
                    if (_sectionUserManager.CreateSectionUsers(_sectionUser))
                    {
                        MessageBox.Show("Section user added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService?.GoBack();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save record: {ex.Message}", "Error Saving", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Cancels the operation and returns back.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
