using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using WpfPresentation.Pages;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 02/02/2026     
    /// Summary: ViewList page for general users and control buttons for admin roles.
    /// Last Updated By: Emilia Keller
    /// Last Updated: 02/05/2026
    /// What Was Changed: Added uservm fake to handle role permissions
    /// </summary>
    public partial class ViewListOfServiceAreasPage : Page
    {
        private IUserManager _userManager;
        private UserVM _accessToken = null;
        bool getActiveServiceLists = true;
        private IServiceListManager _serviceListManager;
        bool _focusNewItem = false;
        private ServiceListVM _serviceListVM = new ServiceListVM();


        public ViewListOfServiceAreasPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _serviceListManager = new ServiceListManager();
            _userManager = new UserManager();
            _focusNewItem = false;
            InitializeComponent();
        }


        public ViewListOfServiceAreasPage(UserVM accessToken, ServiceListVM serviceListVM)
        {
            _accessToken = accessToken;
            _serviceListVM = serviceListVM;
            _focusNewItem = true;
            _serviceListManager = new ServiceListManager();
            _userManager = new UserManager();
            InitializeComponent();

        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/06/2026     
        /// Summary: Used to focus data grid on record after insertion / alteration
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/06/2026
        /// What Was Changed: init create
        /// </summary>
        private void FocusServiceList(ServiceListVM serviceListVM, List<ServiceListVM> serviceListVMs)
        {
            foreach (var slvm in serviceListVMs)
            {
                if (serviceListVM.ServiceName == slvm.ServiceName && serviceListVM.WebsiteLink == slvm.WebsiteLink)
                {
                    datServiceList.SelectedItem = slvm;
                    datServiceList.ScrollIntoView(datServiceList.SelectedItem);
                }
            }
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/02/2026     
        /// Summary: Sets up UI to show list of service lists, along side buttons for admin use only.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/27/2026
        /// What Was Changed: Added Filter functionality
        /// </summary>
        private void SetUpServiceGridUI()
        {
            List<ServiceListVM> _serviceListVMs = new List<ServiceListVM>();
            try
            {
                if (cmbServiceTypeFilter.SelectedValue.ToString() == "System.Windows.Controls.ComboBoxItem: All Service Areas")
                {
                    _serviceListVMs = _serviceListManager.GetActiveServiceLists(getActiveServiceLists);
                }
                else if (cmbServiceTypeFilter.SelectedValue.ToString() == "System.Windows.Controls.ComboBoxItem: Virtual Only")
                {
                    _serviceListVMs = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(getActiveServiceLists, false);
                }
                else // state
                {
                    if (cmbStateFilter.SelectedValue.ToString() != "System.Windows.Controls.ComboBoxItem: Filter By State")
                    {
                        _serviceListVMs = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(getActiveServiceLists, true);
                        string filterByState = cmbStateFilter.SelectedValue.ToString();
                        filterByState = filterByState.Substring((filterByState.IndexOf("(") + 1), 2);
                        _serviceListVMs = _serviceListVMs.Where(x => x.USState == filterByState).ToList();
                    }
                    else 
                    {
                        _serviceListVMs = _serviceListManager.GetActiveServiceLists(getActiveServiceLists);
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            datServiceList.ItemsSource = null;
            datServiceList.Items.Clear();
            datServiceList.ItemsSource = _serviceListVMs;
            if (_serviceListVMs.Count == 0)
            {
                if (cmbServiceTypeFilter.SelectedValue.ToString() == "System.Windows.Controls.ComboBoxItem: All Service Areas") 
                {
                    bdrFilterRow.Visibility = Visibility.Collapsed;
                    lblServiceListEmptyMsg.Content = "No Service Listings have yet been added.";
                }
                else 
                {
                    bdrFilterRow.Visibility = Visibility.Visible;
                    lblServiceListEmptyMsg.Content = "No Service Listings Under This Filter.";
                }

                datServiceList.Visibility = Visibility.Hidden;
                lblServiceListEmptyMsg.Visibility = Visibility.Visible;
            }
            else
            {
                lblServiceListEmptyMsg.Visibility = Visibility.Collapsed;
                datServiceList.Visibility = Visibility.Visible;
                lblServiceListEmptyMsg.Visibility = Visibility.Collapsed;
                datServiceList.Columns[0].Visibility = Visibility.Hidden;
                datServiceList.Columns[1].Visibility = Visibility.Hidden;

                datServiceList.Columns[2].Visibility = Visibility.Hidden;
                datServiceList.Columns[3].Visibility = Visibility.Hidden;
                datServiceList.Columns[4].Visibility = Visibility.Hidden;
                datServiceList.Columns[4].Header = "ID";
                datServiceList.Columns[5].Header = "Service Name";
                datServiceList.Columns[5].Width = 300;
                datServiceList.Columns[6].Visibility = Visibility.Hidden;
                datServiceList.Columns[7].Visibility = Visibility.Hidden;
                datServiceList.Columns[8].Header = "Website Link";
                datServiceList.Columns[11].Visibility = Visibility.Hidden;
                datServiceList.Columns[12].Visibility = Visibility.Hidden;
            }
            if (_accessToken != null)
            {
                foreach (var role in _accessToken.Roles)
                {
                    switch (role)
                    {
                        case ("Admin"):
                            {
                                datServiceList.Columns[4].Visibility = Visibility.Visible;
                                datServiceList.Columns[4].Width = 50;
                                datServiceList.Columns[5].Width = 225;
                                btnAddServiceList.Visibility = Visibility.Visible;
                                btnDeReactivateServiceList.Visibility = Visibility.Visible;
                                btnSwitchViewActivation.Visibility = Visibility.Visible;
                                if (_focusNewItem)
                                {
                                    FocusServiceList(_serviceListVM, _serviceListVMs);
                                }
                                btnEditServiceList.Visibility = Visibility.Visible;
                                break;
                            }
                        default:
                            {
                                SetVisabilityNonAdmin();
                                break;
                            }
                    }
                }
            }
            else
            {
                SetVisabilityNonAdmin();
            }
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/06/2026     
        /// Summary: Set Visability for non admin users.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/06/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void SetVisabilityNonAdmin()
        {
            datServiceList.Columns[4].Visibility = Visibility.Hidden;
            btnAddServiceList.Visibility = Visibility.Hidden;
            btnDeReactivateServiceList.Visibility = Visibility.Hidden;
            btnSwitchViewActivation.Visibility = Visibility.Hidden;
            btnEditServiceList.Visibility = Visibility.Hidden;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/02/2026     
        /// Summary: Page load event invoking .
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/01/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SetUpServiceGridUI();
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Swaps data in the datServiceList to inactive items
        /// if already seeing inactive items, back to active items.
        /// Also Swaps Deactivate functionality to reactivate, and vis versa.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnSwitchViewActivation_Click(object sender, RoutedEventArgs e)
        {
            if (getActiveServiceLists)
            {
                btnSwitchViewActivation.Content = "View Active Service Lists";
                btnDeReactivateServiceList.Content = "Reactivate a Service List";
                lblServiceListEmptyMsg.Content = "No Service Listings have yet been deactivated.";
                txbHeader.Text = "View Inactive Service Areas";
                lblServiceListEmptyMsg.Content = "No Service Listings have yet been deactivated.";
                getActiveServiceLists = false;
            }
            else
            {
                btnSwitchViewActivation.Content = "View Inactive Service Lists";
                btnDeReactivateServiceList.Content = "Deactivate a Service List";
                lblServiceListEmptyMsg.Content = "No Service Listings have yet been added.";
                txbHeader.Text = "View Service Areas";
                lblServiceListEmptyMsg.Content = "No Service Listings have yet been added.";
                getActiveServiceLists = true;
            }
            SetUpServiceGridUI();
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Swaps data in the datServiceList to inactive items
        /// if already seeing inactive items, back to active items.
        /// Also Swaps Deactivate functionality to reactivate, and vis versa.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnDeReactivateServiceList_Click(object sender, RoutedEventArgs e)
        {
            if (datServiceList.SelectedItems.Count > 0)
            {
                ServiceListVM serviceListVM = (ServiceListVM)datServiceList.SelectedItems[0];
                string warningMessage = "";
                bool setActive = false;

                if ((string)btnDeReactivateServiceList.Content == "Deactivate a Service List")
                {
                    warningMessage = "Are you sure you want to deactivate this service list " + serviceListVM.ServiceName + "?";
                }
                else
                {
                    setActive = true;
                    warningMessage = "Are you sure you want to reactivate this service list " + serviceListVM.ServiceName + "?";
                }

                MessageBoxResult isAltered = MessageBox.Show(warningMessage, "Set Activation Confirmation", MessageBoxButton.YesNo);

                if (isAltered == MessageBoxResult.Yes)
                {
                    try
                    {
                        _serviceListManager.SetActvationOnServiceList(serviceListVM.ServiceListID, setActive);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        string userMessage = "";
                        if (setActive)
                        {
                            userMessage = serviceListVM.ServiceName + " reactivated";
                        }
                        else
                        {
                            userMessage = serviceListVM.ServiceName + " deactivated";
                        }
                        MessageBox.Show(userMessage);
                        SetUpServiceGridUI();
                    }
                }
            }
            else
            {
                MessageBox.Show("No Service List Selected.");
            }
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/07/2026     
        /// Summary: Sends admin user to add mode in CreateEditServiceAreaPage
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnAddServiceList_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CreateEditServiceAreaPage(_accessToken));
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/07/2026     
        /// Summary: event handler for double click row event for view detail
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void Row_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            ServiceListVM _serviceListVM = (ServiceListVM)datServiceList.SelectedItems[0];

            try
            {
                _serviceListVM = _serviceListManager.GetDetailsForServiceList(_serviceListVM.ServiceListID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            NavigationService?.Navigate(new CreateEditServiceAreaPage(_accessToken, _serviceListVM));
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/07/2026     
        /// Summary: event handler for to send to edit page for a service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnEditServiceList_Click(object sender, RoutedEventArgs e)
        {
            if (datServiceList.SelectedItems.Count > 0)
            {
                ServiceListVM _serviceListVM = (ServiceListVM)datServiceList.SelectedItems[0];
                // get _newServiceList to get all info to edit in edit window.
                bool setEdit = true;
                try
                {
                    _serviceListVM = _serviceListManager.GetDetailsForServiceList(_serviceListVM.ServiceListID);
                    NavigationService?.Navigate(new CreateEditServiceAreaPage(_accessToken, _serviceListVM, setEdit));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("No Service List Selected to edit.");
            }
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/27/2026     
        /// Summary: event handler for selecting service type filter
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/27/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void cmbServiceTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            List<ServiceListVM> _filteredServiceListVMs = new List<ServiceListVM>();
            if (cmbServiceTypeFilter.SelectedValue.ToString() == "System.Windows.Controls.ComboBoxItem: State")
            {
                if (cmbStateFilter.SelectedValue.ToString() != "System.Windows.Controls.ComboBoxItem: Filter By State")
                {
                    SetUpServiceGridUI();
                }
                cmbStateFilter.Visibility = Visibility.Visible;
            }
            else if (cmbServiceTypeFilter.SelectedValue.ToString() == "System.Windows.Controls.ComboBoxItem: All Service Areas")
            {
                if (datServiceList != null)
                {
                    SetUpServiceGridUI();
                }
                cmbStateFilter.Visibility = Visibility.Hidden;
            }
            else  // virtual only
            {

                SetUpServiceGridUI();
                cmbStateFilter.Visibility = Visibility.Hidden;
            }
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/27/2026     
        /// Summary: event handler for selecting filter by state
        /// Last Updated By: Emilia Keller
        /// Last Updated: 04/10/2026
        /// What Was Changed: Added {} to meet coding standards
        /// </summary>
        private void cmbStateFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbStateFilter.SelectedValue.ToString() != "System.Windows.Controls.ComboBoxItem: Filter By State")
            { 
                SetUpServiceGridUI(); 
            }
            
        }
    }
}