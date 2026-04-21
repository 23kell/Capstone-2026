using System.Windows;

namespace WpfPresentation.Windows
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: Dialog window for collecting deactivation reason from user.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public partial class DeactivationReasonDialog : Window
    {
        public string Reason { get; private set; }

        public DeactivationReasonDialog(string donationID)
        {
            InitializeComponent();
            txtDonationID.Text = donationID;
            txtReason.Text = "Please provide a detailed reason for this deactivation request...";
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReason.Text) || 
                txtReason.Text == "Please provide a detailed reason for this deactivation request...")
            {
                MessageBox.Show("Please provide a reason for the deactivation request.", 
                    "Required Field", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Reason = txtReason.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void txtReason_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtReason.Text == "Please provide a detailed reason for this deactivation request...")
            {
                txtReason.Text = "";
            }
        }

        private void txtReason_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                txtReason.Text = "Please provide a detailed reason for this deactivation request...";
            }
        }
    }
}
