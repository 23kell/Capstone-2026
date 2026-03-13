using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Windows
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/05/2026
    /// Summary: Pop-up window for displaying donation receipts immediately after donation creation.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class DonationReceiptPopup : Window
    {
        private readonly IDonationManager _donationManager;
        private DonationReceipt? _receipt;
        private Donation? _donation;

        public DonationReceiptPopup(string donationID)
        {
            InitializeComponent();
            _donationManager = new DonationManager(new DataAccessLayer.DonationAccessor(), new NotificationManager());
            
            LoadReceiptData(donationID);
        }

        /// <summary>
        /// Loads receipt data for the specified donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The donation ID to load receipt for</param>
        private void LoadReceiptData(string donationID)
        {
            try
            {
                // Get donation details
                _donation = _donationManager.GetDonationByDonationID(donationID);
                if (_donation == null)
                {
                    MessageBox.Show($"Donation {donationID} not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                    return;
                }

                // Get or create receipt
                _receipt = _donationManager.GetDonationReceiptByDonationID(donationID);
                if (_receipt == null)
                {
                    // Create a receipt if it doesn't exist
                    _receipt = new DonationReceipt
                    {
                        ReceiptID = "RCPT_" + donationID + "_" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        DonationID = donationID,
                        UserID = _donation.UserID,
                        ReceiptType = ReceiptType.Digital,
                        DeliveryMethod = DeliveryMethod.Email,
                        RecipientEmail = _donation.Email,
                        ReceiptContent = GenerateReceiptContent(_donation),
                        DeliveryStatus = DeliveryStatus.Sent,
                        CreatedAt = DateTime.Now
                    };
                }

                // Populate UI with receipt data
                PopulateReceiptUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }

        /// <summary>
        /// Populates UI with receipt data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PopulateReceiptUI()
        {
            if (_receipt == null || _donation == null) return;

            ReceiptIDText.Text = $"Receipt ID: {_receipt.ReceiptID}";
            DonationIDText.Text = $"Donation ID: {_donation.DonationID}";
            DateText.Text = $"Date: {_donation.DonationDate:MM/dd/yyyy HH:mm}";
            DonorNameText.Text = $"Name: {_donation.GivenName} {_donation.FamilyName}";
            DonorEmailText.Text = $"Email: {_donation.Email}";
            DescriptionText.Text = $"Description: {_donation.DonationDescription}";
            StatusText.Text = $"Status: {_donation.Status}";
            HandoffTypeText.Text = $"Handoff Type: {_donation.HandoffType}";

            // Show notes if they exist
            if (!string.IsNullOrEmpty(_donation.Notes))
            {
                NotesLabel.Visibility = Visibility.Visible;
                NotesText.Visibility = Visibility.Visible;
                NotesText.Text = $"Notes: {_donation.Notes}";
            }

            // Set thank you message
            ThankYouText.Text = GenerateThankYouMessage(_donation);
        }

        /// <summary>
        /// Generates receipt content for donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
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
        /// Generates a personalized thank you message.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donation">The donation to generate message for</param>
        /// <returns>Personalized thank you message</returns>
        private string GenerateThankYouMessage(Donation donation)
        {
            var firstName = !string.IsNullOrEmpty(donation.GivenName) ? donation.GivenName : "Valued Donor";
            return $"Dear {firstName},\n\nThank you so much for your generous donation!\n\nYour contribution of {donation.DonationDescription} will make a significant difference in our community. We appreciate your support and commitment to helping others.\n\nThis receipt confirms your donation has been received and processed.\n\nSincerely,\nCommunity Resource System Team";
        }

        /// <summary>
        /// Handles Print button click event.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    // Create a simple printable version
                    var printableContent = new TextBlock
                    {
                        Text = _receipt?.ReceiptContent ?? "Receipt content not available",
                        FontFamily = new System.Windows.Media.FontFamily("Consolas"),
                        FontSize = 12,
                        Margin = new Thickness(20)
                    };

                    printDialog.PrintVisual(printableContent, "Donation Receipt");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing receipt: {ex.Message}", "Print Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Save button click event.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
                    FileName = $"DonationReceipt_{_donation?.DonationID}_{DateTime.Now:yyyyMMdd}.txt"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    File.WriteAllText(saveFileDialog.FileName, _receipt?.ReceiptContent ?? "Receipt content not available");
                    MessageBox.Show("Receipt saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving receipt: {ex.Message}", "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Close button click event.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Handles window loaded event to show success animation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Add a subtle animation when the window loads
            this.Opacity = 0;
            this.Top = -50;
            
            var fadeInAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new System.Windows.Media.Animation.QuadraticEase()
            };

            var slideAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = -50,
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new System.Windows.Media.Animation.QuadraticEase()
            };

            this.BeginAnimation(Window.OpacityProperty, fadeInAnimation);
            this.BeginAnimation(Window.TopProperty, slideAnimation);
        }
    }
}
