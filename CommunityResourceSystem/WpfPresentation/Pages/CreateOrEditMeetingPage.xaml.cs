using System.Windows;
using System.Windows.Controls;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
// TODO: Add these using statements as needed:
// using DataDomain;
// using LogicLayerInterfaces;
// using LogicLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 01/28/2026
    /// Summary: This class is for dealing with creating and editting meetings.
    /// Last updated by: Lawson Brandenburg
    /// Last updated: 02/8/2026
    /// Changes: Remade constructor for making a new meeting.
    /// </summary>
    public partial class CreateOrEditMeetingPage : Page
    {
        private IMeetingManager _meetingManager;
        bool _isEdit;
        Meeting _meeting;
        UserVM _accessToken;


        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/8/2026
        /// Summary: A constructor to prepare for creating a meeting.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/8/2026
        /// Changes: Added accesstoken to pass in user information.
        /// </summary>
        public CreateOrEditMeetingPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _meetingManager = new MeetingManager();
            _meeting = new Meeting();
            _isEdit = false;
            InitializeComponent();
        }


        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/3/2026
        /// Summary: A constructor which takes in the users access token, the selected meeting object
        /// and their manager for use in editting the given meeting.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/3/2026
        /// Changes: Initial Creation.
        public CreateOrEditMeetingPage(IMeetingManager meetingManager, Meeting meeting, UserVM accessToken)
        {
            _accessToken = accessToken;
            _meetingManager = meetingManager;
            _meeting = meeting;
            InitializeComponent();
        }


        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/5/2026
        /// Summary: A click event which sends the user back to a previous page if touched.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/5/2026
        /// Changes: Initial Creation.
        private void btnCancelMeetingCreation_Click(object sender, RoutedEventArgs e)
        {
            SendUserBack();
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/5/2026
        /// Summary: A method for checking if the user can be sent back and is sent back if they can be.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/5/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void SendUserBack()
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 01/28/2026
        /// Summary: The click event handler for handling actions done with the page
        /// it checks if all fields have been filled then attempts to perform its operation.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/11/2026
        /// Changes: Pops up a message to confirm if the meeting was successfully made.
        /// </summary>
        private void btnMeetingAction_Click(object sender, RoutedEventArgs e)
        {
            bool inputComplete = CheckInput();
            if (!inputComplete)
            {
                return;
            }
            if (btnMeetingAction.Content == "Create Meeting")
            {
                Meeting newMeeting = new Meeting()
                {
                    MeetingName = txtMeetingName.Text,
                    MeetingType = cmbMeetingType.SelectedItem.ToString(),
                    MeetingAddress = txtAppointmentLocation.Text,
                    MaxCapacity = (int)cmbMeetingCapacity.SelectedItem,
                    Limitations = txtLimitations.Text,
                    MeetingDay = txtMeetingDate.Text,
                    MeetingDescription = txtMeetingDescription.Text,
                    MeetingFrequency = cmbMeetingFrequency.Text,
                    StartTime = TimeOnly.Parse(cmbMeetingStartTime.Text),
                    EndTime = TimeOnly.Parse(cmbMeetingEndTime.Text),
                    SponsorID = 100000,
                    Notes = txtMeetingNotes.Text
                };
                try
                {
                    _meetingManager.AddMeeting(newMeeting);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                MessageBox.Show("Meeting created successfully.");
                SendUserBack();
            } 
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 01/29/2026
        /// Summary: The method for checking if all input fields have been entered.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 01/29/2026
        /// Changes: Initial Creation.
        /// </summary>
        private bool CheckInput()
        {

            if (cmbMeetingStartTime.SelectedIndex == -1)
            {
                MessageBox.Show("Must select a valid start time");
                return false;
            }
            if (cmbMeetingEndTime.SelectedIndex == -1)
            {
                MessageBox.Show("Must select a valid end time");
                return false;
            }
            if (txtLimitations.Text is null || txtLimitations.Text.Trim() == "")
            {
                txtLimitations.Text = "None";
            }
            if(txtAppointmentLocation.Text is null || txtAppointmentLocation.Text.Trim() == "")
            {
                MessageBox.Show("Must enter an appointment location.");
                return false;
            }
            if(txtMeetingDate.Text is null || txtMeetingDate.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a date.");
                return false;
            }
            if (!IsValidDate(txtMeetingDate.Text))
            {
                MessageBox.Show("Please enter a date in the proper format or one that has not already passed.");
                return false;
            }
            if (txtMeetingDescription.Text is null || txtMeetingDescription.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a meeting description.");
                return false;
            }
            if (txtMeetingName.Text is null || txtMeetingName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a name for the meeting.");
                return false;
            }
            if (cmbMeetingCapacity.SelectedIndex == -1)
            {
                MessageBox.Show("Must select a capacity for the meeting.");
                return false;
            }
            if (cmbMeetingFrequency.SelectedIndex == -1)
            {
                cmbMeetingFrequency.SelectedIndex = 0;
            }
            if (cmbMeetingType.SelectedIndex == -1)
            {
                MessageBox.Show("Must select a meeting type.");
                return false;
            }
            if (txtMeetingName.Text.Trim().Length > 50)
            {
                MessageBox.Show("Please shorten the meeting name.");
                return false;
            }
            if (txtMeetingDescription.Text.Trim().Length > 255)
            {
                MessageBox.Show("Meeting description is too long.");
                return false;
            }
            if (txtAppointmentLocation.Text.Trim().Length > 255)
            {
                MessageBox.Show("Address too long");
                return false;
            }
            if(txtMeetingNotes.Text.Trim().Length > 255)
            {
                MessageBox.Show("Meeting notes are too long");
                return false;
            }
            if(txtLimitations.Text.Trim().Length > 50)
            {
                MessageBox.Show("List of limitations is too long.");
                return false;
            }



            return true;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 01/29/2026
        /// Summary: The method for confirming that the user has entered a valid date
        /// following the required format and that it has not passed.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 01/29/2026
        /// Changes: Initial Creation.
        /// </summary>
        private bool IsValidDate(string inputDate)
        {
            return DateTime.TryParseExact(
                inputDate,
                "MM/dd/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedDate)
                && parsedDate.Date >= DateTime.Today;
        }


        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 01/29/2026
        /// Summary: The method for changing things on the page depending on if it is entered
        /// in edit mode.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 01/29/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            cmbMeetingCapacity.ItemsSource = new List<int> { 5, 10, 15, 20 };
            cmbMeetingType.Items.Clear();
            cmbMeetingType.ItemsSource = _meetingManager.GetAllMeetingTypes();
            if (!_isEdit)
            {
                btnMeetingAction.Content = "Create Meeting";
            } else
            {
                btnMeetingAction.Content = "Save Changes";
            }
        }
    }
}