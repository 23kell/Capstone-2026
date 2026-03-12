using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
// TODO: Add these using statements as needed:
// using DataDomain;
// using LogicLayerInterfaces;
// using LogicLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 02/22/2026
    /// Summary: A page for viewing all provider restrictions.
    /// Last Updated By: Lawson Brandenburg
    /// Last Updated: 02/22/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public partial class ViewProviderRestrictionDetail : Page
    {
        IProviderRestrictionManager _providerRestrictionManager;
        UserVM _accessToken;
        ServiceProviderManager _serviceProviderManager;
        int _providerRestrictionID;
        ProviderRestrictionVM _providerRestriction;
        // TODO: Add your manager interfaces here
        // Example:
        // private IAppointmentManager _appointmentManager;

        public ViewProviderRestrictionDetail(UserVM accessToken, int providerRestrictionID, IProviderRestrictionManager providerRestrictionManager)
        {
            _providerRestrictionID = providerRestrictionID;
            _serviceProviderManager = new ServiceProviderManager();
            _providerRestrictionManager = providerRestrictionManager;
            _providerRestriction = new ProviderRestrictionVM();
            _accessToken = accessToken;
            InitializeComponent();

            // TODO: Initialize your managers here
            // Example:
            // _appointmentManager = new AppointmentManager();
        }
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: The load event for the page.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _providerRestriction = _providerRestrictionManager.GetAProviderRestrictionByID(_providerRestrictionID);
            }
            catch (Exception ex)
            {

                MessageBox.Show("There was an issue getting this restriction, " + ex.InnerException.Message);
            }
            lblUserFullName.Content = _providerRestriction.FullName;
            lblUserID.Content = "User ID: " + _providerRestriction.UserID;
            txtAdditionalNotes.Text = _providerRestriction.AdditionalNotes;
            txtDateImplemented.Text = _providerRestriction.CreatedAt.ToString();
            txtImplementedBy.Text = _providerRestriction.OrganizationName;
            txtRestrictionDuration.Text = _providerRestriction.RestrictionDuration.ToString();
            txtRestrictionReason.Text = _providerRestriction.RestrictionReason;
            txtRestrictionType.Text = _providerRestriction.RestrictionType;
        }
        

        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: A method for checking if the user can be sent back and is sent back if they can be.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/23/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void SendUserBack()
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: A method for sending the user to the edit page from this one.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/23/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnEditRestriction_Click(object sender, RoutedEventArgs e)
        {
            _providerRestriction = _providerRestrictionManager.GetAProviderRestrictionByID(_providerRestrictionID);
            CreateOrEditProviderRestriction createOrEditProviderRestriction = new CreateOrEditProviderRestriction(_accessToken, _providerRestrictionManager, _providerRestriction);
            NavigationService.Navigate(createOrEditProviderRestriction);
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: A click event to send the user back to their previous page.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/23/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnBackToList_Click(object sender, RoutedEventArgs e)
        {
            SendUserBack();
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: A click event for the deactivate button.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/01/2026
        /// Changes: added deactivation functionality.
        /// </summary>
        private void btnDeactivateRestriction_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are your sure you want to deactivate this restriction?", "Question", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {

                    _providerRestrictionManager.DeactivateProviderRestriction(_providerRestrictionID);
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Deactivating the restriction failed");
                }
                MessageBox.Show("Restriction successfully deactivated");
                SendUserBack();
            }
        }

        // TODO: Add additional event handlers for your controls here
        // Example:
        // private void cmbServiceType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        // {
        //     // Handle selection change
        // }
    }
}