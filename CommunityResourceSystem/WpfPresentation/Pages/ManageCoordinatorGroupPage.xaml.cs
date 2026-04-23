using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/08/2026
    /// Summary: Code-behind for ManageCoordinatorGroupPage (CRS-VT-76).
    ///          Admin-only page. Loads ALL coordinator groups across all users
    ///          into a DataGrid (active first). When a row is selected the
    ///          Deactivate button enables for active groups and the Reactivate
    ///          button enables for inactive groups. Clicking either button
    ///          calls the appropriate manager method, shows a result message,
    ///          and refreshes the grid.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ManageCoordinatorGroupPage : Page
    {
        private readonly ICoordinatorGroupManager _groupManager;
        private readonly UserVM _accessToken;

        // Thin display wrapper so the DataGrid can show "Active" / "Inactive"
        // as a string instead of a raw bool.
        private class GroupDisplayRow
        {
            public int GroupID { get; set; }
            public string GroupName { get; set; } = string.Empty;
            public string UserID { get; set; } = string.Empty;
            public bool IsActive { get; set; }
            public string StatusDisplay => IsActive ? "Active" : "Inactive";
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Default constructor — wires up the real manager.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ManageCoordinatorGroupPage(UserVM accessToken)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _groupManager = new CoordinatorGroupManager();
            LoadAllGroups();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Dependency-injection constructor for testing with fakes.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ManageCoordinatorGroupPage(UserVM accessToken,
            ICoordinatorGroupManager groupManager)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _groupManager = groupManager;
            LoadAllGroups();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Loads all groups (active and inactive) from the manager,
        ///          maps them to GroupDisplayRow for the StatusDisplay column,
        ///          sorts active-first, and binds to dgAllGroups.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadAllGroups()
        {
            try
            {
                List<CoordinatorGroup> groups = _groupManager.GetAllGroups();

                var rows = groups
                    .Select(g => new GroupDisplayRow
                    {
                        GroupID = g.GroupID,
                        GroupName = g.GroupName,
                        UserID = g.UserID,
                        IsActive = g.IsActive
                    })
                    .OrderByDescending(r => r.IsActive)
                    .ThenBy(r => r.GroupID)
                    .ToList();

                dgAllGroups.ItemsSource = rows;

                // Reset button states after every load
                btnDeactivate.IsEnabled = false;
                btnReactivate.IsEnabled = false;
                lblNoSelectionWarning.Visibility = Visibility.Collapsed;
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Fires when the admin selects a row in dgAllGroups. Enables
        ///          only the appropriate button based on the group's IsActive state:
        ///          active groups enable Deactivate; inactive groups enable Reactivate.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DgAllGroups_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAllGroups.SelectedItem is GroupDisplayRow selected)
            {
                lblNoSelectionWarning.Visibility = Visibility.Collapsed;
                btnDeactivate.IsEnabled = selected.IsActive;
                btnReactivate.IsEnabled = !selected.IsActive;
            }
            else
            {
                btnDeactivate.IsEnabled = false;
                btnReactivate.IsEnabled = false;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Handles the Deactivate button click. Confirms the action
        ///          with the admin, calls DeactivateGroup on the manager, shows
        ///          a result message, and refreshes the grid.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BtnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            if (dgAllGroups.SelectedItem is not GroupDisplayRow selected)
            {
                lblNoSelectionWarning.Visibility = Visibility.Visible;
                return;
            }

            var confirm = MessageBox.Show(
                $"Deactivate group \"{selected.GroupName}\" (ID: {selected.GroupID})?\n\n" +
                "Volunteers in this group will no longer see it.",
                "Confirm Deactivation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                bool success = _groupManager.DeactivateGroup(selected.GroupID);

                if (success)
                {
                    MessageBox.Show(
                        $"Group \"{selected.GroupName}\" has been deactivated.",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Deactivation failed. The group may have already been removed.",
                        "No Change", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                LoadAllGroups();
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Handles the Reactivate button click. Calls ReactivateGroup
        ///          on the manager (no confirmation — non-destructive action),
        ///          shows a result message, and refreshes the grid.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void BtnReactivate_Click(object sender, RoutedEventArgs e)
        {
            if (dgAllGroups.SelectedItem is not GroupDisplayRow selected)
            {
                lblNoSelectionWarning.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                bool success = _groupManager.ReactivateGroup(selected.GroupID);

                if (success)
                {
                    MessageBox.Show(
                        $"Group \"{selected.GroupName}\" has been reactivated.",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Reactivation failed. The group could not be found.",
                        "No Change", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                LoadAllGroups();
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}