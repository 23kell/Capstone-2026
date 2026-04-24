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
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: Class for deactivating a user
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class DeleteUser : Page
    {
        private IUserManager _userManager;
        private UserVM _accessToken;
        public DeleteUser(IUserManager userManager, UserVM accessToken)
        {
            _userManager = userManager;
            _accessToken = accessToken;
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Handles logic for an admin wanting to deactivate a user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            string accountToDelete = txtEmail.Text.Trim();
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete the account associated with " + accountToDelete + 
                    "?\nThis action cannot be undone."
                , "Confirm Cancellation"
                , MessageBoxButton.YesNo
                , MessageBoxImage.Warning);
            try
            {
                if(!_userManager.IsDuplicateEmail(accountToDelete))
                {
                    // Account does not exist
                    MessageBox.Show(
                        $"There is not an account associated with " + accountToDelete + ".",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                if (result == MessageBoxResult.Yes)
                {
                    bool deactivated = _userManager.DeactivateUserByEmail(accountToDelete);
                    if (deactivated)
                    {
                        MessageBox.Show(
                            $"Successfully deleted account associated with " + accountToDelete,
                            "Success!",
                            MessageBoxButton.OK);
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Failed to deleted account associated with " + accountToDelete,
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to delete user:\n\n{ex.InnerException.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Logic for when a user clicks cancel on the delete user page
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if(NavigationService.CanGoBack) 
            { 
                NavigationService.GoBack(); 
            }
        }
    }
}
