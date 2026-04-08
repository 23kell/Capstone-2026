using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for ResourceUpdateListPage. Loads all active
    ///          resource updates and applies date range and type filters.
    ///          Clicking a card or "View Full Post" navigates to detail page.
    ///          CRS-SP-45 (View All), CRS-SP-46 (Filter).
    ///          Login required — Non-provider service coordinator.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ResourceUpdateListPage : Page
    {
        private readonly IResourceUpdateManager _manager;
        private readonly UserVM _accessToken;
        private List<ResourceUpdateCardVM> _allCards = new();

        public ResourceUpdateListPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _manager = new ResourceUpdateManager();
            InitializeComponent();
            Loaded += ResourceUpdateListPage_Loaded;
        }

        public ResourceUpdateListPage(
            UserVM accessToken,
            IResourceUpdateManager manager)
        {
            _accessToken = accessToken;
            _manager = manager;
            InitializeComponent();
            Loaded += ResourceUpdateListPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Triggers the full update list load on page entry.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ResourceUpdateListPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAll();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active resource updates, wraps them in card
        ///          ViewModels, binds them to the display, and gates the Create
        ///          button and active filter to Staff/Admin roles.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadAll()
        {
            try
            {
                var updates = _manager.GetAllActiveResourceUpdates();
                _allCards = updates
                    .Select(u => new ResourceUpdateCardVM(u))
                    .ToList();
                BindCards(_allCards);
                // Show Create button for Staff/Admin — CRS-SP-44
                bool canManage = _accessToken != null &&
                    (_accessToken.Roles.Contains("Admin") ||
                     _accessToken.Roles.Contains("Manager") ||
                     _accessToken.Roles.Contains("Moderator"));
                btnCreateUpdate.Visibility =
                    canManage ? Visibility.Visible : Visibility.Collapsed;
                cmbActiveFilter.Visibility =
                    canManage ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading resource updates:\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Binds a card list to the ItemsControl and toggles the no-results
        ///          state and result count label accordingly.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void BindCards(List<ResourceUpdateCardVM> cards)
        {
            icUpdates.ItemsSource = cards;
            bool hasResults = cards.Count > 0;
            scrollResults.Visibility =
                hasResults ? Visibility.Visible : Visibility.Collapsed;
            bdrNoResults.Visibility =
                hasResults ? Visibility.Collapsed : Visibility.Visible;
            txtResultCount.Text = cards.Count switch
            {
                0 => "No updates found",
                1 => "Showing 1 update",
                _ => $"Showing {cards.Count} updates"
            };
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Applies date and type filters by calling GetResourceUpdatesByFilter.
        ///          Maps to CRS-SP-46 Normal Flow steps 3-6.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var typeItem = cmbType.SelectedItem as ComboBoxItem;
                string? type = typeItem?.Content?.ToString() == "All Types"
                                 ? null : typeItem?.Content?.ToString();
                DateTime? from = dpDateFrom.SelectedDate;
                DateTime? to = dpDateTo.SelectedDate.HasValue
                                   ? dpDateTo.SelectedDate.Value.AddDays(1).AddSeconds(-1)
                                   : (DateTime?)null;

                // Active filter — only applied if Staff/Admin and combo is visible
                bool? active = true;
                if (cmbActiveFilter.Visibility == Visibility.Visible)
                {
                    var activeItem = cmbActiveFilter.SelectedItem as ComboBoxItem;
                    active = activeItem?.Content?.ToString() switch
                    {
                        "Inactive Only" => false,
                        "All Records" => null,
                        _ => true
                    };
                }

                var updates = _manager.GetResourceUpdatesByFilter(type, from, to, active);
                BindCards(updates.Select(u => new ResourceUpdateCardVM(u)).ToList());
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Filter Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering updates:\n\n{ex.Message}",
                "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Resets all filter controls to defaults and restores the original
        ///          full card list without making a new data call.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            dpDateFrom.SelectedDate = null;
            dpDateTo.SelectedDate = null;
            cmbType.SelectedIndex = 0;
            cmbActiveFilter.SelectedIndex = 0;
            BindCards(_allCards);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles a mouse click on a resource update card Border and
        ///          navigates to the detail page for the selected record.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void Card_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is ResourceUpdateCardVM card)
                NavigateToDetail(card.ResourceUpdateID);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Handles the "View Full Post" button click and navigates to the
        ///          detail page using the resource update ID stored in the Tag.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnViewFull_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
                NavigateToDetail(id);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates to ResourceUpdateDetailPage for the given resource
        ///          update ID, passing the shared manager instance.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void NavigateToDetail(int id)
        {
            NavigationService?.Navigate(
                new ResourceUpdateDetailPage(_accessToken, id, _manager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Navigates to ResourceUpdateManagePage in Create state.
        ///          Staff/Admin only. CRS-SP-44.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCreateUpdate_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(
                new ResourceUpdateManagePage(_accessToken, _manager));
        }

    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Card ViewModel for a ResourceUpdate in the list view.
    ///          Derives badge color and excerpt from domain object.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ResourceUpdateCardVM
    {
        public int ResourceUpdateID { get; }
        public string UpdateTitle { get; }
        public string ServiceName { get; }
        public string UpdateType { get; }
        public string Excerpt { get; }
        public string DateLabel { get; }
        public string TypeBadgeColor { get; }
        public Visibility InactiveBadgeVisibility { get; }

        public ResourceUpdateCardVM(ResourceUpdate u)
        {
            ResourceUpdateID = u.ResourceUpdateID;
            UpdateTitle = u.UpdateTitle;
            ServiceName = u.ServiceName;
            UpdateType = u.UpdateType;
            DateLabel = u.CreatedAt.ToString("MMM d, yyyy");

            Excerpt = string.IsNullOrWhiteSpace(u.UpdateBody)
                ? "No details provided."
                : u.UpdateBody.Length > 110
                    ? u.UpdateBody.Substring(0, 107) + "..."
                    : u.UpdateBody;

            TypeBadgeColor = u.UpdateType switch
            {
                "Emergency Notice" => "#C0392B",
                "Cancellation" => "#E74C3C",
                "Program Change" => "#E8941A",
                "Schedule Change" => "#8E44AD",
                "New Service" => "#27AE60",
                _ => "#4A90A4"   // General Update
            };

            InactiveBadgeVisibility = u.Active
           ? Visibility.Collapsed
           : Visibility.Visible;
        }
       
    }
}