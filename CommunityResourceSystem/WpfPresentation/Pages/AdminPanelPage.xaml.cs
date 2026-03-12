using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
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
using WpfPresentation.Features.MODULE;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/18/2026
    /// Summary: Admin Panel page that serves as a centralized navigation hub for
    ///          administrative functions within the Community Support System. Requires
    ///          the "Admin" role on the authenticated user's access token. Organizes
    ///          admin-accessible features into categorized card-style navigation buttons
    ///          covering User Management, Service Providers, Donations, Programs,
    ///          Inventory, and Communications.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/18/2026
    /// What was Changed: Initial Creation.
    /// </summary>
    public partial class AdminPanelPage : Page
    {
        private MainWindow _parent;
        private UserVM _accessToken;
        private IAnnouncementManager _announcementManager;

        public AdminPanelPage(UserVM? accessToken)
        {
            _accessToken = accessToken;
        }


        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Constructor that accepts the parent MainWindow and the authenticated
        ///          user's access token. Verifies that the user has the "Admin" role
        ///          before displaying the panel contents. Sets the admin name in the header.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        /// <param name="parent">The parent MainWindow that hosts this page and provides
        ///                       frame navigation.</param>
        /// <param name="accessToken">The authenticated user's UserVM access token containing
        ///                            their name, roles, and account information.</param>
        public AdminPanelPage(MainWindow parent, UserVM accessToken)
        {
            InitializeComponent();
            _parent = parent;
            _accessToken = accessToken;
            _announcementManager = new AnnouncementManager();

            // Verify admin role
            if (_accessToken == null
                || _accessToken.Roles == null
                || !_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "You do not have permission to access the Admin Panel.",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Display admin name in header
            txtAdminName.Text = "Logged in as: "
                + _accessToken.GivenName + " " + _accessToken.FamilyName
                + " (Admin)";
        }

        
        // ================================================================
        // USER MANAGEMENT
        // ================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the SelectUsersAdminPage where the admin can view
        ///          and manage all user accounts in the system.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnManageUsers_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new SelectUsersAdminPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the pgManageBans page where the admin can view,
        ///          add, and lift user bans and restrictions.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnManageBans_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new pgManageBans(_parent, _accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the AddEditUserAccount page to create a new
        ///          user account in the system.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnCreateAccount_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new AddEditUserAccount(_parent));
        }

        // ================================================================
        // SERVICE PROVIDERS
        // ================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the ViewAllServiceProvidersPage to display the
        ///          complete list of service providers.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnViewProviders_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new ViewAllServiceProvidersPage());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the ManageServiceProviderPage in CREATE mode
        ///          with the current admin's user ID set as the creator.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnCreateProvider_Click(object sender, MouseButtonEventArgs e)
        {
            var createPage = new ManageServiceProviderPage();
            createPage.CurrentUserId = _accessToken.UserID;
            _parent.FeatureFrame.Navigate(createPage);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the ViewListOfServiceAreasPage where the admin
        ///          can view and manage service area definitions.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnServiceAreas_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new ViewListOfServiceAreasPage(_accessToken));
        }

        // ================================================================
        // DONATIONS & SUPPORT
        // ================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the pgManageDonations page where the admin
        ///          can view and manage donation records.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnManageDonations_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new pgManageDonations(_parent));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the pgWhereToDonate page to view donation
        ///          drop-off locations and guidelines.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnWhereToDonate_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new pgWhereToDonate(_parent));
        }

        // ================================================================
        // PROGRAMS & SCHEDULING
        // ================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the ViewAllCourses page where the admin
        ///          can browse all courses in the system.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnViewCourses_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new ViewAllCourses(_accessToken.UserID.ToString()));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the CreateOrEditMeetingPage where the admin
        ///          can schedule a new meeting or event.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnCreateMeeting_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new CreateOrEditMeetingPage(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the ViewDetailMeetingPage where the admin
        ///          can view details on scheduled meetings.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnViewMeetingDetail_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new ViewDetailMeetingPage());
        }

        // ================================================================
        // INVENTORY & FACILITIES
        // ================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the ViewItemLocations page where the admin
        ///          can view and manage item storage locations.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnItemLocations_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new ViewItemLocations(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the ViewPerishableLocations page where the admin
        ///          can view and manage perishable storage locations.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnPerishableLocations_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new ViewPerishableLocations(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the VehicleListPage where the admin can view
        ///          and manage fleet vehicles.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnVehicles_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(
                new VehicleListPage(new VehicleManager(), _accessToken));
        }

        // ================================================================
        // COMMUNICATIONS
        // ================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/18/2026
        /// Summary: Navigates to the AnnouncementAddEditViewPage where the admin
        ///          can create a new system announcement.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/18/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void btnAnnouncements_Click(object sender, MouseButtonEventArgs e)
        {
            _parent.FeatureFrame.Navigate(
                new AnnouncementAddEditViewPage(_announcementManager));
        }
    }
}
