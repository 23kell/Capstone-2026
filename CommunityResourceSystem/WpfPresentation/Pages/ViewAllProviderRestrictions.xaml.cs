using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;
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
    public partial class ViewAllProviderRestrictions : Page
    {
        IProviderRestrictionManager _providerRestrictionManager;
        UserVM _accessToken;
        ServiceProviderManager _serviceProviderManager;
        ProviderRestriction _providerRestriction;
        bool _pageLoaded;
        // TODO: Add your manager interfaces here
        // Example:
        // private IAppointmentManager _appointmentManager;

        public ViewAllProviderRestrictions(UserVM accessToken)
        {
            _pageLoaded = false;
            _serviceProviderManager = new ServiceProviderManager();
            _providerRestrictionManager = new ProviderRestrictionManager();
            _providerRestriction = new ProviderRestriction();
            _accessToken = accessToken;
            InitializeComponent();

            // TODO: Initialize your managers here
            // Example:
            // _appointmentManager = new AppointmentManager();
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The click event handler for clicking the details button.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void Details_Click(object sender, RoutedEventArgs e)
        {
            var restriction = (ProviderRestrictionVM)((Button)sender).DataContext;
            int restrictionID = restriction.RestrictionID;
            ViewProviderRestrictionDetail viewRestrictionDetail = new ViewProviderRestrictionDetail(_accessToken, restrictionID, _providerRestrictionManager);
            NavigationService.Navigate(viewRestrictionDetail);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The click event handler for clicking the edit button.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/10/2026
        /// What was Changed: Placed some dangerous code inside a try-catch.
        /// </summary>
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var restriction = (ProviderRestrictionVM)((Button)sender).DataContext; 
            try
            {
                _providerRestriction = _providerRestrictionManager.GetAProviderRestrictionByID(restriction.RestrictionID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("There was an issue getting the restriction for editting, " + ex);
            }
            _providerRestriction.RestrictionID = restriction.RestrictionID;
            CreateOrEditProviderRestriction createOrEditProviderRestriction = new CreateOrEditProviderRestriction(_accessToken, _providerRestrictionManager, _providerRestriction);
            NavigationService.Navigate(createOrEditProviderRestriction);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The click event handler for clicking the deactivate button.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/17/2026
        /// What was Changed: Added reactivating functionality.
        /// </summary>
        private void Deactivate_Click(object sender, RoutedEventArgs e)
        {

            var restriction = (ProviderRestrictionVM)((Button)sender).DataContext;
            int restrictionID = restriction.RestrictionID;
            bool isActive = restriction.StatusLabel == "Active";

            string action = isActive ? "deactivate" : "activate";
            string successMessage = isActive
                ? "Restriction successfully deactivated"
                : "Restriction successfully activated";

            if (MessageBox.Show($"Are you sure you want to {action} this restriction?",
                    "Question",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    if (isActive)
                    {
                        _providerRestrictionManager.DeactivateProviderRestriction(restrictionID);
                    }
                    else
                    {
                        _providerRestrictionManager.ReactivateProviderRestriction(restrictionID);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to {action} the restriction because " + ex);
                    return;
                }

                MessageBox.Show(successMessage);
                FillRestrictionList();

            }
        }
        // Used to check if the data has already been loaded before.
        bool tabRestrictionDataLoaded = false;
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The load event for the page.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

            cmbProviderNames.SelectedIndex = 0;
            cmbRestrictionTypeFilter.SelectedIndex = 0;
            cmbRestrictionStatusFilter.SelectedIndex = 0;
            FillRestrictionList();
            _pageLoaded = true;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: A method for populating the listbox with the required information.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What was Changed: Added functionality for populating the filter fields.
        /// </summary>
        private void FillRestrictionList()
        {
            string providerID = null;
            lstboxRestrictions.ItemsSource = null;
            lstboxRestrictions.Items.Clear();
            cmbProviderNames.ItemsSource = null;
            cmbProviderNames.Items.Clear();
            cmbRestrictionTypeFilter.ItemsSource = null;
            cmbRestrictionTypeFilter.Items.Clear();

            try
            {
                cmbProviderNames.ItemsSource = _serviceProviderManager
                    .GetServiceProvidersByUserId(_accessToken.UserID);
                cmbProviderNames.DisplayMemberPath = "OrganizationName";
                cmbProviderNames.SelectedValuePath = "ProviderID";
                cmbRestrictionTypeFilter.ItemsSource = _providerRestrictionManager.GetProviderRestrictionTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("There was an issue populating some fields, " + ex);
            }
            if (cmbProviderNames.Items.Count > 0)
            {
                cmbProviderNames.SelectedIndex = 0;
            }
            try
            {
                providerID = cmbProviderNames.SelectedValue.ToString();
                if (providerID == null)
                {
                    MessageBox.Show("You are not registered as a service provider");
                    SendUserBack();
                    return;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("The following issue has arisen while attempting to validate you as a service provider, " + ex.InnerException.Message);
            }
            try
            {
                lstboxRestrictions.ItemsSource = _providerRestrictionManager.GetAllProviderRestrictionsByActive(providerID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("There was an issue populating the list, " + ex);
            }
            tabRestrictionDataLoaded = true;
            cmbRestrictionStatusFilter.SelectedIndex = 0;
            cmbRestrictionTypeFilter.SelectedIndex = 0;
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
        /// Summary: The click event for the Clear Filters button.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/02/2026
        /// Changes: Extracted ClearFilters to its own method for use elsewhere.
        /// </summary>
        private void btnClearRestrictionFilters_Click(object sender, RoutedEventArgs e)
        {
            ClearFilterList();
        }

        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: A method for clearing all of the filters for the viewall.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/02/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ClearFilterList()
        {
            cmbRestrictionStatusFilter.SelectedIndex = 0;
            cmbRestrictionTypeFilter.SelectedIndex = 0;
            dtepckStartDate.Text = string.Empty;
            dtepckEndDate.Text = string.Empty;
            FillRestrictionList();
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: A method for checking if the user can be sent back and is sent back if they can be.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/24/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnAddRestriction_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateOrEditProviderRestriction(_accessToken, _providerRestrictionManager));
        }

        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: A method checking when the restriction status filter changes.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/02/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void cmbRestrictionStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbRestrictionStatusFilter.SelectedIndex == 0)
            {
                return;
            }
            else
            {
                FilterProviderRestrictions();
            }
        }

        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: A method for checking when the restriction type filter changes.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/02/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void cmbRestrictionTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
                FilterProviderRestrictions();
            
        }

        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: A method for checking of the start date datepicker changes then executes logic for filtering.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/02/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void dtepckStartDate_CalendarClosed(object sender, RoutedEventArgs e)
        {
            if (dtepckStartDate.Text == string.Empty)
            {
                return;
            }
            else
            {
                FilterProviderRestrictions();
            }
        }

        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: A method for checking of the end date datepicker changes then executes logic for filtering.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/02/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void dtepckEndDate_CalendarClosed(object sender, RoutedEventArgs e)
        {
            if (dtepckEndDate.Text == string.Empty)
            {
                return;
            }
            else
            {
                FilterProviderRestrictions();
            }
        }


        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: A helper method which gets all the fields for the restriction then fills in
        ///     the list box with the returned list.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/04/2026
        /// What Was Changed: Added protection against early loading triggers.
        /// </summary>
        public void FilterProviderRestrictions()
        {
            bool? isActive;
            string providerID;
            DateTime? startDate;
            DateTime? endDate;
            string? restrictionType;

            if (!_pageLoaded)
            {
                return;
            }
            if (cmbRestrictionStatusFilter.SelectedIndex ==  0)
            {
                isActive = true;
            }
            else if (cmbRestrictionStatusFilter.SelectedIndex == 1)
            {
                isActive = false;
            }
            else
            {
                isActive = null;
            }
            if (cmbProviderNames.SelectedValue == null)
            {
                return;
            }
            else
            {
                providerID = cmbProviderNames.SelectedValue.ToString();
            }
            if (dtepckStartDate.SelectedDate == null)
            {
                startDate = null;
            }
            else
            {
                startDate = dtepckStartDate.SelectedDate;
            }
            if (dtepckEndDate.SelectedDate == null)
            {
                endDate = null;
            }
            else
            {
                endDate = dtepckEndDate.SelectedDate;
            }
            if (cmbRestrictionTypeFilter.SelectedIndex == 0)
            {
                restrictionType = null;
            }
            else
            {
                restrictionType = cmbRestrictionTypeFilter.SelectedItem.ToString();
            }

            lstboxRestrictions.ItemsSource = null;
            lstboxRestrictions.Items.Clear();
            try
            {
                lstboxRestrictions.ItemsSource = _providerRestrictionManager.GetFilteredListOfProviderRestrictionVMs(isActive, restrictionType, providerID, startDate, endDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show("There was an error when trying to filter the restrictions, " + ex);
            }
        }
    }
}