// Creator:         Edward McKeown
// Created:         04/19/2026
// Summary:         Code-behind for AnnouncementListPage.xaml (CRS-SP-63).
//                  Loads announcements via the injected IAnnouncementManager,
//                  binds them to the DataGrid, and handles the three user
//                  actions: toggle active-only filter, post new (role-gated),
//                  and open detail view on row click.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Initial Creation.

using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using WpfPresentation.Features.MODULE;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            WPF code-behind for the announcement list
    ///                     (CRS-SP-63). Shows currently-displayable announcements
    ///                     by default; checkbox toggles to show all. Role-gates
    ///                     the Post New button to ServiceProvider / Manager /
    ///                     Admin. Row click or View hyperlink navigates to the
    ///                     existing AnnouncementAddEditViewPage in view/edit mode.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public partial class AnnouncementListPage : Page
    {
        private readonly UserVM _accessToken;
        private readonly IAnnouncementManager _announcementManager;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Default constructor used by MainWindow's nav
        ///                     handler. Creates a real AnnouncementManager
        ///                     internally.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public AnnouncementListPage(UserVM accessToken)
            : this(accessToken, new AnnouncementManager())
        { }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            DI-style constructor — accepts an explicit
        ///                     IAnnouncementManager. Used by MainWindow
        ///                     (which already holds a reusable instance) and
        ///                     by unit tests that want to inject a fake.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public AnnouncementListPage(UserVM accessToken,
                                    IAnnouncementManager announcementManager)
        {
            _accessToken = accessToken;
            _announcementManager = announcementManager
                ?? throw new ArgumentNullException(nameof(announcementManager));

            InitializeComponent();
            Loaded += AnnouncementListPage_Loaded;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Sets up role-gated UI and kicks off the first
        ///                     data load.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void AnnouncementListPage_Loaded(object sender, RoutedEventArgs e)
        {
            btnPostNew.Visibility = UserCanPost()
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadAnnouncements();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns true if the signed-in user's role list
        ///                     contains ServiceProvider, Manager, or Admin.
        ///                     Case-insensitive.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private bool UserCanPost()
        {
            if (_accessToken?.Roles == null) return false;

            return _accessToken.Roles.Any(r =>
                r != null &&
                (r.Equals("ServiceProvider", StringComparison.OrdinalIgnoreCase) ||
                 r.Equals("Manager",         StringComparison.OrdinalIgnoreCase) ||
                 r.Equals("Admin",           StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Fetches announcements from the manager using the
        ///                     current state of the Active-Only checkbox and
        ///                     binds the results. Empty state is shown when the
        ///                     list is zero-length.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void LoadAnnouncements()
        {
            try
            {
                bool activeOnly = chkActiveOnly.IsChecked == true;

                List<Announcement> results =
                    _announcementManager.GetAnnouncements(activeOnly);

                dgAnnouncements.ItemsSource = results;

                bool any = results != null && results.Count > 0;
                dgAnnouncements.Visibility = any
                    ? Visibility.Visible : Visibility.Collapsed;
                bdrNoResults.Visibility = any
                    ? Visibility.Collapsed : Visibility.Visible;

                txtNoResultsMessage.Text = activeOnly
                    ? "No announcements are currently being displayed."
                    : "No announcements exist yet.";

                int count = results?.Count ?? 0;
                txtResultsCount.Text = activeOnly
                    ? $"Showing {count} currently-active announcement(s)"
                    : $"Showing {count} announcement(s) total";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load announcements:\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Reloads when the active-only toggle changes.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void chkActiveOnly_Toggled(object sender, RoutedEventArgs e)
        {
            // chkActiveOnly may fire during InitializeComponent before we have
            // a manager. Guard against that.
            if (_announcementManager == null || !IsLoaded) return;
            LoadAnnouncements();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Refresh from source.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAnnouncements();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Post New button — navigates to the Add-mode
        ///                     constructor of AnnouncementAddEditViewPage.
        ///                     Only reachable when the button is visible, so
        ///                     the role check done by the Loaded handler is
        ///                     authoritative; this method trusts it.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnPostNew_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(
                new AnnouncementAddEditViewPage(_announcementManager));
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Double-click on a row opens that announcement
        ///                     in the existing detail / edit page.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void dgAnnouncements_MouseDoubleClick(
            object sender, MouseButtonEventArgs e)
        {
            if (dgAnnouncements.SelectedItem is Announcement selected)
            {
                NavigateToDetail(selected);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            View hyperlink in the row template — same
        ///                     navigation target as double-click.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void ViewDetail_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Hyperlink link &&
                link.DataContext is Announcement row)
            {
                NavigateToDetail(row);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Shared helper so both entry points (double-click
        ///                     and View hyperlink) use the same constructor call.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void NavigateToDetail(Announcement announcement)
        {
            if (announcement == null) return;

            try
            {
                NavigationService?.Navigate(
                    new AnnouncementAddEditViewPage(
                        _announcementManager, announcement));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not open the announcement detail page:\n\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
