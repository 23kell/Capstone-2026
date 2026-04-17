using System.Windows;
using System.Windows.Controls;
using DataDomain;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Window for displaying detailed information about a specific donation requirement.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public partial class DonationRequirementDetailsWindow : Window
    {
        private readonly DonationRequirement _requirement;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Initializes a new instance of the DonationRequirementDetailsWindow class.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The donation requirement to display details for</param>
        public DonationRequirementDetailsWindow(DonationRequirement requirement)
        {
            InitializeComponent();
            _requirement = requirement;
            LoadRequirementData();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Loads and displays all requirement data in the window controls.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadRequirementData()
        {
            try
            {
                // Basic information
                txtTitle.Text = _requirement.Title;
                txtCategory.Text = _requirement.Category;
                txtDescription.Text = _requirement.Description;

                // Detailed information
                txtGuidelines.Text = _requirement.Guidelines ?? "No specific guidelines provided.";
                txtRequirements.Text = _requirement.Requirements ?? "No specific requirements listed.";
                txtProhibitedItems.Text = _requirement.ProhibitedItems ?? "No prohibited items specified.";
                txtStorageRequirements.Text = _requirement.StorageRequirements ?? "No specific storage requirements.";
                txtExpirationInfo.Text = _requirement.ExpirationInfo ?? "No expiration information provided.";
                txtContactInfo.Text = _requirement.ContactInfo ?? "No contact information available.";

                // Metadata
                txtCreatedAt.Text = _requirement.CreatedAt.ToString("MMMM dd, yyyy 'at' h:mm tt");
                txtUpdatedAt.Text = _requirement.UpdatedAt.ToString("MMMM dd, yyyy 'at' h:mm tt");
                txtUpdatedBy.Text = _requirement.UpdatedBy ?? "Unknown";

                // Download section visibility
                if (string.IsNullOrEmpty(_requirement.DownloadURL))
                {
                    downloadSection.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading requirement data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles the download button click event to initiate guide download.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnDownload_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(_requirement.DownloadURL))
                {
                    // For demo purposes, show download information
                    MessageBox.Show($"Download guide from: {_requirement.DownloadURL}\n\nIn a production environment, this would:\n1. Download the actual PDF file\n2. Save it to the user's Downloads folder\n3. Open the file or show save dialog",
                                  "Download Guide", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error downloading guide: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles the print button click event to print requirement details.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Create a print dialog
                var printDialog = new PrintDialog();

                if (printDialog.ShowDialog() == true)
                {
                    // For demo purposes, show print information
                    MessageBox.Show($"Print functionality would:\n1. Format the requirement details for printing\n2. Include all sections: Description, Guidelines, Requirements, etc.\n3. Add proper headers and footers\n4. Send to selected printer\n\nRequirement: {_requirement.Title}",
                                  "Print Information", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error preparing print: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles the close button click event to close the window.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Formats text with proper line breaks for display.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="text">The text to format</param>
        /// <returns>Formatted text with proper spacing, or "Not specified" if null or empty</returns>
        private string FormatDisplayText(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return "Not specified";

            // Replace newlines with proper spacing and ensure proper formatting
            return text.Replace("\n", "\n\n");
        }
    }
}