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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Celeste Brammer
    /// Created: 03/17/2026
    /// Summary: Code for the ViewSingleAcceptedRequest.xaml page
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public partial class ViewSingleAcceptedRequest : Page
    {
        Request _request;
        UserVM _accessToken;
        Volunteer _volunteerData;
        IRequestManager _requestManager;
        public ViewSingleAcceptedRequest(Request request, UserVM accessToken, Volunteer volunteerData)
        {
            _request = request;
            _requestManager = new RequestManager();
            _accessToken = accessToken;
            _volunteerData = volunteerData;
            InitializeComponent();

            ShowData();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Shows the data of the selected request
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        void ShowData()
        {
            lblType.Content = _request.RequestTypeID;
            txtDescription.Text = _request.RequestDescription;
            lblStartDateAndTime.Content = _request.StartDateTime.ToShortDateString() + " " + _request.StartDateTime.ToShortTimeString();
            txtStartAddress.Text = _request.StartAddress;
            lblEndDateAndTime.Content = _request.EndDateTime.ToShortDateString() + " " + _request.EndDateTime.ToShortTimeString();
            txtEndAddress.Text = _request.EndAddress;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Handles confirmation and calls HandleCancellation
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var confirmation = MessageBox.Show("Are you sure you want to retract your assignment?\nThis action cannot be undone!", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirmation == MessageBoxResult.Yes)
            {
                HandleCancellation();
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Calls the managers CancelRequestSignup and shows result
        /// Last Updated By: Cameron Bredbegr
        /// Last Updated: 04/01/2026
        /// What Was Changed: Added an else and display message if not successful
        /// </summary>
        private void HandleCancellation()
        {
            bool success = false;

            try
            {
                success = _requestManager.CancelRequestSignup(_request.RequestID);
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }

            if (success)
            {
                MessageBox.Show("Successfully retracted your request assignment!");
                NavigationService.Navigate(new ViewAcceptedRequestList(_accessToken, _volunteerData));
            }
            else
            {
                MessageBox.Show("Unable to retract your request assignment.");
                NavigationService.Navigate(new ViewAcceptedRequestList(_accessToken, _volunteerData));
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Sends user back to the list view
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ViewAcceptedRequestList(_accessToken, _volunteerData));
        }
    }
}
