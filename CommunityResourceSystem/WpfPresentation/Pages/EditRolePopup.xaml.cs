using DataDomain;
using LogicLayer;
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
    /// Interaction logic for EditRolePopup.xaml
    /// </summary>
    public partial class EditRolePopup : Page
    {
        private RoleManager _roleManager = null;
        private UserManager _userManager = null;
        private List<string> _userVMRoles = null;
        private List<string> _systemRoles = null;
        private List<string> states = ["Add", "Update", "Delete"];
        private string currentState = "Add";
        private User _userInfo = null;


        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    Initializer for the EditRolePage
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        public EditRolePopup(User userInfo, List<string> userVMRoles, List<string> systemRoles)
        {

            InitializeComponent();

            _roleManager = new RoleManager();
            _userManager = new UserManager();
            _userVMRoles = userVMRoles;
            _systemRoles = systemRoles;
            _userInfo = userInfo;
            txt_UserName.Text = txt_UserName.Text + userInfo.GivenName;
            _userVMRoles = _userManager.GetUserRoles(_userInfo.Email);
            setListboxRoles();
            changeCrudStateInitial(currentState);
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
        private void btn_CancelRoleChange_Click(object sender, RoutedEventArgs e)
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
        private void btn_ConfirmRoleChange_Click(object sender, RoutedEventArgs e)
        {

            // Ensures that the user clicked the necessary items in the list boxes

            if (currentState == "Update")
            {
                string missingSelections = "";

                if (lst_UserRoles.SelectedIndex == -1)
                    missingSelections += "User role";

                if (lst_SystemRoles.SelectedIndex == -1)
                {
                    if (missingSelections != "")
                    {
                        missingSelections += " and ";
                    }
                    missingSelections += "System role";
                }

                if (missingSelections != "")
                {
                    MessageBox.Show($"Please select the following to swap: {missingSelections}");
                    return;
                }
            }
            if (currentState == "Update" && lst_UserRoles.SelectedItem.ToString() == lst_SystemRoles.SelectedItem.ToString())
            {
                MessageBox.Show("You cannot add duplicate roles to a user, please choose a different option.");
                return;
            }

            if (currentState == "Update" && _userVMRoles.Contains(lst_SystemRoles.SelectedItem.ToString()))
            {
                MessageBox.Show("You cannot add duplicate roles to a user, please choose a different option.");
                return;
            }

            if (lst_UserRoles.SelectedIndex == -1 && currentState == "Delete")
            {
                MessageBox.Show($"Please select a role from the user to delete");
                return;
            }
            if (lst_UserRoles.Items.Count <= 1 && currentState == "Delete")
            {
                MessageBox.Show($"The user must have at least one role, cannot delete last role from user.");
                return;
            }

            if (lst_SystemRoles.SelectedIndex == -1 && currentState == "Add")
            {
                MessageBox.Show($"Please select a role to give to the user");
                return;
            }

            if (_userVMRoles.Contains(lst_SystemRoles.SelectedItem) && currentState == "Add") 
            {
                MessageBox.Show("The user already has this role, please select a different role to add.");
                return;
            }
            
            // Logic Methods for the procedures

            switch (currentState)
            {
                case "Add":
                    if (MessageBox.Show(
                         $"Are you sure you want to ADD role '{lst_SystemRoles.SelectedItem.ToString()}' to {_userInfo.GivenName}?",
                         "Confirm Add", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    {
                        return;
                    }
                    var addResult = _roleManager.AddUserRoleAssignment(_userInfo.UserID, lst_SystemRoles.SelectedItem.ToString());
                    if (addResult == true)
                    {
                        MessageBox.Show("User role assignment successfully created");
                        _userVMRoles = _userManager.GetUserRoles(_userInfo.Email);
                        lst_UserRoles.Items.Clear();
                        setListboxRoles();
                    }
                    else
                    {
                        MessageBox.Show("Error occurred trying to add role to user...");
                    }
                    break;

                case "Update":
                    if (MessageBox.Show(
                        $"Are you sure you want to UPDATE role '{lst_UserRoles.SelectedItem.ToString()}' to '{lst_SystemRoles.SelectedItem.ToString()}' for {_userInfo.GivenName}?",
                        "Confirm Update",  MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    {
                        return;
                    }
                    var updateResult = _roleManager.UpdateUserRole(_userInfo.UserID, lst_UserRoles.SelectedItem.ToString()
                            , lst_SystemRoles.SelectedItem.ToString());
                    if (updateResult == true)
                    {
                        MessageBox.Show("User role assignment successfully updated");
                        _userVMRoles = _userManager.GetUserRoles(_userInfo.Email);
                        lst_UserRoles.Items.Clear();
                        setListboxRoles();
                    }
                    else
                    {
                        MessageBox.Show("Error occurred trying to update role for user...");
                    }
                    break;

                case "Delete":
                    if (MessageBox.Show(
                        $"Are you sure you want to DELETE role '{lst_UserRoles.SelectedItem.ToString()}' from {_userInfo.GivenName}?",
                        "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    {
                        return;
                    }
                    var deleteResult = _roleManager.RemoveUserRoleAssignment(_userInfo.UserID, lst_UserRoles.SelectedItem.ToString());
                    if (deleteResult == true)
                    {
                        MessageBox.Show("User role assignment successfully deleted");
                        _userVMRoles = _userManager.GetUserRoles(_userInfo.Email);
                        lst_UserRoles.Items.Clear();
                        setListboxRoles();
                    }
                    else
                    {
                        MessageBox.Show("Error occurred trying to delete role from user...");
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
        private void setListboxRoles()
        {
            if (_userVMRoles != null)
            {
                lst_UserRoles.Items.Clear();
                lst_SystemRoles.Items.Clear();
                foreach (var role in _userVMRoles)
                {
                    lst_UserRoles.Items.Add(role);
                }
                foreach (var role in _systemRoles)
                {
                    lst_SystemRoles.Items.Add(role);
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
        private void changeCrudStateInitial(string newState)
        {
            currentState = newState;
            RoleAssignAddRadioBtn.IsChecked = true;
            RoleAssignEditRadioBtn.IsChecked = false;
            RoleAssignDeleteRadioBtn.IsChecked = false;
            lst_SystemRoles.IsEnabled = true;
            lst_UserRoles.IsEnabled = false;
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
                        lst_SystemRoles.IsEnabled = true;
                        lst_UserRoles.IsEnabled = false;

                        if (lst_SystemRoles.SelectedIndex != -1)
                        {
                            lst_SystemRoles.SelectedItem = null;
                        }
                        if (lst_UserRoles.SelectedIndex != -1)
                        {
                            lst_UserRoles.SelectedItem = null;
                        }




                        break;

                    case "Update":
                        currentState = "Update";

                        // Element Changes
                        lst_SystemRoles.IsEnabled = true;
                        lst_UserRoles.IsEnabled = true;
                        if (lst_SystemRoles.SelectedIndex != -1)
                        {
                            lst_SystemRoles.SelectedItem = null;
                        }
                        if (lst_UserRoles.SelectedIndex != -1)
                        {
                            lst_UserRoles.SelectedItem = null;
                        }
                        break;

                    case "Delete":
                        currentState = "Delete";

                        // Element Changes
                        lst_SystemRoles.IsEnabled = false;
                        lst_UserRoles.IsEnabled = true;
                        if (lst_SystemRoles.SelectedIndex != -1)
                        {
                            lst_SystemRoles.SelectedItem = null;
                        }
                        if (lst_UserRoles.SelectedIndex != -1)
                        {
                            lst_UserRoles.SelectedItem = null;
                        }
                        break;
                }
            }
        }
    }
}
