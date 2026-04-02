using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for ReferralDetailPage.xaml. Loads a single referral
    ///          by ID and displays full details including a status progress bar.
    ///          Implements CRS-SYS-49 (View Referral Status and Details).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ReferralDetailPage : Page
    {
        private readonly int _referralID;
        private readonly UserVM _accessToken;
        private readonly IReferralManager _referralManager;

        public ReferralDetailPage(int referralID, UserVM accessToken)
        {
            _referralID = referralID;
            _accessToken = accessToken;
            _referralManager = new ReferralManager();
            InitializeComponent();
            Loaded += ReferralDetailPage_Loaded;
        }

        public ReferralDetailPage(
            int referralID,
            UserVM accessToken,
            IReferralManager referralManager)
        {
            _referralID = referralID;
            _accessToken = accessToken;
            _referralManager = referralManager;
            InitializeComponent();
            Loaded += ReferralDetailPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Triggers detail load on page entry.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ReferralDetailPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDetail();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves the referral by ID and binds it to the view. Displays a
        ///          warning and navigates back if the record is not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadDetail()
        {
            try
            {
                var referral = _referralManager.GetReferralById(_referralID);
                BindFields(referral);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(
                    "Referral not available.",
                    "Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load referral:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Maps Referral domain object fields to the XAML controls and
        ///          sets the status progress bar step indicator.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void BindFields(Referral referral)
        {
            // Header
            txtReferralTitle.Text = referral.Title;
            txtReferralID.Text = $"Referral #{referral.ReferralID}  •  {referral.UserID}";
            txtStatusBadge.Text = referral.Status;
            bdrStatusBadge.Background = StatusColor(referral.Status);

            // Progress bar
            HighlightProgressStep(referral.Status);

            // Basic info
            txtTitle.Text = referral.Title;
            txtPriority.Text = referral.Priority;
            txtPriority.Foreground = PriorityColor(referral.Priority);
            txtProvider.Text = referral.ProviderID;
            txtDescription.Text = string.IsNullOrWhiteSpace(referral.Description)
                ? "No description provided." : referral.Description;

            // Referred person
            txtReferredName.Text =
                $"{referral.ReferredGivenName} {referral.ReferredFamilyName}".Trim();
            txtEmail.Text =
                string.IsNullOrWhiteSpace(referral.ReferredEmail) ? "—" : referral.ReferredEmail;
            txtPhone.Text =
                string.IsNullOrWhiteSpace(referral.ReferredPhone) ? "—" : referral.ReferredPhone;
            txtContactMethod.Text = referral.PreferredContactMethod switch
            {
                "email" => "Email",
                "phone" => "Phone",
                _ => "No preference"
            };

            // Special considerations
            txtVeteran.Text = referral.IsVeteran ? "✓ Veteran" : "";
            txtSenior.Text = referral.IsSenior ? "✓ Senior (65+)" : "";
            txtDisability.Text = referral.HasDisability ? "✓ Has Disability" : "";
            txtConsiderations.Text =
                string.IsNullOrWhiteSpace(referral.Considerations)
                    ? "None" : referral.Considerations;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Sets the background and foreground on each progress step Border
        ///          to highlight only the step matching the current referral status.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void HighlightProgressStep(string status)
        {
            var active = new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xA4));
            var inactive = new SolidColorBrush(Color.FromRgb(0xE9, 0xEC, 0xEF));
            var white = Brushes.White;
            var dark = new SolidColorBrush(Color.FromRgb(0x44, 0x44, 0x44));

            foreach (var (bdr, step) in new[]
            {
                (bdrStep1, "Submitted"),
                (bdrStep2, "Assigned"),
                (bdrStep3, "In Progress"),
                (bdrStep4, "Resolved")
            })
            {
                bool isActive = status == step;
                bdr.Background = isActive ? active : inactive;
                var tb = (TextBlock)bdr.Child;
                tb.Foreground = isActive ? white : dark;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Returns a SolidColorBrush corresponding to the given referral
        ///          status string for use on the status badge.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private SolidColorBrush StatusColor(string status) => status switch
        {
            "Assigned" => new SolidColorBrush(Color.FromRgb(0x2C, 0x7B, 0xE5)),
            "In Progress" => new SolidColorBrush(Color.FromRgb(0xE8, 0x94, 0x1A)),
            "Resolved" => new SolidColorBrush(Color.FromRgb(0x28, 0xA7, 0x45)),
            _ => new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xA4))
        };

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Returns a SolidColorBrush corresponding to the given priority
        ///          string for use on the priority text label.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private SolidColorBrush PriorityColor(string priority) => priority switch
        {
            "Urgent" => new SolidColorBrush(Color.FromRgb(0xC0, 0x39, 0x2B)),
            "Low" => new SolidColorBrush(Color.FromRgb(0x6C, 0x75, 0x7D)),
            _ => new SolidColorBrush(Color.FromRgb(0x2C, 0x3E, 0x50))
        };

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(
                    new ReferralListPage(_accessToken, _referralManager));
        }
    }
}