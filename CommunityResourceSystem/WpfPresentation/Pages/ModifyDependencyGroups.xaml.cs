using DataDomain;
using LogicLayer;
using System;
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
    ///<Summary>
    ///Creator:			    Gabriel Dillon
    ///Created:			    02/21/2026
    ///Summary:			    The Xaml code behind for the Modify Dependency Groups page, which allows a user to select a dependency 
    ///                     group and view details about it along with the users that are assigned to it, 
    ///                     as well as activate or deactivate the group based on certain conditions
    ///Last Updated By:	    Gabriel Dillon
    ///Last Updated:		02/21/2026	
    ///What Was Changed:	Initial Creation
    ///<Summary>
    public partial class ModifyDependencyGroups : Page
    {
        public ObservableCollection<User> UsersWithSpecificDependencyGroup { get; set; }
        private DependencyGroup dependencyGroupDetails = null;
        private UserManager _userManager = null;
        private DependencyGroupManager _dependencyGroupManager = null;
        private List<DependencyGroup> _dependencyGroups = null;
        public ModifyDependencyGroups()
        {
            InitializeComponent();
            _userManager = new UserManager();
            _dependencyGroupManager = new DependencyGroupManager();
            UsersWithSpecificDependencyGroup = new ObservableCollection<User>();
            DataContext = this;

            GenerateSystemRoleRadioButtons();
        }


        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    Generates a radio button and functionality for each system role in the database, 
        ///                     allowing the user to select a role and view its details
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void GenerateSystemRoleRadioButtons()
        {
            try
            {
                _dependencyGroups = _dependencyGroupManager.GetAllDependencyGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading dependency groups: {ex.Message}");
                return;
            }
            
            bool isFirst = true;

            foreach (var group in _dependencyGroups)
            {
                var radioButton = new RadioButton
                {
                    Content = group.DependencyGroupID.ToString(),
                    GroupName = "DependencyGroupRadioButtons",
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
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            dependencyGroupDetails = null;
            if (sender is not ToggleButton rb)
            {
                return;
            }
            string dependencyGroupText = rb.Content?.ToString();
            if (string.IsNullOrEmpty(dependencyGroupText))
            {
                return;
            }
            dependencyGroupDetails = _dependencyGroupManager.GetDependencyGroupDetails(dependencyGroupText);
            if (dependencyGroupDetails == null)
            {
                return;
            }
            // Clear and Update role details UI
            txt_dependencyGroupModifierHeader.Text = $"Modify {dependencyGroupDetails.DependencyGroupID.ToString()} Role:";
            txt_DependencyGroupDescription.Text = $"Dependency Group Description: {dependencyGroupDetails.DependencyDescription.ToString()}";
            txt_DependencyGroupIsActive.Text = $"Is Dependency Group Currently Active: {dependencyGroupDetails.Active.ToString()}";

            // Update users list
            var users = _dependencyGroupManager.GetUsersByDependencyGroup(dependencyGroupText);
            UsersWithSpecificDependencyGroup.Clear();
            foreach (var user in users)
            {
                UsersWithSpecificDependencyGroup.Add(user);
            }
            txt_depdencyGroupUsersWithDependencyGroupHeader.Text = $"Users with {dependencyGroupText} group assignment:";
        }

        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/21/2026
        ///Summary:			    A click event that handles the activation button for a role based on certain conditions
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/21/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        private void btn_ActivateDependencyUser_Click(object sender, RoutedEventArgs e)
        {
            if (dependencyGroupDetails.Active == true)
            {
                MessageBox.Show("This dependency group is already active");
                return;
            }
            if (MessageBox.Show(
                         $"Are you sure you want to Activate the '{dependencyGroupDetails.DependencyGroupID}' group?",
                         "Confirm Add", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                _dependencyGroupManager.ReactivateDependencyGroup(dependencyGroupDetails.DependencyGroupID);
                MessageBox.Show("Dependency group activated successfully");
                dependencyGroupDetails = _dependencyGroupManager.GetDependencyGroupDetails(dependencyGroupDetails.DependencyGroupID);
                UpdateDependencyGroupDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while activating the dependency group.");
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
        private void btn_DeactivateDependencyUser_Click(object sender, RoutedEventArgs e)
        {
            if (dependencyGroupDetails.Active == false)
            {
                MessageBox.Show("This dependency group is already deactivated");
                return;
            }

            if (MessageBox.Show(
                       $"Are you sure you want to Deactivate the '{dependencyGroupDetails.DependencyGroupID}' group?",
                       "Confirm Add", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _dependencyGroupManager.DeactivateDependencyGroup(dependencyGroupDetails.DependencyGroupID);
                MessageBox.Show("Dependency group deactivated successfully");
                dependencyGroupDetails = _dependencyGroupManager.GetDependencyGroupDetails(dependencyGroupDetails.DependencyGroupID);
                UpdateDependencyGroupDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while deactivating the dependency group.");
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
        private void UpdateDependencyGroupDetails()
        {
            txt_dependencyGroupModifierHeader.Text = $"Modify {dependencyGroupDetails.DependencyGroupID.ToString()} Role:";
            txt_DependencyGroupDescription.Text = $"Dependency Group Description: {dependencyGroupDetails.DependencyDescription.ToString()}";
            txt_DependencyGroupIsActive.Text = $"Is Dependency Group Currently Active: {dependencyGroupDetails.Active.ToString()}";
        }
    }
}
