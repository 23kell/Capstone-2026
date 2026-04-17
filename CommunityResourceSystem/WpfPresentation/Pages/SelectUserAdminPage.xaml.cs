using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Threading;

namespace WpfPresentation.Pages
{


    ///<Summary>
    ///Creator:			Gabriel Dillon
    ///Created:			01/29/2026
    ///Summary:			Initialization for Select All Users page. This page is used to display the details 
    ///                    of a selected user from the SelectUsersAdminPage, it retrieves the user details from 
    ///                    the database and displays them in various data grids, also includes toggle buttons 
    ///                    to show/hide the different sections of user details for better organization and readability.
    ///Last Updated By:	Cameron Bredberg
    ///Last Updated:		04/12/2026	
    ///What Was Changed:	Moved _banManager = new BanManager(); into constructor, applied interfaces
    ///<Summary>
    public partial class SelectUserAdminPage : Page
    {

        public ObservableCollection<string> UserAccountInfo { get; set; }
        private User _detailUser;
        private IUserManager _userManager;
        private IDependencyGroupManager _dependencyGroupManager;
        private List<string> systemRoles;
        private List<string> userRoles;
        private List<DependencyGroup> systemDependencyGroups;
        private List<UserClaim> userDependencyGroups;
        private IRestrictedUserManager _banManager;

