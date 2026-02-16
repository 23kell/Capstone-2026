using DataDomain;
using LogicLayer;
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

namespace WpfPresentation.Pages
{

    /// <Summary>
    /// Creator:			Gabriel Dillon
    /// Created:			01/29/2026
    /// Summary:			Initialize Page for selecting a user to view details 
    ///                     for, displays a list of all users in the system and 
    ///                     allows navigation to the user detail page for each user
    /// Last Updated By:	Gabriel Dillon
    /// Last Updated:		02/06/2026	
    /// What Was Changed:	Update Summary
    /// <Summary>

    public partial class SelectUsersAdminPage : Page
    {

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/29/2026
        /// Summary:			Initialization for Select All Users page, sets up the user manager and gets the user accounts to display
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/06/2026	
        /// What Was Changed:	Update Summary
        /// <Summary>

        public SelectUsersAdminPage()
        {
            InitializeComponent();
            UserAccounts = new ObservableCollection<User>();
            userManager = new UserManager();
            GetUserAccounts();
            this.DataContext = this;
        }

        public ObservableCollection<User> UserAccounts { get; set; }
        private UserManager userManager;





        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/29/2026
        /// Summary:			Method to get the user accounts from the logic layer and add them to the observable collection for display
        /// Last Updated By:	Edward McKeown
        /// Last Updated:		02/13/2026	
        /// What Was Changed:	Added Try Catch
        /// <Summary>

        private void GetUserAccounts()
        {
            try
            {
                var users = userManager.GetUsers();
                UserAccounts.Clear();
                foreach (var user in users)
                {
                    UserAccounts.Add(user);
                }
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "User Accounts Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading User Accounts data:\n\n{ex.Message}" + "\n\n" + ex.InnerException.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/29/2026
        /// Summary:			Method for handling the click event of the "View Details" hyperlink and the 
        ///                     double-click event of the data grid, navigates to the user detail 
        ///                     page for the selected user
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/06/2026	
        /// What Was Changed:	Update Summary
        /// <Summary>

        private void ViewUserDetail_Click(object sender, RoutedEventArgs e)
        {
            User user = null;

            if (sender is Hyperlink hyperlink)
            {
                // Click from "View Details"
                user = hyperlink.DataContext as User;
            }
            else if (sender is DataGrid grid)
            {
                // Double-click from grid
                user = grid.SelectedItem as User;
            }

            if (user == null)
            {
                MessageBox.Show("Couldn't get user details...", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new SelectUserAdminPage(user));
        }
    }
}
