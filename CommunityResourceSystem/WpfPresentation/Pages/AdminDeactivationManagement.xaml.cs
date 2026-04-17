using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using WpfPresentation.ViewModels;
using DataDomain;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: Code-behind for admin donation deactivation management page.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public partial class AdminDeactivationManagement : Page
    {
        private readonly IDonationManager _donationManager;
        private readonly IServiceProviderManager _serviceProviderManager;

        public AdminDeactivationManagement(IDonationManager donationManager, IServiceProviderManager serviceProviderManager)
        {
            this.InitializeComponent();
            _donationManager = donationManager;
            _serviceProviderManager = serviceProviderManager;
            Loaded += AdminDeactivationManagement_Loaded;
        }

        private async void AdminDeactivationManagement_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Loading pending requests...";
                
                // Load pending deactivation requests
                var pendingRequests = await Task.Run(() => _donationManager.GetPendingDeactivationRequests());
                
                // Update UI on UI thread
                Dispatcher.Invoke(() =>
                {
                    PendingRequestsList.ItemsSource = pendingRequests;
                    StatusText.Text = $"Loaded {pendingRequests.Count} pending requests";
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    StatusText.Text = $"Error loading requests: {ex.Message}";
                });
            }
        }

        private async void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            if (PendingRequestsList.SelectedItem is DeactivationRequestDetail selectedRequest)
            {
                try
                {
                    StatusText.Text = "Processing approval...";

                    // Create admin action view model
                    var adminAction = new AdminDeactivationActionViewModel
                    {
                        DeactivationRequestID = selectedRequest.DeactivationRequestID,
                        AdminNotes = "Approved by admin"
                    };

                    // Process approval
                    var result = await Task.Run(() =>
                        _donationManager.AdminApproveDeactivation(
                            selectedRequest.DeactivationRequestID,
                            "CURRENT_ADMIN_ID", // In real app, get current admin ID
                            adminAction.AdminNotes
                        )
                    );

                    Dispatcher.Invoke(() =>
                    {
                        if (result.Success)
                        {
                            StatusText.Text = "Request approved successfully";
                            // Remove from pending list
                            var pendingRequests = (ObservableCollection<DeactivationRequestDetail>)PendingRequestsList.ItemsSource;
                            var itemToRemove = pendingRequests.FirstOrDefault(r => r.DeactivationRequestID == selectedRequest.DeactivationRequestID);
                            if (itemToRemove != null)
                            {
                                pendingRequests.Remove(itemToRemove);
                            }
                        }
                        else
                        {
                            StatusText.Text = $"Approval failed: {result.Message}";
                        }
                    });
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        StatusText.Text = $"Error approving request: {ex.Message}";
                    });
                }
            }
        }

        private async void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            if (PendingRequestsList.SelectedItem is DeactivationRequestDetail selectedRequest)
            {
                try
                {
                    StatusText.Text = "Processing rejection...";

                    // Create admin action view model
                    var adminAction = new AdminDeactivationActionViewModel
                    {
                        DeactivationRequestID = selectedRequest.DeactivationRequestID,
                        AdminNotes = "Rejected by admin"
                    };

                    // Process rejection
                    var result = await Task.Run(() =>
                        _donationManager.AdminRejectDeactivation(
                            selectedRequest.DeactivationRequestID,
                            "CURRENT_ADMIN_ID", // In real app, get current admin ID
                            adminAction.AdminNotes
                        )
                    );

                    Dispatcher.Invoke(() =>
                    {
                        if (result.Success)
                        {
                            StatusText.Text = "Request rejected successfully";
                            // Remove from pending list
                            var pendingRequests = (ObservableCollection<DeactivationRequestDetail>)PendingRequestsList.ItemsSource;
                            var itemToRemove = pendingRequests.FirstOrDefault(r => r.DeactivationRequestID == selectedRequest.DeactivationRequestID);
                            if (itemToRemove != null)
                            {
                                pendingRequests.Remove(itemToRemove);
                            }
                        }
                        else
                        {
                            StatusText.Text = $"Rejection failed: {result.Message}";
                        }
                    });
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        StatusText.Text = $"Error rejecting request: {ex.Message}";
                    });
                }
            }
        }
    }
}
