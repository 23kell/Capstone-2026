using DataDomain;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Interaction logic for ModifySystemRoles.xaml
    /// </summary>
    public partial class ModifySystemRoles : Page
    {
        public ObservableCollection<User> UsersWithSpecificRole { get; set; }
        private Role roleDetails = null;
        private UserManager _userManager = null;
        private RoleManager _roleManager = null;
        private List<string> _systemRoles = null;

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    Initialization for the modify system roles page
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        public ModifySystemRoles()
        {
            InitializeComponent();
            _userManager = new UserManager();
            _roleManager = new RoleManager();
            UsersWithSpecificRole = new ObservableCollection<User>();
            DataContext = this;

            generateSystemRoleRadioButtons();
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    Generates a radio button and functionality for each system role in the database, 
        ///                     allowing the user to select a role and view its details
        ///Last Updated By:	    Cameron Bredberg
        ///Last Updated:		04/12/2026
        ///What Was Changed:	Addded try/catch to _userManager.GetRoles()
        ///<Summary>
        private void generateSystemRoleRadioButtons()
        {
            try
            {
                _systemRoles = _userManager.GetRoles();
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            bool isFirst = true;

            foreach (var role in _systemRoles)
            {
                var radioButton = new RadioButton
                {
                    Content = role.ToString(),
                    GroupName = "SystemRoleRadioButtons",
                    Style = (Style)FindResource(typeof(ToggleButton)),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 4, 0, 4),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Center,
                    MinWidth = 150
                };


                radioButton.Click += RadioButton_Checked;

                stackup_GenerateRadioButtons.Children.Add(radioButton);

                // Set first radio button as checked and manually update UI
                if (isFirst)
                {
                    radioButton.IsChecked = true;
                    isFirst = false;
                    RadioButton_Checked(radioButton, null);
                }
                else
                {
                    radioButton.IsChecked = false;
                }
            }
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A click event that handles updating the role details and users list when a new role is selected by the user
        ///Last Updated By:	    Cameron Bredberg
        ///Last Updated:		04/12/2026
        ///What Was Changed:	Added try/catches
        ///<Summary>
        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            roleDetails = null;
            if (sender is not ToggleButton rb)
            {
                return;
            }
            string roleText = rb.Content?.ToString();
            if (string.IsNullOrEmpty(roleText))
            {
                return;
            }

            try
            {

                roleDetails = _roleManager.GetRoleDetails(roleText);
                if (roleDetails == null)
                {
                    return;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            // Clear and Update role details UI
            txt_systemRoleModifierHeader.Text = $"Modify {roleDetails.RoleID.ToString()} Role:";
            txt_RoleDescription.Text = $"Role Description: {roleDetails.RoleDescription.ToString()}";
            txt_RoleIsAdmin.Text = $"Is Administrator Role: {roleDetails.IsAdmin.ToString()}";
            txt_RoleIsActive.Text = $"Is Role Currently Active: {roleDetails.Active.ToString()}";

            // Update users list
            var users = new List<User>();
            try
            {
                users = _roleManager.GetUsersByRole(roleText);
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }            

            UsersWithSpecificRole.Clear();
            foreach (var user in users)
            {
                UsersWithSpecificRole.Add(user);
            }
            txt_systemRoleUsersWithRoleHeader.Text = $"Users with {roleText} Role:";
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A click event that handles the activation button for a role based on certain conditions
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void btn_Activateuser_Click(object sender, RoutedEventArgs e)
        {
            if (roleDetails.Active == true)
            {
                MessageBox.Show("This role is already active");
                return;
            }
            if (MessageBox.Show(
                         $"Are you sure you want to Activate '{roleDetails.RoleID}'?",
                         "Confirm Add", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                _roleManager.ReactivateSystemRole(roleDetails.RoleID);
                MessageBox.Show("Role activated successfully");
                roleDetails = _roleManager.GetRoleDetails(roleDetails.RoleID);
                UpdateRoleDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while activating the role. \n\n{ex.Message}");
                return;
            }
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A click event handler for the deactivate button that deactivates a role based on certain conditions
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void btn_DeactivateUser_Click(object sender, RoutedEventArgs e)
        {
            if (roleDetails.RoleID == "Admin")
            {
                MessageBox.Show("The Admin role cannot be deactivated");
                return;
            }
            if (roleDetails.Active == false)
            {
                MessageBox.Show("This role is already deactivated");
                return;
            }

            if (MessageBox.Show(
                       $"Are you sure you want to Deactivate '{roleDetails.RoleID}'?",
                       "Confirm Add", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _roleManager.DeactivateSystemRole(roleDetails.RoleID);
                MessageBox.Show("Role deactivated successfully");
                roleDetails = _roleManager.GetRoleDetails(roleDetails.RoleID);
                UpdateRoleDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while deactivating the role. \n\n{ex.Message}");
                return;
            }


        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A helper method to refresh the role details section of the 
        ///                     UI after an update to the role has been made
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void UpdateRoleDetails()
        {
            txt_systemRoleModifierHeader.Text = $"Modify {roleDetails.RoleID.ToString()} Role:";
            txt_RoleDescription.Text = $"Role Description: {roleDetails.RoleDescription.ToString()}";
            txt_RoleIsAdmin.Text = $"Is Administrator Role: {roleDetails.IsAdmin.ToString()}";
            txt_RoleIsActive.Text = $"Is Role Currently Active: {roleDetails.Active.ToString()}";
        }
    }
}

