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
    /// Summary: Code-behind for EditCoordinatorGroupPage (CRS-VT-75).
    ///          Loads the coordinator's existing groups into a DataGrid for
    ///          selection. When a row is selected, its GroupID and GroupName
    ///          are copied into the edit fields. On save, calls
    ///          ICoordinatorGroupManager.EditGroup with the new and old names
    ///          for optimistic concurrency, then refreshes the grid.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class EditCoordinatorGroupPage : Page
    {
        private readonly ICoordinatorGroupManager _groupManager;
        private readonly UserVM _accessToken;

        // Holds the name at the time of selection for optimistic concurrency
        private string _originalGroupName = string.Empty;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Default constructor. Wires up the real manager and loads
        ///          the current user's groups.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public EditCoordinatorGroupPage(UserVM accessToken)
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
        public EditCoordinatorGroupPage(UserVM accessToken, ICoordinatorGroupManager groupManager)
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
        /// Summary: Fires when the user selects a row in dgMyGroups. Copies
        ///          the GroupID and GroupName into the edit fields and stores
        ///          the original name for optimistic concurrency.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DgMyGroups_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgMyGroups.SelectedItem is CoordinatorGroup selected)
            {
                txtGroupID.Text = selected.GroupID.ToString();
                txtGroupName.Text = selected.GroupName;
                _originalGroupName = selected.GroupName;

                lblNoGroupWarning.Visibility = Visibility.Collapsed;
                lblGroupNameWarning.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates inputs, calls EditGroup on the manager using the
        ///          new and original group names, shows a success or concurrency
        ///          conflict message, and refreshes the groups grid.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BtnSaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            if (!int.TryParse(txtGroupID.Text, out int groupID))
            {
                MessageBox.Show("No group selected. Please select a group from the list.",
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool success = _groupManager.EditGroup(
                    groupID,
                    txtGroupName.Text.Trim(),
                    _originalGroupName
                );

                if (success)
                {
                    MessageBox.Show("Group updated successfully.",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    _originalGroupName = txtGroupName.Text.Trim();
                    LoadMyGroups();
                }
                else
                {
                    MessageBox.Show(
                        "Update failed. The group may have been modified by someone else. " +
                        "Please re-select the group and try again.",
                        "Concurrency Conflict", MessageBoxButton.OK, MessageBoxImage.Warning);

                    LoadMyGroups();
                    ClearEditForm();
                }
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
        /// Summary: Validates the edit form. Requires a group to be selected
        ///          and the group name field to be non-empty.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private bool ValidateInputs()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtGroupID.Text))
            {
                lblNoGroupWarning.Visibility = Visibility.Visible;
                isValid = false;
            }
            else
            {
                lblNoGroupWarning.Visibility = Visibility.Collapsed;
            }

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
        /// Summary: Clears the edit fields and resets the original name
        ///          tracker after a concurrency conflict.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void ClearEditForm()
        {
            txtGroupID.Text = string.Empty;
            txtGroupName.Text = string.Empty;
            _originalGroupName = string.Empty;
            dgMyGroups.SelectedItem = null;
        }
    }
}