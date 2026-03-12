using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using TextBox = System.Windows.Controls.TextBox;

namespace WpfPresentation.Pages
{

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-24
    /// Summary: Code for the Create and Edit AppointmentServices
    /// Last Updated By: Hunter Jordan
    /// Last Updated 2026-02-24
    /// What Was Changed: Inital Creation
    /// </summary>
    public partial class CreateAppointmentServicePage : Page
    {
        IAppointmentServiceManager _appointmentServiceManager;
        AppointmentService _newAppointmentService;
        AppointmentService _oldAppointmentService;
        ServiceProvider _serviceProvider;
        string _providerID;
        int _appointmentSlotID;
        bool _isCreateMode;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-24
        /// Summary: Initalize the instance variables and sets _createMode to true
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public CreateAppointmentServicePage(string providerID)
        {
            InitializeComponent();
            _providerID = providerID;
            _isCreateMode = true;
            _appointmentServiceManager = new AppointmentServiceManager();
            _newAppointmentService = new AppointmentService();
            _oldAppointmentService = new AppointmentService()
            { 
                Status = "Available"
            };
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-24
        /// Summary: Initalize the instance variables and sets _createMode to false
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public CreateAppointmentServicePage(string providerID, int appointmentSlotID)
        {
            InitializeComponent();
            _providerID = providerID;
            _appointmentSlotID = appointmentSlotID;
            _isCreateMode = false;
            _appointmentServiceManager = new AppointmentServiceManager();
            _newAppointmentService = new AppointmentService();
            _oldAppointmentService = new AppointmentService();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-24
        /// Summary: Gets a ServiceProvider and Loads the view for create or edit
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-03-03
        /// What Was Changed: Added LoadEditMode()
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComboBoxs();

            if (_isCreateMode)
            {
                PopulateCreateMode();
            }
            else
            {
                PopulateEditMode();
                txtTitle.Text = $"Edit {_oldAppointmentService.ServiceName}";
                btnSave.Content = "Save Changes";
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Prefills the data using the service providers info
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void PopulateCreateMode()
        {
            try
            {
                _serviceProvider = new ServiceProviderManager().GetServiceProviderById(_providerID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }

            // Location Info
            txtStreetAddress.Text = _serviceProvider.Address;
            txtCity.Text = _serviceProvider.City;
            txtState.Text = _serviceProvider.State;
            txtZipCode.Text = _serviceProvider.ZipCode;

            // Contact Info
            txtEmail.Text = _serviceProvider.Email;
            txtPhoneNumber.Text = _serviceProvider.PhoneNumber;
            txtWebsite.Text = _serviceProvider.Website == null ? "" : _serviceProvider.Website;

            // Practice Area
            if (String.IsNullOrWhiteSpace(_serviceProvider.ServiceAreas))
            {
                string[] blankDescriptions = { };
                CreatePracticeAreaGrid(blankDescriptions);
            }
            else
            {
                string[] areas = _serviceProvider.ServiceAreas.Split(",");
                for (int i = 0; i < areas.Count(); i += 4)
                {
                    string[] str = areas.Take(4).ToArray();
                    CreatePracticeAreaGrid(str[1..4], str[0]);
                }
            }

            // Eligibility Requirements
            if (String.IsNullOrWhiteSpace(_serviceProvider.EligibilityRequirements))
            {
                CreateRequirementGrid();
            }
            else
            {
                string[] requirements = _serviceProvider.EligibilityRequirements.Split(",");
                foreach (string requirement in requirements)
                {
                    CreateRequirementGrid(requirement);
                }
            }

            // What to Expect
            txtBeforeExpect.Text = _serviceProvider.BeforeInstructions == null ? "" : _serviceProvider.BeforeInstructions;
            txtDuringExpect.Text = _serviceProvider.DuringInstructions == null ? "" : _serviceProvider.DuringInstructions;
            txtAfterExpect.Text = _serviceProvider.AfterInstructions == null ? "" : _serviceProvider.AfterInstructions;

            // Booking Methods
            chkOnlineBooking.IsChecked = _serviceProvider.OnlineBooking;
            chkPhone.IsChecked = _serviceProvider.PhoneCheckIn;
            chkOnlineQueue.IsChecked = _serviceProvider.OnlineQueueSystem;
            txtAdvanceNotice.Text = _serviceProvider.RecommendedArrivalWindow == null ? "24 - 48 hours preferred" : _serviceProvider.RecommendedArrivalWindow;

            // Modification
            expModification.Visibility = Visibility.Collapsed;

            // Deactivate 
            bdrDeactivate.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Prefills the data using the appointment service info
        ///          from the selected service
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-03-03
        /// What Was Changed: Inital Creation
        /// </summary>
        private void PopulateEditMode()
        {
            try
            {
                _oldAppointmentService = _appointmentServiceManager.GetAppointmentServiceByID(_appointmentSlotID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }

            // Service Types
            foreach (string item in cmbServiceType.Items)
            {
                if (item.Equals(_oldAppointmentService.ServiceType))
                {
                    cmbServiceType.SelectedItem = item;
                    break;
                }
            }

            // Slots Available
            txtCapacity.Text = _oldAppointmentService.Capacity.ToString();

            // Appointment Date
            dpAppointmentDate.Text = _oldAppointmentService.SlotDate.ToString();

            // Appointment Time
            TimeOnly slotTime = _oldAppointmentService.SlotTime;

            if (slotTime.ToString().Contains("PM"))
            {
                // Minus 13 because 12 for the time and 1 for the index
                cmbServiceHour.SelectedIndex = slotTime.Hour - 13;
                cmbServiceAmPm.SelectedIndex = 1;
            }
            else
            {
                cmbServiceHour.SelectedIndex = slotTime.Hour - 1;
                cmbServiceAmPm.SelectedIndex = 0;
            }

            foreach (string item in cmbServiceMinute.Items)
            {
                if (item.Equals(slotTime.Minute.ToString()))
                {
                    cmbServiceMinute.SelectedItem = item;
                    break;
                }
            }

            // Durations
            foreach (string item in cmbDuration.Items)
            {
                if (item.Equals(_oldAppointmentService.DurationMinutes + " minutes"))
                {
                    cmbDuration.SelectedItem = item;
                    break;
                }
            }

            //Service Description
            txtServiceName.Text = _oldAppointmentService.ServiceName;
            txtServiceDescription.Text = _oldAppointmentService.ServiceDescription;

            // Location Info
            txtStreetAddress.Text = _oldAppointmentService.StreetAddress;
            txtCity.Text = _oldAppointmentService.City;
            txtState.Text = _oldAppointmentService.State;
            txtZipCode.Text = _oldAppointmentService.ZipCode;

            // Contact Info
            txtEmail.Text = _oldAppointmentService.Email;
            txtPhoneNumber.Text = _oldAppointmentService.Phone == null ? "" : _oldAppointmentService.Phone;
            txtWebsite.Text = _oldAppointmentService.Website == null ? "" : _oldAppointmentService.Website;

            // Practice Area
            if (String.IsNullOrWhiteSpace(_oldAppointmentService.ServiceSpecialties))
            {
                string[] blankDescriptions = { };
                CreatePracticeAreaGrid(blankDescriptions);
            }
            else
            {
                string[] areas = _oldAppointmentService.ServiceSpecialties.Split(",");
                for (int i = 0; i < areas.Count(); i += 4)
                {
                    string[] str = areas.Take(4).ToArray();
                    CreatePracticeAreaGrid(str[1..4], str[0]);
                }
            }


            // Eligibility Requirements
            if (String.IsNullOrWhiteSpace(_oldAppointmentService.Requirements))
            {
                CreateRequirementGrid();
            }
            else
            {
                string[] requirements = _oldAppointmentService.Requirements.Split(",");

                foreach (string requirement in requirements)
                {
                    CreateRequirementGrid(requirement);
                }
            }


            // What to Expect
            txtBeforeExpect.Text = _oldAppointmentService.BeforeInstructions == null ? "" : _oldAppointmentService.BeforeInstructions;
            txtDuringExpect.Text = _oldAppointmentService.DuringInstructions == null ? "" : _oldAppointmentService.DuringInstructions;
            txtAfterExpect.Text = _oldAppointmentService.AfterInstructions == null ? "" : _oldAppointmentService.AfterInstructions;

            // Booking Methods
            chkOnlineBooking.IsChecked = _oldAppointmentService.OnlineBooking;
            chkPhone.IsChecked = _oldAppointmentService.PhoneCheckIn;
            chkOnlineQueue.IsChecked = _oldAppointmentService.OnlineQueueSystem;
            txtAdvanceNotice.Text = _oldAppointmentService.AdvanceNotice == null ? "24 - 48 hours preferred" : _oldAppointmentService.AdvanceNotice;

            // Special Notes
            txtSpecialNotes.Text = _oldAppointmentService.SpecialRequirements;

            // Modification
            expModification.Visibility = Visibility.Visible;
            expModification.IsExpanded = true;

            // Deactivate 
            bdrDeactivate.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Fills the ComboBoxs on the page 
        ///          and selects a default index
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-03-04
        /// What Was Changed: Inital Creation
        /// </summary>
        private void LoadComboBoxs()
        {
            // Service Types
            try
            {
                cmbServiceType.ItemsSource = _appointmentServiceManager.GetAppointmentServiceTypes()
                                                                       .Prepend("-- Select a service --");
                cmbServiceType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }

            // Appointment Time
            List<string> hours = new List<string>() { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            cmbServiceHour.ItemsSource = hours;
            cmbServiceHour.SelectedIndex = 8;

            List<string> minutes = new List<string>() { "00", "15", "30", "45" };
            cmbServiceMinute.ItemsSource = minutes;
            cmbServiceMinute.SelectedIndex = 0;

            cmbServiceAmPm.SelectedIndex = 0;

            // Durations
            List<string> durations = new List<string>();

            for (int i = 15; i < 120; i += 15)
            {
                durations.Add($"{i} minutes");
            }

            cmbDuration.ItemsSource = durations;
            cmbDuration.SelectedIndex = 0;

        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Attempts to add or edit an AppointmentService
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            if (_isCreateMode)
            {
                AddAppointmentService();
            }
            else
            {
                UpdateAppointmentService();
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Asks a user if they want to cancel there changes
        ///          if so then it returns them to the previous page
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            string cancelMessage = "Are you sure you want to cancel adding this appointment?";
            if (!_isCreateMode)
            {
                cancelMessage = $"Are you sure you want to cancel editing {_oldAppointmentService.ServiceName}? ";
            }

            MessageBoxResult conformationWindow = MessageBox.Show
                    (
                        cancelMessage,
                        "Confirm Cancelation",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

            if (conformationWindow == MessageBoxResult.Yes)
            {
                NavigationService?.GoBack();
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Removes a grid from the practice area section
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnDeletePracticeArea_Click(object sender, RoutedEventArgs e)
        {
            if (ugrdPracticeArea.Children.Count <= 1)
            {
                MessageBox.Show("At least one practicing area is required.");
                return;
            }

            UniformGrid contentGrid = ugrdPracticeArea;
            try
            {
                Grid removeGrid = (sender as Button).Parent as Grid;
                contentGrid.Children.Remove(removeGrid);

                RenamePracticeAreas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Adds a grid from the practice area section
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnAddPracticeArea_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string[] blankDescriptions = { };
                CreatePracticeAreaGrid(blankDescriptions);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Adds a grid from the requirements section
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnAddRequirement_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CreateRequirementGrid();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Removes a grid from the requirements section
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnDeleteRequirement_Click(object sender, RoutedEventArgs e)
        {
            if (spEligibility.Children.Count <= 1)
            {
                MessageBox.Show("At least one eligibility requirement is required.");
                return;
            }
            try
            {
                Grid removedGrid = (sender as Button).Parent as Grid;

                spEligibility.Children.Remove(removedGrid);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Creates the grid and all UIElements inside for
        ///          the Add Requirements Button, and Prefill
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void CreateRequirementGrid(string requirement = "")
        {
            StackPanel contentPanel = spEligibility;

            Grid newGrid = new Grid()
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition() { Width = new GridLength(100) }
                }
            };

            TextBox txtRequirement = new TextBox();
            txtRequirement.Text = requirement;
            txtRequirement.Margin = new Thickness(10, 5, 10, 5);
            txtRequirement.Height = 28.0;
            txtRequirement.VerticalContentAlignment = VerticalAlignment.Center;

            Button btnRemove = new Button();
            btnRemove.Content = "Remove";
            btnRemove.Margin = new Thickness(10, 5, 10, 5);
            btnRemove.Height = 28.0;
            btnRemove.Click += btnDeleteRequirement_Click;

            Grid.SetColumn(txtRequirement, 0);
            Grid.SetColumn(btnRemove, 1);

            newGrid.Children.Add(txtRequirement);
            newGrid.Children.Add(btnRemove);

            contentPanel.Children.Add(newGrid);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Creates the grid and all UIElements inside for
        ///          the Add Practice Area Button, and Prefill
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void CreatePracticeAreaGrid(string[] areaDescriptions, string areaName = "")
        {
            UniformGrid contentGrid = ugrdPracticeArea;

            Grid newGrid = new Grid()
            {
                RowDefinitions =
                {
                    new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) },
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition() { Width = new GridLength(220) },
                    new ColumnDefinition() { Width = new GridLength(120) },
                }
            };

            Label lblArea = new Label();
            lblArea.Content = "Area " + (contentGrid.Children.Count + 1);
            lblArea.Margin = new Thickness(10, 5, 10, 2);
            lblArea.FontWeight = FontWeights.Bold;

            Button btnRemove = new Button();
            btnRemove.Content = "Remove";
            btnRemove.Margin = new Thickness(10, 2, 10, 5);
            btnRemove.Height = 28.0;
            btnRemove.Click += btnDeletePracticeArea_Click;

            TextBox txtName = new TextBox();
            txtName.Text = areaName;
            txtName.Margin = new Thickness(10, 2, 10, 5);
            txtName.Height = 28.0;
            txtName.VerticalContentAlignment = VerticalAlignment.Center;

            TextBox txtDescription = new TextBox();
            txtDescription.AcceptsReturn = true;
            txtDescription.Margin = new Thickness(10, 5, 10, 5);
            txtDescription.Padding = new Thickness(5);
            txtDescription.MinHeight = 60;
            txtDescription.MaxHeight = 120;
            txtDescription.TextWrapping = TextWrapping.Wrap;

            if (areaDescriptions.Count() <= 0)
            {
                txtDescription.Text = "";
            }
            else
            {
                foreach (string description in areaDescriptions)
                {
                    txtDescription.Text += description + "\r\n";
                }
                // removes the extra new line
                txtDescription.Text = txtDescription.Text.Substring(0, txtDescription.Text.Length - 2);
            }


            Grid.SetRow(lblArea, 0);
            Grid.SetColumn(lblArea, 0);
            newGrid.Children.Add(lblArea);

            Grid.SetRow(btnRemove, 1);
            Grid.SetColumn(btnRemove, 1);
            newGrid.Children.Add(btnRemove);

            Grid.SetRow(txtName, 1);
            Grid.SetColumn(txtName, 0);
            newGrid.Children.Add(txtName);

            Grid.SetRow(txtDescription, 2);
            Grid.SetColumnSpan(txtDescription, 2);
            newGrid.Children.Add(txtDescription);

            contentGrid.Children.Add(newGrid);
        }

        #region Validation

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in the database 
        ///          Calls all other Validate methods to validate the user's input
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateInput()
        {
            bool isValid = true;

            // Appointment Slot Details
            if (!ValidateAppointmentDetails())
            {
                isValid = false;
            }

            // Service Description
            else if (!ValidateServiceDescription())
            {
                isValid = false;
            }

            // Location
            else if (!ValidateLocation())
            {
                isValid = false;
            }

            // Contact
            else if (!ValidateContactInfo())
            {
                isValid = false;
            }

            // Practice Areas
            else if (!ValidatePracticeAreas())
            {
                isValid = false;
            }

            // Eligibility Requirements
            else if (!ValidateRequirements())
            {
                isValid = false;
            }

            // What To Expect
            else if (!ValidateWhatToExpect())
            {
                isValid = false;
            }

            // Booking Methods
            else if (!ValidateBookingMethod())
            {
                isValid = false;
            }

            // Special Requirements and Notes
            else if (!ValidateSpecialRequirements())
            {
                isValid = false;
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Appointment Details section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateAppointmentDetails()
        {
            bool isValid = true;

            // Appointment Slot Details
            if (cmbServiceType.SelectedIndex <= 0)
            {
                isValid = false;
                MessageBox.Show("Please select a service type.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtCapacity.Text) ||
                    !Int32.TryParse(txtCapacity.Text, out int capacity) ||
                    capacity <= 0)
            {

                isValid = false;
                txtCapacity.Focus();
                MessageBox.Show("Number of slots must be a positive whole number.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(dpAppointmentDate.Text) ||
                    !DateOnly.TryParse(dpAppointmentDate.Text, out DateOnly dateOnly) ||
                    dateOnly <= DateOnly.FromDateTime(DateTime.Now))
            {
                isValid = false;
                MessageBox.Show("Appointment date is invalid please reenter a value.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Service Description section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateServiceDescription()
        {
            bool isValid = true;

            if (String.IsNullOrWhiteSpace(txtServiceName.Text))
            {
                isValid = false;
                txtServiceName.Focus();
                MessageBox.Show("Please enter a service name.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtServiceName.Text.Length > 100)
            {
                isValid = false;
                txtServiceName.Focus();
                MessageBox.Show("Service name is to long it must be less than 100 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtServiceDescription.Text))
            {
                isValid = false;
                txtServiceDescription.Focus();
                MessageBox.Show("Please enter a service description.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtServiceDescription.Text.Length > 2000)
            {
                isValid = false;
                txtServiceDescription.Focus();
                MessageBox.Show("Service description is to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Location section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateLocation()
        {
            bool isValid = true;

            if (String.IsNullOrWhiteSpace(txtStreetAddress.Text))
            {
                isValid = false;
                txtStreetAddress.Focus();
                MessageBox.Show("Please enter a street address.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtStreetAddress.Text.Length > 500)
            {
                isValid = false;
                txtStreetAddress.Focus();
                MessageBox.Show("Appointment location is to long it must be less than 500 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtCity.Text))
            {
                isValid = false;
                txtCity.Focus();
                MessageBox.Show("Please enter a city.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtCity.Text.Length > 100)
            {
                isValid = false;
                txtCity.Focus();
                MessageBox.Show("The city is to long it must be less than 100 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtState.Text))
            {
                isValid = false;
                txtState.Focus();
                MessageBox.Show("Please enter a state.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtState.Text.Length > 50)
            {
                isValid = false;
                txtState.Focus();
                MessageBox.Show("The state is to long it must be less than 50 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtZipCode.Text))
            {
                isValid = false;
                txtZipCode.Focus();
                MessageBox.Show("Please enter a zipcode.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (!Regex.IsMatch(txtZipCode.Text, "^(?!0{3})\\d{5}(?:-?\\d{4})?$"))
            {
                isValid = false;
                txtZipCode.Focus();
                MessageBox.Show("Please reenter the zipcode.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Contact info section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateContactInfo()
        {
            bool isValid = true;

            if (String.IsNullOrWhiteSpace(txtEmail.Text))
            {
                isValid = false;
                txtEmail.Focus();
                MessageBox.Show("Please enter an email address.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (!Regex.IsMatch(txtEmail.Text, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$") ||
                    txtEmail.Text.Length > 250)
            {
                isValid = false;
                txtEmail.Focus();
                MessageBox.Show("Please reenter your email address.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (!String.IsNullOrWhiteSpace(txtPhoneNumber.Text) && (txtPhoneNumber.Text.Length > 15 ||
                    !Regex.IsMatch(txtPhoneNumber.Text, @"^(\+\d{1,2}\s)?\(?\d{3}\)?[\s.-]\d{3}[\s.-]\d{4}$")))
            {
                isValid = false;
                txtPhoneNumber.Focus();
                MessageBox.Show("Please reenter your phone number.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (!String.IsNullOrWhiteSpace(txtWebsite.Text) && (txtWebsite.Text.Length > 250 ||
                    !Regex.IsMatch(txtWebsite.Text, @"^(https?://)?([\da-z\.-]+)\.([a-z\.]{2,6})([/\\\w \.-]*)*/?$")))
            {
                isValid = false;
                txtWebsite.Focus();
                MessageBox.Show("Please reenter your website's URL.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Practice Areas section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidatePracticeAreas()
        {
            bool isValid = true;

            for (int i = 0; i < ugrdPracticeArea.Children.Count; i++)
            {
                Grid grdArea = ugrdPracticeArea.Children[i] as Grid;

                TextBox txtName = grdArea.Children[2] as TextBox;
                TextBox txtDescription = grdArea.Children[3] as TextBox;

                string name = txtName.Text.Trim();
                string description = txtDescription.Text.Trim();
                var descriptions = description.Split("\r\n");

                // Area is blank so it's removed
                if (String.IsNullOrWhiteSpace(name) &&
                    String.IsNullOrWhiteSpace(description) &&
                    ugrdPracticeArea.Children.Count > 1)
                {
                    ugrdPracticeArea.Children.RemoveAt(i);
                    i--;
                    continue;
                }

                // Area is missing a name text
                if (String.IsNullOrWhiteSpace(name))
                {
                    isValid = false;
                    MessageBox.Show("Each practice area must have a name.", "Invalid Input",
                                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    break;
                }

                // Area is missing or has to many descriptions
                if (descriptions.Length != 3)
                {
                    isValid = false;
                    MessageBox.Show($"Practice area {name} must have exactly 3 services (one per line).", "Invalid Input",
                                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    break;
                }
            }
            RenamePracticeAreas();

            if (isValid)
            {
                string areas = BuildPracticeAreas();
                if (areas.Length > 2000)
                {
                    isValid = false;
                    MessageBox.Show("Combined practice areas are to long it must be less than 2000 characters.", "Invalid Input",
                                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Eligibility Requirements section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateRequirements()
        {
            bool isValid = true;

            string requirements = BuildRequirements();

            if (String.IsNullOrWhiteSpace(requirements))
            {
                isValid = false;
                MessageBox.Show("Please enter at least one requirement.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (requirements.Length > 2000)
            {
                isValid = false;
                MessageBox.Show("Combined requirements are to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the What To Expect section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateWhatToExpect()
        {
            bool isValid = true;

            if (String.IsNullOrWhiteSpace(txtBeforeExpect.Text))
            {
                isValid = false;
                txtBeforeExpect.Focus();
                MessageBox.Show("Please enter what a client should do before arriving.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtBeforeExpect.Text.Length > 2000)
            {
                isValid = false;
                txtBeforeExpect.Focus();
                MessageBox.Show("Before appointment is to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtDuringExpect.Text))
            {
                isValid = false;
                txtDuringExpect.Focus();
                MessageBox.Show("Please enter what a client should expect at the appointment.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtDuringExpect.Text.Length > 2000)
            {
                isValid = false;
                txtDuringExpect.Focus();
                MessageBox.Show("During appointment is to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtAfterExpect.Text))
            {
                isValid = false;
                txtAfterExpect.Focus();
                MessageBox.Show("Please enter what a client should expect after the appointment.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtAfterExpect.Text.Length > 2000)
            {
                isValid = false;
                txtAfterExpect.Focus();
                MessageBox.Show("After appointment is to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Booking Method section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateBookingMethod()
        {
            bool isValid = true;
            bool isAnyChecked = chkOnlineBooking.IsChecked == true ||
                                chkPhone.IsChecked == true ||
                                chkOnlineQueue.IsChecked == true;

            if (!isAnyChecked)
            {
                isValid = false;
                MessageBox.Show("Please make sure to select at least one booking method.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (String.IsNullOrWhiteSpace(txtAdvanceNotice.Text))
            {
                isValid = false;
                txtAdvanceNotice.Focus();
                MessageBox.Show("Please enter how much notice it preferred.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (txtAdvanceNotice.Text.Length > 500)
            {
                isValid = false;
                txtAdvanceNotice.Focus();
                MessageBox.Show("Advanced notice is to long it must be less than 500 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Returns false if the data would throw an error in 
        ///          the database for the Special Requirements section, true otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private bool ValidateSpecialRequirements()
        {
            bool isValid = true;

            if (!String.IsNullOrWhiteSpace(txtSpecialNotes.Text) &&
                txtSpecialNotes.Text.Length > 2000)
            {
                isValid = false;
                txtSpecialNotes.Focus();
                MessageBox.Show("Special notes is to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }

            return isValid;
        }

        #endregion

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-27
        /// Summary: Sets the appointmentService properties then trys to create a new record
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-27
        /// What Was Changed: Inital Creation
        /// </summary>
        private void AddAppointmentService()
        {
            try
            {
                BuildAppointmentSerivce();

                int newID = _appointmentServiceManager.AddAppointmentService(_newAppointmentService);
                _newAppointmentService.AppointmentSlotID = newID;
                AppointmentService addedAppointmentService = _appointmentServiceManager.GetAppointmentServiceByID(newID);

                if (addedAppointmentService != null)
                {
                    MessageBox.Show($"The appointment {_newAppointmentService.ServiceName} was successfully created.");
                    MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
                    mainWindow.FeatureFrame.Navigate(new DetailedAppointmentService(_newAppointmentService.AppointmentSlotID, _appointmentServiceManager));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-023-03
        /// Summary: Trys to update the users Appointment Service
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-03-03
        /// What Was Changed: Inital Creation
        /// </summary>
        private void UpdateAppointmentService()
        {
            if (String.IsNullOrWhiteSpace(txtModification.Text))
            {
                txtModification.Focus();
                MessageBox.Show("Please enter a reason for the modifications.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            else if (txtModification.Text.Length > 2000)
            {
                txtModification.Focus();
                MessageBox.Show("Modification reason is to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            try
            {
                BuildAppointmentSerivce();
                _newAppointmentService.AppointmentSlotID = _appointmentSlotID;
                _newAppointmentService.ModificationReason = txtModification.Text;

                if (_appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService))
                {
                    MessageBox.Show($"The appointment {_newAppointmentService.ServiceName} was successfully updated.");
                    MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
                    mainWindow.FeatureFrame.Navigate(new DetailedAppointmentService(_newAppointmentService.AppointmentSlotID, _appointmentServiceManager));
                }
                else
                {
                    MessageBox.Show($"The appointment {_newAppointmentService.ServiceName} could not be updated. ", "Failed update",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Iterates through the StackPanel that stores the grids of requirements
        ///          then creates a comma seperated list and returns it
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private string BuildRequirements()
        {
            string result = "";

            List<string> requirementList = new List<string>();

            for (int i = 0; i < spEligibility.Children.Count; i++)
            {
                Grid grdRequirement = spEligibility.Children[i] as Grid;
                string requirement = (grdRequirement.Children[0] as TextBox).Text.Trim().Replace(",", "");

                if (!String.IsNullOrWhiteSpace(requirement))
                {
                    requirementList.Add(requirement);
                }

                // Removes blank requirement grids
                else if (spEligibility.Children.Count > 1)
                {
                    spEligibility.Children.RemoveAt(i);
                    i--;
                }
            }

            result = String.Join(",", requirementList);
            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Iterates through the UniformGrid that stores the grids of practice areas
        ///          then creates a comma seperated list and returns it
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private string BuildPracticeAreas()
        {
            string result = "";

            List<string> areaList = new List<string>();

            for (int i = 0; i < ugrdPracticeArea.Children.Count; i++)
            {
                Grid grdArea = ugrdPracticeArea.Children[i] as Grid;

                string name = (grdArea.Children[2] as TextBox).Text.Trim();
                string description = (grdArea.Children[3] as TextBox).Text.Trim();
                var descriptions = description.Split("\r\n");

                if (!String.IsNullOrWhiteSpace(name) &&
                    !String.IsNullOrWhiteSpace(description))
                {
                    areaList.Add(name);
                    areaList.AddRange(descriptions);
                }
            }

            result = String.Join(",", areaList);
            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-27
        /// Summary: Combined the ComboBoxs under Appointment Time
        ///          to create a TimeOnly object
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-27
        /// What Was Changed: Inital Creation
        /// </summary>
        private TimeOnly BuildSlotTime()
        {
            TimeOnly result = new TimeOnly();

            string hour = cmbServiceHour.SelectedItem.ToString();
            string minute = cmbServiceMinute.SelectedItem.ToString();
            string amPm = cmbServiceAmPm.SelectedItem.ToString();

            if (amPm.Equals("PM"))
            {
                hour += Convert.ToInt32(hour) + 12;
            }

            result = TimeOnly.Parse(hour + ":" + minute);

            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Renames the Practice Areas so they don't repeat labels
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        private void RenamePracticeAreas()
        {
            UniformGrid contentGrid = ugrdPracticeArea;
            for (int i = 0; i < contentGrid.Children.Count; i++)
            {
                Grid areaGrid = contentGrid.Children[i] as Grid;
                Label areaLabel = areaGrid.Children[0] as Label;
                if (areaLabel != null)
                {
                    areaLabel.Content = "Area " + (i + 1);
                }
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-023-03
        /// Summary: Puts the basic AppointmentService together
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-03-03
        /// What Was Changed: Inital Creation
        /// </summary>
        private void BuildAppointmentSerivce()
        {
            _newAppointmentService.ProviderID = _providerID;
            _newAppointmentService.ServiceName = txtServiceName.Text;
            _newAppointmentService.ServiceDescription = txtServiceDescription.Text;
            _newAppointmentService.SlotDate = DateOnly.Parse(dpAppointmentDate.Text);
            _newAppointmentService.SlotTime = BuildSlotTime();
            _newAppointmentService.DurationMinutes = Convert.ToInt32((cmbDuration.SelectedItem.ToString()).Substring(0, 3));
            _newAppointmentService.ServiceType = cmbServiceType.SelectedItem.ToString();
            _newAppointmentService.Capacity = Convert.ToInt32(txtCapacity.Text);
            _newAppointmentService.BookedCount = 0;
            _newAppointmentService.Status = _oldAppointmentService.Status;
            _newAppointmentService.StreetAddress = txtStreetAddress.Text;
            _newAppointmentService.City = txtCity.Text;
            _newAppointmentService.State = txtState.Text;
            _newAppointmentService.ZipCode = txtZipCode.Text;
            _newAppointmentService.Phone = txtPhoneNumber.Text;
            _newAppointmentService.Email = String.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text;
            _newAppointmentService.Website = String.IsNullOrWhiteSpace(txtWebsite.Text) ? null : txtWebsite.Text;
            _newAppointmentService.ServiceSpecialties = BuildPracticeAreas();
            _newAppointmentService.Requirements = BuildRequirements();
            _newAppointmentService.BeforeInstructions = txtBeforeExpect.Text;
            _newAppointmentService.DuringInstructions = txtDuringExpect.Text;
            _newAppointmentService.AfterInstructions = txtAfterExpect.Text;
            _newAppointmentService.OnlineBooking = (bool)chkOnlineBooking.IsChecked;
            _newAppointmentService.PhoneCheckIn = (bool)chkPhone.IsChecked;
            _newAppointmentService.OnlineQueueSystem = (bool)chkOnlineQueue.IsChecked;
            _newAppointmentService.AdvanceNotice = txtAdvanceNotice.Text;
            _newAppointmentService.SpecialRequirements = txtSpecialNotes.Text;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-023-03
        /// Summary: Deactivates the Appointment Service
        ///          also makes sure the user input a reason, notes and timing.
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-03-03
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            string reason = (cmbDeactivationReason.SelectedItem as ComboBoxItem).Content.ToString();
            MessageBox.Show(reason);
            string notes = txtDeactivationNotes.Text.Trim();
            string timing = rbImmediate.IsChecked.Equals(true) ? "Immediate"
                : rbAfterService.IsChecked.Equals(true) ? "AfterCurrentPeriod"
                : "EndOfBusinessDay";

            if (String.IsNullOrWhiteSpace(reason) || reason.Equals("-- Select a Reason --"))
            {
                MessageBox.Show("Please select a deactivation reason.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            if (String.IsNullOrWhiteSpace(notes))
            {
                MessageBox.Show("Please fill out the deactivation notes.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            if (notes.Length > 2000)
            {
                MessageBox.Show("Deactivation notes are to long it must be less than 2000 characters.", "Invalid Input",
                                MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            var result = MessageBox.Show(
                    "Are you sure you want to close this service early?",
                    "Confirm Close Early",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (_appointmentServiceManager.DeactivateAppointmentService(_appointmentSlotID, reason, notes))
                {
                    MessageBox.Show("The service was successfully deactivated.");
                    MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
                    mainWindow.FeatureFrame.GoBack();
                }
                else
                {
                    MessageBox.Show("The service could not be deactivated. Please check if it is already deactivated.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }
    }
}
