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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/29/2026
    /// Summary: This page serves as the default landing page. It displays a public welcome
    ///          view for unauthenticated users and a personalized dashboard with quick actions
    ///          for authenticated users based on their roles.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/13/2026
    /// What was Changed: Added UserVM constructor overload, SetUpAuthenticatedView method,
    ///                   and role-based UI toggling between logged-out and logged-in panels.
    /// </summary>
    public partial class HomePage : Page
    {
        private UserVM _user = null;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: Default constructor for unauthenticated users. Displays the
        ///          public welcome view with login prompt and feature overview cards.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/13/2026
        /// What was Changed: Initial Creation of parameterless constructor.
        /// </summary>
        public HomePage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/13/2026
        /// Summary: Constructor overload for authenticated users. Accepts a UserVM access token
        ///          and configures the page to display the personalized dashboard with the user's
        ///          name, roles, and role-appropriate quick action cards.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/13/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        /// <param name="user">The authenticated user's UserVM access token containing
        ///                     their name, roles, and account information.</param>
        public HomePage(UserVM user)
        {
            InitializeComponent();
            _user = user;

            if (_user != null)
            {
                SetUpAuthenticatedView();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/13/2026
        /// Summary: Configures the page UI for an authenticated user by hiding the public
        ///          login prompt panel, showing the personalized dashboard panel, setting
        ///          the greeting with the user's given name, displaying their assigned roles,
        ///          and showing role-dependent quick action cards such as Manage Providers
        ///          for Admin users.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/13/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void SetUpAuthenticatedView()
        {
            // Toggle panel visibility
            pnlLoggedOut.Visibility = Visibility.Collapsed;
            pnlLoggedIn.Visibility = Visibility.Visible;

            // Set personalized welcome header
            txtWelcomeHeader.Text = "Welcome back, " + _user.GivenName + "!";
            txtWelcomeSubtitle.Text = "Here is your personalized dashboard.";

            // Set greeting and role info
            txtGreeting.Text = "Hello, " + _user.GivenName + " " + _user.FamilyName + "!";

            if (_user.Roles != null && _user.Roles.Count > 0)
            {
                string roleList = string.Join(", ", _user.Roles);
                txtRoleInfo.Text = "You are signed in with the following roles: " + roleList + ".";

                // Show Manage Providers card for Admin or Provider roles
                if (_user.Roles.Contains("Admin") || _user.Roles.Contains("Provider"))
                {
                    cardManageProviders.Visibility = Visibility.Visible;
                }
            }
            else
            {
                txtRoleInfo.Text = "No roles are currently assigned to your account.";
            }
        }
    }
}