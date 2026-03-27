using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for EditUserDependencyGroups.xaml
    /// </summary>


    public partial class EditUserDependencyGroups : Page
    {
        private DependencyGroupManager _dependencyGroupManager = null;
        private UserManager _userManager = null;
        private List<UserClaim> _userVMDependencyGroups = null;
        private List<DependencyGroup> _dependencyGroups = null;
        private List<string> states = ["Add", "Update", "Delete"];
        private string currentState = "Add";
        private User _userInfo = null;

        public EditUserDependencyGroups(User userInfo, List<UserClaim> userVMDependencyGroups, List<DependencyGroup> dependencyGroups)
        {
            InitializeComponent();
            _dependencyGroupManager = new DependencyGroupManager();
            _userManager = new UserManager();
            _userVMDependencyGroups = userVMDependencyGroups;
            _dependencyGroups = dependencyGroups;
            _userInfo = userInfo;
            txt_UserName.Text = txt_UserName.Text + userInfo.GivenName;
            try
            {
                _userVMDependencyGroups = _dependencyGroupManager.GetSingleUserClaims(_userInfo.UserID);
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred while trying to get the user's current group information: {ex.Message}");
                return;
            }
            SetListboxDependencyGroups();
            ChangeCrudStateInitial(currentState);
            this.DataContext = this;
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A button handler that goes back to the user details page
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void btn_CancelGroupChange_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A click event handler that performs the neccessary action based on the state and condition of
        ///                     both the user roles and system roles.
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void btn_ConfirmGroupChange_Click(object sender, RoutedEventArgs e)
        {

            // Ensures that the user clicked the necessary items in the list boxes

            if (currentState == "Update")
            {
                string missingSelections = "";

                if (lst_UserDependencyGroups.SelectedIndex == -1)
                    missingSelections += "User Group";

                if (lst_DependencyGroups.SelectedIndex == -1)
                {
                    if (missingSelections != "")
                    {
                        missingSelections += " and ";
                    }
                    missingSelections += "Dependency Group";
                }

                if (missingSelections != "")
                {
                    MessageBox.Show($"Please select the following to swap: {missingSelections}");
                    return;
                }
            }
            if (currentState == "Update" && lst_UserDependencyGroups.SelectedItem.ToString() == lst_DependencyGroups.SelectedItem.ToString())
            {
                MessageBox.Show("You cannot add duplicate groups to a user, please choose a different option.");
                return;
            }

            if (currentState == "Update" && _userVMDependencyGroups.Any(g => g.DependencyGroupID == lst_DependencyGroups.SelectedItem?.ToString()))
            {
                MessageBox.Show("You cannot add duplicate groups to a user, please choose a different option.");
                return;
            }

            if (lst_UserDependencyGroups.SelectedIndex == -1 && currentState == "Delete")
            {
                MessageBox.Show($"Please select a group from the user to delete");
                return;
            }

            if (lst_DependencyGroups.SelectedIndex == -1 && currentState == "Add")
            {
                MessageBox.Show($"Please select a group to give to the user");
                return;
            }

            if (_userVMDependencyGroups.Contains(lst_DependencyGroups.SelectedItem) && currentState == "Add")
            {
                MessageBox.Show("The user already has this group, please select a different group to add.");
                return;
            }

            // Logic Methods for the procedures

            switch (currentState)
            {
                case "Add":
                    if (MessageBox.Show(
                         $"Are you sure you want to ADD dependency group '{lst_DependencyGroups.SelectedItem.ToString()}' to {_userInfo.GivenName}?",
                         "Confirm Add", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    {
                        return;
                    }
                    var addResult = false;
                    try
                    {
                        addResult = _dependencyGroupManager.CreateUserClaim(_userInfo.UserID, lst_DependencyGroups.SelectedItem.ToString());
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show($"An error occurred while trying to add the group to the user: {ex.Message}");
                        return;
                    }
                    if (addResult == true)
                    {
                        MessageBox.Show("User group assignment successfully created");
                        try
                        {
                            _userVMDependencyGroups = _dependencyGroupManager.GetSingleUserClaims(_userInfo.UserID);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"An error occurred while refreshing the user group information: {ex.Message}");
                            return;
                        }
                        
                        lst_UserDependencyGroups.Items.Clear();
                        SetListboxDependencyGroups();
                    }
                    else
                    {
                        MessageBox.Show("Error occurred trying to add role to user...");
                    }
                    break;

                case "Update":
                    if (MessageBox.Show(
                        $"Are you sure you want to UPDATE group assignment '{lst_UserDependencyGroups.SelectedItem.ToString()}' to '{lst_DependencyGroups.SelectedItem.ToString()}' for {_userInfo.GivenName}?",
                        "Confirm Update", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    {
                        return;
                    }
                    var updateResult = false;
                    try
                    {
                        updateResult = _dependencyGroupManager.UpdateUserClaim(_userInfo.UserID, lst_UserDependencyGroups.SelectedItem.ToString()
                            , lst_DependencyGroups.SelectedItem.ToString());
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show($"An error occurred while trying to update the group for the user: {ex.Message}");
                        return;
                    }
                    if (updateResult == true)
                    {
                        MessageBox.Show("User group assignment successfully updated");
                        try
                        {
                            _userVMDependencyGroups = _dependencyGroupManager.GetSingleUserClaims(_userInfo.UserID);
                        }
                        catch(Exception ex)
                        {
                            MessageBox.Show($"An error occurred while refreshing the user group information: {ex.Message}");
                            return;
                        }
                        lst_UserDependencyGroups.Items.Clear();
                        SetListboxDependencyGroups();
                    }
                    else
                    {
                        MessageBox.Show("Error occurred trying to update role for user...");
                    }
                    break;

                case "Delete":
                    if (MessageBox.Show(
                        $"Are you sure you want to DELETE group assignment '{lst_UserDependencyGroups.SelectedItem.ToString()}' from {_userInfo.GivenName}?",
                        "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    {
                        return;
                    }
                    var deleteResult = false;
                    try
                    {
                        deleteResult = _dependencyGroupManager.RemoveUserClaim(_userInfo.UserID, lst_UserDependencyGroups.SelectedItem.ToString());
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show($"An error occurred while trying to delete the group from the user: {ex.Message}");
                        return;
                    }
                    if (deleteResult == true)
                    {
                        MessageBox.Show("User group assignment successfully deleted");
                        try
                        {
                            _userVMDependencyGroups = _dependencyGroupManager.GetSingleUserClaims(_userInfo.UserID);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"An error occurred while refreshing the user group information: {ex.Message}");
                            return;
                        }
                        lst_UserDependencyGroups.Items.Clear();
                        SetListboxDependencyGroups();
                    }
                    else
                    {
                        MessageBox.Show("Error occurred trying to delete group assignment from user...");
                    }
                    break;
            }

        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A helper method that sets the list boxes for the user roles and system roles based on the 
        ///                     current user role information and system role information
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void SetListboxDependencyGroups()
        {
            if (_userVMDependencyGroups != null)
            {
                lst_UserDependencyGroups.Items.Clear();
                lst_DependencyGroups.Items.Clear();
                foreach (var group in _userVMDependencyGroups)
                {
                    lst_UserDependencyGroups.Items.Add(group.DependencyGroupID.ToString());
                }
                foreach (var group in _dependencyGroups)
                {
                    lst_DependencyGroups.Items.Add(group.DependencyGroupID.ToString());
                }
            }
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A helper method that handles the initial state of the page when it is first navigated to, 
        ///                     setting the default state to add and disabling/enabling
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void ChangeCrudStateInitial(string newState)
        {
            currentState = newState;
            GroupAssignAddRadioBtn.IsChecked = true;
            GroupAssignEditRadioBtn.IsChecked = false;
            GroupAssignDeleteRadioBtn.IsChecked = false;
            lst_DependencyGroups.IsEnabled = true;
            lst_UserDependencyGroups.IsEnabled = false;
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A method that changes the elements based on the state and what radio button is currently toggled.
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void ChangeCrudState(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string mode)
            {
                switch (mode)
                {
                    case "Add":
                        currentState = "Add";

                        // Element Changes
                        lst_DependencyGroups.IsEnabled = true;
                        lst_UserDependencyGroups.IsEnabled = false;

                        if (lst_DependencyGroups.SelectedIndex != -1)
                        {
                            lst_DependencyGroups.SelectedItem = null;
                        }
                        if (lst_UserDependencyGroups.SelectedIndex != -1)
                        {
                            lst_UserDependencyGroups.SelectedItem = null;
                        }




                        break;

                    case "Update":
                        currentState = "Update";

                        // Element Changes
                        lst_DependencyGroups.IsEnabled = true;
                        lst_UserDependencyGroups.IsEnabled = true;
                        if (lst_DependencyGroups.SelectedIndex != -1)
                        {
                            lst_DependencyGroups.SelectedItem = null;
                        }
                        if (lst_UserDependencyGroups.SelectedIndex != -1)
                        {
                            lst_UserDependencyGroups.SelectedItem = null;
                        }
                        break;

                    case "Delete":
                        currentState = "Delete";

                        // Element Changes
                        lst_DependencyGroups.IsEnabled = false;
                        lst_UserDependencyGroups.IsEnabled = true;
                        if (lst_DependencyGroups.SelectedIndex != -1)
                        {
                            lst_DependencyGroups.SelectedItem = null;
                        }
                        if (lst_UserDependencyGroups.SelectedIndex != -1)
                        {
                            lst_UserDependencyGroups.SelectedItem = null;
                        }
                        break;
                }
            }
        }
    }
}

