using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: Code for View list of AppointmentServices page
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/27/2026
    /// What Was Changed: Added optional UserVM currentUser parameter to both constructors;
    ///                   stored as _currentUser field; passed through to
    ///                   DetailedAppointmentService in btnDetail_Click so the booking
    ///                   flow has the logged-in user available for CreateAppointmentPage.
    /// </summary>
    public partial class ViewAppointmentServices : Page
    {
        PaginatedResult<AppointmentServiceVM> _appointmentServiceVMs;
        IAppointmentServiceManager _appointmentServiceManager;
        ServiceProvider _accessToken;
        private UserVM? _currentUser;
        private int _currentPage;

        private const int PageSize = 10;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Constructor to initialize the AppointmentServiceManager and save the
        ///          ServiceProvider. Accepts an optional UserVM for passing through to the
        ///          booking flow via DetailedAppointmentService.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Added optional UserVM currentUser parameter; stored as _currentUser.
        /// </summary>
        public ViewAppointmentServices(ServiceProvider accessToken, UserVM? currentUser = null)
        {
            InitializeComponent();
            _appointmentServiceManager = new AppointmentServiceManager();
            _currentPage = 1;
            _accessToken = accessToken;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Constructor to initialize the AppointmentServiceManager passed in and save
        ///          the ServiceProvider. Accepts an optional UserVM for passing through to the
        ///          booking flow via DetailedAppointmentService.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Added optional UserVM currentUser parameter; stored as _currentUser.
        /// </summary>
        public ViewAppointmentServices(ServiceProvider accessToken, IAppointmentServiceManager appointmentServiceManager, UserVM? currentUser = null)
        {
            InitializeComponent();
            _appointmentServiceManager = appointmentServiceManager;
            _currentPage = 1;
            _accessToken = accessToken;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Loads the pages content
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            FillComboBoxes();
            cmbServiceType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;

            FillDataTemplate();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Resets the selected filters
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void txtClearFilter_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            cmbServiceType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: When the comboboxes selection is changed it 
        ///          trys to reload the data but with a filter
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void comboBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                FillDataTemplate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Loads the data for the combo boxes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void FillComboBoxes()
        {
            try
            {
                cmbServiceType.ItemsSource = _appointmentServiceManager.GetServiceTypesByProviderID(_accessToken.ProviderID).Prepend("All Categories");
                cmbStatus.ItemsSource = _appointmentServiceManager.GetStatuses().Prepend("All Availabilities");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Loads the data for the list of appointments
        ///          If a combobox selectedItem changes it trys to apply a filter
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void FillDataTemplate()
        {
            if (0 < cmbServiceType.SelectedIndex && 0 < cmbStatus.SelectedIndex)
            {
                // both filters
                _appointmentServiceVMs = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(_accessToken.ProviderID,
                                                                                        status: (string)cmbStatus.SelectedItem,
                                                                                        serviceType: (string)cmbServiceType.SelectedItem,
                                                                                        pageNumber: _currentPage,
                                                                                        pageSize: PageSize);
            }
            else if (0 < cmbServiceType.SelectedIndex)
            {
                // apply a Availability filter
                _appointmentServiceVMs = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(_accessToken.ProviderID,
                                                                                        serviceType: (string)cmbServiceType.SelectedItem,
                                                                                        pageNumber: _currentPage,
                                                                                        pageSize: PageSize);
            }
            else if (0 < cmbStatus.SelectedIndex)
            {
                // apply a serviceType filter
                _appointmentServiceVMs = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(_accessToken.ProviderID,
                                                                                        status: (string)cmbStatus.SelectedItem,
                                                                                        pageNumber: _currentPage,
                                                                                        pageSize: PageSize);
            }
            else
            {
                // no filter
                _appointmentServiceVMs = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(_accessToken.ProviderID,
                                                                                        pageNumber: _currentPage,
                                                                                        pageSize: PageSize);
            }

            itemAppointment.ItemsSource = _appointmentServiceVMs.Item;
            DisplayPagination();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Hides btnNextPage if there isn't a second page
        ///          also updates the Page count at the bottom to match the
        ///          Pagination results.
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayPagination()
        {
            if (_appointmentServiceVMs.TotalPages <= 1)
            {
                btnNextPage.IsEnabled = false;
                lblCurrentPage.Content = "Page 1 of 1";
            }
            else
            {
                btnNextPage.IsEnabled = true;
                lblCurrentPage.Content = "Page " + _currentPage + " of " + _appointmentServiceVMs.TotalPages;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Loads the Detailed View for the Appointment Service attached to the button.
        ///          Passes _currentUser through to DetailedAppointmentService so the Book
        ///          Appointment button can navigate to CreateAppointmentPage with the logged-in
        ///          user already available.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Added _currentUser as third argument to DetailedAppointmentService.
        /// </summary>
        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button?.DataContext is AppointmentServiceVM selectedAppointment)
            {
                int id = selectedAppointment.AppointmentSlotID;

                MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
                mainWindow.FeatureFrame.Navigate(new DetailedAppointmentService(id, _appointmentServiceManager, _currentUser));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-20
        /// Summary: Loads the edit Appointment page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-20
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);

            if (mainWindow == null)
            {
                return;
            }

            Button button = sender as Button;

            if (button?.DataContext is AppointmentServiceVM selectedAppointment)
            {
                int id = selectedAppointment.AppointmentSlotID;
                mainWindow.FeatureFrame.Navigate(new CreateAppointmentServicePage(_accessToken.ProviderID, id));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-20
        /// Summary: Deactivate or Reactivate the service depending on the 
        ///          Active property of the Appointment
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Added implementation
        /// </summary>
        private void btnActivate_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button?.DataContext is not AppointmentServiceVM selectedAppointment)
            {
                return;
            }
            int id = selectedAppointment.AppointmentSlotID;

            if (!selectedAppointment.Active)
            {
                ReactivateService(id);
            }
            else
            {
                DeactivateService(id);
            }

        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Deactivates the selected Appointment Service
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Inital Creation
        /// </summary>
        private void DeactivateService(int id)
        {
            var result = MessageBox.Show(
                                "Are you sure you want to close this service early?\n\n" +
                                "This will deactivate the service immediately.",
                                "Confirm Close Early",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {

                string reason = "Closed early by provider";
                string notes = "Service closed early from list view";

                if (_appointmentServiceManager.DeactivateAppointmentService(id, reason, notes))
                {
                    MessageBox.Show("The service was successfully deactivated.");
                }
                else
                {
                    MessageBox.Show("The service could not be deactivated. Please check if it is already deactive.");
                }

                FillDataTemplate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Reactivates the selected Appointment Service
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-04
        /// What Was Changed: Inital Creation
        /// </summary>
        private void ReactivateService(int id)
        {
            var result = MessageBox.Show(
                                "Are you sure you want to reopen this service?",
                                "Confirm Close Early",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (_appointmentServiceManager.ReactivateAppointmentService(id))
                {
                    MessageBox.Show("The service was successfully reactivated.");
                }
                else
                {
                    MessageBox.Show("The service could not be reactivated. Please check if it is already active.");
                }

                FillDataTemplate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Requery the list of provider's appointmnet
        ///          with the updated page number
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnPreviosPage_Click(object sender, RoutedEventArgs e)
        {
            _currentPage--;
            lblCurrentPage.Content = "Page " + _currentPage + " of " + _appointmentServiceVMs.TotalPages;

            FillDataTemplate();

            if (_appointmentServiceVMs.PageNumber < _appointmentServiceVMs.TotalPages)
            {
                btnNextPage.IsEnabled = true;
            }
            if (_currentPage == 1)
            {
                btnPreviosPage.IsEnabled = false;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Requery the list of provider's appointmnet
        ///          with the updated page number
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnNextPage_Click(object sender, RoutedEventArgs e)
        {
            _currentPage++;
            lblCurrentPage.Content = "Page " + _currentPage + " of " + _appointmentServiceVMs.TotalPages;

            FillDataTemplate();

            if (_currentPage > 1)
            {
                btnPreviosPage.IsEnabled = true;
            }

            if (_currentPage == _appointmentServiceVMs.TotalPages)
            {
                btnNextPage.IsEnabled = false;
            }
        }
    }
}
