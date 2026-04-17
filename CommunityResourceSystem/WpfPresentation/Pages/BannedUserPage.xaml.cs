/*
    Creator: Yahya Halim 
    Created: 02/06/2026
    Summary: Code-behind for BannedUserPage. Displays ban message and when the ban
             will be lifted; provides a button to return to the login page.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Code-behind for BannedUserPage. Displays ban message and when the ban will be lifted;
    ///          provides a button to return to the login page. This page is shown to users who have active restrictions/bans.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public partial class BannedUserPage : Page
    {
        private readonly MainWindow _parent;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/06/2026
        /// Summary: Creates the banned user page with the given active restrictions for the user.
        ///          Shows the latest expiration date, or "indefinite" if no expiration.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="parent">The parent window for navigation</param>
        /// <param name="activeRestrictions">List of active restrictions for the user</param>
        public BannedUserPage(MainWindow parent, List<RestrictedUser> activeRestrictions)
        {
            _parent = parent ?? throw new ArgumentNullException(nameof(parent));
            InitializeComponent();

            if (activeRestrictions == null || activeRestrictions.Count == 0)
            {
                txtBanReason.Text = "—";
                txtLiftTime.Text = "Your account is currently restricted. Please contact an administrator for more information.";
                return;
            }

            // Pick the primary restriction (one with latest expiration, or first if none have a date) for reason and lift time
            var withDate = activeRestrictions.Where(r => r.ExpirationDate.HasValue).ToList();
            RestrictedUser primary = withDate.Count > 0
                ? withDate.OrderByDescending(r => r.ExpirationDate).First()
                : activeRestrictions.First();

            txtBanReason.Text = string.IsNullOrWhiteSpace(primary.RestrictionReason)
                ? "No reason provided."
                : primary.RestrictionReason.Trim();

            // Set message based on restriction type
            if (primary.RestrictionType == "Suspended")
            {
                lblHeader.Text = "ACCOUNT SUSPENDED";
                txtBannedMessage.Text = "Your account has been temporarily suspended.";
            }
            else
            {
                lblHeader.Text = "ACCOUNT RESTRICTED";
                txtBannedMessage.Text = "Your account has been restricted by an administrator.";
            }

            if (primary.ExpirationDate.HasValue)
                txtLiftTime.Text = $"Your ban will be lifted on: {primary.ExpirationDate!.Value:MMMM d, yyyy 'at' h:mm tt}.";
            else
                txtLiftTime.Text = "This ban does not have an expiration date. Please contact an administrator if you believe this is an error.";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/06/2026
        /// Summary: Handles the click event for the back to login button.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Routed event arguments</param>
        private void btnBackToLogin_Click(object sender, RoutedEventArgs e)
        {
            if (_parent == null) return;
            try
            {
                _parent.LogOut();
                _parent.FeatureFrame?.Navigate(new LoginPage(_parent));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}