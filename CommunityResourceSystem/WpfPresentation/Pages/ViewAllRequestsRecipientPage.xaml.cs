using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;

namespace WpfPresentation
{
    public partial class ViewAllRequestsRecipientPage : Page
    {
        private IRequestManager _requestManager;
        private List<Request> _allRequests;
        private List<Request> _filteredRequests;

        private int _currentPage = 1;
        private int _itemsPerPage = 6; 

        private readonly string _currentUserId;

        private const string PlaceholderText = "Search by description, type, or address...";

        /// <summary>
        /// Initializes the ViewAllRequestsRecipientPage for the specified user.
        /// Creates the request manager, stores the current user ID, and loads the user's requests.
        /// </summary>
        /// <param name="userId">The ID of the currently logged-in user.</param>
        public ViewAllRequestsRecipientPage(string userId)
        {
            InitializeComponent();
            _requestManager = new RequestManager();
            _currentUserId = userId;

            LoadRequests();
        }


        /// <summary>
        /// Loads all requests for the current user from the request manager.
        /// Initializes the filtered list to show all results, resets pagination, and displays results.
        /// Includes error handling for validation, logic, and database exceptions.
        /// </summary>
        private void LoadRequests()
        {
            try
            {
                _allRequests = _requestManager.GetRequestsByUser(_currentUserId) ?? new List<Request>();
                _filteredRequests = _allRequests.ToList();
                _currentPage = 1;

                DisplayRequests();
            }
            catch (ValidationException vex)
            {
                MessageBox.Show($"Validation Error:\n\n{vex.Message}",
                    "Validation Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show($"Error:\n\n{ioex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (SqlException sex)
            {
                MessageBox.Show($"Database Error:\n\n{sex.Message}",
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Displays the current page of requests in the ItemsControl.
        /// Handles "no results" state, updates results count text, and manages pagination controls.
        /// </summary>
        private void DisplayRequests()
        {
            
            if (_filteredRequests == null) _filteredRequests = new List<Request>();

            if (_filteredRequests.Count == 0)
            {
                icRequests.ItemsSource = null;
                txtResultsCount.Text = "Showing 0 requests";

                scrollRequests.Visibility = Visibility.Collapsed;
                bdrNoResults.Visibility = Visibility.Visible;

                lblPageInfo.Text = "Page 0 of 0";
                btnPrevious.IsEnabled = false;
                btnNext.IsEnabled = false;
                return;
            }

            int totalPages = (int)Math.Ceiling((double)_filteredRequests.Count / _itemsPerPage);
            _currentPage = Math.Max(1, Math.Min(_currentPage, totalPages));

            int skip = (_currentPage - 1) * _itemsPerPage;
            var pageItems = _filteredRequests.Skip(skip).Take(_itemsPerPage).ToList();

            icRequests.ItemsSource = pageItems;

            
            if (_filteredRequests.Count == _allRequests.Count)
            {
                txtResultsCount.Text = $"Showing all {_allRequests.Count} requests";
            }
            else
            {
                txtResultsCount.Text = $"Showing {_filteredRequests.Count} of {_allRequests.Count} requests";
            }

           
            scrollRequests.Visibility = Visibility.Visible;
            bdrNoResults.Visibility = Visibility.Collapsed;

           
            lblPageInfo.Text = $"Page {_currentPage} of {totalPages}";
            btnPrevious.IsEnabled = _currentPage > 1;
            btnNext.IsEnabled = _currentPage < totalPages;
        }


        /// <summary>
        /// Applies the current search text and status filter to the request list.
        /// Resets to page 1 and refreshes the display.
        /// </summary>
        private void ApplyFilters()
        {
            _filteredRequests = _allRequests.ToList();

            
            string searchText = txtSearchRequests.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText) && searchText != PlaceholderText.ToLower())
            {
                _filteredRequests = _filteredRequests.Where(r =>
                    (r.RequestDescription ?? "").ToLower().Contains(searchText) ||
                    (r.RequestTypeID ?? "").ToLower().Contains(searchText) ||
                    (r.StartAddress ?? "").ToLower().Contains(searchText) ||
                    r.RequestID.ToString().Contains(searchText)
                ).ToList();
            }

           
            if (cmbStatusFilter.SelectedIndex > 0)
            {
                string status = ((ComboBoxItem)cmbStatusFilter.SelectedItem).Content.ToString();
                if (status == "Active Only")
                {
                    _filteredRequests = _filteredRequests.Where(r => r.Active).ToList();
                }
                else if (status == "Cancelled Only")
                {
                    _filteredRequests = _filteredRequests.Where(r => !r.Active).ToList();
                }
            }

            _currentPage = 1;
            DisplayRequests();
        }


        /// <summary>
        /// Search button click handler.
        /// Applies the current filters to refresh the displayed results.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Filter ComboBox SelectionChanged handler.
        /// Applies filters when the status filter changes (if requests are already loaded).
        /// </summary>
        /// <param name="sender">The control that raised the selection change event.</param>
        /// <param name="e">Event arguments for the selection change.</param>
        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_allRequests != null)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Clears search text and status filter back to defaults and refreshes the displayed results.
        /// Restores placeholder text styling.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearchRequests.Text = PlaceholderText;
            txtSearchRequests.Foreground = new SolidColorBrush(Colors.Gray);

            cmbStatusFilter.SelectedIndex = 0;

            ApplyFilters();
        }

        /// <summary>
        /// Refresh button click handler.
        /// Reloads the user's requests from the data source and refreshes the display.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        /// <summary>
        /// Create Request button click handler.
        /// Navigates to the CreateOrEditRequestPage in create mode.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnCreateRequest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new WpfPresentation.Pages.CreateOrEditRequestPage(_currentUserId));
        }


        /// <summary>
        /// Search textbox GotFocus handler.
        /// Clears the placeholder text and restores normal text color when the user begins typing.
        /// </summary>
        /// <param name="sender">The control that raised the focus event.</param>
        /// <param name="e">Event arguments for the focus event.</param>
        private void txtSearchRequests_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearchRequests.Text == PlaceholderText)
            {
                txtSearchRequests.Text = "";
                txtSearchRequests.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        /// <summary>
        /// Search textbox LostFocus handler.
        /// Restores placeholder text and gray coloring when the textbox is empty.
        /// </summary>
        /// <param name="sender">The control that raised the focus event.</param>
        /// <param name="e">Event arguments for the focus event.</param>
        private void txtSearchRequests_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchRequests.Text))
            {
                txtSearchRequests.Text = PlaceholderText;
                txtSearchRequests.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        /// <summary>
        /// Search textbox KeyDown handler.
        /// Applies filters when the user presses Enter inside the search box.
        /// </summary>
        /// <param name="sender">The control that raised the key event.</param>
        /// <param name="e">Key event arguments.</param>
        private void txtSearchRequests_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ApplyFilters();
            }
        }


        /// <summary>
        /// Previous page button click handler.
        /// Moves to the previous page (if available) and refreshes the displayed results.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                DisplayRequests();
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Draman
        /// Next page button click handler.
        /// Moves to the next page (if available) and refreshes the displayed results.
        /// </summary>
        /// <param name="sender">The control that raised the click event.</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)_filteredRequests.Count / _itemsPerPage);
            if (_currentPage < totalPages)
            {
                _currentPage++;
                DisplayRequests();
            }
        }


        /// <summary>
        /// Details button click handler.
        /// Loads full request details for the selected request and displays them in a message box.
        /// Includes cancellation details when applicable.
        /// </summary>
        /// <param name="sender">The control that raised the click event (expected to be a Button with Tag=requestId).</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            int requestId = Convert.ToInt32(btn.Tag);

            try
            {
                Request request = _requestManager.GetRequestDetails(requestId);
                if (request == null) return;

                string details = $"Request Details:\n\n" +
                                 $"Request ID: {request.RequestID}\n" +
                                 $"Type: {request.RequestTypeID}\n" +
                                 $"Description: {request.RequestDescription}\n\n" +
                                 $"Start Date: {request.StartDateTime:MMM dd, yyyy hh:mm tt}\n" +
                                 $"Start Address: {request.StartAddress}\n\n" +
                                 $"End Date: {request.EndDateTime:MMM dd, yyyy hh:mm tt}\n" +
                                 $"End Address: {request.EndAddress}\n\n" +
                                 $"Status: {(request.Active ? "Active" : "Cancelled")}\n" +
                                 $"Created: {request.DateCreated:MMM dd, yyyy hh:mm tt}";

                if (!request.Active && request.DateCancelled.HasValue)
                {
                    details += $"\n\nCancelled: {request.DateCancelled.Value:MMM dd, yyyy hh:mm tt}";
                    if (!string.IsNullOrEmpty(request.CancellationReason))
                    {
                        details += $"\nReason: {request.CancellationReason}";
                    }
                }

                MessageBox.Show(details, "Request Details",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading request details: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Edit button click handler.
        /// Loads the selected request, prevents editing if it is cancelled, and navigates to the edit page.
        /// </summary>
        /// <param name="sender">The control that raised the click event (expected to be a Button with Tag=requestId).</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            int requestId = Convert.ToInt32(btn.Tag);

            try
            {
                Request req = _requestManager.GetRequestDetails(requestId);
                if (req == null) return;

                if (!req.Active)
                {
                    MessageBox.Show("You cannot edit a cancelled request.", "Not Allowed",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                NavigationService?.Navigate(new WpfPresentation.Pages.CreateOrEditRequestPage(_currentUserId, req));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening edit page: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Cancel Request button click handler.
        /// Validates the selected request, prompts for a cancellation reason, confirms the action,
        /// and calls the request manager to cancel the request. Refreshes the list after success.
        /// </summary>
        /// <param name="sender">The control that raised the click event (expected to be a Button with Tag=requestId).</param>
        /// <param name="e">Event arguments for the click.</param>
        private void btnCancelReq_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            int requestId = Convert.ToInt32(btn.Tag);

            Request requestToCancel = _allRequests.FirstOrDefault(r => r.RequestID == requestId);
            if (requestToCancel == null)
            {
                MessageBox.Show("Request not found.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!requestToCancel.Active)
            {
                MessageBox.Show("This request has already been cancelled.",
                    "Already Cancelled", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string reason = PromptForCancellationReason();
            if (string.IsNullOrWhiteSpace(reason))
            {
                return;
            }

            MessageBoxResult confirmResult = MessageBox.Show(
                $"Are you sure you want to cancel this request?\n\n" +
                $"Request ID: {requestToCancel.RequestID}\n" +
                $"Type: {requestToCancel.RequestTypeID}\n" +
                $"Description: {requestToCancel.RequestDescription}\n\n" +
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
                bool result = _requestManager.CancelRequest(requestId, reason);
                if (result)
                {
                    MessageBox.Show("Request cancelled successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadRequests();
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
        }

        /// <summary>
        /// Displays a modal dialog window that prompts the user to enter a cancellation reason.
        /// Returns the trimmed reason text if the user clicks OK, or null if the user cancels.
        /// </summary>
        /// <returns>The cancellation reason text, or null if cancelled.</returns>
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
    }
}
