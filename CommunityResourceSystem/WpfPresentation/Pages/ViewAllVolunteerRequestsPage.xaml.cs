using System.Windows;
using System.Windows.Controls;
using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
// TODO: Add these using statements as needed:
// using DataDomain;
// using LogicLayerInterfaces;
// using LogicLayer;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 04/12/2026
    /// Summary: The page for viewing all volunteer requests for a coordinator.
    /// Last Updated By: Lawson Brandenburg 
    /// Last Updated: 04/12/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public partial class ViewAllVolunteerRequestsPage
    {
        IRequestManager _requestManager;
        IUserManager _userManager;
        UserVM _accessToken;
        RequestVM _requestVM;

        public ViewAllVolunteerRequestsPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _requestManager = new RequestManager();
            _userManager = new UserManager();
            _requestVM = new RequestVM();
            InitializeComponent();

        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: The click event for navigating a user to the edit page for a request.
        /// Last Updated By: Lawson Brandenburg 
        /// Last Updated: 04/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnEditRequest_Click(object sender, RoutedEventArgs e)
        {
            var requestVM = (RequestVM)((Button)sender).DataContext;
            int requestID = requestVM.RequestID;

            if (requestVM != null)
            {
                DataDomain.Request req;
                try
                {
                    req = _requestManager.GetRequestDetails(requestID);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("There was an issue getting the request for editting, " + ex);
                    return;
                }
                NavigationService.Navigate(
                    new CreateOrEditRequestPage(_accessToken.UserID, req)
                );
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: The click event for cancelling a request.
        /// Last Updated By: Lawson Brandenburg 
        /// Last Updated: 04/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void btnCancelRequest_Click(object sender, RoutedEventArgs e)
        {
            var requestVM = (RequestVM)((Button)sender).DataContext;
            int requestID = requestVM.RequestID;

            string reason = PromptForCancellationReason();
            if (string.IsNullOrWhiteSpace(reason))
            {
                return;
            }

            MessageBoxResult confirmResult = MessageBox.Show(
                $"Are you sure you want to cancel this request?\n\n" +
                $"This action cannot be undone.",
                "Confirm Cancellation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmResult == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                bool result = _requestManager.CancelRequest(requestID, reason);
                if (result)
                {
                    MessageBox.Show("Request cancelled successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Failed to cancel request.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cancelling request: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            LoadAllRequests();
            
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: The load event for viewing all requests.
        /// Last Updated By: Lawson Brandenburg 
        /// Last Updated: 04/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAllRequests();

        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: A helper method for loading all requests.
        /// Last Updated By: Lawson Brandenburg 
        /// Last Updated: 04/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private void LoadAllRequests()
        {
            lstboxViewAllRequests.ItemsSource = null;
            lstboxViewAllRequests.Items.Clear();

            try
            {
                lstboxViewAllRequests.ItemsSource = _requestManager.GetListOfActiveRequests();

            }
            catch (Exception ex)
            {
                MessageBox.Show("There was an issue getting the list of requests," + ex);
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: Creates the window for prompting for cancellation.
        ///          Original code for this created by Mouftaou Orou for ViewAllRequests feature.
        /// Last Updated By: Lawson Brandenburg 
        /// Last Updated: 04/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        private string PromptForCancellationReason()
        {
            Window inputDialog = new Window
            {
                Title = "Cancellation Reason",
                Width = 400,
                Height = 250,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            Grid grid = new Grid { Margin = new Thickness(15) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            TextBlock prompt = new TextBlock
            {
                Text = "Please provide a reason for cancelling this request:",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            };
            Grid.SetRow(prompt, 0);
            grid.Children.Add(prompt);

            TextBox reasonTextBox = new TextBox
            {
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                MaxLength = 1000
            };
            Grid.SetRow(reasonTextBox, 1);
            grid.Children.Add(reasonTextBox);

            StackPanel buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 10, 0, 0)
            };

            Button okButton = new Button
            {
                Content = "OK",
                Width = 80,
                Height = 30,
                Margin = new Thickness(0, 0, 10, 0),
                IsDefault = true
            };
            okButton.Click += (s, e) => inputDialog.DialogResult = true;

            Button cancelButton = new Button
            {
                Content = "Cancel",
                Width = 80,
                Height = 30,
                IsCancel = true
            };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);

            Grid.SetRow(buttonPanel, 2);
            grid.Children.Add(buttonPanel);

            inputDialog.Content = grid;

            return inputDialog.ShowDialog() == true ? reasonTextBox.Text.Trim() : null;
        }

        private void btnCreateRequest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateOrEditRequestPage(_accessToken.UserID));
        }
    }
}