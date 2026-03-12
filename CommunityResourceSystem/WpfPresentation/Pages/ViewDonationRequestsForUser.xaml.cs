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
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using WpfPresentation.Helpers;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 03/05/2026
    /// Summary: The logic behind displaying a users donation requests
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class ViewDonationRequestsForUser : Page
    {
        private IDonationRequestManager _donationRequestManager;
        private List<DonationRequestDisplayItem> _donationRequests;
        private UserVM _accessToken;
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: The only constructor, a users information is necessary
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ViewDonationRequestsForUser(UserVM accessToken)
        {
            InitializeComponent();
            _donationRequestManager = new DonationRequestManager();
            _accessToken = accessToken;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: The primary method, it retrieves a list of the users
        ///          donation requests and displays the pertinent information
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadData()
        {
            try
            {
                var requests = _donationRequestManager.GetUserDonationRequests(_accessToken.UserID);
                if(requests.Count <= 0)
                {
                    lblRequestsFound.Visibility = Visibility.Visible;
                }
                else
                {
                    lblRequestsFound.Visibility = Visibility.Hidden;
                    _donationRequests = requests.Select(request => new DonationRequestDisplayItem
                    {
                        RequestID = request.DonationRequestID,
                        UserID = request.UserID,
                        StreetAddress = request.StreetAddress,
                        City = request.City,
                        State = request.State,
                        ZipCode = request.ZipCode,
                        Status = request.StatusID,
                        DeliveryDetail = request.PickupDeliveryDetailsID,
                        RequestDate = request.RequestDate.ToShortDateString(),
                        Active = request.IsActive,
                        NumRequestedItems = request.RequestLines.Sum(requestLine => requestLine.Quantity),
                        StatusText = request.StatusID,
                        StatusColor =
                             request.StatusID == "Delivered" ?
                             ServiceProviderUIHelper.GetStatusBadgeColor(true) :
                             ServiceProviderUIHelper.GetStatusBadgeColor(false),

                    }).ToList();

                    _donationRequests.ToList();

                    icDonationRequests.ItemsSource = _donationRequests;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Adds display properties for a users donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private class DonationRequestDisplayItem
        {
            public int RequestID { get; set; }
            public string? UserID { get; set; }
            public string? StreetAddress { get; set; }
            public string? City { get; set; }
            public string? State { get; set; }
            public string? ZipCode { get; set; }
            public string? Status { get; set; }
            public int DeliveryDetail { get; set; }
            public string? RequestDate { get; set; }
            public bool Active { get; set; }
            public int NumRequestedItems { get; set; }
            public string StatusText { get; set; }
            public SolidColorBrush StatusColor { get; set; }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Event handler for when the user clicks on one of their donation requests,
        ///          it sends the user to the page containing detailed info about the selected
        ///          donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border border = sender as Border;
            if (border != null && border.DataContext is DonationRequestDisplayItem selectedItem)
            {
                NavigationService.Navigate(new DonationRequestDetailView(selectedItem.RequestID, _donationRequestManager));
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if(_donationRequests != null && _donationRequests.Count > 0)
            {
                _donationRequests.Clear();
                icDonationRequests.ItemsSource = null;
            }
            LoadData();
        }
    }


}
