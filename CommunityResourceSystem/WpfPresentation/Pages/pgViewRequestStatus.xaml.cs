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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/05/2026
    /// Summary: Interaction logic for pgViewRequestStatus.xaml (UC-VRS-01).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/05/2026



    /// </summary>
    public partial class pgViewRequestStatus : Page
    {
        private IDonationRequestManager _requestManager = null;
        private User _user = null;
        private List<DonationRequest> _requests = new List<DonationRequest>();

        public pgViewRequestStatus(User user)
        {
            InitializeComponent();
            _user = user;
            _requestManager = new DonationRequestManager();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (_user == null)
            {
                MessageBox.Show("You must be logged in to view your request status.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            RefreshRequestList();
        }

        private void RefreshRequestList()
        {
            try
            {
                _requests = _requestManager.GetDonationRequestsByUser(_user.UserID);
                icOrders.ItemsSource = _requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your orders.\n\n" + ex.Message, "Error Loading", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnViewOrder_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            int requestID = (int)btn.Tag;
            var req = _requests.FirstOrDefault(r => r.DonationRequestID == requestID);
            
            if (req != null)
            {
                lblDetailOrderID.Text = req.DonationRequestID.ToString();
                lblDetailDate.Text = req.RequestDate.ToString("MMM dd, yyyy");
                lblDetailStatus.Text = req.StatusID;

                if (req.StatusID == "Pending")
                    lblDetailStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F39C12"));
                else if (req.StatusID == "Approved")
                    lblDetailStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#27AE60"));
                else
                    lblDetailStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E"));

                try
                {
                    var lines = _requestManager.GetDonationRequestLinesByRequestID(requestID);
                    dgOrderLines.ItemsSource = lines;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not load order details.\n\n" + ex.Message, "Error Loading", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                bdOrderDetails.Visibility = Visibility.Visible;
                lblPlaceholder.Visibility = Visibility.Collapsed;
            }
        }
    }
}
