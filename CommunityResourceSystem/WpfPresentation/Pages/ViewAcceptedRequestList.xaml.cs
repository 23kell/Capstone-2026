using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Celeste Brammer
    /// Created: 03/16/2026
    /// Summary: Code for the ViewAcceptedDonationList.xaml page
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 03/16/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public partial class ViewAcceptedRequestList : Page
    {
        UserVM _accessToken;
        List<Request> _allRequests;
        List<Request> _filteredRequests;
        IRequestManager _requestManager;
        IVolunteerManager _volunteerManager;
        Volunteer _volunteerData;
        string _placeholder = "Search by description, type, or address...";

        public ViewAcceptedRequestList(UserVM accessToken, Volunteer volunteerData)
        {
            _accessToken = accessToken;
            _volunteerData = volunteerData;
            _requestManager = new RequestManager();
            _volunteerManager = new VolunteerManager();
            _allRequests = new List<Request>();
            _filteredRequests = new List<Request>();
            InitializeComponent();

            LoadRequests();
            DisplayRequests();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/16/2026
        /// Summary: Initalizes the Request lists
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/16/2026
        /// What Was Changed: Initial creation
        /// </summary>
        void LoadRequests()
        {
            try
            {
                _allRequests = _requestManager.GetRequestsByVolunteerID(_volunteerData.VolunteerID);
                _filteredRequests = _requestManager.GetRequestsByVolunteerID(_volunteerData.VolunteerID);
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
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/16/2026
        /// Summary: Populates display with requests
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/16/2026
        /// What Was Changed: Initial creation
        /// </summary>
        void DisplayRequests()
        {
            if (_filteredRequests.Count > 0)
            {
                icRequests.Visibility = Visibility.Visible;
                bdrNoResults.Visibility = Visibility.Collapsed;
                icRequests.ItemsSource = _filteredRequests;
            }
            else
            {
                icRequests.Visibility = Visibility.Collapsed;
                bdrNoResults.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/16/2026
        /// Summary: Handles search bar display when focused
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/16/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void txtSearchRequests_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearchRequests.Text.Equals(_placeholder))
            {
                txtSearchRequests.Text = "";
                txtSearchRequests.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/16/2026
        /// Summary: Handles search bar display when losing focus
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/16/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void txtSearchRequests_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearchRequests.Text.Trim().Equals(""))
            {
                txtSearchRequests.Text = _placeholder;
                txtSearchRequests.Foreground = new SolidColorBrush(Colors.Gray);
            }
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
                HandleCancellation(sender);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Calls the managers CancelRequestSignup and shows result
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void HandleCancellation(object sender)
        {
            Button btn = (Button)sender;
            int requestId = Convert.ToInt32(btn.Tag);

            bool success = false;

            try
            {
                success = _requestManager.CancelRequestSignup(requestId);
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
                ReloadDisplay();
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Reloads the list with all accepted requests
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void ReloadDisplay()
        {
            txtSearchRequests.Text = _placeholder;
            txtSearchRequests.Foreground = new SolidColorBrush(Colors.Gray);
            LoadRequests();
            DisplayRequests();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Loads ViewSingleAcceptedRequests with the selected request
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int requestId = Convert.ToInt32(btn.Tag);

            Request selectedRequest = FindRequest(requestId);

            if(selectedRequest != null)
            {
                NavigationService.Navigate(new ViewSingleAcceptedRequest(selectedRequest, _accessToken, _volunteerData));
            }
            else
            {
                MessageBox.Show("Unable to get request data");
            }

        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Returns the request from _allRequests with the same supplied requestId
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private Request FindRequest(int requestId)
        {
            Request request = null;

            if (_allRequests != null)
            {
                foreach (var req in _allRequests)
                {
                    if (requestId == req.RequestID)
                    {
                        request = req;
                        break;
                    }
                }
            }

            return request;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Shows requests matching search criteria
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearchRequests.Text.ToLower();
            if(search.Trim().Equals("") || search.Equals(_placeholder.ToLower()))
            {
                _filteredRequests = _allRequests;
            }
            else
            {
                _filteredRequests = _allRequests.Where(r =>
                    (r.RequestDescription ?? "").ToLower().Contains(search) ||
                    (r.RequestTypeID ?? "").ToLower().Contains(search) ||
                    (r.StartAddress ?? "").ToLower().Contains(search)
                ).ToList();
            }
            DisplayRequests();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/17/2026
        /// Summary: Resets search
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearchRequests.Text = _placeholder;
            txtSearchRequests.Foreground = new SolidColorBrush(Colors.Gray);
            btnSearch_Click(sender, e);
        }
    }
}
