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
    /// Summary: This class is for dealing with viewing the details of a meeting
    /// Last updated by: Lawson Brandenburg
    /// Last updated: 02/1/2026
    /// Changes: Created new constructor for testing purposes..
    /// </summary>
    public partial class ViewDetailMeetingPage : Page
    {
        private IMeetingManager _meetingManager;
        private Meeting _meeting;
        private UserVM _accessToken;

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/10/2026
        /// Summary: A constructor taking no arguments existing for testing purposes maninly.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/10/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ViewDetailMeetingPage()
        {
            _meeting = new Meeting() { MeetingID = 100000};
            _meetingManager = new MeetingManager();
            _accessToken = new UserVM();
            _accessToken.Roles = new List<string>()
            {
                "Admin"
            };
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/7/2026
        /// Summary: A constructor taking a manager, a Meeting object and an access token
        /// and displaying information related to the given meeting.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/7/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ViewDetailMeetingPage(IMeetingManager meetingManager, Meeting meeting, UserVM accessToken)
        {
            _meetingManager = meetingManager;
            _meeting = meeting;
            _accessToken = accessToken;
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/8/2026
        /// Summary: A loaded method for checking the user's role then populating the fields
        /// with gotten information.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/8/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            _meeting = _meetingManager.GetAMeetingByID(_meeting.MeetingID);
            btnCancel.Content = "Close Meeting";
            foreach (var role in _accessToken.Roles)
            {
                switch (role)
                {
                    case "Guest":
                        btnDeactivateMeeting.Visibility = Visibility.Hidden;
                        btnModifyMeeting.Visibility = Visibility.Hidden;
                        break;
                    default:
                        break;
                }
            }
            lblMeetingName.Content = _meeting.MeetingName;
            txtMeetingDescription.Text = _meeting.MeetingDescription;
            txtMeetingLimitations.Text = _meeting.Limitations;
            txtMeetingDate.Text = _meeting.MeetingDay;
            txtMeetingStartTime.Text = _meeting.StartTime.ToString();
            txtMeetingEndTime.Text = _meeting.EndTime.ToString();
            txtMeetingAddress.Text = _meeting.MeetingAddress;
            txtMeetingCapcity.Text = _meeting.MaxCapacity.ToString();
            txtMeetingFrequency.Text = _meeting.MeetingFrequency;

        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/9/2026
        /// Summary: Attempts to send the user to the edit page with the selected meeting.
        /// with gotten information.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnModifyMeeting_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateOrEditMeetingPage(_meetingManager, _meeting, _accessToken));
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/9/2026
        /// Summary: Confirms with user if they want to deactivate a meeting then
        /// deactivates it and sends them back to their previous page.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnDeactivateMeeting_Click(object sender, RoutedEventArgs e)
        {
            if(MessageBox.Show("Are your sure you want to deactivate this meeting?", "Question", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {

                    _meetingManager.DeactivateMeetingByID(_meeting.MeetingID);
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Deactiving the meeting failed");
                }
                MessageBox.Show("Meeting successfully deactivated");
                SendUserBack();
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/9/2026
        /// Summary: Sends the user back to their previous page if clicked.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            SendUserBack();
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/9/2026
        /// Summary: A helper method for sending a user back to their previous page.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void SendUserBack()
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}