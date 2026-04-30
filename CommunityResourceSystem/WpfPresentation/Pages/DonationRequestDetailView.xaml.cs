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
using Azure.Core;
using DataDomain;
using LogicLayerInterfaces;
using WpfPresentation.Helpers;
using Xceed.Wpf.Toolkit.Primitives;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 03/05/2026
    /// Summary: Logic behind viewing the detailed information of a donation request
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class DonationRequestDetailView : Page
    {
        private IDonationRequestManager _donationRequestManager;
        private int _donationRequestID;
        private DonationRequest _currentDonationRequest;
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: The only constructor, requires the donationRequestID of what donation request to view
        ///          and takes in the already instantiated manager
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequestDetailView(int donationRequestID, IDonationRequestManager donationRequestManager)
        {
            _donationRequestID = donationRequestID;
            _donationRequestManager = donationRequestManager;
            InitializeComponent();
            LoadData();
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Primary logic for displaying the detailed info
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadData()
        {
            try
            {
                _currentDonationRequest = _donationRequestManager.GetDonationRequestByID(_donationRequestID);
                icDonationRequestLines.ItemsSource =
                    _currentDonationRequest.RequestLines.Select(requestLine => new RequestLineDisplayItem
                    {
                        ItemID = requestLine.ItemID,
                        Quantity = requestLine.Quantity,
                        Perishable = requestLine.Perishable == true ? "Yes" : "No",
                        Status = requestLine.StatusID,
                        StatusColor =
                            requestLine.StatusID == "Approved" || requestLine.StatusID == "Completed" ?
                                ServiceProviderUIHelper.GetStatusBadgeColor(true) :
                                ServiceProviderUIHelper.GetStatusBadgeColor(false),
                    }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load items:\n\n{ex.InnerException.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: A class for displaying item information in a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private class RequestLineDisplayItem
        {
            public string ItemID { get; set; }
            public int Quantity { get; set; }
            public string Perishable { get; set; }
            public string Status { get; set; }
            public SolidColorBrush StatusColor { get; set; }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Event handler for deactivating a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to cancel this donation request?\nThis action cannot be undone."
                , "Confirm Cancellation"
                , MessageBoxButton.YesNo
                , MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool cancelled = _donationRequestManager.CancelDonationRequestByID(_donationRequestID);
                    if (cancelled)
                    {
                        MessageBox.Show("Request successfully cancelled.");
                        this.NavigationService.GoBack();
                    }
                    else
                    {
                        MessageBox.Show("Failed to cancel request.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Failed to cancel request:\n\n{ex.InnerException.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            else
            {
                return;
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Event handler for when a user wants to Edit their donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditDonationRequest(_currentDonationRequest));
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Event handler for when a user wants to go back to viewing their donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnGoBack_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.GoBack();
        }
    }
}
