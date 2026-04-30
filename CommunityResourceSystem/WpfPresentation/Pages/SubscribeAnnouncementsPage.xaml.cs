using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Code-behind for SubscribeAnnouncementsPage. Shows available
    ///          announcement groups and the user's current subscriptions.
    ///          User can subscribe to new groups or unsubscribe from existing ones.
    ///          Implements CRS-SR-42 (Subscribe for Announcements).
    ///          Login required — actor is Referral Recipient.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class SubscribeAnnouncementsPage : Page
    {
        private readonly IAnnouncementSubscriptionManager _subscriptionManager;
        private readonly UserVM _accessToken;
        private List<string> _allGroups = new();
        private List<AnnouncementSubscription> _subscriptions = new();

        public SubscribeAnnouncementsPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _subscriptionManager = new AnnouncementSubscriptionManager();
            InitializeComponent();
            Loaded += SubscribeAnnouncementsPage_Loaded;
        }

        public SubscribeAnnouncementsPage(
            UserVM accessToken,
            IAnnouncementSubscriptionManager subscriptionManager)
        {
            _accessToken = accessToken;
            _subscriptionManager = subscriptionManager;
            InitializeComponent();
            Loaded += SubscribeAnnouncementsPage_Loaded;
        }

        private void SubscribeAnnouncementsPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves available groups and the user's current subscriptions
        ///          from the manager and refreshes the list displays.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadData()
        {
            try
            {
                _allGroups = _subscriptionManager.GetAvailableGroups();
                _subscriptions = _subscriptionManager
                    .GetSubscriptionsByUser(_accessToken.UserID);
                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading subscription data:\n\n{ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Rebuilds the Available and My Subscriptions list boxes from
        ///          current in-memory state. Also updates the subscription count label
        ///          and clears any prior status message.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void RefreshLists()
        {
            var subscribedGroups = _subscriptions
                .Select(s => s.GroupsName)
                .ToHashSet();

            // Available = all groups the user is NOT already subscribed to
            lstAvailableGroups.ItemsSource = _allGroups
                .Where(g => !subscribedGroups.Contains(g))
                .ToList();

            lstMySubscriptions.ItemsSource = _subscriptions
                .Select(s => s.GroupsName)
                .ToList();

            txtSubCount.Text = _subscriptions.Count switch
            {
                0 => "No active subscriptions",
                1 => "1 active subscription",
                _ => $"{_subscriptions.Count} active subscriptions"
            };

            txtStatusMessage.Text = string.Empty;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Subscribes the user to the selected group.
        ///          Maps to CRS-SR-42 Normal Flow steps 2-3.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSubscribe_Click(object sender, RoutedEventArgs e)
        {
            string selectedGroup = lstAvailableGroups.SelectedItem as string;
            if (selectedGroup == null)
            {
                txtStatusMessage.Text = "Please select a group to subscribe to.";
                return;
            }

            try
            {
                _subscriptionManager.Subscribe(_accessToken.UserID, selectedGroup);
                _subscriptions = _subscriptionManager
                    .GetSubscriptionsByUser(_accessToken.UserID);
                RefreshLists();
                txtStatusMessage.Text =
                    $"✓ Subscribed to \"{selectedGroup}\"";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to subscribe:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Unsubscribes the user from the selected group.
        ///          Maps to CRS-SR-42 Alternative Flow: recipient changes preferences.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnUnsubscribe_Click(object sender, RoutedEventArgs e)
        {
            string selectedGroup = lstMySubscriptions.SelectedItem as string;
            if (selectedGroup == null)
            {
                txtStatusMessage.Text =
                    "Please select a subscription to remove.";
                return;
            }

            var confirm = MessageBox.Show(
                $"Unsubscribe from \"{selectedGroup}\"?",
                "Confirm Unsubscribe",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _subscriptionManager.Unsubscribe(
                    _accessToken.UserID, selectedGroup);
                _subscriptions = _subscriptionManager
                    .GetSubscriptionsByUser(_accessToken.UserID);
                RefreshLists();
                txtStatusMessage.Text =
                    $"✓ Unsubscribed from \"{selectedGroup}\"";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to unsubscribe:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Navigates back in the frame stack when a back entry is available.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(new HomePage(_accessToken));
        }
    }
}