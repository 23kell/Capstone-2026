using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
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
    /// Creator: Hunter Jordan
    /// Created: 2026-02-17
    /// Summary: Code for View a Detailed AppointmentService page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-17
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class DetailedAppointmentService : Page
    {
        private IAppointmentServiceManager _appointmentServiceManager;
        private AppointmentService _appointmentService;
        private ServiceProvider _serviceProvider;
        private int _appointmentSlotID;
        private readonly UserVM? _currentUser;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-17
        /// Summary: Constructor to initialize the AppointmentServiceManager
        ///          and the appointmentSlotID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        public DetailedAppointmentService(int appointmentSlotID, IAppointmentServiceManager appointmentServiceManager)
        {
            InitializeComponent();
            _appointmentServiceManager = appointmentServiceManager;
            _appointmentSlotID = appointmentSlotID;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/27/2026
        /// Summary: Constructor overload that also accepts an optional UserVM so the
        ///          logged-in user context is preserved when navigating from
        ///          ViewAppointmentServices through to CreateAppointmentPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public DetailedAppointmentService(int appointmentSlotID,
                        IAppointmentServiceManager appointmentServiceManager,
                        UserVM? currentUser)
        {
            InitializeComponent();
            _appointmentServiceManager = appointmentServiceManager;
            _appointmentSlotID = appointmentSlotID;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-17
        /// Summary: Loads the page content and get the AppointmentService
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _appointmentService = _appointmentServiceManager.GetAppointmentServiceByID(_appointmentSlotID);
                _serviceProvider = new ServiceProviderManager().GetServiceProviderById(_appointmentService.ProviderID);
                DisplayPageContent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);

                MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
                mainWindow.FeatureFrame.GoBack();
            }
        }



        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-20
        /// Summary: Registers for the Appointment from the page
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Replaced "Needs implementation" stub with navigation to
        ///                   CreateAppointmentPage(_currentUser, _serviceProvider,
        ///                   _appointmentService). Added null check for _currentUser
        ///                   with a friendly authentication prompt.
        /// </summary>
        private void btnBook_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show(
                    "Please log in to book an appointment.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.FeatureFrame.Navigate(
                new CreateAppointmentPage(_currentUser, _serviceProvider, _appointmentService));
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-17
        /// Summary: Brings the user back to the list view page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.FeatureFrame.GoBack();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-17
        /// Summary: Sends the user to another services details page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;

            if (button?.DataContext is AppointmentServiceVM appointment)
            {
                int id = appointment.AppointmentSlotID;
                MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
                mainWindow.FeatureFrame.Navigate(new DetailedAppointmentService(id, _appointmentServiceManager));
            }


        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Uses the other Display methods to load the 
        ///          AppointmentService to the page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayPageContent()
        {
            // Title
            txtTitle.Text = _appointmentService.ServiceName + " Information";

            // Service Overiew
            txtDescription.Text = _appointmentService.ServiceDescription;

            // Availability
            txtDuration.Text = _appointmentService.DurationMinutes.ToString() + " minutes";
            txtAvailableDate.Text = _appointmentService.SlotDate.ToString() + " at " + _appointmentService.SlotTime.ToString();
            DisplayBookingMethods();
            txtNotice.Text = _appointmentService.AdvanceNotice;
            int remainingSpots = (int)(_appointmentService.Capacity - _appointmentService.BookedCount);
            txtRemainingSpot.Text = remainingSpots.ToString();

            // Location
            DisplayLocation();

            // Eligibility
            DisplayEligibilityCriteria();

            // Prcactice Areas
            DisplayPracticeArea();

            // What To Expect
            DisplayWhatToExpect();

            // Special Requirements
            if (String.IsNullOrWhiteSpace(_appointmentService.SpecialRequirements))
            {
                expNotes.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtSpecialRequirements.Text = _appointmentService.SpecialRequirements;
            }
            // Related Services
            DisplayRelatedServices();

        }


        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-25
        /// Summary: Displays the content in the
        ///          What to Expect section of the page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-25
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayWhatToExpect()
        {
            txtBeforeExpect.Text = "";
            txtDuringExpect.Text = "";
            txtAfterExpect.Text = "";

            var beforeExpect = _appointmentService.BeforeInstructions.Split(",");

            for (int i = 0; i < beforeExpect.Length; i++)
            {
                txtBeforeExpect.Text += beforeExpect[i] + "\n";
            }

            var duringExpect = _appointmentService.DuringInstructions.Split(",");

            for (int i = 0; i < duringExpect.Length; i++)
            {
                txtDuringExpect.Text += duringExpect[i] + "\n";
            }

            var afterExpect = _appointmentService.AfterInstructions.Split(",");

            for (int i = 0; i < afterExpect.Length; i++)
            {
                txtAfterExpect.Text += afterExpect[i] + "\n";
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Displays the content in the 
        ///          Location section of the page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        public void DisplayLocation()
        {
            string streetAddress = _appointmentService.StreetAddress;
            string city = _appointmentService.City;
            string state = _appointmentService.State;
            string zipCode = _appointmentService.ZipCode;
            txtAddress.Text = streetAddress + "\n" + city + "," + state + ", " + zipCode; ;

            if (_appointmentService.Phone == null)
            {
                lblPhone.Visibility = Visibility.Collapsed;
                txtPhone.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtPhone.Text = _appointmentService.Phone;
            }

            if (_appointmentService.Email == null)
            {
                lblEmail.Visibility = Visibility.Collapsed;
                txtEmail.Visibility = Visibility.Collapsed;
                txtPhone.Padding = new Thickness(20, 0, 0, 5);
            }
            else
            {
                txtEmail.Text = _appointmentService.Email;
            }

            if (_appointmentService.Website == null)
            {
                //hide section
                lblWebsite.Visibility = Visibility.Collapsed;
                txtWebsite.Visibility = Visibility.Collapsed;
                txtEmail.Padding = new Thickness(20, 0, 0, 5);
            }
            else
            {
                txtWebsite.Text = _serviceProvider.Website;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Displays the content in the 
        ///          Location section of the page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayBookingMethods()
        {
            if (_appointmentService.OnlineBooking)
            {
                TextBlock txtBooking = new TextBlock()
                {
                    Text = "• Online Booking",
                    Margin = new Thickness(40, 2, 0, 2),
                };
                panelBookingMethod.Children.Add(txtBooking);
            }

            if (_appointmentService.PhoneCheckIn)
            {
                TextBlock txtBooking = new TextBlock()
                {
                    Text = "• Phone " + _appointmentService.Phone,
                    Margin = new Thickness(40, 2, 0, 2),
                };
                panelBookingMethod.Children.Add(txtBooking);
            }

            if (_appointmentService.OnlineQueueSystem)
            {
                TextBlock txtBooking = new TextBlock()
                {
                    Text = "• Online Queue System",
                    Margin = new Thickness(40, 2, 0, 2),
                };
                panelBookingMethod.Children.Add(txtBooking);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Displays the content in the 
        ///          Eligibility section of the page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayEligibilityCriteria()
        {
            string[] eligibilities = _appointmentService.Requirements.Split(",");

            foreach (string eligibility in eligibilities)
            {
                TextBlock txtEligibility = new TextBlock()
                {
                    Text = "✓ " + eligibility,
                    Margin = new Thickness(40, 2, 0, 2),
                };

                panelEligibility.Children.Add(txtEligibility);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Displays the content in the 
        ///          Practice Area section of the page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayPracticeArea()
        {
            // Stored as Title,Description,Description,Description,Title,...
            var practiceArr = _appointmentService.ServiceSpecialties.Split(",");

            // Creates an anonymous object to insert into the itemPractice section
            var paired = practiceArr.Select((value, index) => new { value, index })
                                     .Where(x => x.index % 4 == 0)
                                     .Select(x => new
                                     {
                                         Title = x.value,
                                         Description = string.Join("\n", practiceArr.Skip(x.index + 1).Take(3))
                                     });

            itemPractice.ItemsSource = paired;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Displays the content in the 
        ///          Related Services section of the page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DisplayRelatedServices()
        {
            itemRelated.ItemsSource = _appointmentServiceManager.GetRelatedAppointmentServices(_appointmentSlotID, _appointmentService.ServiceType);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Brings the user back to the previous page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnGoBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            if (mainWindow != null)
            {
                mainWindow.FeatureFrame.GoBack();
            }
        }
    }
}