        private DispatcherTimer _rolesPopupTimer;
        private DispatcherTimer _groupsPopupTimer;
        ///<Summary>
        ///Creator:			    Gabriel Dillon
        ///Created:			    02/06/2026
        ///Summary:			    Initialization for Select User page, sets up the user manager and gets the user details to display
        ///Last Updated By:	    Gabriel Dillon
        ///Last Updated:		02/06/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        public SelectUserAdminPage(User detailUser)
        {
            InitializeComponent();

            // This is an extra precaution
            if (detailUser == null)
            {
                throw new ArgumentNullException(nameof(detailUser));
            }

            _userManager = new UserManager();
            _dependencyGroupManager = new DependencyGroupManager();
            _banManager = new BanManager();
            _detailUser = detailUser;
            setPageLoadStyling();
            getUserDetails();

            try
            {
                userRoles = _userManager.GetUserRoles(_detailUser.Email);
                userDependencyGroups = _dependencyGroupManager.GetSingleUserClaims(_detailUser.UserID);
                systemRoles = _userManager.GetRoles();
                systemDependencyGroups = _dependencyGroupManager.GetAllDependencyGroups();
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            _rolesPopupTimer = new DispatcherTimer();
            _rolesPopupTimer.Interval = TimeSpan.FromMilliseconds(200);
            _rolesPopupTimer.Tick += RolesPopupTimer_Tick;

            _groupsPopupTimer = new DispatcherTimer();
            _groupsPopupTimer.Interval = TimeSpan.FromMilliseconds(200);
            _groupsPopupTimer.Tick += GroupsPopupTimer_Tick;


            this.DataContext = this;
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to get the user details from the database and display them on the page, 
        ///                    also sets the user's given name as the header for the details section
        ///Last Updated By:	   Cameron Bredberg
        ///Last Updated:	   04/12/2026	
        ///What Was Changed:   Added try/catch to _userManager.GetUser(_detailUser.UserID);
        ///<Summary>
        private void getUserDetails()
        {
            var userInfo = new User();
            try
            {

                userInfo = _userManager.GetUser(_detailUser.UserID);

                if (userInfo != null)
                {
                    UserAccountInfo = new ObservableCollection<string>
                {
                    $"User ID: {userInfo.UserID}",
                    $"Family Name: {userInfo.FamilyName}",
                    $"Phone Number: {userInfo.PhoneNumber}",
                    $"Zip Code: {userInfo.ZipCode}",
                    $"Is Active: {userInfo.IsActive}",
                    $"Date Timeout: {userInfo.DateTimeout}",
                    $"Created At: {userInfo.CreatedAt}",
                    $"Message Status: {userInfo.MessagesStatus}"

                };
                    UserInfoNameTextBlock.Text = userInfo.GivenName;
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


            try
            {
                var restrictedUser = _banManager.GetUserRestrictions(userInfo.UserID);
                if (restrictedUser.Count > 0)
                {
                    if (restrictedUser[0] != null && restrictedUser[0].ExpirationDate >= DateTime.Now && restrictedUser[0].RestrictionType == "Ban")
                    {
                        txbActiveBan.Text = "Banned";
                    }
                    else
                    {
                        txbActiveBan.Text = "";
                        txbBanEndDate.Text = "";
                    }
                    if (restrictedUser[0] != null && !restrictedUser[0].ExpirationDate.HasValue && restrictedUser[0].RestrictionType == "Ban")
                    {
                        txbBanEndDate.Text = "Permanent Ban";
                    }
                    else if (restrictedUser[0].RestrictionType == "Ban")
                    {
                        txbBanEndDate.Text = "Expiration Date: " + restrictedUser[0].ExpirationDate.ToString().Substring(0, 8);
                    }
                }
                else
                {
                    txbActiveBan.Text = "";
                    txbBanEndDate.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to set the initial styling for the page load, collapses all the data 
        ///                    grids until the user clicks the toggle buttons to view them
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Update Summary
        ///<Summary>
        private void setPageLoadStyling()
        {
            UserInfoDataGrid.Visibility = Visibility.Collapsed;
            UserPostAndCommentsGrid.Visibility = Visibility.Collapsed;
            UserTicketsGrid.Visibility = Visibility.Collapsed;
            VolunteerPastGrid.Visibility = Visibility.Collapsed;
            OtherPastGrid.Visibility = Visibility.Collapsed;
            ServicesPastGrid.Visibility = Visibility.Collapsed;
        }

        //-------------------------Table Toggling Visibility Section -------------------------------

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to toggle the visibility of the user info data grid when the corresponding button is clicked, 
        ///                    checks the current visibility and toggles between visible and collapsed
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Update Summary
        ///<Summary>
        private void UserInfoToggle_Click(object sender, RoutedEventArgs e)
        {
            if (UserInfoDataGrid.Visibility == Visibility.Collapsed)
            {
                UserInfoDataGrid.Visibility = Visibility.Visible;
            }
            else
            {
                UserInfoDataGrid.Visibility = Visibility.Collapsed;
            }
        }



        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to toggle the visibility of the user posts and comments data grid when the corresponding button is clicked, 
        ///                    checks the current visibility and toggles between visible and collapsed
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Update Summary
        ///<Summary>
        private void UserPostAndCommentsToggle_Click(object sender, RoutedEventArgs e)
        {
            if (UserPostAndCommentsGrid.Visibility == Visibility.Collapsed)
            {
                UserPostAndCommentsGrid.Visibility = Visibility.Visible;
            }
            else
            {
                UserPostAndCommentsGrid.Visibility = Visibility.Collapsed;
            }
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to toggle the visibility of the user tickets data grid when the corresponding button is clicked, 
        ///                    checks the current visibility and toggles between visible and collapsed
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Update Summary
        ///<Summary>
        private void UserTicketsToggle_Click(object sender, RoutedEventArgs e)
        {
            if (UserTicketsGrid.Visibility == Visibility.Collapsed)
            {
                UserTicketsGrid.Visibility = Visibility.Visible;
            }
            else
            {
                UserTicketsGrid.Visibility = Visibility.Collapsed;
            }
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to toggle the visibility of the volunteer past data grid when the corresponding button is clicked, 
        ///                    checks the current visibility and toggles between visible and collapsed
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Update Summary
        ///<Summary>
        private void VolunteerPastToggle_Click(object sender, RoutedEventArgs e)
        {
            if (VolunteerPastGrid.Visibility == Visibility.Collapsed)
            {
                VolunteerPastGrid.Visibility = Visibility.Visible;
            }
            else
            {
                VolunteerPastGrid.Visibility = Visibility.Collapsed;
            }
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to toggle the visibility of the services past data grid when the corresponding button is clicked, 
        ///                    checks the current visibility and toggles between visible and collapsed
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Update Summary
        ///<Summary>
        private void ServicesPastToggle_Click(object sender, RoutedEventArgs e)
        {
            if (ServicesPastGrid.Visibility == Visibility.Collapsed)
            {
                ServicesPastGrid.Visibility = Visibility.Visible;
            }
            else
            {
                ServicesPastGrid.Visibility = Visibility.Collapsed;
            }
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   01/29/2026
        ///Summary:			   Method to toggle the visibility of the other past data grid when the corresponding button is clicked, 
        ///                    checks the current visibility and toggles between visible and collapsed
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Update Summary
        ///<Summary>
        private void OthersToggle_Click(object sender, RoutedEventArgs e)
        {
            if (OtherPastGrid.Visibility == Visibility.Collapsed)
            {
                OtherPastGrid.Visibility = Visibility.Visible;
            }
            else
            {
                OtherPastGrid.Visibility = Visibility.Collapsed;
            }
        }


        //------------------------- End Of Table Toggling Visibility Section -------------------------------


        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   02/06/2026
        ///Summary:			   Method to handle the click event of the edit role button, currently a placeholder for 
        ///                    future feature implementation, will eventually navigate to an 
        ///                    edit role page for the selected user
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Initial Creation, placeholder for future feature implementation, 
        ///                    currently shows a message box when the edit role button is clicked
        ///<Summary>
        private void StackPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new EditRolePopup(_detailUser, userRoles, systemRoles));
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   02/06/2026
        ///Summary:			   Method to handle the click event of the warning symbol button, currently a placeholder for 
        ///                    future feature implementation, will eventually navigate to a warning details 
        ///                    page for the selected user
        ///Last Updated By:	   Emilia Keller
        ///Last Updated:	   03/03/2026	
        ///What Was Changed:   Added redirect implementation
        ///<Summary>
        private void WarningSymbol_Click(object sender, RoutedEventArgs e)
        {
            MainWindow _parent = Window.GetWindow(this) as MainWindow;
            UserVM _accessToken = _parent._accessToken;
            NavigationService?.Navigate(new frmAddEditBan(_parent, _accessToken, _detailUser, true));

        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   02/06/2026
        ///Summary:			   Method to handle the click event of the timeout user button, currently a placeholder for 
        ///                    future feature implementation, will eventually navigate to a timeout details 
        ///                    page for the selected user
        ///Last Updated By:	   Emilia Keller
        ///Last Updated:	   03/03/2026	
        ///What Was Changed:   Added redirect implementation
        ///<Summary>
        private void TimeOutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow _parent = Window.GetWindow(this) as MainWindow;
            UserVM _accessToken = _parent._accessToken;
            NavigationService?.Navigate(new frmAddEditBan(_parent, _accessToken, _detailUser, false));
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   02/06/2026
        ///Summary:			   Method to handle the click event of the gear symbol button, currently a placeholder for 
        ///                    future feature implementation, will eventually navigate to a user settings 
        ///                    page for the selected user
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Initial Creation, placeholder for future feature implementation, currently 
        ///                    shows a message box when the gear symbol button is clicked
        ///<Summary>
        private void GearIcon_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Gear Symbol Clicked");
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   02/06/2026
        ///Summary:			   Method to handle the click event for going back to the users list page
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   02/06/2026	
        ///What Was Changed:   Initial Creation
        ///<Summary>
        private void btnBackToUserDetail_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        ///<Summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   02/23/2026
        ///Summary:			   Method to refresh the roles text box whenever the page is loaded
        ///Last Updated By:	   Cameron Bredberg
        ///Last Updated:	   04/12/2026
        ///What Was Changed:   Added try/catch to  _userManager.GetUserRoles(_detailUser.Email);
        ///<Summary>
        ///
        private void txt_userRoles_Loaded(object sender, RoutedEventArgs e)
        {
            // Fetch data
            var roles = new List<string>();

            try
            {
                roles = _userManager.GetUserRoles(_detailUser.Email);

                if (roles != null && roles.Any())
                {
                    lstUserRoles.ItemsSource = roles;
                    lstUserRoles.FontStyle = FontStyles.Normal;
                    lstUserRoles.Foreground = Brushes.Black;
                }
                else
                {
                    // Explicitly show "None" if list is empty
                    lstUserRoles.ItemsSource = new List<string> { "None" };
                    lstUserRoles.FontStyle = FontStyles.Italic;
                    lstUserRoles.Foreground = Brushes.Gray;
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

        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   02/23/2026
        ///Summary:			   Method to refresh the user dependency groups whenever the page is loaded
        ///Last Updated By:	   Cameron Bredberg
        ///Last Updated:	   04/12/2026
        ///What Was Changed:   Added try/catch to _dependencyGroupManager.GetSingleUserClaims(_detailUser.UserID);
        /// </summary>
        private void txt_userDependencyGroups_Loaded(object sender, RoutedEventArgs e)
        {
            // Fetch data
            var groups  = new List<UserClaim>();
            try
            {
                groups = _dependencyGroupManager.GetSingleUserClaims(_detailUser.UserID);

                if (groups != null && groups.Any())
                {
                    lstUserGroups.ItemsSource = groups.Select(g => g.DependencyGroupID).ToList();
                    lstUserGroups.FontStyle = FontStyles.Normal;
                    lstUserGroups.Foreground = Brushes.Black;
                }
                else
                {
                    lstUserGroups.ItemsSource = new List<string> { "None" };
                    lstUserGroups.FontStyle = FontStyles.Italic;
                    lstUserGroups.Foreground = Brushes.Gray;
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
            
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   Navigates to the EditUserDependecnyGroup Page
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        private void StackPanel_MouseLeftButtonDown_1(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new EditUserDependencyGroups(_detailUser, userDependencyGroups, systemDependencyGroups));
        }


        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   Opens the Roles Popup
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// </summary>
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        // Ensure the Click events trigger the Popups
        private void txt_userRoles_Click(object sender, MouseButtonEventArgs e)
        {
            popupUserRoles.IsOpen = true;
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   Opens the Dependency Group Popup
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        private void txt_userDependencyGroups_Click(object sender, MouseButtonEventArgs e)
        {
            popupUserGroups.IsOpen = true;
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   Starts a timer until the popup closes
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        private void popupUserRoles_MouseLeave(object sender, MouseEventArgs e)
        {
            _rolesPopupTimer.Start();
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   stops the timer to hide the popup
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        private void popupUserRoles_MouseEnter(object sender, MouseEventArgs e)
        {
            _rolesPopupTimer.Stop();
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   Starts a timer until the popup closes
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        private void popupUserGroups_MouseLeave(object sender, MouseEventArgs e)
        {
            _groupsPopupTimer.Start();
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   stops the timer to hide the popup
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        private void popupUserGroups_MouseEnter(object sender, MouseEventArgs e)
        {
            _groupsPopupTimer.Stop();
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   Closes the Roles popup
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// </summary>
        private void RolesPopupTimer_Tick(object sender, EventArgs e)
        {
            _rolesPopupTimer.Stop();
            popupUserRoles.IsOpen = false;
        }

        /// <summary>
        ///Creator:			   Gabriel Dillon
        ///Created:			   04/04/2026
        ///Summary:			   Closes the Dependency Group popup
        ///Last Updated By:	   Gabriel Dillon
        ///Last Updated:	   04/16/2026
        ///What Was Changed:   Added Summary Comment
        /// Final Check By:	   Cameron Bredberg
        /// Review Date:	       04/15/2026
        /// </summary>
        private void GroupsPopupTimer_Tick(object sender, EventArgs e)
        {
            _groupsPopupTimer.Stop();
            popupUserGroups.IsOpen = false;
        }
    }
}
