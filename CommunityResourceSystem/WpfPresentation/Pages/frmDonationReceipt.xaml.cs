using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/04/2026
    /// Summary: Code-behind for the Donation Receipt page (UC-DON-19). Handles displaying
    ///          donation receipts, managing delivery status, and providing user actions
    ///          for receipt management.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting
    /// </summary>
    public partial class frmDonationReceipt : Page
    {
        private readonly IDonationManager _donationManager;
        private readonly INotificationManager _notificationManager;
        private List<DonationReceipt> _userReceipts;
        private DonationReceipt? _currentReceipt;
        private MainWindow _parent;
        private string? _targetDonationID;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Default constructor that initializes the donation receipt page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        public frmDonationReceipt()
        {
            try
            {
                InitializeComponent();
                _donationManager = new DonationManager(new DataAccessLayer.DonationAccessor(), new NotificationManager());
                _notificationManager = new NotificationManager();
                _userReceipts = new List<DonationReceipt>();

                Loaded += FrmDonationReceipt_Loaded;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing donation receipt page: " + ex.Message,
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Constructor for receipt page with parent window for navigation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added constructor for auto-navigation from donation creation
        /// </summary>
        /// <param name="parent">Parent MainWindow for navigation</param>
        public frmDonationReceipt(MainWindow parent)
        {
            try
            {
                InitializeComponent();
                _parent = parent;
                _donationManager = new DonationManager(new DataAccessLayer.DonationAccessor(), new NotificationManager());
                _notificationManager = new NotificationManager();
                _userReceipts = new List<DonationReceipt>();

                Loaded += FrmDonationReceipt_Loaded;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing donation receipt page: " + ex.Message,
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Constructor for receipt page with specific donation ID to show.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added constructor for showing specific donation receipt
        /// </summary>
        /// <param name="parent">Parent MainWindow for navigation</param>
        /// <param name="donationID">Specific donation ID to show receipt for</param>
        public frmDonationReceipt(MainWindow parent, string donationID)
        {
            try
            {
                InitializeComponent();
                _parent = parent;
                _targetDonationID = donationID;
                _donationManager = new DonationManager(new DataAccessLayer.DonationAccessor(), new NotificationManager());
                _notificationManager = new NotificationManager();
                _userReceipts = new List<DonationReceipt>();

                Loaded += FrmDonationReceipt_Loaded;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing donation receipt page: " + ex.Message,
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Handles page load event to initialize receipt data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Enhanced to handle specific donation ID and auto-show recent receipt
        /// </summary>
        private async void FrmDonationReceipt_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await LoadUserReceipts();

                // If we have a target donation ID, show that specific receipt
                if (!string.IsNullOrEmpty(_targetDonationID))
                {
                    var targetReceipt = _userReceipts.FirstOrDefault(r => r.DonationID == _targetDonationID);
                    if (targetReceipt != null)
                    {
                        // Select this receipt in the combo box
                        var targetItem = cmbReceipts.Items.Cast<ComboBoxItem>()
                            .FirstOrDefault(item => item.Tag?.ToString() == _targetDonationID);
                        if (targetItem != null)
                        {
                            cmbReceipts.SelectedItem = targetItem;
                        }

                        // Show success message for new donation
                        System.Diagnostics.Debug.WriteLine($"Showing receipt for newly created donation: {_targetDonationID}");
                    }
                    else
                    {
                        // If no receipt exists yet for this donation, create a mock one
                        await CreateAndShowNewDonationReceipt(_targetDonationID);
                    }
                }
                else
                {
                    // Auto-select the most recent receipt if no specific target
                    if (_userReceipts.Any())
                    {
                        cmbReceipts.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donation receipts: " + ex.Message,
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Creates and shows a new donation receipt for the specified donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Enhanced to create receipt object directly instead of retrieving non-existent one
        /// </summary>
        /// <param name="donationID">The newly created donation ID</param>
        private async System.Threading.Tasks.Task CreateAndShowNewDonationReceipt(string donationID)
        {
            try
            {
                // Get the donation details
                var donation = _donationManager.GetDonationByDonationID(donationID);
                if (donation != null)
                {
                    // Create a new receipt object for this donation
                    var newReceipt = new DonationReceipt
                    {
                        ReceiptID = "RCPT_" + donationID + "_" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        DonationID = donationID,
                        UserID = donation.UserID,
                        ReceiptType = ReceiptType.Digital,
                        DeliveryMethod = DeliveryMethod.Email,
                        RecipientEmail = donation.Email,
                        ReceiptContent = GenerateReceiptContent(donation),
                        ThankYouMessage = GenerateThankYouMessage(donation),
                        DeliveryStatus = DeliveryStatus.Sent,
                        CreatedAt = DateTime.Now,
                        DeliveryAttempts = 1,
                        MaxRetries = 3,
                        LastDeliveryAttempt = DateTime.Now,
                        ErrorMessage = null,
                        UpdatedAt = DateTime.Now,
                        Notes = "Receipt created automatically for new donation"
                    };

                    _userReceipts.Add(newReceipt);

                    // Add to combo box
                    var item = new ComboBoxItem
                    {
                        Content = $"Donation {donationID} - {donation.DonationDate:MM/dd/yyyy}",
                        Tag = newReceipt
                    };
                    cmbReceipts.Items.Insert(0, item); // Insert at beginning
                    cmbReceipts.SelectedIndex = 0;

                    // Display the receipt details
                    DisplayReceiptDetails(newReceipt);

                    System.Diagnostics.Debug.WriteLine($"Created and displayed receipt for new donation: {donationID}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating receipt for new donation: {ex.Message}");
                // Show error message
                ShowError($"Failed to create receipt for donation {donationID}: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Loads all receipts for the current user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Enhanced to handle target donation ID and create receipts for new donations
        /// </summary>
        private async System.Threading.Tasks.Task LoadUserReceipts()
        {
            try
            {
                // Get current user ID from parent window
                string userID = _parent?._accessToken?.UserID ?? "CURRENT_USER_ID";

                // If we have a target donation ID, create and show that receipt immediately
                if (!string.IsNullOrEmpty(_targetDonationID))
                {
                    // Get the donation details
                    var donation = _donationManager.GetDonationByDonationID(_targetDonationID);
                    if (donation != null && donation.UserID == userID)
                    {
                        // Create a receipt for this donation if it doesn't exist
                        var receipt = _donationManager.GetDonationReceiptByDonationID(_targetDonationID);
                        if (receipt != null)
                        {
                            _userReceipts.Add(receipt);

                            // Add to combo box
                            var item = new System.Windows.Controls.ComboBoxItem
                            {
                                Content = $"Donation {_targetDonationID} - {donation.DonationDate:MM/dd/yyyy}",
                                Tag = receipt
                            };
                            cmbReceipts.Items.Add(item);
                            cmbReceipts.SelectedIndex = 0;

                            // Display the receipt details
                            DisplayReceiptDetails(receipt);

                            System.Diagnostics.Debug.WriteLine($"Loaded receipt for target donation: {_targetDonationID}");
                            return;
                        }
                        else
                        {
                            // Create a receipt for the new donation
                            await CreateAndShowNewDonationReceipt(_targetDonationID);
                            return;
                        }
                    }
                }

                // Load existing receipts (for completed donations)
                try
                {
                    _userReceipts = _donationManager.GetUserReceipts(userID);
                }
                catch (ApplicationException ex)
                {
                    // Handle case where no receipts exist or database error
                    System.Diagnostics.Debug.WriteLine($"Error loading user receipts: {ex.Message}");
                    _userReceipts = new List<DonationReceipt>();
                }

                // Populate combo box
                cmbReceipts.Items.Clear();
                foreach (var receipt in _userReceipts.OrderByDescending(r => r.CreatedAt))
                {
                    var item = new System.Windows.Controls.ComboBoxItem
                    {
                        Content = $"{receipt.ReceiptID} - {receipt.CreatedAt:yyyy-MM-dd HH:mm}",
                        Tag = receipt
                    };
                    cmbReceipts.Items.Add(item);
                }

                if (_userReceipts.Any())
                {
                    cmbReceipts.SelectedIndex = 0;
                    DisplayReceiptDetails(_userReceipts[0]);
                }
                else
                {
                    // No receipts found - show message for new donations
                    if (!string.IsNullOrEmpty(_targetDonationID))
                    {
                        // Create receipt for the target donation even if no receipts exist
                        await CreateAndShowNewDonationReceipt(_targetDonationID);
                    }
                    else
                    {
                        ShowNoReceiptsMessage();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Shows a message when no receipts are found.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void ShowNoReceiptsMessage()
        {
            // Hide receipt details panel and show error panel
            receiptDetailsPanel.Visibility = Visibility.Collapsed;
            errorPanel.Visibility = Visibility.Visible;

            // Set error message
            txtErrorMessage.Text = "No donation receipts found. Receipts are generated when your donations are created or completed.";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Displays receipt details in the UI.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="receipt">The receipt to display</param>
        private void DisplayReceiptDetails(DonationReceipt receipt)
        {
            try
            {
                _currentReceipt = receipt;

                // Show receipt details panel and hide error panel
                receiptDetailsPanel.Visibility = Visibility.Visible;
                errorPanel.Visibility = Visibility.Collapsed;

                // Populate receipt information
                txtReceiptID.Text = receipt.ReceiptID;
                txtDonationID.Text = receipt.DonationID;
                txtGeneratedDate.Text = receipt.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

                // Get donation details for additional information
                var donation = _donationManager.GetDonationByDonationID(receipt.DonationID);
                if (donation != null)
                {
                    txtDeliveryMethod.Text = receipt.DeliveryMethod.ToString();
                    txtRecipientEmail.Text = receipt.RecipientEmail ?? "N/A";
                    txtDeliveryAttempts.Text = receipt.DeliveryAttempts.ToString();
                    txtLastAttempt.Text = receipt.LastDeliveryAttempt?.ToString("yyyy-MM-dd HH:mm") ?? "N/A";

                    // Update status badge
                    txtDeliveryStatus.Text = receipt.DeliveryStatus.ToString();
                    UpdateStatusBadge(receipt.DeliveryStatus);

                    // Set receipt content
                    txtReceiptContent.Text = receipt.ReceiptContent;

                    // Set thank you message
                    txtThankYouMessage.Text = GenerateThankYouMessage(donation);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to display receipt details: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Updates the status badge color based on delivery status.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="status">The delivery status</param>
        private void UpdateStatusBadge(DeliveryStatus status)
        {
            var badge = statusBadge;
            if (badge != null)
            {
                switch (status)
                {
                    case DeliveryStatus.Sent:
                        badge.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(39, 174, 96)); // Green
                        break;
                    case DeliveryStatus.Pending:
                        badge.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 196, 15)); // Yellow
                        break;
                    case DeliveryStatus.Failed:
                        badge.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(231, 76, 60)); // Red
                        break;
                    case DeliveryStatus.Retrying:
                        badge.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(52, 152, 219)); // Blue
                        break;
                    default:
                        badge.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(149, 165, 166)); // Gray
                        break;
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Shows an error message.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="message">The error message to display</param>
        private void ShowError(string message)
        {
            receiptDetailsPanel.Visibility = Visibility.Collapsed;
            errorPanel.Visibility = Visibility.Visible;
            txtErrorMessage.Text = message;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Handles refresh button click to reload user receipts.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadUserReceipts();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Handles resend receipt button click to retry sending the receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private async void BtnResend_Click(object sender, RoutedEventArgs e)
        {
            if (_currentReceipt == null) return;

            try
            {
                btnResend.IsEnabled = false;
                btnResend.Content = "🔄 Sending...";

                // Update status to retrying
                var result = _donationManager.UpdateReceiptDeliveryStatus(
                    _currentReceipt.ReceiptID,
                    DeliveryStatus.Retrying);

                if (result.Success)
                {
                    // Trigger delivery processing
                    int processed = _donationManager.ProcessPendingReceipts();

                    MessageBox.Show("Receipt resend initiated successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Refresh the receipt details
                    await LoadUserReceipts();

                    // Find and reselect the current receipt
                    var updatedReceipt = _userReceipts.FirstOrDefault(r => r.ReceiptID == _currentReceipt.ReceiptID);
                    if (updatedReceipt != null)
                    {
                        var item = cmbReceipts.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                            .FirstOrDefault(i => ((DonationReceipt)i.Tag).ReceiptID == updatedReceipt.ReceiptID);
                        if (item != null)
                        {
                            cmbReceipts.SelectedItem = item;
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"Failed to resend receipt: {result.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resending receipt: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnResend.IsEnabled = true;
                btnResend.Content = "📧 Resend Receipt";
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Handles print receipt button click to print the current receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (_currentReceipt == null) return;

            try
            {
                // Create a simple print dialog
                PrintDialog printDialog = new PrintDialog();

                // Create a text block with receipt content for printing
                var printTextBlock = new TextBlock
                {
                    Text = _currentReceipt?.ReceiptContent ?? "Receipt content not available",
                    FontFamily = new FontFamily("Consolas"),
                    FontSize = 12,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(50)
                };

                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(printTextBlock, $"Donation Receipt {_currentReceipt.ReceiptID}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing receipt: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Handles download PDF button click for receipt download functionality.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            if (_currentReceipt == null) return;

            try
            {
                // TODO: Implement PDF generation and download
                // For now, show a message that this feature is coming soon
                MessageBox.Show("PDF download feature will be available soon.", "Coming Soon",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error downloading PDF: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Handles back button click to navigate to the previous page.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            // Navigate back to donations page
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                // For now, just go back - the parent window should handle navigation
                NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Generates receipt content for the donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donation">The donation to generate content for</param>
        /// <returns>Formatted receipt content</returns>
        private string GenerateReceiptContent(Donation donation)
        {
            var content = new System.Text.StringBuilder();
            content.AppendLine("DONATION RECEIPT");
            content.AppendLine("==================");
            content.AppendLine($"Receipt ID: RCPT_{donation.DonationID}_{DateTime.Now:yyyyMMddHHmmss}");
            content.AppendLine($"Donation ID: {donation.DonationID}");
            content.AppendLine($"Date: {DateTime.Now:MM/dd/yyyy}");
            content.AppendLine($"Donor: {donation.GivenName} {donation.FamilyName}");
            content.AppendLine($"Email: {donation.Email}");
            content.AppendLine($"Description: {donation.DonationDescription}");
            content.AppendLine($"Status: {donation.Status}");
            content.AppendLine($"Handoff Type: {donation.HandoffType}");
            if (!string.IsNullOrEmpty(donation.Notes))
            {
                content.AppendLine($"Notes: {donation.Notes}");
            }
            content.AppendLine("==================");
            content.AppendLine("Thank you for your generous donation!");
            content.AppendLine("This receipt serves as confirmation of your contribution.");

            return content.ToString();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Generates a personalized thank you message.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donation">The donation to generate message for</param>
        /// <returns>Personalized thank you message</returns>
        private string GenerateThankYouMessage(Donation donation)
        {
            var firstName = !string.IsNullOrEmpty(donation.GivenName) ? donation.GivenName : "Valued Donor";
            return $"Dear {firstName},\n\nThank you so much for your generous donation!\n\nYour contribution of {donation.DonationDescription} will make a significant difference in our community. We appreciate your support and commitment to helping others.\n\nThis receipt confirms your donation has been received and processed.\n\nSincerely,\nCommunity Resource System Team";
        }
    }
}