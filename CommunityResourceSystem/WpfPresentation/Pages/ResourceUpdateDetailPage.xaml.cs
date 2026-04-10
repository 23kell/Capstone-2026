using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for ResourceUpdateDetailPage. Loads and displays
    ///          the full detail of a single resource update including the
    ///          linked provider contact information.
    ///          "Go to this Provider" opens the provider's website.
    ///          "Contact Provider" opens the default mail client.
    ///          Implements CRS-SP-47 (View Detailed Resource Update Information).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ResourceUpdateDetailPage : Page
    {
        private readonly IResourceUpdateManager _manager;
        private readonly UserVM _accessToken;
        private readonly int _resourceUpdateID;
        private ResourceUpdate _update;

        public ResourceUpdateDetailPage(
            UserVM accessToken,
            int resourceUpdateID,
            IResourceUpdateManager manager)
        {
            _accessToken = accessToken;
            _resourceUpdateID = resourceUpdateID;
            _manager = manager;
            InitializeComponent();
            Loaded += ResourceUpdateDetailPage_Loaded;
        }

        public ResourceUpdateDetailPage(
            UserVM accessToken,
            int resourceUpdateID)
        {
            _accessToken = accessToken;
            _resourceUpdateID = resourceUpdateID;
            _manager = new ResourceUpdateManager();
            InitializeComponent();
            Loaded += ResourceUpdateDetailPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Triggers detail load on page entry.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ResourceUpdateDetailPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDetail();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves the resource update by ID from the manager and calls
        ///          PopulateFields. Displays an error and stays on page if load fails.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadDetail()
        {
            try
            {
                _update = _manager.GetResourceUpdateByID(_resourceUpdateID);
                PopulateFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading resource update:\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Populates all page controls from the loaded ResourceUpdate.
        ///          Type badge color matches wireframe color coding.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PopulateFields()
        {
            txtTitle.Text = _update.UpdateTitle;
            txtSubHeader.Text = $"CRS-SP-47 — {_update.UpdateType} " +
                                  $"— {_update.CreatedAt:MMM d, yyyy}";
            txtServiceName.Text = _update.ServiceName;
            txtType.Text = _update.UpdateType;
            txtDate.Text = _update.CreatedAt.ToString("MMMM d, yyyy");
            txtBody.Text = _update.UpdateBody;

            // Badge color matching list page
            string hex = _update.UpdateType switch
            {
                "Emergency Notice" => "#C0392B",
                "Cancellation" => "#E74C3C",
                "Program Change" => "#E8941A",
                "Schedule Change" => "#8E44AD",
                "New Service" => "#27AE60",
                _ => "#4A90A4"
            };
            bdrTypeBadge.Background =
                new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString(hex));

            // Provider buttons — disable if contact info unavailable
            btnGoToProvider.IsEnabled =
                !string.IsNullOrWhiteSpace(_update.WebsiteLink);
            btnContactProvider.IsEnabled =
                !string.IsNullOrWhiteSpace(_update.Email);

            // Show Edit/Deactivate/Reactivate for Staff/Admin — CRS-SP-48/49
            bool canManage = _accessToken != null &&
                (_accessToken.Roles.Contains("Admin") ||
                 _accessToken.Roles.Contains("Manager") ||
                 _accessToken.Roles.Contains("Moderator"));

            pnlStaffControls.Visibility =
                canManage ? Visibility.Visible : Visibility.Collapsed;

            // Toggle Deactivate vs Reactivate based on current Active state
            if (canManage)
            {
                btnDeactivateUpdate.Visibility =
                    _update.Active ? Visibility.Visible : Visibility.Collapsed;
                btnReactivateUpdate.Visibility =
                    _update.Active ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Opens the provider's website in the default browser.
        ///          Matches wireframe "Go to this Provider" button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnGoToProvider_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_update?.WebsiteLink)) return;
            try
            {
                string url = _update.WebsiteLink.StartsWith("http")
                    ? _update.WebsiteLink
                    : "https://" + _update.WebsiteLink;
                Process.Start(new ProcessStartInfo(url)
                { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open website:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Opens default mail client with provider email address.
        ///          Matches wireframe "Contact Provider" button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnContactProvider_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_update?.Email)) return;
            try
            {
                Process.Start(new ProcessStartInfo(
                    $"mailto:{_update.Email}")
                { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open email client:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Navigates to ResourceUpdateManagePage in Edit state.
        ///          Staff/Admin only. CRS-SP-48.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnEditUpdate_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(
                new ResourceUpdateManagePage(
                    _accessToken,
                    _update,
                    ResourceUpdateManagePage.PageState.Edit,
                    _manager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Navigates to ResourceUpdateManagePage in Deactivate state.
        ///          Staff/Admin only. CRS-SP-49.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnDeactivateUpdate_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(
                new ResourceUpdateManagePage(
                    _accessToken,
                    _update,
                    ResourceUpdateManagePage.PageState.Deactivate,
                    _manager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Reactivates a deactivated resource update and refreshes the page.
        ///          Staff/Admin only. CRS-SP-49 extension.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnReactivateUpdate_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show(
                $"Reactivate \"{_update.UpdateTitle}\"?\n\n" +
                "It will become visible to all users again.",
                "Confirm Reactivation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _manager.ReactivateResourceUpdate(_update.ResourceUpdateID);
                MessageBox.Show(
                    "Resource update successfully reactivated.",
                    "Reactivated",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                // Reload the detail page to reflect new Active state
                LoadDetail();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reactivating update:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates back in the frame stack, or falls back to
        ///          ResourceUpdateListPage if no back entry is available.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(
                    new ResourceUpdateListPage(_accessToken));
        }


    }
}