using System;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Code-behind for CreateCoordinatorGroupPage (CRS-VT-74).
    ///          Allows a logged-in Volunteer Coordinator to create a new group
    ///          by entering a group name. On submit, calls
    ///          ICoordinatorGroupManager.CreateGroup, shows the resulting
    ///          GroupID in a success message, refreshes the groups grid,
    ///          and resets the form.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class CreateCoordinatorGroupPage : Page
    {
        private readonly ICoordinatorGroupManager _groupManager;
        private readonly UserVM _accessToken;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Default constructor. Wires up the real manager and loads
        ///          the current user's groups on page load.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public CreateCoordinatorGroupPage(UserVM accessToken)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _groupManager = new CoordinatorGroupManager();
            LoadMyGroups();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Dependency-injection constructor for testing with fakes.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public CreateCoordinatorGroupPage(UserVM accessToken, ICoordinatorGroupManager groupManager)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _groupManager = groupManager;
            LoadMyGroups();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Loads all groups owned by the current user and binds
        ///          them to dgMyGroups.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadMyGroups()
        {
            try
            {
                dgMyGroups.ItemsSource = _groupManager.GetGroupsByUser(_accessToken.UserID);
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates the group name field, calls CreateGroup on the
        ///          manager, shows a success message with the new GroupID,
        ///          refreshes the grid, and resets the form.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BtnSaveGroup_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            try
            {
                int newGroupID = _groupManager.CreateGroup(
                    _accessToken.UserID,
                    txtGroupName.Text.Trim()
                );

                MessageBox.Show(
                    "Group created successfully. Group ID: " + newGroupID,
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadMyGroups();
                ResetForm();
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates that the group name field is not empty. Shows
        ///          an inline warning and returns false if invalid.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private bool ValidateInputs()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtGroupName.Text))
            {
                lblGroupNameWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblGroupNameWarning.Visibility = Visibility.Collapsed;
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Resets the form fields and hides all warnings after a
        ///          successful group creation.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void ResetForm()
        {
            txtGroupName.Text = string.Empty;
            lblGroupNameWarning.Visibility = Visibility.Collapsed;
        }
    }
}